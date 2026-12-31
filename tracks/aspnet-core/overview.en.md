---
title: "ASP.NET Core"
lang: en
track: aspnet-core
kind: track
doc: overview
slug: aspnet-core
tags: [aspnet-core, web, dotnet, http]
versions: ".NET 11"
default_level: 4
status: draft
updated: 2026-12-28
---

# ASP.NET Core

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

ASP.NET Core is the cross-platform .NET framework for web applications and APIs. The Kestrel server accepts a request, passes it through the middleware pipeline and hands it to an endpoint: a Minimal API handler, a controller action, a Razor page or a SignalR hub. Services, configuration and logging come from a common host and the built-in dependency container.

**Prerequisites:** [C#](../csharp/overview.en.md), especially [async/await](../csharp/modules/10-async-await/overview.en.md) and [DI, configuration, logging](../csharp/modules/13-di-config-logging/overview.en.md); [HTTP](../networks/modules/05-http/overview.en.md).

Unfamiliar terms are explained in the [glossary](glossary.en.md): the site highlights them in the text and shows a hint on click.

## Environment

| What | Tool |
|---|---|
| SDK | .NET 11 |
| A single example | a file `app.cs` and `dotnet run app.cs` |
| Module code (levels 5–6) | `code/`: a `Code.slnx` solution as in the C# track |
| Run all module tests | `dotnet test` in `code/` |

Examples in the text are whole applications in one file: the first line `#:sdk Microsoft.NET.Sdk.Web` pulls in the web SDK. To show a result they start on a free port, send requests to themselves and stop. `PublishAot=false` is needed because file-based apps are built with Native AOT settings by default, where reflection-based JSON is off.

## Roadmap

Modules are generated at detail level **4** by default (theory and self-check), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · Hosting and application startup](modules/01-hosting/overview.en.md) — WebApplication, environments, configuration, addresses, lifetime
- [02 · The middleware pipeline](modules/02-middleware/overview.en.md) — order, Use, Run, Map, custom middleware
- [03 · Routing](modules/03-routing/overview.en.md) — templates, constraints, groups, link generation
- [04 · Minimal APIs](modules/04-minimal-apis/overview.en.md) — binding, results, filters, code organisation
- [05 · Controllers and MVC](modules/05-controllers-and-mvc/overview.en.md) — ApiController, actions, filters, views
- [06 · Binding and validation](modules/06-binding-and-validation/overview.en.md) — data sources, DataAnnotations, ProblemDetails
- [07 · Configuration, DI and options on the web](modules/07-configuration-and-di/overview.en.md) — lifetimes, request scope, IOptions, keyed services

### Part 2. Advanced topics

- [08 · Error handling](modules/08-error-handling/overview.en.md) — exceptions, IExceptionHandler, ProblemDetails, status codes
- [09 · Authentication](modules/09-authentication/overview.en.md) — schemes, cookies, JWT bearer, claims
- [10 · Authorization](modules/10-authorization/overview.en.md) — roles, policies, requirements, resource-based checks
- [11 · OpenAPI and versioning](modules/11-openapi-and-versioning/overview.en.md) — document generation, metadata, API versions
- [12 · Caching](modules/12-caching/overview.en.md) — IMemoryCache, HybridCache, output caching, HTTP caching
- [13 · Outgoing HTTP calls](modules/13-http-clients/overview.en.md) — IHttpClientFactory, typed clients, resilience
- [14 · Background services](modules/14-background-services/overview.en.md) — IHostedService, BackgroundService, queues, shutdown
- [15 · Integration testing](modules/15-integration-testing/overview.en.md) — WebApplicationFactory, replacing services, test authentication

### Part 3. Expert topics

- [16 · Kestrel and protocols](modules/16-kestrel-and-protocols/overview.en.md) — HTTP/1.1, HTTP/2, HTTP/3, limits, reverse proxy
- [17 · Performance and Native AOT](modules/17-performance-and-aot/overview.en.md) — allocations, compression, metrics, AOT limits
- [18 · SignalR and gRPC](modules/18-realtime-and-grpc/overview.en.md) — hubs, groups, SSE, gRPC contracts, streams
- [19 · Deployment and observability](modules/19-deployment-and-observability/overview.en.md) — publishing, containers, health checks, OpenTelemetry
- [20 · Razor Pages](modules/20-razor-pages/overview.en.md) — pages, handlers, forms, tag helpers

## Code review

[Code review tasks](code-review/overview.en.md): changes from PRs with planted problems, topics mixed.

## Libraries

- [FluentValidation](../csharp/libraries/fluentvalidation/overview.en.md)
- [Serilog](../csharp/libraries/serilog/overview.en.md)
- [Polly](../csharp/libraries/polly/overview.en.md)
- [Refit](../csharp/libraries/refit/overview.en.md)

## Recipes

Recipes are shared with the C# track:

- [JWT authentication](../csharp/recipes/jwt-auth/overview.en.md)
- [Caching](../csharp/recipes/caching/overview.en.md)
- [Rate limiting](../csharp/recipes/rate-limiting/overview.en.md)
- [File upload](../csharp/recipes/file-upload/overview.en.md)
- [Pagination and filtering](../csharp/recipes/pagination-filtering/overview.en.md)
- [Resilient HTTP client](../csharp/recipes/http-client-resilience/overview.en.md)
- [Background jobs](../csharp/recipes/background-jobs/overview.en.md)
- [gRPC service](../csharp/recipes/grpc-service/overview.en.md)
- [Real-time with SignalR](../csharp/recipes/signalr-realtime/overview.en.md)

## Projects

- [Todo API](../csharp/projects/todo-api/overview.en.md)

## Related tracks

- [Blazor](../blazor/overview.en.md) — component UI on top of ASP.NET Core
- [Application security](../application-security/overview.en.md) — general security theory
- [Architecture and system design](../system-design/overview.en.md)
- [Docker](../docker/overview.en.md) and [Kubernetes](../kubernetes/overview.en.md) — deployment
- [Testing](../testing/overview.en.md)
- [MongoDB](../mongodb/overview.en.md)
- [gRPC and Protocol Buffers](../grpc-and-protobuf/overview.en.md)
- [Observability](../observability/overview.en.md)
- [REST API](../rest/overview.en.md)
- [AI on .NET](../dotnet-ai/overview.en.md)

## Sources

- [ASP.NET Core documentation](https://learn.microsoft.com/en-us/aspnet/core/?view=aspnetcore-11.0)
- [What's new in ASP.NET Core 11](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11?view=aspnetcore-11.0)
- [Breaking changes in ASP.NET Core 11](https://learn.microsoft.com/en-us/aspnet/core/breaking-changes/11/overview)
