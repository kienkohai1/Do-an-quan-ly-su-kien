using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using quản_lý_sự_kiện.Data;
using quản_lý_sự_kiện.Models.Entities;

namespace quản_lý_sự_kiện.Services;

public sealed record RebuildSyncResult(bool Success, int EventsIndexed, int FaqsIndexed, string? ErrorMessage = null);

/// <summary>
/// Đồng bộ dữ liệu sự kiện và FAQ sang Python AI Service (SPEC 7.3 & 8.1).
/// </summary>
public interface IAiSyncService
{
    Task SyncEventAsync(Guid eventId, CancellationToken cancellationToken = default);
    Task DeleteEventAsync(Guid eventId, CancellationToken cancellationToken = default);
    Task SyncFaqAsync(Guid faqId, CancellationToken cancellationToken = default);
    Task DeleteFaqAsync(Guid faqId, CancellationToken cancellationToken = default);
    Task<RebuildSyncResult> RebuildAllAsync(CancellationToken cancellationToken = default);
}

public class NoOpAiSyncService : IAiSyncService
{
    private readonly ILogger<NoOpAiSyncService> _logger;

    public NoOpAiSyncService(ILogger<NoOpAiSyncService> logger)
    {
        _logger = logger;
    }

    public Task SyncEventAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("[AiSync NoOp] SyncEvent {EventId}", eventId);
        return Task.CompletedTask;
    }

    public Task DeleteEventAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("[AiSync NoOp] DeleteEvent {EventId}", eventId);
        return Task.CompletedTask;
    }

    public Task SyncFaqAsync(Guid faqId, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("[AiSync NoOp] SyncFaq {FaqId}", faqId);
        return Task.CompletedTask;
    }

    public Task DeleteFaqAsync(Guid faqId, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("[AiSync NoOp] DeleteFaq {FaqId}", faqId);
        return Task.CompletedTask;
    }

    public Task<RebuildSyncResult> RebuildAllAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(new RebuildSyncResult(false, 0, 0, "NoOpAiSyncService đang được bật."));
    }
}

public class HttpAiSyncService : IAiSyncService
{
    private readonly HttpClient _httpClient;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<HttpAiSyncService> _logger;

    public HttpAiSyncService(
        HttpClient httpClient,
        IServiceScopeFactory scopeFactory,
        ILogger<HttpAiSyncService> logger)
    {
        _httpClient = httpClient;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public async Task SyncEventAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var ev = await db.Events
                .AsNoTracking()
                .Include(e => e.TicketTypes)
                .FirstOrDefaultAsync(e => e.Id == eventId, cancellationToken);

            if (ev == null || ev.Status != EventStatuses.Published)
            {
                await DeleteEventAsync(eventId, cancellationToken);
                return;
            }

            var payload = BuildEventSyncPayload(ev);
            using var response = await _httpClient.PostAsJsonAsync("internal/sync/event", payload, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Đồng bộ Event {EventId} sang AI Service thất bại ({StatusCode}).", eventId, response.StatusCode);
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            _logger.LogWarning(ex, "Không thể kết nối AI Service khi đồng bộ Event {EventId}. Có thể dùng nút Re-sync Vector DB sau.", eventId);
        }
    }

