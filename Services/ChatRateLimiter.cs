using System.Collections.Concurrent;
using StackExchange.Redis;

namespace quản_lý_sự_kiện.Services;

public sealed record RateLimitResult(bool Allowed, int Remaining, int RetryAfterSeconds);

public interface IChatRateLimiter
{
    Task<RateLimitResult> CheckAndIncrementAsync(
        string clientKey,
        int maxRequestsPerMinute = 15,
        CancellationToken ct = default);
}

public class ChatRateLimiter : IChatRateLimiter
{
    private static readonly ConcurrentDictionary<string, Queue<DateTime>> LocalBuckets = new(StringComparer.Ordinal);
    private readonly IConnectionMultiplexer _redis;
    private readonly ILogger<ChatRateLimiter> _logger;
    private int _fallbackWarned;

    public ChatRateLimiter(IConnectionMultiplexer redis, ILogger<ChatRateLimiter> logger)
    {
        _redis = redis;
        _logger = logger;
    }

    public async Task<RateLimitResult> CheckAndIncrementAsync(
        string clientKey,
        int maxRequestsPerMinute = 15,
        CancellationToken ct = default)
    {
        if (_redis.IsConnected)
        {
            try
            {
                var db = _redis.GetDatabase();
                var key = $"chat:ratelimit:{clientKey}";
                var count = await db.StringIncrementAsync(key);
                if (count == 1)
                {
                    await db.KeyExpireAsync(key, TimeSpan.FromSeconds(60));
                }

                var ttl = await db.KeyTimeToLiveAsync(key);
                var retryAfter = Math.Max(1, (int)Math.Ceiling((ttl ?? TimeSpan.FromSeconds(60)).TotalSeconds));
                var remaining = Math.Max(0, maxRequestsPerMinute - (int)count);
                return new RateLimitResult(count <= maxRequestsPerMinute, remaining, retryAfter);
            }
            catch (Exception ex) when (ex is RedisConnectionException or RedisTimeoutException)
            {
                if (Interlocked.Exchange(ref _fallbackWarned, 1) == 0)
                {
                    _logger.LogWarning(ex, "Redis unavailable for ChatRateLimiter; falling back to in-memory sliding window.");
                }
            }
        }

        var bucket = LocalBuckets.GetOrAdd(clientKey, _ => new Queue<DateTime>());
        var now = DateTime.UtcNow;
        var windowStart = now.AddSeconds(-60);

        lock (bucket)
        {
            while (bucket.Count > 0 && bucket.Peek() <= windowStart)
            {
                bucket.Dequeue();
            }

            if (bucket.Count >= maxRequestsPerMinute)
            {
                var oldest = bucket.Peek();
                var retryAfter = Math.Max(1, (int)Math.Ceiling((oldest.AddSeconds(60) - now).TotalSeconds));
                return new RateLimitResult(false, 0, retryAfter);
            }

            bucket.Enqueue(now);
            var remaining = Math.Max(0, maxRequestsPerMinute - bucket.Count);
            return new RateLimitResult(true, remaining, 60);
        }
    }
}
