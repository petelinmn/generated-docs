---
title: "Deployment and observability: advanced"
lang: en
track: aspnet-core
kind: module
doc: advanced
slug: 19-deployment-and-observability
part: 3
tags: [aspnet-core, deployment, health-checks, observability, opentelemetry]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Deployment and observability: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Structured logs

```csharp
logger.LogInformation("Order {OrderId} paid, total {Total}", id, total);
```

A template with named fields lets you search by `OrderId`. The interpolation `$"Order {id}"` loses this structure. Secrets and personal data are not logged.

## Metrics

The framework already measures requests. You can read the measurements with a `MeterListener`:

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using System.Diagnostics.Metrics;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/items/{id}", (int id) => "ok");

var seen = new System.Collections.Concurrent.ConcurrentQueue<string>();
using var listener = new MeterListener();
listener.InstrumentPublished = (instrument, l) =>
{
    if (instrument.Meter.Name == "Microsoft.AspNetCore.Hosting" && instrument.Name == "http.server.request.duration")
        l.EnableMeasurementEvents(instrument);
};
listener.SetMeasurementEventCallback<double>((instrument, value, tags, state) =>
{
    var map = tags.ToArray().ToDictionary(t => t.Key, t => t.Value?.ToString());
    seen.Enqueue($"{instrument.Name} route={map["http.route"]} status={map["http.response.status_code"]}");
});
listener.Start();

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
await http.GetStringAsync("/items/1");
await http.GetStringAsync("/items/2");
await Task.Delay(200);
foreach (var line in seen) Console.WriteLine(line);
await app.StopAsync();
```

```text
http.server.request.duration route=/items/{id} status=200
http.server.request.duration route=/items/{id} status=200
```

The tags contain the route template, not the path: this way the number of series does not grow with the number of orders.

## Traces and OpenTelemetry

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:package OpenTelemetry.Extensions.Hosting@1.22.0
#:package OpenTelemetry.Exporter.InMemory@1.22.0
using System.Diagnostics;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var spans = new List<Activity>();
builder.Services.AddOpenTelemetry().WithTracing(t => t.AddSource("Microsoft.AspNetCore").AddSource("Shop").AddInMemoryExporter(spans));
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

var source = new ActivitySource("Shop");
app.MapGet("/orders/{id}", (int id) =>
{
    using var activity = source.StartActivity("load order");
    return "ok";
});

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
await http.GetStringAsync("/orders/7");
await app.StopAsync();
app.Services.GetRequiredService<TracerProvider>().ForceFlush();
foreach (var span in spans.OrderBy(s => s.StartTimeUtc))
    Console.WriteLine($"{span.DisplayName} route={span.GetTagItem("http.route") ?? "-"} child={span.ParentSpanId != default}");
```

```text
GET /orders/{id} route=/orders/{id} child=False
load order route=- child=True
```

A trace connects the server span and your nested one into one tree. Starting with .NET 11 the framework fills the standard HTTP attributes itself, so `AddSource("Microsoft.AspNetCore")` is enough. In production OTLP is used instead of the in-memory export.

## Best practices

- Correlate logs by trace id.
- Alerts on error rates and latency percentiles.
- One and the same image for all environments, differences in configuration.

## Common mistakes

- ❌ A user identifier in metric tags.
- ❌ A health check that runs a heavy query.

## Related materials

- [Logs and errors](../../../application-security/modules/13-logging-and-errors/overview.en.md)

## Sources

- [.NET: Observability with OpenTelemetry](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/observability-with-otel)
- [ASP.NET Core: Metrics](https://learn.microsoft.com/en-us/aspnet/core/log-mon/metrics/metrics?view=aspnetcore-11.0)
