using quản_lý_sự_kiện.Models.Entities;

namespace quản_lý_sự_kiện.Services;

public static class EventDisplayHelper
{
    public static readonly string[] AllCategories =
    {
        EventCategories.Music,
        EventCategories.Workshop,
        EventCategories.Conference,
        EventCategories.Sports,
        EventCategories.Art
    };

    public static readonly string[] SuggestedCities =
    {
        "Hà Nội",
        "TP.HCM",
        "Đà Nẵng",
        "Hải Phòng",
        "Cần Thơ",
        "Huế",
        "Nha Trang",
        "Đà Lạt"
    };

    public static readonly string[] FaqCategories =
    {
        "General",
        "Refund",
        "CheckIn",
        "Invoice"
    };

    public static string CategoryLabel(string? category) => category switch
    {
        EventCategories.Music => "Âm nhạc",
        EventCategories.Workshop => "Workshop",
        EventCategories.Conference => "Hội nghị",
        EventCategories.Sports => "Thể thao",
        EventCategories.Art => "Nghệ thuật",
        _ => category ?? "Khác"
    };

    public static string CategoryIcon(string? category) => category switch
    {
        EventCategories.Music => "bi-music-note-beamed",
        EventCategories.Workshop => "bi-tools",
        EventCategories.Conference => "bi-mic",
        EventCategories.Sports => "bi-trophy",
        EventCategories.Art => "bi-palette",
        _ => "bi-calendar-event"
    };

    public static string CategoryGradientClass(string? category) => category switch
    {
        EventCategories.Music => "banner-grad-music",
        EventCategories.Workshop => "banner-grad-workshop",
        EventCategories.Conference => "banner-grad-conference",
        EventCategories.Sports => "banner-grad-sports",
        EventCategories.Art => "banner-grad-art",
        _ => "banner-grad-default"
    };

    public static string EventStatusLabel(string? status) => status switch
    {
        EventStatuses.Draft => "Bản nháp",
        EventStatuses.Pending => "Chờ duyệt",
        EventStatuses.Published => "Đã công khai",
        EventStatuses.Rejected => "Bị từ chối",
        EventStatuses.Cancelled => "Đã hủy",
        _ => status ?? "Không rõ"
    };

    public static string EventStatusBadgeClass(string? status) => status switch
    {
        EventStatuses.Draft => "badge-soft-secondary",
        EventStatuses.Pending => "badge-soft-warning",
        EventStatuses.Published => "badge-soft-success",
        EventStatuses.Rejected => "badge-soft-danger",
        EventStatuses.Cancelled => "badge-soft-dark",
        _ => "badge-soft-secondary"
    };

    public static string RoleLabel(string? role) => role switch
    {
        UserRoles.Admin => "Quản trị viên",
        UserRoles.Organizer => "Nhà tổ chức",
        UserRoles.Attendee => "Người tham dự",
        _ => role ?? "Khách"
    };

    public static string RoleBadgeClass(string? role) => role switch
    {
        UserRoles.Admin => "badge-soft-danger",
        UserRoles.Organizer => "badge-soft-primary",
        UserRoles.Attendee => "badge-soft-info",
        _ => "badge-soft-secondary"
    };

    public static string FaqCategoryLabel(string? category) => category switch
    {
        "Refund" => "Hoàn / Đổi vé",
        "CheckIn" => "Check-in & QR",
        "Invoice" => "Hóa đơn VAT",
        "General" => "Quy định chung",
        _ => category ?? "Chung"
    };

    public static string FormatVnd(decimal amount)
    {
        return amount <= 0 ? "Miễn phí" : $"{amount:N0} ₫";
    }

    public static string OrderStatusLabel(string? status) => status switch
    {
        OrderStatuses.Pending => "Chờ thanh toán",
        OrderStatuses.Paid => "Đã thanh toán",
        OrderStatuses.Expired => "Hết hạn giữ chỗ",
        OrderStatuses.Cancelled => "Đã hủy",
        OrderStatuses.Refunded => "Đã hoàn tiền",
        _ => status ?? "Không rõ"
    };

    public static string OrderStatusBadgeClass(string? status) => status switch
    {
        OrderStatuses.Pending => "badge-soft-warning",
        OrderStatuses.Paid => "badge-soft-success",
        OrderStatuses.Expired => "badge-soft-secondary",
        OrderStatuses.Cancelled => "badge-soft-dark",
        OrderStatuses.Refunded => "badge-soft-info",
        _ => "badge-soft-secondary"
    };

    public static string SupportTicketStatusLabel(string? status) => status switch
    {
        SupportTicketStatuses.Open => "Mới tiếp nhận",
        SupportTicketStatuses.InProgress => "Đang xử lý",
        SupportTicketStatuses.Resolved => "Đã giải quyết",
        SupportTicketStatuses.Closed => "Đã đóng",
        _ => status ?? "Không rõ"
    };

    public static string SupportTicketStatusBadgeClass(string? status) => status switch
    {
        SupportTicketStatuses.Open => "badge-soft-danger",
        SupportTicketStatuses.InProgress => "badge-soft-warning",
        SupportTicketStatuses.Resolved => "badge-soft-success",
        SupportTicketStatuses.Closed => "badge-soft-secondary",
        _ => "badge-soft-secondary"
    };

    public static string SupportTicketCategoryLabel(string? category) => category switch
    {
        SupportTicketCategories.PaymentIssue => "Sự cố thanh toán",
        SupportTicketCategories.RefundRequest => "Yêu cầu hoàn vé",
        SupportTicketCategories.Technical => "Lỗi kỹ thuật",
        SupportTicketCategories.Other => "Khác",
        _ => category ?? "Khác"
    };
}
