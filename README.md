# SimpleService

Minimal ASP.NET Core API on .NET 11 with strict JSON handling, Problem Details,
and OpenAPI in Development.

## Prerequisites

- .NET SDK 11.0.x (`dotnet --list-sdks`)

## Run

```sh
dotnet run --project SimpleService
```

The API listens on `http://localhost:5095` (http profile).

## Endpoints

| Route | Description |
| --- | --- |
| `GET /` | Service descriptor (`status`, `service`) |
| `GET /health` | Liveness check (`{"status":"ok"}`) |
| `GET /openapi/v1.json` | OpenAPI document (Development only) |

Unknown routes return RFC 9457 Problem Details (`application/problem+json`).

## Build and test

```sh
dotnet restore
dotnet build --configuration Release
dotnet test --configuration Release
```

Package versions are centralized in `Directory.Packages.props`; shared build
settings live in `Directory.Build.props`.

## Layout

```text
SimpleService/             API project (Program.cs, endpoints)
SimpleService.Tests/       xUnit integration tests (WebApplicationFactory)
Directory.Packages.props   Central package versions
Directory.Build.props      Shared build and audit settings
SimpleService.slnx         Solution
```
