using System.ComponentModel.DataAnnotations;

namespace quản_lý_sự_kiện.Models.Entities;

public class EventFaq
{
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>NULL = Chính sách chung của sàn</summary>
    public Guid? EventId { get; set; }

    [Required, MaxLength(50)]
    public string Category { get; set; } = "General";

    [Required, MaxLength(500)]
    public string Question { get; set; } = string.Empty;

    [Required]
    public string Answer { get; set; } = string.Empty;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Event? Event { get; set; }
}
