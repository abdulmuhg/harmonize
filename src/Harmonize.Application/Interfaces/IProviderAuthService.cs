namespace Harmonize.Application.Interfaces;

public interface IProviderAuthService
{
    string GetAuthorizationUrl(string state);
    Task<string> ExchangeCodeForTokenAsync(string code, CancellationToken ct = default);
}
