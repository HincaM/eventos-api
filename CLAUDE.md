# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project state

This is a freshly scaffolded .NET 10 solution for an "Eventos" (events) API. As of now it contains only the default ASP.NET Core Web API template — `Program.cs` has no real endpoints, `Eventos.Api/Endpoints/` is empty, and `Eventos.Application`, `Eventos.Domain`, `Eventos.Infrastructure` contain no source files (csproj only, no project references wired up yet). There is no test project yet.

## Architecture

The solution is laid out for a Clean Architecture / layered design, split into four projects:

- **Eventos.Domain** — intended for entities/domain logic, no external dependencies.
- **Eventos.Application** — intended for use cases/business logic, depends on Domain.
- **Eventos.Infrastructure** — intended for persistence/external integrations, depends on Application/Domain.
- **Eventos.Api** (`Microsoft.NET.Sdk.Web`) — ASP.NET Core entry point, depends on the above.

None of these dependencies are wired up yet (no `ProjectReference`s exist), and only `Eventos.Api` is included in `Eventos.Api.slnx`. When adding code to Application/Domain/Infrastructure, also add the corresponding `ProjectReference` in the consuming `.csproj` and add the project to the `.slnx` solution file.

The API uses `AddControllers()`/`MapControllers()` (controller-based, not minimal API endpoints), and `AddOpenApi()`/`MapOpenApi()` for OpenAPI in Development.

## Common commands

Run from the repository root (where `Eventos.Api.slnx` lives):

```
dotnet build Eventos.Api.slnx
dotnet run --project Eventos.Api
dotnet watch run --project Eventos.Api
```

There is no test project in the solution yet; once one is added, use `dotnet test`.

The app runs on `http://localhost:5267` (http profile) or `https://localhost:7187` (https profile) per `Eventos.Api/Properties/launchSettings.json`. `Eventos.Api/Eventos.Api.http` has sample requests for manual testing via the `.http` file format.

## Docker

`Eventos.Api/Dockerfile` is a multi-stage build (`mcr.microsoft.com/dotnet/sdk:10.0` → `mcr.microsoft.com/dotnet/aspnet:10.0`) expecting to be built from the repository root (it does `COPY ["Eventos.Api/Eventos.Api.csproj", "Eventos.Api/"]` then `COPY . .`), exposing ports 8080/8081.
