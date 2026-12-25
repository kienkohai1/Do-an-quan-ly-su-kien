using System.ComponentModel.DataAnnotations;
using quản_lý_sự_kiện.Models.Entities;

namespace quản_lý_sự_kiện.Models.ViewModels;

public class OrganizerEventRowViewModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public int TicketTypeCount { get; set; }
    public int TotalQuantity { get; set; }
    public int SoldQuantity { get; set; }
    public int ReservedQuantity { get; set; }
    public decimal Revenue { get; set; }
}

public class OrganizerDashboardViewModel
{
    public int TotalEvents { get; set; }
    public int PublishedEvents { get; set; }
    public int PendingEvents { get; set; }
    public int TotalTicketsSold { get; set; }
    public decimal TotalRevenue { get; set; }
    public string? StatusFilter { get; set; }
    public List<OrganizerEventRowViewModel> Events { get; set; } = new();
}

public class EventFormViewModel
{
    public Guid? Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên sự kiện.")]
    [StringLength(255, MinimumLength = 5, ErrorMessage = "Tên sự kiện phải từ 5 đến 255 ký tự.")]
    [Display(Name = "Tên sự kiện")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn thể loại.")]
    [Display(Name = "Thể loại")]
    public string Category { get; set; } = EventCategories.Music;

    [Required(ErrorMessage = "Vui lòng nhập mô tả chi tiết sự kiện.")]
    [MinLength(20, ErrorMessage = "Mô tả cần tối thiểu 20 ký tự.")]
    [Display(Name = "Mô tả chi tiết")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập hoặc chọn thành phố.")]
    [StringLength(100)]
    [Display(Name = "Thành phố")]
    public string City { get; set; } = "Hà Nội";

    [Required(ErrorMessage = "Vui lòng nhập tên địa điểm.")]
    [StringLength(255)]
    [Display(Name = "Tên địa điểm")]
    public string VenueName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập địa chỉ cụ thể.")]
    [StringLength(500)]
    [Display(Name = "Địa chỉ chi tiết")]
    public string VenueAddress { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn thời gian bắt đầu.")]
    [Display(Name = "Thời gian bắt đầu (UTC+7)")]
    public DateTime StartTimeLocal { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn thời gian kết thúc.")]
    [Display(Name = "Thời gian kết thúc (UTC+7)")]
    public DateTime EndTimeLocal { get; set; }

    [Display(Name = "Ảnh banner tải lên (.jpg, .png, .webp ≤ 5MB)")]
    public IFormFile? BannerFile { get; set; }

    [StringLength(500)]
    [Display(Name = "Hoặc đường dẫn ảnh Banner")]
    public string? ExistingBannerUrl { get; set; }

    [Display(Name = "Gửi duyệt ngay sau khi lưu")]
    public bool SubmitForApproval { get; set; } = true;

    public string? CurrentStatus { get; set; }
}

public class TicketTypeFormViewModel
{
    public Guid? Id { get; set; }
    public Guid EventId { get; set; }
    public string? EventTitle { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên hạng vé.")]
    [StringLength(100)]
    [Display(Name = "Tên hạng vé")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Mô tả quyền lợi")]
    public string? Description { get; set; }

    [Range(0, 1000000000, ErrorMessage = "Giá vé không được âm.")]
    [Display(Name = "Giá vé (VNĐ)")]
    public decimal Price { get; set; }

    [Range(1, 1000000, ErrorMessage = "Tổng số lượng vé phải lớn hơn 0.")]
    [Display(Name = "Tổng số lượng")]
    public int TotalQuantity { get; set; } = 50;

    public int SoldQuantity { get; set; }
    public int ReservedQuantity { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn thời gian mở bán.")]
    [Display(Name = "Bắt đầu mở bán (UTC+7)")]
    public DateTime SaleStartTimeLocal { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn thời gian kết thúc bán.")]
    [Display(Name = "Kết thúc mở bán (UTC+7)")]
    public DateTime SaleEndTimeLocal { get; set; }
}

public class VoucherFormViewModel
{
    public Guid? Id { get; set; }
    public Guid? EventId { get; set; }
    public string? EventTitle { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mã giảm giá.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Mã giảm giá từ 3 đến 50 ký tự.")]
    [RegularExpression(@"^[A-Za-z0-9_-]+$", ErrorMessage = "Mã giảm giá chỉ gồm chữ không dấu, số, dấu gạch ngang hoặc gạch dưới.")]
    [Display(Name = "Mã Voucher")]
    public string Code { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Loại giảm giá")]
    public string DiscountType { get; set; } = DiscountTypes.Percent;

    [Range(0.01, 1000000000, ErrorMessage = "Giá trị giảm phải lớn hơn 0.")]
    [Display(Name = "Giá trị giảm")]
    public decimal DiscountValue { get; set; } = 10;

    [Range(1, 1000000, ErrorMessage = "Số lượt tối đa phải lớn hơn 0.")]
    [Display(Name = "Số lượt sử dụng tối đa")]
    public int MaxUsage { get; set; } = 50;

    public int UsedCount { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn ngày hiệu lực.")]
    [Display(Name = "Hiệu lực từ (UTC+7)")]
    public DateTime ValidFromLocal { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn ngày hết hạn.")]
    [Display(Name = "Hiệu lực đến (UTC+7)")]
    public DateTime ValidToLocal { get; set; }

    [Display(Name = "Đang kích hoạt")]
    public bool IsActive { get; set; } = true;
}

public class FaqFormViewModel
{
    public Guid? Id { get; set; }
    public Guid? EventId { get; set; }
    public string? EventTitle { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn danh mục FAQ.")]
    [StringLength(50)]
    [Display(Name = "Danh mục")]
    public string Category { get; set; } = "General";

    [Required(ErrorMessage = "Vui lòng nhập câu hỏi.")]
    [StringLength(500, MinimumLength = 5, ErrorMessage = "Câu hỏi phải từ 5 đến 500 ký tự.")]
    [Display(Name = "Câu hỏi")]
    public string Question { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập nội dung trả lời.")]
    [MinLength(10, ErrorMessage = "Câu trả lời cần tối thiểu 10 ký tự.")]
    [Display(Name = "Câu trả lời")]
    public string Answer { get; set; } = string.Empty;
}

public class OrganizerManageEventViewModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string VenueName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string ActiveTab { get; set; } = "tickets";
    public int TotalQuantity { get; set; }
    public int SoldQuantity { get; set; }
    public int ReservedQuantity { get; set; }
    public decimal Revenue { get; set; }

    public List<TicketType> TicketTypes { get; set; } = new();
    public List<Voucher> Vouchers { get; set; } = new();
    public List<EventFaq> Faqs { get; set; } = new();

    public TicketTypeFormViewModel NewTicketType { get; set; } = new();
    public VoucherFormViewModel NewVoucher { get; set; } = new();
    public FaqFormViewModel NewFaq { get; set; } = new();
}

public class RecentCheckInItemViewModel
{
    public string TicketCode { get; set; } = string.Empty;
    public string TicketTypeName { get; set; } = string.Empty;
    public string AttendeeName { get; set; } = string.Empty;
    public string OrderCode { get; set; } = string.Empty;
    public DateTime CheckedInAt { get; set; }
}

public class OrganizerCheckInViewModel
{
    public Guid EventId { get; set; }
    public string EventTitle { get; set; } = string.Empty;
    public string EventSlug { get; set; } = string.Empty;
    public string EventStatus { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public string VenueName { get; set; } = string.Empty;
    public int TotalSoldTickets { get; set; }
    public int CheckedInTickets { get; set; }
    public List<RecentCheckInItemViewModel> RecentCheckIns { get; set; } = new();
}

public class CheckInRequestDto
{
    public Guid EventId { get; set; }
    public string QrPayload { get; set; } = string.Empty;
}

public class OrganizerOrderRowViewModel
{
    public Guid OrderId { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public string BuyerName { get; set; } = string.Empty;
    public string BuyerEmail { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? PaymentMethod { get; set; }
    public decimal TotalAmount { get; set; }
    public int TicketCount { get; set; }
    public int CheckedInCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? PaidAt { get; set; }
    public bool CanRefund { get; set; }
}

public class OrganizerEventOrdersViewModel
{
    public Guid EventId { get; set; }
    public string EventTitle { get; set; } = string.Empty;
    public string EventSlug { get; set; } = string.Empty;
    public DateTime EventStartTime { get; set; }
    public string? StatusFilter { get; set; }
    public List<OrganizerOrderRowViewModel> Orders { get; set; } = new();
}
