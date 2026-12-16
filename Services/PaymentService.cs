using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using quản_lý_sự_kiện.Models.Entities;

namespace quản_lý_sự_kiện.Services;

public sealed class VnPayCallbackResult
{
    public bool SignatureValid { get; init; }
    public bool IsSuccess { get; init; }
    public string OrderCode { get; init; } = string.Empty;
    public string ExternalTransactionId { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public string ResponseCode { get; init; } = string.Empty;
    public string RawPayload { get; init; } = string.Empty;
}

public interface IPaymentService
{
    bool UseMockPayment { get; }
    string CreateVnPayPaymentUrl(Order order, string clientIp);
    VnPayCallbackResult ValidateVnPayCallback(IQueryCollection query);
}

public class PaymentService : IPaymentService
{
    private readonly IConfiguration _config;

    public PaymentService(IConfiguration config)
    {
        _config = config;
    }

    public bool UseMockPayment => _config.GetValue("Payment:UseMockPayment", true);

    public string CreateVnPayPaymentUrl(Order order, string clientIp)
    {
        var tmnCode = _config["Payment:VNPay:TmnCode"] ?? string.Empty;
        var hashSecret = _config["Payment:VNPay:HashSecret"] ?? string.Empty;
        var baseUrl = _config["Payment:VNPay:BaseUrl"] ?? "https://sandbox.vnpayment.vn/paymentv2/vpcpay.html";
        var returnUrl = _config["Payment:VNPay:ReturnUrl"] ?? "http://localhost:5228/Booking/PaymentReturn";

        var createDate = VietnamTimeHelper.NowVietnam;
        var expireDate = VietnamTimeHelper.ToVietnamTime(order.ExpiresAt);

        var vnpParams = new SortedDictionary<string, string>(StringComparer.Ordinal)
        {
            ["vnp_Version"] = "2.1.0",
            ["vnp_Command"] = "pay",
            ["vnp_TmnCode"] = tmnCode,
            ["vnp_Amount"] = ((long)Math.Round(order.TotalAmount * 100m, MidpointRounding.AwayFromZero)).ToString(),
            ["vnp_CurrCode"] = "VND",
            ["vnp_TxnRef"] = order.OrderCode,
            ["vnp_OrderInfo"] = $"Thanh toan don hang {order.OrderCode}",
            ["vnp_OrderType"] = "other",
            ["vnp_Locale"] = "vn",
            ["vnp_ReturnUrl"] = returnUrl,
            ["vnp_IpAddr"] = string.IsNullOrWhiteSpace(clientIp) ? "127.0.0.1" : clientIp,
            ["vnp_CreateDate"] = createDate.ToString("yyyyMMddHHmmss"),
            ["vnp_ExpireDate"] = expireDate.ToString("yyyyMMddHHmmss")
        };

        var queryString = BuildSortedQueryString(vnpParams);
        var secureHash = ComputeHmacSha512(hashSecret, queryString);

        return $"{baseUrl}?{queryString}&vnp_SecureHash={secureHash}";
    }

    public VnPayCallbackResult ValidateVnPayCallback(IQueryCollection query)
    {
        var hashSecret = _config["Payment:VNPay:HashSecret"] ?? string.Empty;
        var vnpParams = new SortedDictionary<string, string>(StringComparer.Ordinal);
        var rawDict = new Dictionary<string, string>(StringComparer.Ordinal);
        var providedHash = string.Empty;

        foreach (var kv in query)
        {
            var val = kv.Value.ToString();
            rawDict[kv.Key] = val;

            if (string.Equals(kv.Key, "vnp_SecureHash", StringComparison.OrdinalIgnoreCase))
            {
                providedHash = val;
            }
            else if (kv.Key.StartsWith("vnp_", StringComparison.OrdinalIgnoreCase) &&
                     !string.Equals(kv.Key, "vnp_SecureHashType", StringComparison.OrdinalIgnoreCase) &&
                     !string.IsNullOrEmpty(val))
            {
                vnpParams[kv.Key] = val;
            }
        }

        var signData = BuildSortedQueryString(vnpParams);
        var computedHash = ComputeHmacSha512(hashSecret, signData);

        var expectedBytes = Encoding.UTF8.GetBytes(computedHash.ToLowerInvariant());
        var providedBytes = Encoding.UTF8.GetBytes(providedHash.Trim().ToLowerInvariant());
        var sigValid = expectedBytes.Length == providedBytes.Length &&
                       CryptographicOperations.FixedTimeEquals(expectedBytes, providedBytes);

        var responseCode = vnpParams.GetValueOrDefault("vnp_ResponseCode", string.Empty);
        var txStatus = vnpParams.GetValueOrDefault("vnp_TransactionStatus", string.Empty);
        long.TryParse(vnpParams.GetValueOrDefault("vnp_Amount", "0"), out var amountX100);

        return new VnPayCallbackResult
        {
            SignatureValid = sigValid,
            IsSuccess = sigValid && responseCode == "00" && (string.IsNullOrEmpty(txStatus) || txStatus == "00"),
            OrderCode = vnpParams.GetValueOrDefault("vnp_TxnRef", string.Empty),
            ExternalTransactionId = vnpParams.GetValueOrDefault("vnp_TransactionNo", string.Empty),
            Amount = amountX100 / 100m,
            ResponseCode = responseCode,
            RawPayload = JsonSerializer.Serialize(rawDict)
        };
    }

    private static string BuildSortedQueryString(SortedDictionary<string, string> parameters)
    {
        var sb = new StringBuilder();
        foreach (var (key, value) in parameters)
        {
            if (string.IsNullOrEmpty(value))
            {
                continue;
            }

            if (sb.Length > 0)
            {
                sb.Append('&');
            }

            sb.Append(WebUtility.UrlEncode(key));
            sb.Append('=');
            sb.Append(WebUtility.UrlEncode(value));
        }

        return sb.ToString();
    }

    private static string ComputeHmacSha512(string secret, string data)
    {
        var keyBytes = Encoding.UTF8.GetBytes(secret);
        var dataBytes = Encoding.UTF8.GetBytes(data);
        using var hmac = new HMACSHA512(keyBytes);
        var hash = hmac.ComputeHash(dataBytes);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}
