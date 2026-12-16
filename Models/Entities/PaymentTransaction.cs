using System.ComponentModel.DataAnnotations;

namespace quản_lý_sự_kiện.Models.Entities;

public class PaymentTransaction
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid OrderId { get; set; }

    [Required, MaxLength(50)]
    public string Gateway { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? ExternalTransactionId { get; set; }

    public decimal Amount { get; set; }

    [Required, MaxLength(30)]
    public string Status { get; set; } = PaymentTransactionStatuses.Initiated;

    public string? RawPayload { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Order Order { get; set; } = null!;
}
