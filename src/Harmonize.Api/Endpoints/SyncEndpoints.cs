using Harmonize.Application.DTOs;
using Harmonize.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Harmonize.Api.Endpoints;

public static class SyncEndpoints
{
    public static void MapSyncEndpoints(this WebApplication app)
    {
        app.MapPost("/api/sync/dry-run", async (
            [FromBody] DryRunRequest request,
            IMigrationService migrationService,
            CancellationToken ct) =>
        {
            var report = await migrationService.DryRunAsync(request, ct);
            return Results.Ok(report);
        })
        .WithName("PostDryRun")
        .WithTags("Sync");

        app.MapPost("/api/sync/execute", async (
            [FromBody] ExecuteMigrationRequest request,
            IMigrationService migrationService,
            CancellationToken ct) =>
        {
            var jobId = await migrationService.ExecuteMigrationAsync(request, ct);
            return Results.Accepted($"/api/sync/status/{jobId}", new { jobId });
        })
        .WithName("PostExecuteMigration")
        .WithTags("Sync");

        app.MapGet("/api/sync/status/{id}", async (
            [FromRoute] string id,
            IMigrationService migrationService,
            CancellationToken ct) =>
        {
            var job = await migrationService.GetJobStatusAsync(id, ct);
            return job is not null ? Results.Ok(job) : Results.NotFound();
        })
        .WithName("GetMigrationStatus")
        .WithTags("Sync");
    }
}
