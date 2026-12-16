using System.ComponentModel.DataAnnotations;

namespace quản_lý_sự_kiện.Models.Entities;

public class Ticket
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid OrderId { get; set; }

    public Guid TicketTypeId { get; set; }

    /// <summary>Định dạng: TKT-XXXXXXXXXXXX</summary>
    [Required, MaxLength(64)]
    public string TicketCode { get; set; } = string.Empty;

    /// <summary>HMAC-SHA256(TicketCode + "|" + EventId, QrSecretKey)</summary>
    [Required, MaxLength(128)]
    public string QrSignature { get; set; } = string.Empty;

    public bool IsCheckedIn { get; set; }

    public DateTime? CheckedInAt { get; set; }

    public Guid? CheckedInBy { get; set; }

    // Navigation properties
    public Order Order { get; set; } = null!;
    public TicketType TicketType { get; set; } = null!;
    public User? CheckedInByUser { get; set; }
}
