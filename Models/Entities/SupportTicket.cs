using System.ComponentModel.DataAnnotations;

namespace quản_lý_sự_kiện.Models.Entities;

public class SupportTicket
{
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Định dạng: SUP-YYYYMMDD-XXXX</summary>
    [Required, MaxLength(50)]
    public string TicketNumber { get; set; } = string.Empty;

    public Guid? UserId { get; set; }

    [MaxLength(50)]
    public string? OrderCode { get; set; }

    [Required, MaxLength(100)]
    public string SessionId { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Category { get; set; } = SupportTicketCategories.Other;

    [Required, MaxLength(1000)]
    public string Summary { get; set; } = string.Empty;

    [Required, MaxLength(30)]
    public string Status { get; set; } = SupportTicketStatuses.Open;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public User? User { get; set; }
}
