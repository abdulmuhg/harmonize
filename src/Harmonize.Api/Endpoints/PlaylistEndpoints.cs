using Harmonize.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Harmonize.Api.Endpoints;

public static class PlaylistEndpoints
{
    public static void MapPlaylistEndpoints(this WebApplication app)
    {
        app.MapGet("/api/playlists", async (
            [FromQuery] string provider,
            [FromQuery] string accessToken,
            IProviderFactory providerFactory,
            CancellationToken ct) =>
        {
            try
            {
                var musicProvider = providerFactory.GetProvider(provider);
                var playlists = await musicProvider.GetPlaylistsAsync(accessToken, ct);
                return Results.Ok(playlists.Select(p => new { p.ProviderId, p.Name, p.ProviderName }));
            }
            catch (NotSupportedException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        })
        .WithName("GetPlaylists")
        .WithTags("Playlists");
    }
}
