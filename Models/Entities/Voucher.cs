using System.ComponentModel.DataAnnotations;

namespace quản_lý_sự_kiện.Models.Entities;

public class Voucher
{
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>NULL = áp dụng toàn sàn</summary>
    public Guid? EventId { get; set; }

    [Required, MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string DiscountType { get; set; } = DiscountTypes.Percent;

    public decimal DiscountValue { get; set; }

    public int MaxUsage { get; set; }

    public int UsedCount { get; set; }

    public DateTime ValidFrom { get; set; }

    public DateTime ValidTo { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation properties
    public Event? Event { get; set; }
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
