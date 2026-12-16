using System.ComponentModel.DataAnnotations;

namespace quản_lý_sự_kiện.Models.Entities;

public class Event
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid OrganizerId { get; set; }

    [Required, MaxLength(255)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(255)]
    public string Slug { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Category { get; set; } = EventCategories.Music;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string City { get; set; } = string.Empty;

    [Required, MaxLength(255)]
    public string VenueName { get; set; } = string.Empty;

    [Required, MaxLength(500)]
    public string VenueAddress { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? BannerUrl { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    [Required, MaxLength(30)]
    public string Status { get; set; } = EventStatuses.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public User Organizer { get; set; } = null!;
    public ICollection<TicketType> TicketTypes { get; set; } = new List<TicketType>();
    public ICollection<Voucher> Vouchers { get; set; } = new List<Voucher>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<EventFaq> Faqs { get; set; } = new List<EventFaq>();
}
