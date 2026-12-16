using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using quản_lý_sự_kiện.Data;
using quản_lý_sự_kiện.Models.Entities;
using quản_lý_sự_kiện.Models.ViewModels;
using quản_lý_sự_kiện.Services;

namespace quản_lý_sự_kiện.Controllers;

public class EventController : Controller
{
    private const int PageSize = 9;
    private readonly AppDbContext _db;

    public EventController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? keyword,
        string? city,
        string? category,
        decimal? maxPrice,
        string? sortBy = "soonest",
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        var normalizedSort = sortBy is "soonest" or "price_asc" or "price_desc" or "newest"
            ? sortBy
            : "soonest";

        var query = _db.Events
            .AsNoTracking()
            .Where(e => e.Status == EventStatuses.Published);

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var term = keyword.Trim();
            query = query.Where(e =>
                e.Title.Contains(term) ||
                e.Description.Contains(term) ||
                e.VenueName.Contains(term) ||
                e.City.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(city))
        {
            var selectedCity = city.Trim();
            query = query.Where(e => e.City == selectedCity);
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            var selectedCategory = category.Trim();
            query = query.Where(e => e.Category == selectedCategory);
        }

        if (maxPrice.HasValue && maxPrice.Value >= 0)
        {
            query = query.Where(e => e.TicketTypes.Any(t => t.Price <= maxPrice.Value));
        }

        var projected = query.Select(e => new EventCardViewModel
        {
            Id = e.Id,
            Title = e.Title,
            Slug = e.Slug,
            Category = e.Category,
            City = e.City,
            VenueName = e.VenueName,
            BannerUrl = e.BannerUrl,
            StartTime = e.StartTime,
            EndTime = e.EndTime,
            MinPrice = e.TicketTypes.Any() ? e.TicketTypes.Min(t => t.Price) : null,
            MaxPrice = e.TicketTypes.Any() ? e.TicketTypes.Max(t => t.Price) : null,
            TotalAvailableTickets = e.TicketTypes.Sum(t => t.TotalQuantity - t.SoldQuantity - t.ReservedQuantity)
        });

        projected = normalizedSort switch
        {
            "price_asc" => projected.OrderBy(e => e.MinPrice ?? decimal.MaxValue).ThenBy(e => e.StartTime),
            "price_desc" => projected.OrderByDescending(e => e.MinPrice ?? 0m).ThenBy(e => e.StartTime),
            "newest" => projected.OrderByDescending(e => e.StartTime),
            _ => projected.OrderBy(e => e.StartTime)
        };

