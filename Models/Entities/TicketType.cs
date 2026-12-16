using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace quản_lý_sự_kiện.Models.Entities;

public class TicketType
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid EventId { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int TotalQuantity { get; set; }

    public int SoldQuantity { get; set; }

    public int ReservedQuantity { get; set; }

    public DateTime SaleStartTime { get; set; }

    public DateTime SaleEndTime { get; set; }

    [NotMapped]
    public int AvailableQuantity => TotalQuantity - SoldQuantity - ReservedQuantity;

    // Navigation properties
    public Event Event { get; set; } = null!;
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
