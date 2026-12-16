---
title: "Instrumenting applications: expert theory"
lang: en
track: observability
kind: module
doc: expert
slug: 09-instrumenting-applications
part: 2
tags: [observability, instrumentation, dotnet, python, metrics, activity]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167, prometheus_client 0.27, .NET 11"
status: draft
updated: 2026-12-16
---

# Instrumenting applications: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## The cost of instrumentation

`Counter.Add` without a listener is almost free. Computing attributes and strings is what gets expensive: check `Enabled` of an instrument or `activity?.IsAllDataRequested`.

## Connecting export in ASP.NET Core

```csharp
builder.Services.AddOpenTelemetry()
    .WithMetrics(m => m.AddAspNetCoreInstrumentation().AddMeter("Shop").AddOtlpExporter())
    .WithTracing(t => t.AddAspNetCoreInstrumentation().AddSource("Shop").AddOtlpExporter());
```

The packages `OpenTelemetry.Extensions.Hosting`, `OpenTelemetry.Instrumentation.AspNetCore` and the OTLP exporter are needed. The fragment was not run.

## Testing telemetry

In tests collect measurements with a listener or `MetricCollector<T>` from `Microsoft.Extensions.Diagnostics.Testing`.

## Reference

| .NET | OpenTelemetry |
|---|---|
| `Activity` | span |
| `ActivitySource` | tracer |
| `Meter` | meter |
| `ILogger` | logs |

| Python Prometheus | Behavior |
|---|---|
| `Counter` | grows, `_total` suffix |
| `Gauge` | any value |
| `Histogram` | `_bucket`, `_sum`, `_count` |

## Gotchas

### Gotcha 1. Using `activity` without `?.`

Without a listener there is a `NullReferenceException`.

### Gotcha 2. Forgotten `AddMeter` or `AddSource`

Metrics are created but go nowhere.

### Gotcha 3. A `user_id` label

An explosion of series.

## Code review checklist

- [ ] There is RED for each service
- [ ] Business events are measured
- [ ] Units and names follow the rules
- [ ] Labels are bounded
- [ ] Errors are reflected in the span status
- [ ] Sources are connected in the export settings

## Code review example 1: Metrics in a handler

Bad:

```csharp
public async Task Checkout(Order order)
{
    var meter = new Meter("Shop");
    var counter = meter.CreateCounter<int>("checkout_" + order.Id);
    counter.Add(1, new KeyValuePair<string, object?>("email", order.Email));
    logger.LogInformation($"order {order.Id} by {order.Email}");
}
```

Reviewer's notes: a `Meter` is created on each call; the metric name contains an identifier; email is personal data and an unbounded label; interpolation breaks the structured log.

Better (instruments are created once):

```csharp
_orders.Add(1, new KeyValuePair<string, object?>("status", "paid"));
logger.LogInformation("order {OrderId} paid", order.Id);
```

## Interview questions

**1. What represents a span in .NET?**

<details><summary>Answer</summary>

`Activity`.

</details>

**2. Why can `StartActivity` return `null`?**

<details><summary>Answer</summary>

Nobody listens or the trace is not sampled.

</details>

**3. What is RED?**

<details><summary>Answer</summary>

Rate, errors, duration.

</details>

**4. And USE?**

<details><summary>Answer</summary>

Utilization, saturation, errors.

</details>

**5. Trick: are histogram buckets cumulative?**

<details><summary>Answer</summary>

Yes.

</details>

**6. Where to create a `Meter`?**

<details><summary>Answer</summary>

Once, better through `IMeterFactory`.

</details>

**7. How to connect your sources to OpenTelemetry?**

<details><summary>Answer</summary>

`AddMeter` and `AddSource` by name.

</details>

**8. Which labels are dangerous?**

<details><summary>Answer</summary>

With an unbounded number of values.

</details>

**9. What does auto-instrumentation give?**

<details><summary>Answer</summary>

Transport spans and metrics without code.

</details>

**10. What does it not give?**

<details><summary>Answer</summary>

Business meaning.

</details>

## Cheat sheet

```text
.NET: ActivitySource/Activity, Meter; activity?. always
export: AddSource("Name"), AddMeter("Name")
RED for services, USE for resources
units in names; bounded labels
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [.NET: distributed tracing instrumentation](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/distributed-tracing-instrumentation-walkthroughs)
- [.NET: creating metrics](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/metrics-instrumentation)
- [.NET observability with OpenTelemetry](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/observability-with-otel)
- [Prometheus Python client](https://prometheus.github.io/client_python/)
- [Prometheus: Metric and label naming](https://prometheus.io/docs/practices/naming/)
