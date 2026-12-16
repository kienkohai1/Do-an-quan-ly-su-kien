using System.Collections.Concurrent;
using StackExchange.Redis;

namespace quản_lý_sự_kiện.Services;

public sealed class AcquiredLockHandle
{
    public required string Key { get; init; }
    public required string Token { get; init; }
    public required bool UsedLocalFallback { get; init; }
}

public interface IRedisLockService
{
    bool IsUsingRedis { get; }

    Task<AcquiredLockHandle?> AcquireLockAsync(
        string key,
        string lockToken,
        TimeSpan expiry,
        int maxRetries = 3,
        int retryDelayMs = 150,
        CancellationToken cancellationToken = default);

    Task ReleaseLockAsync(AcquiredLockHandle handle);

    Task<List<AcquiredLockHandle>?> AcquireMultiLocksAsync(
        IEnumerable<string> keys,
        TimeSpan expiry,
        int maxRetries = 3,
        int retryDelayMs = 150,
        CancellationToken cancellationToken = default);

    Task ReleaseMultiLocksAsync(IEnumerable<AcquiredLockHandle> handles);
}

public class RedisLockService : IRedisLockService
{
    private const string ReleaseLuaScript = @"
if redis.call('GET', KEYS[1]) == ARGV[1] then
    return redis.call('DEL', KEYS[1])
else
    return 0
end";

    private static readonly ConcurrentDictionary<string, SemaphoreSlim> LocalLocks = new(StringComparer.Ordinal);
    private readonly IConnectionMultiplexer _redis;
    private readonly ILogger<RedisLockService> _logger;
    private int _fallbackWarningLogged;

    public RedisLockService(IConnectionMultiplexer redis, ILogger<RedisLockService> logger)
    {
        _redis = redis;
        _logger = logger;
    }

    public bool IsUsingRedis => _redis.IsConnected;

    public async Task<AcquiredLockHandle?> AcquireLockAsync(
        string key,
        string lockToken,
        TimeSpan expiry,
        int maxRetries = 3,
        int retryDelayMs = 150,
        CancellationToken cancellationToken = default)
    {
        if (_redis.IsConnected)
        {
            try
            {
                var db = _redis.GetDatabase();
                for (var attempt = 0; attempt <= maxRetries; attempt++)
                {
                    var acquired = await db.StringSetAsync(key, lockToken, expiry, When.NotExists);
                    if (acquired)
                    {
                        return new AcquiredLockHandle
                        {
                            Key = key,
                            Token = lockToken,
                            UsedLocalFallback = false
                        };
                    }

                    if (attempt < maxRetries)
                    {
                        await Task.Delay(retryDelayMs, cancellationToken);
                    }
                }

                return null;
            }
            catch (Exception ex) when (ex is RedisConnectionException or RedisTimeoutException)
            {
                LogFallbackOnce(ex);
            }
        }
        else
        {
            LogFallbackOnce(null);
        }

        // Fallback an toàn trong tiến trình khi máy dev chưa chạy Redis
        var semaphore = LocalLocks.GetOrAdd(key, _ => new SemaphoreSlim(1, 1));
        for (var attempt = 0; attempt <= maxRetries; attempt++)
        {
            if (await semaphore.WaitAsync(retryDelayMs, cancellationToken))
            {
                return new AcquiredLockHandle
                {
                    Key = key,
                    Token = lockToken,
                    UsedLocalFallback = true
                };
            }
        }

        return null;
    }

    public async Task ReleaseLockAsync(AcquiredLockHandle handle)
    {
        if (handle.UsedLocalFallback)
        {
            if (LocalLocks.TryGetValue(handle.Key, out var semaphore))
            {
                try
                {
                    semaphore.Release();
                }
                catch (SemaphoreFullException)
                {
                    // Ignore double release safety
                }
            }
            return;
        }

        try
        {
            if (_redis.IsConnected)
            {
                var db = _redis.GetDatabase();
                await db.ScriptEvaluateAsync(
                    ReleaseLuaScript,
                    new RedisKey[] { handle.Key },
                    new RedisValue[] { handle.Token });
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Không thể giải phóng Redis lock {Key}; lock sẽ tự hết hạn theo TTL.", handle.Key);
        }
    }

    public async Task<List<AcquiredLockHandle>?> AcquireMultiLocksAsync(
        IEnumerable<string> keys,
        TimeSpan expiry,
        int maxRetries = 3,
        int retryDelayMs = 150,
        CancellationToken cancellationToken = default)
    {
        // Sắp xếp khóa tăng dần để chống Deadlock (SPEC 7.1 bước 2)
        var orderedKeys = keys
            .Distinct(StringComparer.Ordinal)
            .OrderBy(k => k, StringComparer.Ordinal)
            .ToList();

        var token = Guid.NewGuid().ToString("N");
        var acquired = new List<AcquiredLockHandle>(orderedKeys.Count);

        foreach (var key in orderedKeys)
        {
            var handle = await AcquireLockAsync(key, token, expiry, maxRetries, retryDelayMs, cancellationToken);
            if (handle == null)
            {
                await ReleaseMultiLocksAsync(acquired);
                return null;
            }
            acquired.Add(handle);
        }

        return acquired;
    }

    public async Task ReleaseMultiLocksAsync(IEnumerable<AcquiredLockHandle> handles)
    {
        foreach (var handle in handles.Reverse())
        {
            await ReleaseLockAsync(handle);
        }
    }

    private void LogFallbackOnce(Exception? ex)
    {
        if (Interlocked.Exchange(ref _fallbackWarningLogged, 1) == 0)
        {
            _logger.LogWarning(
                ex,
                "Redis hiện không kết nối được. Hệ thống tạm dùng khóa cục bộ (SemaphoreSlim) kết hợp SQL atomic UPDATE cho môi trường local.");
        }
    }
}
