using System.Net.Http.Json;
using Harmonize.Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Harmonize.Infrastructure.Providers.YouTube;

public class YouTubeAuthService(HttpClient httpClient, IConfiguration config) : IProviderAuthService
{
    private readonly string _clientId = config["YouTube:ClientId"] ?? throw new InvalidOperationException("YouTube:ClientId not configured");
    private readonly string _clientSecret = config["YouTube:ClientSecret"] ?? throw new InvalidOperationException("YouTube:ClientSecret not configured");
    private readonly string _redirectUri = config["YouTube:RedirectUri"] ?? throw new InvalidOperationException("YouTube:RedirectUri not configured");

    public string GetAuthorizationUrl(string state)
    {
        const string scope = "https://www.googleapis.com/auth/youtube";
        return $"https://accounts.google.com/o/oauth2/v2/auth?client_id={_clientId}&response_type=code&redirect_uri={Uri.EscapeDataString(_redirectUri)}&scope={Uri.EscapeDataString(scope)}&state={state}&access_type=offline";
    }

    public async Task<string> ExchangeCodeForTokenAsync(string code, CancellationToken ct = default)
    {
        var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["code"] = code,
            ["client_id"] = _clientId,
            ["client_secret"] = _clientSecret,
            ["redirect_uri"] = _redirectUri,
            ["grant_type"] = "authorization_code"
        });

        var response = await httpClient.PostAsync("https://oauth2.googleapis.com/token", form, ct);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<YouTubeTokenResponse>(cancellationToken: ct)
            ?? throw new InvalidOperationException("Empty token response from Google");

        return result.AccessToken;
    }
}

file record YouTubeTokenResponse(
    [property: System.Text.Json.Serialization.JsonPropertyName("access_token")] string AccessToken);
