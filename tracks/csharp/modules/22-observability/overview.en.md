---
title: "Observability"
lang: en
track: csharp
kind: module
doc: overview
slug: 22-observability
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [observability, logging, metrics, tracing, opentelemetry, health-checks, sampling]
versions: ".NET 11, C# 15; OpenTelemetry 1.22.0"
status: verified
updated: 2026-12-30
---

# Observability

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Observability is the ability to understand what is happening inside a running system from the signals it emits itself: logs (what happened), metrics (how many and how often) and traces (where a request's time went across services). In .NET the signal sources are built into the platform (`ILogger`, `Meter`, `ActivitySource`), while OpenTelemetry is the standard that subscribes to them and sends data to any backend. Health checks give an orchestrator a simple "alive" and "ready" answer.

## Key ideas

- **Three signals:** logs, metrics (`Counter`, `Histogram`, `ObservableGauge`), traces (`Activity` = a span).
- **Source — listener:** without a listener `StartActivity` returns `null`, so instrumentation is added freely (`?.`).
- **Trace context:** `traceparent` (W3C) is passed through `HttpClient`/ASP.NET Core; in the verified example five spans ended up in one trace.
- **Tag cardinality:** `region` is fine, `user_id` is not; details belong in traces and logs.
- **OpenTelemetry:** `AddSource`/`AddMeter`, instrumentations, exporters (OTLP, in-memory for tests).
- **Health checks:** liveness without dependencies, readiness with them; `Degraded` is HTTP 200 by default.
- **Sampling and SLOs:** we do not keep everything; alert on symptoms, set goals through SLI/SLO.

## Minimal example

```csharp
var source = new ActivitySource("Demo.Shop");
var meter = new Meter("Demo.Shop");
var orders = meter.CreateCounter<long>("shop.orders");

using (var span = source.StartActivity("PlaceOrder"))     // null when nobody listens
{
    span?.SetTag("order.id", 42);
    orders.Add(1, new KeyValuePair<string, object?>("region", "eu"));
}
```

## When to use and when not

- ✅ Any service in production: logs with a `TraceId`, basic metrics, health checks.
- ✅ Several services: distributed tracing and consistent sampling.
- ✅ SLOs and alerts on user-visible symptoms.
- ❌ Metric tags with user identifiers.
- ❌ Secrets and personal data in logs, tags, baggage.
- ❌ A liveness check that depends on a database or external services.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | the three signals, structured logs, `Meter` and instruments, `ActivitySource`, health checks |
| [2. Advanced](advanced.en.md) | the OpenTelemetry SDK, W3C context propagation, tags and statuses, sampling, metric practices, correlation, probes |
| [3. Expert](expert.en.md) | the source—listener model, `Tags` and `TagObjects`, cardinality, head/tail sampling, SLI/SLO, OTLP to a collector, diagnostic tools, `AddException`, links, `InstrumentAdvice`, `IMeterFactory`, gotchas, code review checklist, 16 interview questions |
| [4. Self-check](quiz.en.md) | 11 questions and [5 exercises](exercises.en.md) with solutions |
| [5. Runnable examples](code/) | `code/Examples/` and `code/Solutions/`, the `Code.slnx` solution |
| [6. Tests](code/) | `code/Tests/`, run `dotnet test` in `code/` |

## Related materials

- Prerequisites: [13 · DI, configuration, logging](../13-di-config-logging/overview.en.md), [14 · ASP.NET Core: Minimal API](../14-aspnet-core-minimal-api/overview.en.md)
- Nearby: [19 · Performance](../19-performance/overview.en.md), [21 · Application architecture](../21-architecture/overview.en.md)
- Deployment: [Kubernetes](../../../kubernetes/overview.en.md) — probes and metrics
- The same idea in other tracks: [Python](../../../python/overview.en.md) — logging and monitoring
- Recipes and libraries: [BenchmarkDotNet](../../libraries/benchmarkdotnet/overview.en.md), [Polly](../../libraries/polly/overview.en.md), [Serilog](../../libraries/serilog/overview.en.md), [Background jobs](../../recipes/background-jobs/overview.en.md), [Caching](../../recipes/caching/overview.en.md), [gRPC service](../../recipes/grpc-service/overview.en.md), [Resilient HttpClient](../../recipes/http-client-resilience/overview.en.md), [JWT authentication](../../recipes/jwt-auth/overview.en.md), [Rate limiting](../../recipes/rate-limiting/overview.en.md), [Real-time with SignalR](../../recipes/signalr-realtime/overview.en.md)
- [SLIs, SLOs and load estimates](../../../system-design/modules/01-design-process/overview.en.md)
- [System design: observability and SLOs](../../../system-design/modules/14-observability-and-slo/overview.en.md)
- [Cloud: observability](../../../cloud/modules/12-observability/overview.en.md)
- [Go logging and configuration](../../../golang/modules/14-logging-and-configuration/overview.en.md)
- Application security: [Logging and error handling](../../../application-security/modules/13-logging-and-errors/overview.en.md)
- ASP.NET Core: [Deployment and observability](../../../aspnet-core/modules/19-deployment-and-observability/overview.en.md)
- [.NET internals: diagnostics tools](../../../dotnet-internals/modules/10-diagnostics-tools/overview.en.md)
