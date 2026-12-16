using System.Security.Cryptography;
using System.Text;
using QRCoder;

namespace quản_lý_sự_kiện.Services;

public interface IQrTicketService
{
    string GenerateTicketCode();
    string ComputeSignature(string ticketCode, Guid eventId);
    string BuildQrPayload(string ticketCode, Guid eventId, string qrSignature);
    bool TryParseQrPayload(string? rawQrText, out string ticketCode, out Guid eventId, out string signature);
    bool VerifySignature(string ticketCode, Guid eventId, string providedSignature);
    string GenerateQrCodeDataUri(string qrPayload, int pixelsPerModule = 8);
}

public class QrTicketService : IQrTicketService
{
    private readonly byte[] _secretKeyBytes;

    public QrTicketService(IConfiguration configuration)
    {
        var secret = configuration["QrSecurity:HmacSecretKey"];
        if (string.IsNullOrWhiteSpace(secret))
        {
            secret = "CHANGE_ME_QR_HMAC_SECRET_KEY";
        }
        _secretKeyBytes = Encoding.UTF8.GetBytes(secret);
    }

    public string GenerateTicketCode()
    {
        Span<byte> randomBytes = stackalloc byte[6];
        RandomNumberGenerator.Fill(randomBytes);
        return $"TKT-{Convert.ToHexString(randomBytes)}";
    }

    public string ComputeSignature(string ticketCode, Guid eventId)
    {
        var data = $"{ticketCode}|{eventId:D}";
        var dataBytes = Encoding.UTF8.GetBytes(data);
        using var hmac = new HMACSHA256(_secretKeyBytes);
        var hash = hmac.ComputeHash(dataBytes);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    public string BuildQrPayload(string ticketCode, Guid eventId, string qrSignature)
    {
        return $"{ticketCode}|{eventId:D}|{qrSignature}";
    }

    public bool TryParseQrPayload(string? rawQrText, out string ticketCode, out Guid eventId, out string signature)
    {
        ticketCode = string.Empty;
        eventId = Guid.Empty;
        signature = string.Empty;

        if (string.IsNullOrWhiteSpace(rawQrText))
        {
            return false;
        }

        var parts = rawQrText.Trim().Split('|', StringSplitOptions.TrimEntries);
        if (parts.Length != 3)
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(parts[0]) ||
            !Guid.TryParse(parts[1], out var parsedEventId) ||
            string.IsNullOrWhiteSpace(parts[2]))
        {
            return false;
        }

        ticketCode = parts[0];
        eventId = parsedEventId;
        signature = parts[2];
        return true;
    }

    public bool VerifySignature(string ticketCode, Guid eventId, string providedSignature)
    {
        if (string.IsNullOrWhiteSpace(providedSignature))
        {
            return false;
        }

        var expected = ComputeSignature(ticketCode, eventId);
        var expectedBytes = Encoding.UTF8.GetBytes(expected);
        var providedBytes = Encoding.UTF8.GetBytes(providedSignature.Trim().ToLowerInvariant());

        if (expectedBytes.Length != providedBytes.Length)
        {
            return false;
        }

        return CryptographicOperations.FixedTimeEquals(expectedBytes, providedBytes);
    }

    public string GenerateQrCodeDataUri(string qrPayload, int pixelsPerModule = 8)
    {
        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(qrPayload, QRCodeGenerator.ECCLevel.M);
        var pngQr = new PngByteQRCode(data);
        var bytes = pngQr.GetGraphic(pixelsPerModule);
        return $"data:image/png;base64,{Convert.ToBase64String(bytes)}";
    }
}
