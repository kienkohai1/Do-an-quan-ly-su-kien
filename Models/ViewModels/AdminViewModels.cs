using quản_lý_sự_kiện.Models.Entities;

namespace quản_lý_sự_kiện.Models.ViewModels;

public class AdminEventRowViewModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string OrganizerName { get; set; } = string.Empty;
    public string OrganizerEmail { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int TicketTypeCount { get; set; }
    public int TotalQuantity { get; set; }
    public int SoldQuantity { get; set; }
}

public class AdminDashboardViewModel
{
    public int PendingEventsCount { get; set; }
    public int PublishedEventsCount { get; set; }
    public int TotalUsersCount { get; set; }
    public int GlobalFaqsCount { get; set; }
    public string? StatusFilter { get; set; }
    public string? Keyword { get; set; }
    public List<AdminEventRowViewModel> Events { get; set; } = new();
}

public class AdminUserRowViewModel
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public int OrganizedEventCount { get; set; }
    public int OrderCount { get; set; }
}

public class AdminUsersViewModel
{
    public string? RoleFilter { get; set; }
    public string? Keyword { get; set; }
    public Guid CurrentAdminId { get; set; }
    public List<AdminUserRowViewModel> Users { get; set; } = new();
}

public class AdminFaqsViewModel
{
    public List<EventFaq> GlobalFaqs { get; set; } = new();
    public FaqFormViewModel NewFaq { get; set; } = new();
}

public class AdminVouchersViewModel
{
    public List<Voucher> GlobalVouchers { get; set; } = new();
    public VoucherFormViewModel NewVoucher { get; set; } = new();
}

public class AdminSupportTicketRowViewModel
{
    public Guid Id { get; set; }
    public string TicketNumber { get; set; } = string.Empty;
    public string? UserName { get; set; }
    public string? UserEmail { get; set; }
    public string? OrderCode { get; set; }
    public string SessionId { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class AdminSupportTicketsViewModel
{
    public string? StatusFilter { get; set; }
    public List<AdminSupportTicketRowViewModel> Tickets { get; set; } = new();
}
