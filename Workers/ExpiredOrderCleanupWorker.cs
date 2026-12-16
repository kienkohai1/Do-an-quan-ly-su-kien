using Microsoft.EntityFrameworkCore;
using quản_lý_sự_kiện.Data;
using quản_lý_sự_kiện.Models.Entities;
using quản_lý_sự_kiện.Services;

namespace quản_lý_sự_kiện.Workers;

public class ExpiredOrderCleanupWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ExpiredOrderCleanupWorker> _logger;

    public ExpiredOrderCleanupWorker(
        IServiceScopeFactory scopeFactory,
        ILogger<ExpiredOrderCleanupWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(30));

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await CleanupExpiredOrdersAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi trong ExpiredOrderCleanupWorker khi dọn dẹp đơn quá hạn.");
            }

            try
            {
                if (!await timer.WaitForNextTickAsync(stoppingToken))
                {
                    break;
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }
    }

    private async Task CleanupExpiredOrdersAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var bookingService = scope.ServiceProvider.GetRequiredService<IBookingService>();

        var now = DateTime.UtcNow;
        var expiredIds = await db.Orders
            .AsNoTracking()
            .Where(o => o.Status == OrderStatuses.Pending && o.ExpiresAt < now)
            .OrderBy(o => o.ExpiresAt)
            .Select(o => o.Id)
            .Take(50)
            .ToListAsync(ct);

        if (expiredIds.Count == 0)
        {
            return;
        }

        var cleanedCount = 0;
        foreach (var orderId in expiredIds)
        {
            if (ct.IsCancellationRequested)
            {
                break;
            }

            try
            {
                if (await bookingService.ExpireSingleOrderAsync(orderId, ct))
                {
                    cleanedCount++;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Không thể nhả vé cho đơn quá hạn {OrderId}.", orderId);
            }
        }

        if (cleanedCount > 0)
        {
            _logger.LogInformation("Đã tự động nhả vé cho {Count} đơn hàng hết hạn giữ chỗ.", cleanedCount);
        }
    }
}
