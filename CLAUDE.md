# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

JobsService is a .NET 9 microservice in the Vludik.Arbitrage crypto arbitrage platform. It owns the lifecycle of "jobs" (open/close arbitrage operations between two exchanges) — accepting create/delete requests over HTTP, persisting them to Postgres, and publishing lifecycle events to RabbitMQ for other services (e.g. MarketDataService) to react to. It has no consumers — publish-only.

## Commands

Build and restore (the `Vludik.Arbitrage.Events` package is on a private GitHub Packages feed — restore requires `GITHUB_TOKEN` to be set in the environment; see `nuget.config`):

```bash
dotnet restore
dotnet build JobsService.sln
```

Run locally (needs Postgres + RabbitMQ reachable per `appsettings.json`/env config):

```bash
dotnet run --project src/JobsService.API
```

Run the full stack (API + Postgres + RabbitMQ) via Docker — copy `.env.example` to `.env` and fill in real values first:

```bash
docker compose up -d --build
```

EF Core migrations (local tool, pinned via `.config/dotnet-tools.json` — run `dotnet tool restore` once first):

```bash
dotnet ef migrations add <Name> --project src/JobsService.Infrastructure --startup-project src/JobsService.Infrastructure --output-dir Persistence/Migrations
dotnet ef database update --project src/JobsService.Infrastructure --startup-project src/JobsService.Infrastructure
```

Migrations also apply automatically on API startup via `db.Database.MigrateAsync()` in `Program.cs`.

There is no test project yet.

## Architecture

Four-project Clean Architecture solution under `src/`, referenced as `Domain ← Core ← Infrastructure ← API` (each layer only depends on the ones to its left):

- **JobsService.Domain** — zero dependencies. Holds the enums (`JobState`, `JobType`, `ContractType`, `MarginType`), `JobNotFoundException`, and **`JobEntity`** (the EF Core entity, Data-Annotation-mapped to the `jobs` table). `JobEntity` lives here rather than in Infrastructure: `IJobRepository` (in Core) is typed against it, and Core cannot depend on Infrastructure without inverting the dependency graph — so the entity has to live somewhere both Core and Infrastructure can see.
- **JobsService.Core** — CQRS via MediatR. `Commands/CreateJob` and `Commands/DeleteJob` each hold a command record, handler, and (for `CreateJob`) a `FluentValidation` validator. `Behaviors/ValidationBehavior` is a MediatR pipeline behavior that runs validators automatically and throws `FluentValidation.ValidationException` on failure. Notably, Core also takes direct package references on `MassTransit` and `Vludik.Arbitrage.Events` — the command handlers build and publish domain events (`JobCreatedEvent`, `JobStoppedEvent`) directly via `IPublishEndpoint`, so event-publishing logic lives in Core, not Infrastructure.
- **JobsService.Infrastructure** — `JobsDbContext` (Npgsql), `JobRepository` (implements Core's `IJobRepository`), and MassTransit/RabbitMQ bus configuration. `DeleteAsync` is a soft delete: it sets `State = "stopped"` and `UpdatedAt`, never removes the row.
- **JobsService.API** — ASP.NET Core Web API with controllers (not minimal APIs). `JobsController` maps HTTP requests to MediatR commands. `Middleware/ExceptionHandlingMiddleware` is the single global error handler, translating exceptions to RFC 7807 `ProblemDetails`: `JobNotFoundException` → 404, `FluentValidation.ValidationException` → 400 (with a per-field `errors` dict), anything else → 500.

### Persistence

Postgres, single table `jobs`, snake_case columns. Decimal precision (`spread_perc` 5,2; `size`/`chunk_size` 18,8) and the two named indexes (`ix_jobs_state`, `ix_jobs_symbol`) are configured via Fluent API in `JobsDbContext.OnModelCreating` rather than data annotations. No DB-side defaults (`gen_random_uuid()`, `now()`) — the app always sets `Id`/`CreatedAt`/`UpdatedAt`/`State` explicitly in C# before insert.

### Messaging

MassTransit + RabbitMQ, **publish-only** (no consumers, no `ReceiveEndpoint`s registered). Events are published to a single topic exchange, `arbitrage.events`, with per-event routing keys (`job.created`, `job.stopped`) set up via `cfg.Message<T>().SetEntityName(...)` + `cfg.Publish<T>().ExchangeType` + `cfg.Send<T>().UseRoutingKeyFormatter(...)` in `InfrastructureServiceExtensions`. Event contracts (`JobCreatedEvent`, `JobStoppedEvent`, `ExchangeRef`) come from the external `Vludik.Arbitrage.Events` NuGet package (private GitHub Packages feed, see `nuget.config`), shared across the Vludik.Arbitrage services. Endpoint names use `KebabCaseEndpointNameFormatter`.

### Validation and enum handling

Request DTOs and MediatR commands carry contract-type/job-type/margin-type as raw strings (not enums) so `CreateJobCommandValidator` can validate them as plain strings via `Enum.TryParse<T>(..., ignoreCase: true)` against the Domain enums and return a friendly 400 instead of failing to bind. Handlers parse/lowercase these strings only when constructing the `JobEntity` or the outgoing event's `ExchangeRef`/`ContractType` (which is a *different* `ContractType` enum, defined in `Vludik.Arbitrage.Events.Entities` — disambiguate with a `using EventsContractType = ...` alias when both are in scope).

### Configuration

Config keys (bindable from `appsettings.json` or env vars with `__` separators in containers): `ConnectionStrings:JobsDb`, `RabbitMq:Host`/`RabbitMq:Username`/`RabbitMq:Password`. `docker-compose.yml` passes `GITHUB_TOKEN` only as a Docker build arg (consumed by the `build` stage in `Dockerfile` for NuGet restore) — it is never present in the running container's environment or the final image layers.
