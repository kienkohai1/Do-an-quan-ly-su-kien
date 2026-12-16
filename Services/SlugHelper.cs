using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using quản_lý_sự_kiện.Data;

namespace quản_lý_sự_kiện.Services;

public static partial class SlugHelper
{
    public static string ToSlug(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return "su-kien";
        }

        var replaced = input.Trim()
            .Replace('đ', 'd')
            .Replace('Đ', 'D');

        var normalized = replaced.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(normalized.Length);

        foreach (var ch in normalized)
        {
            var category = CharUnicodeInfo.GetUnicodeCategory(ch);
            if (category != UnicodeCategory.NonSpacingMark)
            {
                sb.Append(ch);
            }
        }

        var ascii = sb.ToString().Normalize(NormalizationForm.FormC).ToLowerInvariant();
        ascii = NonAlphaNumRegex().Replace(ascii, "-");
        ascii = MultiDashRegex().Replace(ascii, "-").Trim('-');

        if (string.IsNullOrEmpty(ascii))
        {
            return "su-kien";
        }

        return ascii.Length > 200 ? ascii[..200].TrimEnd('-') : ascii;
    }

    public static async Task<string> GenerateUniqueEventSlugAsync(
        AppDbContext db,
        string title,
        Guid? excludeEventId = null,
        CancellationToken cancellationToken = default)
    {
        var baseSlug = ToSlug(title);
        var candidate = baseSlug;
        var suffix = 2;

        while (await db.Events
            .AsNoTracking()
            .AnyAsync(e => e.Slug == candidate && (!excludeEventId.HasValue || e.Id != excludeEventId.Value), cancellationToken))
        {
            candidate = $"{baseSlug}-{suffix}";
            suffix++;
        }

        return candidate;
    }

    [GeneratedRegex("[^a-z0-9]+")]
    private static partial Regex NonAlphaNumRegex();

    [GeneratedRegex("-{2,}")]
    private static partial Regex MultiDashRegex();
}
