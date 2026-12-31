---
title: "Instrumenting applications"
lang: en
track: observability
kind: module
doc: overview
slug: 09-instrumenting-applications
part: 2
levels: [1, 2, 3, 4]
tags: [observability, instrumentation, dotnet, python, metrics, activity]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167, prometheus_client 0.27, .NET 11"
status: draft
updated: 2026-12-30
---

# Instrumenting applications

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Frameworks give metrics and spans about transport, and **business meaning** is added by you: order counters, operation durations, attributes. In .NET there are `Meter` and `ActivitySource` for this, in Python the Prometheus client or OpenTelemetry.

## Key ideas

- Transport automatically, meaning by hand
- Instruments are created once
- Without a listener it is cheap
- Labels are bounded
- Sources must be connected

## Minimal example

```csharp
#:property PublishAot=false
using System.Diagnostics;
using System.Diagnostics.Metrics;

var meter = new Meter("Shop");
var orders = meter.CreateCounter<int>("shop.orders", "{order}");
var duration = meter.CreateHistogram<double>("shop.checkout.duration", "s");
var source = new ActivitySource("Shop");

// a listener stands where an exporter would be
using var meterListener = new MeterListener();
meterListener.InstrumentPublished = (instrument, l) =>
{
    if (instrument.Meter.Name == "Shop") l.EnableMeasurementEvents(instrument);
};
meterListener.SetMeasurementEventCallback<int>((i, value, tags, _) => Print(i.Name, value, tags));
meterListener.SetMeasurementEventCallback<double>((i, value, tags, _) => Print(i.Name, value, tags));
meterListener.Start();

Console.WriteLine($"without listener: {source.StartActivity("checkout")?.OperationName ?? "null"}");

using var activityListener = new ActivityListener
{
    ShouldListenTo = s => s.Name == "Shop",
    Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
    ActivityStopped = a => Console.WriteLine(
        $"span {a.OperationName} status={a.Status} tags={string.Join(",", a.TagObjects.Select(t => $"{t.Key}={t.Value}"))}")
};
ActivitySource.AddActivityListener(activityListener);

using (var activity = source.StartActivity("checkout"))
{
    activity?.SetTag("order.items", 3);
    orders.Add(1, new KeyValuePair<string, object?>("status", "paid"));
    duration.Record(0.25);
    activity?.SetStatus(ActivityStatusCode.Ok);
}

static void Print<T>(string name, T value, ReadOnlySpan<KeyValuePair<string, object?>> tags)
{
    var text = string.Join(",", tags.ToArray().Select(t => $"{t.Key}={t.Value}"));
    Console.WriteLine(FormattableString.Invariant($"metric {name} {value} {text}"));
}
```

```text
without listener: null
metric shop.orders 1 status=paid
metric shop.checkout.duration 0.25
span checkout status=Ok tags=order.items=3
```

## When you need this

- **Always:** RED at service boundaries and the main business events.
- **Not worth it:** measuring everything.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | .NET and Python by example |
| [2. Advanced](advanced.en.md) | what to measure, names |
| [3. Expert](expert.en.md) | cost, export, tests |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands of the module in order: from an empty terminal to cleanup |

## Related materials

- [Next module: SLI and SLO](../10-slo/overview.en.md)
- [Prometheus](../02-prometheus/overview.en.md)
- [C#](../../../csharp/overview.en.md)
- [ASP.NET Core](../../../aspnet-core/overview.en.md)
- [Python](../../../python/overview.en.md)
- [Track glossary](../../glossary.en.md)
- [11 · Observability (Rust web)](../../../rust-web/modules/11-observability/overview.en.md)
- [13 · Production (FastAPI)](../../../fastapi/modules/13-production/overview.en.md)
- [12 · Observability (Go web)](../../../go-web/modules/12-observability/overview.en.md)
