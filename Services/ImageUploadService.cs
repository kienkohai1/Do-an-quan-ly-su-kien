namespace quản_lý_sự_kiện.Services;

public interface IImageUploadService
{
    Task<(bool Success, string? Url, string? ErrorMessage)> SaveEventBannerAsync(
        IFormFile file,
        CancellationToken cancellationToken = default);

    void DeleteBannerIfManaged(string? bannerUrl);
}

public class ImageUploadService : IImageUploadService
{
    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB
    private const string UploadRelativeFolder = "uploads/events";

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp"
    };

    private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg", "image/png", "image/webp"
    };

    private readonly IWebHostEnvironment _env;
    private readonly ILogger<ImageUploadService> _logger;

    public ImageUploadService(IWebHostEnvironment env, ILogger<ImageUploadService> logger)
    {
        _env = env;
        _logger = logger;
    }

    public async Task<(bool Success, string? Url, string? ErrorMessage)> SaveEventBannerAsync(
        IFormFile file,
        CancellationToken cancellationToken = default)
    {
        if (file == null || file.Length == 0)
        {
            return (false, null, "Tệp ảnh trống.");
        }

        if (file.Length > MaxFileSizeBytes)
        {
            return (false, null, "Dung lượng ảnh không được vượt quá 5MB.");
        }

        var extension = Path.GetExtension(file.FileName);
        if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.Contains(extension))
        {
            return (false, null, "Chỉ chấp nhận định dạng ảnh .jpg, .jpeg, .png hoặc .webp.");
        }

        if (!string.IsNullOrWhiteSpace(file.ContentType) && !AllowedContentTypes.Contains(file.ContentType))
        {
            return (false, null, "Loại nội dung tệp ảnh không hợp lệ.");
        }

        var webRoot = string.IsNullOrWhiteSpace(_env.WebRootPath)
            ? Path.Combine(_env.ContentRootPath, "wwwroot")
            : _env.WebRootPath;

        var uploadDir = Path.Combine(webRoot, "uploads", "events");
        Directory.CreateDirectory(uploadDir);

        var fileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var fullPath = Path.Combine(uploadDir, fileName);

        await using var stream = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(stream, cancellationToken);

        return (true, $"/{UploadRelativeFolder}/{fileName}", null);
    }

    public void DeleteBannerIfManaged(string? bannerUrl)
    {
        if (string.IsNullOrWhiteSpace(bannerUrl))
        {
            return;
        }

        var normalized = bannerUrl.Replace('\\', '/');
        if (!normalized.StartsWith($"/{UploadRelativeFolder}/", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var fileName = Path.GetFileName(normalized);
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return;
        }

        var webRoot = string.IsNullOrWhiteSpace(_env.WebRootPath)
            ? Path.Combine(_env.ContentRootPath, "wwwroot")
            : _env.WebRootPath;

        var fullPath = Path.Combine(webRoot, "uploads", "events", fileName);
        try
        {
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Không thể xóa file ảnh banner cũ: {Path}", fullPath);
        }
    }
}
