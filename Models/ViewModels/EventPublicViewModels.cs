namespace quản_lý_sự_kiện.Models.ViewModels;

public class EventCardViewModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string VenueName { get; set; } = string.Empty;
    public string? BannerUrl { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public int TotalAvailableTickets { get; set; }
}

public class HomeIndexViewModel
{
    public List<EventCardViewModel> FeaturedEvents { get; set; } = new();
    public List<string> AvailableCities { get; set; } = new();
    public List<FaqItemViewModel> PlatformFaqs { get; set; } = new();
    public int TotalPublishedEvents { get; set; }
}

public class EventListViewModel
{
    public List<EventCardViewModel> Events { get; set; } = new();
    public List<string> AvailableCities { get; set; } = new();
    public string? Keyword { get; set; }
    public string? City { get; set; }
    public string? Category { get; set; }
    public decimal? MaxPrice { get; set; }
    public string SortBy { get; set; } = "soonest";
    public int Page { get; set; } = 1;
    public int TotalPages { get; set; }
    public int TotalCount { get; set; }
}

public class TicketTypePublicViewModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int TotalQuantity { get; set; }
    public int AvailableQuantity { get; set; }
    public DateTime SaleStartTime { get; set; }
    public DateTime SaleEndTime { get; set; }
    public bool IsOnSale { get; set; }
    public string SaleStatusLabel { get; set; } = string.Empty;
    public string SaleStatusBadgeClass { get; set; } = "badge-soft-secondary";
}

public class FaqItemViewModel
{
    public Guid Id { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
    public bool IsEventSpecific { get; set; }
}

public class EventDetailViewModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string VenueName { get; set; } = string.Empty;
    public string VenueAddress { get; set; } = string.Empty;
    public string? BannerUrl { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string Status { get; set; } = string.Empty;
    public string OrganizerName { get; set; } = string.Empty;
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public int TotalAvailableTickets { get; set; }
    public bool IsPreviewMode { get; set; }
    public bool CanManageEvent { get; set; }
    public List<TicketTypePublicViewModel> TicketTypes { get; set; } = new();
    public List<FaqItemViewModel> EventFaqs { get; set; } = new();
    public List<FaqItemViewModel> PlatformFaqs { get; set; } = new();
    public List<EventCardViewModel> RelatedEvents { get; set; } = new();
}
