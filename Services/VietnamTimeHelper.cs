namespace quản_lý_sự_kiện.Services;

public static class VietnamTimeHelper
{
    private static readonly TimeSpan VietnamOffset = TimeSpan.FromHours(7);

    public static DateTime NowVietnam => DateTime.UtcNow.Add(VietnamOffset);

    public static DateTime ToVietnamTime(DateTime utcDateTime)
    {
        var utc = utcDateTime.Kind == DateTimeKind.Local
            ? utcDateTime.ToUniversalTime()
            : DateTime.SpecifyKind(utcDateTime, DateTimeKind.Utc);
        return DateTime.SpecifyKind(utc.Add(VietnamOffset), DateTimeKind.Unspecified);
    }

    public static DateTime FromVietnamLocalToUtc(DateTime vietnamLocalDateTime)
    {
        return DateTime.SpecifyKind(vietnamLocalDateTime.Subtract(VietnamOffset), DateTimeKind.Utc);
    }

    public static string FormatDateTime(DateTime utcDateTime)
    {
        return ToVietnamTime(utcDateTime).ToString("dd/MM/yyyy HH:mm");
    }

    public static string FormatDate(DateTime utcDateTime)
    {
        return ToVietnamTime(utcDateTime).ToString("dd/MM/yyyy");
    }

    public static string FormatTimeRange(DateTime startUtc, DateTime endUtc)
    {
        var start = ToVietnamTime(startUtc);
        var end = ToVietnamTime(endUtc);

        if (start.Date == end.Date)
        {
            return $"{start:HH:mm} - {end:HH:mm}, {start:dd/MM/yyyy}";
        }

        return $"{start:dd/MM/yyyy HH:mm} - {end:dd/MM/yyyy HH:mm}";
    }

    public static string ToDateTimeLocalInput(DateTime utcDateTime)
    {
        return ToVietnamTime(utcDateTime).ToString("yyyy-MM-ddTHH:mm");
    }

    public static string FormatIsoVietnam(DateTime utcDateTime)
    {
        return ToVietnamTime(utcDateTime).ToString("yyyy-MM-dd'T'HH:mm:ss'+07:00'");
    }
}
