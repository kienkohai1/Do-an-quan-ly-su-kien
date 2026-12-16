using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using quản_lý_sự_kiện.Data;
using quản_lý_sự_kiện.Models;
using quản_lý_sự_kiện.Models.Entities;
using quản_lý_sự_kiện.Models.ViewModels;

namespace quản_lý_sự_kiện.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;

    public HomeController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var publishedQuery = _db.Events
            .AsNoTracking()
            .Where(e => e.Status == EventStatuses.Published);

        var totalPublished = await publishedQuery.CountAsync(cancellationToken);

        var featured = await publishedQuery
            .OrderBy(e => e.StartTime)
            .Take(6)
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

        var cities = await publishedQuery
            .Select(e => e.City)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync(cancellationToken);

        var faqs = await _db.EventFaqs
            .AsNoTracking()
            .Where(f => f.EventId == null)
            .OrderBy(f => f.Category)
            .ThenByDescending(f => f.UpdatedAt)
            .Take(5)
            .Select(f => new FaqItemViewModel
            {
                Id = f.Id,
                Category = f.Category,
                Question = f.Question,
                Answer = f.Answer,
                IsEventSpecific = false
            })
            .ToListAsync(cancellationToken);

        var vm = new HomeIndexViewModel
        {
            FeaturedEvents = featured,
            AvailableCities = cities,
            PlatformFaqs = faqs,
            TotalPublishedEvents = totalPublished
        };

        return View(vm);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
