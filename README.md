# ClickHouse Analytics Starter for ASP.NET Core 10

A free, open-source starter kit for integrating ClickHouse into an ASP.NET Core 10 Web API.
Get a working connection, a production-ready service pattern, and a real analytics endpoint
running locally in under ten minutes.

---

## What's Included (Free)

- ASP.NET Core 10 Minimal API wired to ClickHouse via `ClickHouse.Client`
- Dependency-injected `ClickHouseConnectionFactory` with connection pooling
- `ReportService` pattern for organizing parameterized analytical queries
- `GET /reports/stats` endpoint returning aggregated totals for a date range
- Docker Compose setup -- one command to start ClickHouse locally
- SQL schema with MergeTree engine, `LowCardinality` columns, and TTL
- Sample seed data to get rows in the table immediately
- `.env.example` for environment-based configuration
- Scalar UI mounted at `/scalar` for interactive exploration

---

## What's in the Pro Version

The free tier gives you the foundation. The Pro version adds the features that take two
engineering sprints to build correctly from scratch:

| Feature | Free | Pro |
|---------|------|-----|
| `ClickHouseConnectionFactory` + DI setup | yes | yes |
| Docker Compose (single-node ClickHouse) | yes | yes |
| Basic schema + sample seed data | yes | yes |
| `GET /reports/stats` (totals for date range) | yes | yes |
| `ApplyReportFilter` composable filter engine | -- | yes |
| `GET /reports/time-series` (daily/hourly breakdown) | -- | yes |
| `GET /reports/breakdown` (top N by dimension) | -- | yes |
| `GET /reports/funnel` (`windowFunnel` implementation) | -- | yes |
| Full seeder with 90 days of realistic sample data | -- | yes |
| Dimension filters (country, device, source, event name) | -- | yes |

[Get the Pro version →](https://gumroad.com/yourlink)

---

## Tech Stack

- .NET 10
- ASP.NET Core Minimal APIs
- [ClickHouse.Client](https://github.com/DarkWanderer/ClickHouse.Client) (ADO.NET driver)
- ClickHouse 24.x
- Docker + Docker Compose

---

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker](https://www.docker.com/)

### 1. Clone the repo

```bash
git clone https://github.com/davis-ian/clickhouse-dotnet-starter
cd clickhouse-dotnet-starter
```

### 2. Start ClickHouse

```bash
docker compose up -d
```

Starts ClickHouse on `localhost:8123`. Confirm it's running at `localhost:8123/play`.

### 3. Seed the database

```bash
dotnet run --project tools/Seeder
```

Creates the `analytics` database, applies the schema, and inserts sample rows.

### 4. Run the API

```bash
dotnet run --project src/ClickHouseStarter.Api
```

API available at `https://localhost:5001`. Scalar UI at `https://localhost:5001/scalar`.

---

## Project Structure

```
clickhouse-dotnet-starter/
├── src/
│   └── ClickHouseStarter.Api/
│       ├── Endpoints/          # Minimal API endpoint definitions
│       ├── Services/           # ReportService
│       ├── Infrastructure/     # ClickHouseConnectionFactory, DI extensions
│       ├── Models/             # Request/response records
│       └── Program.cs
├── sql/
│   └── schema.sql              # Table definitions with MergeTree engine
├── docker-compose.yml
├── .env.example
└── README.md
```

---

## Configuration

Copy `.env.example` to `.env`:

```env
CLICKHOUSE_HOST=localhost
CLICKHOUSE_PORT=8123
CLICKHOUSE_DATABASE=analytics
CLICKHOUSE_USERNAME=default
CLICKHOUSE_PASSWORD=
```

`ClickHouseConnectionFactory` reads these via `IConfiguration` automatically.

---

## Key Patterns

### Connection Factory

```csharp
// Singleton -- registered via AddClickHouse(configuration) extension method
services.AddClickHouse(configuration);
```

### Parameterized Queries

All queries use named parameters. No string interpolation in SQL anywhere in this codebase.

```csharp
var command = connection.CreateCommand();
command.CommandText = """
    SELECT count() AS events,
           uniq(user_id) AS unique_users,
           uniq(session_id) AS unique_sessions
    FROM analytics.events
    WHERE timestamp >= @from AND timestamp < @to
    """;
command.AddParameter("from", filter.From);
command.AddParameter("to", filter.To);
```

### ReportService Pattern

```csharp
public class ReportService(ClickHouseConnectionFactory factory)
{
    public async Task<MainStatsDto> GetMainStatsAsync(ReportFilter filter, CancellationToken ct)
    { ... }
}
```

Endpoints stay thin -- they validate input, call the service, and return a typed result.
No ClickHouse references outside `Infrastructure/` and `Services/`.

---

## Sample Schema

```sql
CREATE TABLE analytics.events
(
    event_id    UUID            DEFAULT generateUUIDv4(),
    user_id     String,
    session_id  String,
    event_name  LowCardinality(String),
    source      LowCardinality(String),
    country     LowCardinality(String),
    device_type LowCardinality(String),
    timestamp   DateTime64(3)   DEFAULT now64(),
    properties  String          DEFAULT '{}'
)
ENGINE = MergeTree()
PARTITION BY toYYYYMM(timestamp)
ORDER BY (event_name, timestamp)
TTL timestamp + INTERVAL 2 YEAR;
```

---

## Adapting to Your Schema

1. Replace `sql/schema.sql` with your table definitions
2. Update `Models/` DTOs to match your response shapes
3. Rewrite the query in `ReportService` to target your tables

The `ClickHouseConnectionFactory` and DI setup carry over unchanged regardless of schema.

---

## What This Is Not

This free tier does not include dimension filtering, time-series queries, breakdown
aggregations, or funnel analysis. Those patterns are in the
[Pro version](https://gumroad.com/yourlink), which is the part that takes two sprints
to get right on your own.

This starter does not include authentication, rate limiting, caching, or a frontend.
It is intentionally scoped to the ClickHouse integration layer.

---

## License

MIT. Use it in commercial projects, internal tools, or client work without restriction.

---

## Questions or Issues

Open an issue on GitHub. If this saved you time, a star goes a long way.
