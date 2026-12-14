---
title: "Deployment and observability"
lang: en
track: aspnet-core
kind: module
doc: overview
slug: 19-deployment-and-observability
part: 3
levels: [1, 2, 3, 4]
tags: [aspnet-core, deployment, health-checks, observability, opentelemetry]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Deployment and observability

🌐 [Русский](overview.ru.md) · **English**

## In short

An application has to be built, run where it is used, and you have to understand what happens to it. There is `dotnet publish`, container images, health checks and three kinds of telemetry: logs, metrics and traces.

## Key ideas

- Publishing gives a set of files that does not require the SDK.
- .NET images listen on port 8080 and run not as root.
- Liveness answers "is the process alive", readiness "may traffic be sent".
- Metrics and traces are already built into ASP.NET Core.
- OpenTelemetry sends them to any compatible system.

## Minimal example

```csharp
builder.Services.AddHealthChecks();
app.MapHealthChecks("/healthz");
```

## When to use it and when not

- ✅ Health checks and structured logs from day one.
- ❌ Do not check external dependencies in liveness: their failure would cause useless restarts.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | publishing, a container, health checks |
| [2. Advanced theory](advanced.en.md) | logs, metrics, traces and OpenTelemetry |
| [3. Expert theory](expert.en.md) | liveness and readiness, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn aspnet-core 19-deployment-and-observability level 5` |
| 6. Tests | not created yet — `/learn aspnet-core 19-deployment-and-observability level 6` |

## Related materials

- Prerequisites: [01 · Hosting](../01-hosting/overview.en.md)
- Infrastructure: [Docker](../../../docker/overview.en.md), [Kubernetes](../../../kubernetes/overview.en.md), [CI/CD](../../../cicd/overview.en.md)
- Library: [Serilog](../../../csharp/libraries/serilog/overview.en.md)
- Next step: [20 · Razor Pages](../20-razor-pages/overview.en.md)
