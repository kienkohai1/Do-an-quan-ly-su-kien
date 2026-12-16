using System.ComponentModel.DataAnnotations;

namespace quản_lý_sự_kiện.Models.Entities;

public class Order
{
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Định dạng: ORD-YYYYMMDD-XXXXXX</summary>
    [Required, MaxLength(50)]
    public string OrderCode { get; set; } = string.Empty;

    public Guid UserId { get; set; }

    public Guid EventId { get; set; }

    public Guid? VoucherId { get; set; }

    public decimal SubTotal { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal TotalAmount { get; set; }

    [Required, MaxLength(30)]
    public string Status { get; set; } = OrderStatuses.Pending;

    [MaxLength(50)]
    public string? PaymentMethod { get; set; }

    [MaxLength(100)]
    public string? PaymentTransactionId { get; set; }

    public DateTime ExpiresAt { get; set; }

    public DateTime? PaidAt { get; set; }

    [Timestamp]
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public User User { get; set; } = null!;
    public Event Event { get; set; } = null!;
    public Voucher? Voucher { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    public ICollection<PaymentTransaction> PaymentTransactions { get; set; } = new List<PaymentTransaction>();
}
