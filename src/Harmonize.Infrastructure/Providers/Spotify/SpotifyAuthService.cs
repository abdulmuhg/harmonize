using System.Net.Http.Json;
using Harmonize.Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Harmonize.Infrastructure.Providers.Spotify;

public class SpotifyAuthService(HttpClient httpClient, IConfiguration config) : IProviderAuthService
{
    private readonly string _clientId = config["Spotify:ClientId"] ?? throw new InvalidOperationException("Spotify:ClientId not configured");
    private readonly string _clientSecret = config["Spotify:ClientSecret"] ?? throw new InvalidOperationException("Spotify:ClientSecret not configured");
    private readonly string _redirectUri = config["Spotify:RedirectUri"] ?? throw new InvalidOperationException("Spotify:RedirectUri not configured");

    public string GetAuthorizationUrl(string state)
    {
        var scopes = "playlist-read-private playlist-read-collaborative playlist-modify-private playlist-modify-public";
        return $"https://accounts.spotify.com/authorize?client_id={_clientId}&response_type=code&redirect_uri={Uri.EscapeDataString(_redirectUri)}&scope={Uri.EscapeDataString(scopes)}&state={state}";
    }

    public async Task<string> ExchangeCodeForTokenAsync(string code, CancellationToken ct = default)
    {
        var credentials = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes($"{_clientId}:{_clientSecret}"));
        httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", credentials);

        var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["grant_type"] = "authorization_code",
            ["code"] = code,
            ["redirect_uri"] = _redirectUri
        });

        var response = await httpClient.PostAsync("https://accounts.spotify.com/api/token", form, ct);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<SpotifyTokenResponse>(cancellationToken: ct)
            ?? throw new InvalidOperationException("Empty token response from Spotify");

        return result.AccessToken;
    }
}

file record SpotifyTokenResponse(
    [property: System.Text.Json.Serialization.JsonPropertyName("access_token")] string AccessToken);
