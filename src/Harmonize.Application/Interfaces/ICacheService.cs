namespace Harmonize.Application.Interfaces;

public interface ICacheService
{
    Task<T?> GetAsync<T>(string key, CancellationToken ct = default);
    Task SetAsync<T>(string key, T value, TimeSpan expiry, CancellationToken ct = default);
    Task<bool> AcquireLockAsync(string key, TimeSpan expiry, CancellationToken ct = default);
    Task ReleaseLockAsync(string key, CancellationToken ct = default);
}
