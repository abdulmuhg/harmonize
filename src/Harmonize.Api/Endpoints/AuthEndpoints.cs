using Harmonize.Infrastructure.Providers.Spotify;
using Harmonize.Infrastructure.Providers.YouTube;
using Microsoft.AspNetCore.Mvc;

namespace Harmonize.Api.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        app.MapGet("/api/auth/{provider}/login", (
            [FromRoute] string provider,
            [FromQuery] string state,
            SpotifyAuthService spotifyAuth,
            YouTubeAuthService youtubeAuth) =>
        {
            var url = provider.ToLowerInvariant() switch
            {
                "spotify" => spotifyAuth.GetAuthorizationUrl(state),
                "youtube" => youtubeAuth.GetAuthorizationUrl(state),
                _ => null
            };

            return url is not null
                ? Results.Redirect(url)
                : Results.BadRequest(new { error = $"Provider '{provider}' not supported" });
        })
        .WithName("GetAuthLogin")
        .WithTags("Auth");

        app.MapGet("/api/auth/{provider}/callback", async (
            [FromRoute] string provider,
            [FromQuery] string code,
            SpotifyAuthService spotifyAuth,
            YouTubeAuthService youtubeAuth,
            CancellationToken ct) =>
        {
            var token = provider.ToLowerInvariant() switch
            {
                "spotify" => await spotifyAuth.ExchangeCodeForTokenAsync(code, ct),
                "youtube" => await youtubeAuth.ExchangeCodeForTokenAsync(code, ct),
                _ => null
            };

            return token is not null
                ? Results.Ok(new { access_token = token })
                : Results.BadRequest(new { error = $"Provider '{provider}' not supported" });
        })
        .WithName("GetAuthCallback")
        .WithTags("Auth");
    }
}
