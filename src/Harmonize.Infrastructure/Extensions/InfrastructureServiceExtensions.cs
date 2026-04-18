using Harmonize.Application.Interfaces;
using Harmonize.Domain.Interfaces;
using Harmonize.Infrastructure.Cache;
using Harmonize.Infrastructure.Matching;
using Harmonize.Infrastructure.Messaging.Consumers;
using Harmonize.Infrastructure.Persistence;
using Harmonize.Infrastructure.Persistence.Repositories;
using Harmonize.Infrastructure.Providers;
using Harmonize.Infrastructure.Providers.Spotify;
using Harmonize.Infrastructure.Providers.YouTube;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace Harmonize.Infrastructure.Extensions;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        // PostgreSQL
        services.AddDbContext<HarmonizeDbContext>(opts =>
            opts.UseNpgsql(config.GetConnectionString("Default")
                ?? throw new InvalidOperationException("Connection string 'Default' not configured")));

        // Redis
        services.AddSingleton<IConnectionMultiplexer>(_ =>
            ConnectionMultiplexer.Connect(config["Redis:ConnectionString"]
                ?? throw new InvalidOperationException("Redis:ConnectionString not configured")));
        services.AddScoped<ICacheService, RedisCacheService>();

        // Repositories
        services.AddScoped<IMigrationJobRepository, MigrationJobRepository>();

        // HTTP clients with standard resilience (retry + circuit breaker via Polly v8)
        services.AddHttpClient<SpotifyMusicProvider>().AddStandardResilienceHandler();
        services.AddHttpClient<SpotifyAuthService>().AddStandardResilienceHandler();
        services.AddHttpClient<YouTubeMusicProvider>().AddStandardResilienceHandler();
        services.AddHttpClient<YouTubeAuthService>().AddStandardResilienceHandler();

        // Providers registered as IMusicProvider so ProviderFactory receives IEnumerable<IMusicProvider>
        services.AddTransient<IMusicProvider, SpotifyMusicProvider>();
        services.AddTransient<IMusicProvider, YouTubeMusicProvider>();
        services.AddScoped<IProviderFactory, ProviderFactory>();

        // Matching
        services.AddSingleton<LevenshteinCalculator>();
        services.AddSingleton<IsrcMatchStrategy>();
        services.AddSingleton<FuzzyMetadataMatchStrategy>();
        services.AddScoped<IMatchEngine, SmartMatchEngine>();

        // Application services
        services.AddScoped<IMigrationService, Application.Services.MigrationService>();

        // MassTransit + RabbitMQ
        services.AddMassTransit(x =>
        {
            x.AddConsumer<MigrationJobConsumer>();
            x.UsingRabbitMq((ctx, cfg) =>
            {
                cfg.Host(config["RabbitMQ:Host"] ?? "localhost", h =>
                {
                    h.Username(config["RabbitMQ:Username"] ?? "guest");
                    h.Password(config["RabbitMQ:Password"] ?? "guest");
                });
                cfg.ConfigureEndpoints(ctx);
            });
        });

        return services;
    }
}