        var totalCount = await projected.CountAsync(cancellationToken);
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)PageSize));
        if (page > totalPages)
        {
            page = totalPages;
        }

        var items = await projected
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync(cancellationToken);

        var cities = await _db.Events
            .AsNoTracking()
            .Where(e => e.Status == EventStatuses.Published)
            .Select(e => e.City)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync(cancellationToken);

        var vm = new EventListViewModel
        {
            Events = items,
            AvailableCities = cities,
            Keyword = keyword,
            City = city,
            Category = category,
            MaxPrice = maxPrice,
            SortBy = normalizedSort,
            Page = page,
            TotalPages = totalPages,
            TotalCount = totalCount
        };

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> Detail(string slug, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(slug))
        {
            return NotFound();
        }

        var ev = await _db.Events
            .AsNoTracking()
            .Include(e => e.Organizer)
            .Include(e => e.TicketTypes)
            .Include(e => e.Faqs)
            .FirstOrDefaultAsync(e => e.Slug == slug, cancellationToken);

        if (ev == null)
        {
            return NotFound();
        }

        var currentUserId = User.GetUserId();
        var isAdmin = User.IsInRole(UserRoles.Admin);
        var isOwner = currentUserId.HasValue && ev.OrganizerId == currentUserId.Value;

        if (ev.Status != EventStatuses.Published && !isOwner && !isAdmin)
        {
            return NotFound();
        }

        var now = DateTime.UtcNow;
        var ticketTypes = ev.TicketTypes
            .OrderBy(t => t.Price)
            .Select(t =>
            {
                var available = Math.Max(0, t.TotalQuantity - t.SoldQuantity - t.ReservedQuantity);
                var isSoldOut = available == 0;
                var notStarted = now < t.SaleStartTime;
                var ended = now > t.SaleEndTime;
                var isOnSale = ev.Status == EventStatuses.Published && !isSoldOut && !notStarted && !ended;

                var (label, badge) = (ev.Status != EventStatuses.Published, isSoldOut, notStarted, ended) switch
                {
                    (true, _, _, _) => ("Chưa mở công khai", "badge-soft-secondary"),
                    (_, true, _, _) => ("Hết vé", "badge-soft-danger"),
                    (_, _, true, _) => ("Sắp mở bán", "badge-soft-info"),
                    (_, _, _, true) => ("Ngừng bán", "badge-soft-dark"),
                    _ => ("Đang mở bán", "badge-soft-success")
                };

                return new TicketTypePublicViewModel
                {
                    Id = t.Id,
                    Name = t.Name,
                    Description = t.Description,
                    Price = t.Price,
                    TotalQuantity = t.TotalQuantity,
                    AvailableQuantity = available,
                    SaleStartTime = t.SaleStartTime,
                    SaleEndTime = t.SaleEndTime,
                    IsOnSale = isOnSale,
                    SaleStatusLabel = label,
                    SaleStatusBadgeClass = badge
                };
            })
            .ToList();

        var platformFaqs = await _db.EventFaqs
            .AsNoTracking()
            .Where(f => f.EventId == null)
            .OrderBy(f => f.Category)
            .Select(f => new FaqItemViewModel
            {
                Id = f.Id,
                Category = f.Category,
                Question = f.Question,
                Answer = f.Answer,
                IsEventSpecific = false
            })
            .ToListAsync(cancellationToken);

        var related = await _db.Events
            .AsNoTracking()
            .Where(e => e.Status == EventStatuses.Published && e.Id != ev.Id && (e.Category == ev.Category || e.City == ev.City))
            .OrderBy(e => e.StartTime)
            .Take(3)
            .Select(e => new EventCardViewModel
            {
                Id = e.Id,
                Title = e.Title,
                Slug = e.Slug,
                Category = e.Category,
                City = e.City,
                VenueName = e.VenueName,
                BannerUrl = e.BannerUrl,
                StartTime = e.StartTime,
                EndTime = e.EndTime,
                MinPrice = e.TicketTypes.Any() ? e.TicketTypes.Min(t => t.Price) : null,
                MaxPrice = e.TicketTypes.Any() ? e.TicketTypes.Max(t => t.Price) : null,
                TotalAvailableTickets = e.TicketTypes.Sum(t => t.TotalQuantity - t.SoldQuantity - t.ReservedQuantity)
            })
            .ToListAsync(cancellationToken);

        var vm = new EventDetailViewModel
        {
            Id = ev.Id,
            Title = ev.Title,
            Slug = ev.Slug,
            Category = ev.Category,
            Description = ev.Description,
            City = ev.City,
            VenueName = ev.VenueName,
            VenueAddress = ev.VenueAddress,
            BannerUrl = ev.BannerUrl,
            StartTime = ev.StartTime,
            EndTime = ev.EndTime,
            Status = ev.Status,
            OrganizerName = ev.Organizer.FullName,
            MinPrice = ticketTypes.Count > 0 ? ticketTypes.Min(t => t.Price) : null,
            MaxPrice = ticketTypes.Count > 0 ? ticketTypes.Max(t => t.Price) : null,
            TotalAvailableTickets = ticketTypes.Sum(t => t.AvailableQuantity),
            IsPreviewMode = ev.Status != EventStatuses.Published,
            CanManageEvent = isOwner || isAdmin,
            TicketTypes = ticketTypes,
            EventFaqs = ev.Faqs
                .OrderByDescending(f => f.UpdatedAt)
                .Select(f => new FaqItemViewModel
                {
                    Id = f.Id,
                    Category = f.Category,
                    Question = f.Question,
                    Answer = f.Answer,
                    IsEventSpecific = true
                })
                .ToList(),
            PlatformFaqs = platformFaqs,
            RelatedEvents = related
        };

        return View(vm);
    }
}
