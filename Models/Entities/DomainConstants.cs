namespace quản_lý_sự_kiện.Models.Entities;

public static class UserRoles
{
    public const string Attendee = "Attendee";
    public const string Organizer = "Organizer";
    public const string Admin = "Admin";
}

public static class EventStatuses
{
    public const string Draft = "Draft";
    public const string Pending = "Pending";
    public const string Published = "Published";
    public const string Rejected = "Rejected";
    public const string Cancelled = "Cancelled";
}

public static class EventCategories
{
    public const string Music = "Music";
    public const string Workshop = "Workshop";
    public const string Conference = "Conference";
    public const string Sports = "Sports";
    public const string Art = "Art";
}

public static class DiscountTypes
{
    public const string Percent = "Percent";
    public const string FixedAmount = "FixedAmount";
}

public static class OrderStatuses
{
    public const string Pending = "Pending";
    public const string Paid = "Paid";
    public const string Expired = "Expired";
    public const string Cancelled = "Cancelled";
    public const string Refunded = "Refunded";
}

public static class SupportTicketCategories
{
    public const string PaymentIssue = "PaymentIssue";
    public const string RefundRequest = "RefundRequest";
    public const string Technical = "Technical";
    public const string Other = "Other";
}

public static class SupportTicketStatuses
{
    public const string Open = "Open";
    public const string InProgress = "InProgress";
    public const string Resolved = "Resolved";
    public const string Closed = "Closed";
}

public static class PaymentTransactionStatuses
{
    public const string Initiated = "Initiated";
    public const string Success = "Success";
    public const string Failed = "Failed";
}
