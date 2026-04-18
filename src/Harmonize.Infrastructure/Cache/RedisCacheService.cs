using System.Text.Json;
using Harmonize.Application.Interfaces;
using StackExchange.Redis;

namespace Harmonize.Infrastructure.Cache;

public class RedisCacheService(IConnectionMultiplexer redis) : ICacheService
{
    private readonly IDatabase _db = redis.GetDatabase();

    public async Task<T?> GetAsync<T>(string key, CancellationToken ct = default)
    {
        var value = await _db.StringGetAsync(key);
        if (!value.HasValue) return default;
        return JsonSerializer.Deserialize<T>(value!);
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan expiry, CancellationToken ct = default)
    {
        var json = JsonSerializer.Serialize(value);
        await _db.StringSetAsync(key, json, expiry);
    }

    public async Task<bool> AcquireLockAsync(string key, TimeSpan expiry, CancellationToken ct = default)
    {
        return await _db.StringSetAsync($"lock:{key}", "1", expiry, When.NotExists);
    }

    public async Task ReleaseLockAsync(string key, CancellationToken ct = default)
    {
        await _db.KeyDeleteAsync($"lock:{key}");
    }
}
