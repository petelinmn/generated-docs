---
title: "Deployment and observability: expert"
lang: en
track: aspnet-core
kind: module
doc: expert
slug: 19-deployment-and-observability
part: 3
tags: [aspnet-core, deployment, health-checks, observability, opentelemetry]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Deployment and observability: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

For every request hosting creates an `Activity` (if somebody listens), records metrics through a `Meter` and opens a log scope with identifiers. OpenTelemetry exporters are listeners of the same .NET primitives.

```mermaid
flowchart LR
    R[Request] --> A[Activity] & M[Meter] & L[ILogger]
    A --> O[OpenTelemetry SDK]
    M --> O
    L --> O
    O --> C[Collector or backend]
```

## Reference

| What | Value |
|---|---|
| default container port | 8080 |
| environment of a published application | `Production` |
| health check status | `Healthy` 200, `Degraded` 200, `Unhealthy` 503 |
| OTLP address variable | `OTEL_EXPORTER_OTLP_ENDPOINT` |

Ways of hosting: a container in an orchestrator, a systemd service behind nginx, IIS, managed platforms (Azure App Service, Container Apps).

## Gotchas

### Degraded still answers 200

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.Extensions.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddHealthChecks().AddCheck("cache", () => HealthCheckResult.Degraded("slow"));
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapHealthChecks("/healthz");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var r = await http.GetAsync("/healthz");
Console.WriteLine($"{(int)r.StatusCode} {await r.Content.ReadAsStringAsync()}");
await app.StopAsync();
```

```text
200 Degraded
```

The orchestrator looks at the status and considers the application healthy. If degradation must take traffic away, set `ResultStatusCodes`.

## Trade-offs and alternatives

- A framework-dependent image is smaller and gets runtime fixes with the base image; self-contained does not depend on an installed runtime.
- A Dockerfile is more flexible, `PublishContainer` is simpler.
- Full tracing is expensive: sampling is used.

## Interview questions

**1. Framework-dependent and self-contained?**

<details><summary>Answer</summary>

The runtime is installed separately or is part of the publication.

</details>

**2. Liveness and readiness?**

<details><summary>Answer</summary>

Whether a restart is needed, and whether traffic may be directed.

</details>

**3. The three pillars of observability?**

<details><summary>Answer</summary>

Logs, metrics, traces.

</details>

**4. What is high cardinality?**

<details><summary>Answer</summary>

Too many different tag values.

</details>

**5. What is a span?**

<details><summary>Answer</summary>

A segment of work inside a trace with a start, an end and attributes.

</details>

**6. How does a trace pass between services?**

<details><summary>Answer</summary>

In the `traceparent` header (W3C Trace Context).

</details>

**7. Why not interpolate strings in logs?**

<details><summary>Answer</summary>

Structured fields are lost and work is spent when the level is off.

</details>

**8. What is the default port in a .NET image?**

<details><summary>Answer</summary>

8080\.

</details>

**9. What happens when a container stops?**

<details><summary>Answer</summary>

The application receives SIGTERM and finishes requests within the shutdown timeout.

</details>

**10. How do you check an image without Docker?**

<details><summary>Answer</summary>

Publish into an archive with the `ContainerArchiveOutputPath` property.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| a build for a server | `dotnet publish -c Release` |
| an image | `-t:PublishContainer` |
| checks | `AddHealthChecks` |
| telemetry | OpenTelemetry + OTLP |

## Related materials

- [Probes in Kubernetes](../../../kubernetes/overview.en.md)

## Sources

- [ASP.NET Core: Host and deploy](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/?view=aspnetcore-11.0)
- [ASP.NET Core 11 release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11?view=aspnetcore-11.0)