    public async Task DeleteEventAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await _httpClient.DeleteAsync($"internal/sync/event/{eventId:D}", cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Xóa Event {EventId} khỏi AI Service thất bại ({StatusCode}).", eventId, response.StatusCode);
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            _logger.LogWarning(ex, "Không thể kết nối AI Service khi xóa Event {EventId}.", eventId);
        }
    }

    public async Task SyncFaqAsync(Guid faqId, CancellationToken cancellationToken = default)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var faq = await db.EventFaqs
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.Id == faqId, cancellationToken);

            if (faq == null)
            {
                await DeleteFaqAsync(faqId, cancellationToken);
                return;
            }

            var payload = BuildFaqSyncPayload(faq);
            using var response = await _httpClient.PostAsJsonAsync("internal/sync/faq", payload, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Đồng bộ FAQ {FaqId} sang AI Service thất bại ({StatusCode}).", faqId, response.StatusCode);
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            _logger.LogWarning(ex, "Không thể kết nối AI Service khi đồng bộ FAQ {FaqId}.", faqId);
        }
    }

    public async Task DeleteFaqAsync(Guid faqId, CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await _httpClient.DeleteAsync($"internal/sync/faq/{faqId:D}", cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Xóa FAQ {FaqId} khỏi AI Service thất bại ({StatusCode}).", faqId, response.StatusCode);
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            _logger.LogWarning(ex, "Không thể kết nối AI Service khi xóa FAQ {FaqId}.", faqId);
        }
    }

    public async Task<RebuildSyncResult> RebuildAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var publishedEvents = await db.Events
                .AsNoTracking()
                .Include(e => e.TicketTypes)
                .Where(e => e.Status == EventStatuses.Published)
                .ToListAsync(cancellationToken);

            var allFaqs = await db.EventFaqs
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            var request = new RebuildSyncRequestDto
            {
                Events = publishedEvents.Select(BuildEventSyncPayload).ToList(),
                Faqs = allFaqs.Select(BuildFaqSyncPayload).ToList()
            };

            using var response = await _httpClient.PostAsJsonAsync("internal/sync/rebuild", request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync(cancellationToken);
                return new RebuildSyncResult(false, 0, 0, $"AI Service trả về {(int)response.StatusCode}: {body}");
            }

            var result = await response.Content.ReadFromJsonAsync<RebuildSyncResponseDto>(cancellationToken: cancellationToken);
            return result == null
                ? new RebuildSyncResult(false, 0, 0, "Phản hồi từ AI Service không hợp lệ.")
                : new RebuildSyncResult(true, result.EventsIndexed, result.FaqsIndexed);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            _logger.LogWarning(ex, "Không thể kết nối tới AI Service để Re-sync Vector DB.");
            return new RebuildSyncResult(false, 0, 0, "Không kết nối được tới AI Service (hãy kiểm tra dịch vụ Python FastAPI đang chạy tại port 8000).");
        }
    }

    private static EventSyncDto BuildEventSyncPayload(Event ev)
    {
        var minPrice = ev.TicketTypes.Count > 0 ? ev.TicketTypes.Min(t => t.Price) : 0m;
        var maxPrice = ev.TicketTypes.Count > 0 ? ev.TicketTypes.Max(t => t.Price) : 0m;

        return new EventSyncDto
        {
            EventId = ev.Id.ToString("D"),
            Title = ev.Title,
            Slug = ev.Slug,
            Category = ev.Category,
            Description = ev.Description,
            City = ev.City,
            VenueName = ev.VenueName,
            StartTime = VietnamTimeHelper.FormatIsoVietnam(ev.StartTime),
            MinPrice = minPrice,
            MaxPrice = maxPrice,
            Status = ev.Status
        };
    }

    private static FaqSyncDto BuildFaqSyncPayload(EventFaq faq)
    {
        return new FaqSyncDto
        {
            FaqId = faq.Id.ToString("D"),
            EventId = faq.EventId?.ToString("D"),
            Category = faq.Category,
            Question = faq.Question,
            Answer = faq.Answer
        };
    }

    private sealed class EventSyncDto
    {
        [JsonPropertyName("event_id")] public string EventId { get; set; } = string.Empty;
        [JsonPropertyName("title")] public string Title { get; set; } = string.Empty;
        [JsonPropertyName("slug")] public string Slug { get; set; } = string.Empty;
        [JsonPropertyName("category")] public string Category { get; set; } = string.Empty;
        [JsonPropertyName("description")] public string Description { get; set; } = string.Empty;
        [JsonPropertyName("city")] public string City { get; set; } = string.Empty;
        [JsonPropertyName("venue_name")] public string VenueName { get; set; } = string.Empty;
        [JsonPropertyName("start_time")] public string StartTime { get; set; } = string.Empty;
        [JsonPropertyName("min_price")] public decimal MinPrice { get; set; }
        [JsonPropertyName("max_price")] public decimal MaxPrice { get; set; }
        [JsonPropertyName("status")] public string Status { get; set; } = string.Empty;
    }

    private sealed class FaqSyncDto
    {
        [JsonPropertyName("faq_id")] public string FaqId { get; set; } = string.Empty;
        [JsonPropertyName("event_id")] public string? EventId { get; set; }
        [JsonPropertyName("category")] public string Category { get; set; } = string.Empty;
        [JsonPropertyName("question")] public string Question { get; set; } = string.Empty;
        [JsonPropertyName("answer")] public string Answer { get; set; } = string.Empty;
    }

    private sealed class RebuildSyncRequestDto
    {
        [JsonPropertyName("events")] public List<EventSyncDto> Events { get; set; } = new();
        [JsonPropertyName("faqs")] public List<FaqSyncDto> Faqs { get; set; } = new();
    }

    private sealed class RebuildSyncResponseDto
    {
        [JsonPropertyName("events_indexed")] public int EventsIndexed { get; set; }
        [JsonPropertyName("faqs_indexed")] public int FaqsIndexed { get; set; }
    }
}
