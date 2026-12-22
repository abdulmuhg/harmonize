# Harmonize

![CI](https://github.com/abdulmuhg/harmonize/actions/workflows/ci.yml/badge.svg)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-9.0-blueviolet)](https://dotnet.microsoft.com/)

A backend service that migrates music playlists between **Spotify** and **YouTube Music**. It uses a smart matching engine to find tracks on the target platform — first by ISRC code (exact match), then by fuzzy title/artist similarity with duration validation.

## How It Works

1. Call `POST /api/sync/execute` with your source and target tokens
2. The API acquires a per-user distributed lock and publishes a job message to RabbitMQ
3. The Worker picks up the job and processes each track:
   - Tries ISRC exact match (score = 1.0)
   - Falls back to fuzzy metadata match (Levenshtein on title + artist, ±5s duration check)
   - Records success or failure per track in the audit log
4. Poll `GET /api/sync/status/{id}` to check progress

```mermaid
sequenceDiagram
    participant C as Client
    participant A as Harmonize.Api
    participant R as Redis
    participant Q as RabbitMQ
    participant W as Harmonize.Worker
    participant P as Spotify / YouTube Music
    participant D as PostgreSQL
    C->>A: POST /api/sync/execute
    A->>R: take per-user lock
    A->>Q: publish migration job
    A-->>C: 202 + job id
    Q->>W: deliver job
    loop each track
        W->>P: search target by ISRC, then title and artist
        W->>D: record match or failure
    end
    C->>A: GET /api/sync/status/{id}
    A->>D: read progress
    A-->>C: status
```

## Architecture

```
Harmonize.Domain          ← Entities, interfaces, value objects (no dependencies)
Harmonize.Application     ← DTOs, service interfaces, MigrationService
Harmonize.Infrastructure  ← EF Core, Redis, Spotify/YouTube providers, MassTransit consumer
Harmonize.Api             ← ASP.NET Core 9 Minimal API
Harmonize.Worker          ← Background worker (MassTransit consumer host)
```

**Stack:** .NET 9 · PostgreSQL · Redis · RabbitMQ · MassTransit · Polly · Serilog · Docker

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- Spotify app credentials → [Spotify Developer Dashboard](https://developer.spotify.com/dashboard)
- YouTube/Google OAuth credentials → [Google Cloud Console](https://console.cloud.google.com/)

## Setup

**1. Start infrastructure**

Run this and every later step from the repository root:

```bash
docker compose -f docker/docker-compose.yml up -d postgres redis rabbitmq
```

**2. Add credentials**

Copy the example settings for the API and the Worker. The copies are ignored by git, so your secrets stay on your machine:

```bash
cp src/Harmonize.Api/appsettings.Development.example.json src/Harmonize.Api/appsettings.Development.json
cp src/Harmonize.Worker/appsettings.Development.example.json src/Harmonize.Worker/appsettings.Development.json
```

Then put your Spotify and Google client ID and secret into `src/Harmonize.Api/appsettings.Development.json`. In both developer dashboards, register these redirect URIs:

- `http://localhost:5190/api/auth/spotify/callback`
- `http://localhost:5190/api/auth/youtube/callback`

Keep `appsettings.json` free of real credentials: it is committed.

**3. Apply database migrations**

```bash
dotnet ef database update --project src/Harmonize.Infrastructure --startup-project src/Harmonize.Api
```

**4. Run the API**

```bash
dotnet run --project src/Harmonize.Api
```

Open http://localhost:5190/swagger for interactive API docs.

**5. Run the Worker** (separate terminal)

```bash
dotnet run --project src/Harmonize.Worker
```

## API Endpoints

| Method | Path | Description |
|--------|------|-------------|
| `GET` | `/api/auth/{provider}/login` | Redirect to Spotify or YouTube OAuth login |
| `GET` | `/api/auth/{provider}/callback` | Exchange auth code for access token |
| `GET` | `/api/playlists?provider=&accessToken=` | List playlists for a provider |
| `POST` | `/api/sync/dry-run` | Preview matches without migrating |
| `POST` | `/api/sync/execute` | Start an async migration job |
| `GET` | `/api/sync/status/{id}` | Check migration job status |

`{provider}` is either `spotify` or `youtube`.

## Running with Docker (full stack)

```bash
cd docker
docker-compose up --build
```

API will be available at http://localhost:5000/swagger.

## Running Tests

```bash
dotnet test
```

23 tests covering the matching engine (Levenshtein, ISRC, fuzzy metadata, SmartMatchEngine) and MigrationService.

## Match Engine

| Strategy | Trigger | Score |
|----------|---------|-------|
| ISRC Exact | Both tracks have matching ISRC | 1.0 |
| Fuzzy Metadata | Title similarity × 0.6 + artist similarity × 0.4 ≥ 0.7, duration within ±5s | 0.7–1.0 |
| No Match | Neither strategy finds a result | 0.0 |

## Contributing

Contributions are welcome! Please read [CONTRIBUTING.md](CONTRIBUTING.md) to get started.

## License

This project is licensed under the [MIT License](LICENSE).
