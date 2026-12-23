---
title: "Observability and SLOs: basics"
lang: en
track: system-design
kind: module
doc: basics
slug: 14-observability-and-slo
part: 3
tags: [system-design, observability, metrics, tracing, logs, slo, histogram, opentelemetry]
versions: ".NET 11, C# 15 (code verified on the .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Observability and SLOs: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [01 · Design process](../01-design-process/basics.en.md) (SLI, SLO), [08 · Messaging and events](../08-messaging-and-events/basics.en.md), .NET web applications · **Time:** ~2 h

## What this module is about

The system built in the earlier modules consists of many services, queues and databases, and failures in it are partial ([module 09](../09-reliability-patterns/basics.en.md)). "Everything is slow" is not a diagnosis: you need to know what share of requests suffers, since when and in which part. [Module 01](../01-design-process/basics.en.md#sli-slo-and-sla) set a quality goal as an SLO ("99.9% of requests succeed") but did not say where the numbers for checking it come from.

**Observability** is the property of a system that lets you understand what happens inside from the data it emits, including for problems never seen before. The module answers these questions:

1. **What signals exist** (metrics, traces, logs) and which questions each answers.
2. **How to collect metrics and spans in .NET** and why nothing is collected without a listener.
3. **How to get an SLI from metrics** and check the SLO.
4. **Why latency percentiles are computed from histograms** rather than averaged.

After the module you can instrument a service with a counter, a histogram and a span, compute the share of successful requests and understand the error of a percentile derived from buckets. The next step is [security architecture](../15-security-architecture/basics.en.md).

## Preparation

A .NET SDK is required (the track targets .NET 11; the examples were verified on .NET 10). Create a console project:

```bash
dotnet new console -o observability
cd observability
```

Put the files `Ex01_Instrumentation.cs` and `Ex02_Histogram.cs` from the sections below next to `Program.cs`; ready-made versions are in [code/Examples/](code/Examples/), tests are in [code/Tests/](code/Tests/) (`dotnet test` in the `code/` folder). `Program.cs` is assembled in parts. No extra packages are needed: metrics and tracing are part of `System.Diagnostics`. The running example is the order checkout service `CheckoutService`.

## Three signals

An analogy: a hospital. The patient's thermometer and lab tests are **metrics**: numbers that are easy to compare and plot ("temperature 38.5"). The step-by-step treatment history is a **trace**: what was done to this patient, when and in which ward. The doctor's notes are **logs**: a detailed story of a particular case. Metrics tell you that something is wrong; a trace shows where; a log explains what exactly happened.

| Signal | What it is | Answers | Cost grows with |
|---|---|---|---|
| Metrics | numbers over time (counters, distributions) | how many, how often, what share fails | the number of tag combinations |
| Traces | a tree of **spans**: segments of work of one request across all services | where the time went, who called whom | the number of stored spans |
| Logs | records of events | what exactly happened in this request | the volume of events |

```mermaid
flowchart LR
    S[Service] -->|counters, histograms| M[(Metrics)]
    S -->|spans| T[(Traces)]
    S -->|records| L[(Logs)]
    M -->|SLI| SLO{SLO violated?}
    SLO -->|yes| A[Alert]
    A --> T
    T --> L
```

A typical investigation goes left to right: an alert on a metric (more errors), a trace of a slow request shows which call is slow, and the log of that request explains why. To move between signals, a shared `trace_id` is added to logs and spans.

A span is the unit of a trace: an operation with a start, a duration, a status and tags. Spans of one request form a tree, and the shared `trace_id` links them even when they ran in different services (how the identifier travels between services is in the [advanced theory](advanced.en.md#context-propagation)). The OpenTelemetry standard is often used to collect and ship the data, and in .NET instrumentation is done with standard classes that it picks up; collection and analysis are covered by the [Observability track](../../../observability/overview.en.md).

## Metrics and spans in .NET

Metric types in `System.Diagnostics.Metrics`:

| Instrument | Used for |
|---|---|
| `Counter` | only grows: number of requests, errors |
| `UpDownCounter` | grows and shrinks: items in a queue |
| `Gauge`, `ObservableGauge` | the current value: temperature, memory in use |
| `Histogram` | a distribution of values: request durations |

A metric is described by a name, a unit and **tags**: key-value pairs that split the data into independent series (`outcome=ok` and `outcome=error`). In .NET a span is an `Activity` and a source of spans is an `ActivitySource`. The file `Ex01_Instrumentation.cs` instruments order checkout:

```csharp
// Example: metrics and traces with System.Diagnostics.
// Module: system-design/14-observability-and-slo (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Instrumentation"
using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace Observability.Examples;

public sealed class CheckoutService : IDisposable
{
    private readonly Meter _meter;
    private readonly Counter<long> _orders;
    private readonly Histogram<double> _duration;

    public ActivitySource Source { get; }

    // The name is a parameter only so that parallel tests do not hear each other.
    public CheckoutService(string name = "Shop.Checkout")
    {
        _meter = new Meter(name);
        _orders = _meter.CreateCounter<long>("shop.checkout.orders");
        _duration = _meter.CreateHistogram<double>("shop.checkout.duration", unit: "s");
        Source = new ActivitySource(name);
    }

    public void Place(bool succeed, double seconds)
    {
        // Null when nobody listens, hence the "?." below.
        using Activity? activity = Source.StartActivity("PlaceOrder");

        // Tags take few distinct values: never a user id or an order id.
        var outcome = new KeyValuePair<string, object?>("outcome", succeed ? "ok" : "error");
        _orders.Add(1, outcome);
        _duration.Record(seconds, outcome);

        if (!succeed) activity?.SetStatus(ActivityStatusCode.Error);
    }

    public void Dispose()
    {
        _meter.Dispose();
        Source.Dispose();
    }
}
```

`Place` creates the `PlaceOrder` span, increments the order counter and records the duration in a histogram; the result (`ok` or `error`) is a tag. A tag takes few distinct values: a user or order id must not go into a tag, otherwise the number of series grows to millions (**cardinality**, [advanced theory](advanced.en.md#cardinality)). Metric names are lowercase, dot-separated, and the unit is given separately (`s` for seconds).

The key point is that **the code collects nothing by itself**. Metrics and spans reach an exporter only when a **listener** is subscribed: `MeterListener` for metrics and `ActivityListener` for spans. In an application a library (for example OpenTelemetry) plays the listener; here it is written by hand to show the mechanics. Without a listener `StartActivity` returns `null`, so write `activity?.SetStatus(...)`, and the metrics cost almost nothing. The beginning of `Program.cs`:

```csharp
using System.Diagnostics;
using System.Diagnostics.Metrics;
using Observability.Examples;

using var service = new CheckoutService();

// Without a listener nobody collects anything: StartActivity returns null.
Console.WriteLine($"activity without a listener: {service.Source.StartActivity("Probe") is null}");

// 1. Listen to the metrics the way an exporter would.
long good = 0, total = 0;
var durations = new List<double>();
using var meterListener = new MeterListener();
meterListener.InstrumentPublished = (instrument, l) =>
{
    if (instrument.Meter.Name == "Shop.Checkout") l.EnableMeasurementEvents(instrument);
};
meterListener.SetMeasurementEventCallback<long>((instrument, value, tags, _) =>
{
    total += value;
    if (tags[0].Value is "ok") good += value;
});
meterListener.SetMeasurementEventCallback<double>((instrument, value, tags, _) => durations.Add(value));
meterListener.Start();

// 2. Listen to the spans.
var spans = new List<Activity>();
using var activityListener = new ActivityListener
{
    ShouldListenTo = source => source.Name == "Shop.Checkout",
    Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData,
    ActivityStopped = spans.Add,
};
ActivitySource.AddActivityListener(activityListener);

// 200 requests: 198 succeed quickly, 2 fail.
for (int i = 0; i < 200; i++)
{
    bool ok = i % 70 != 69;
    service.Place(ok, ok ? 0.05 + (i % 10) * 0.01 : 0.9);
}
Console.WriteLine($"orders: {total}, ok: {good}, SLI = {(double)good / total:P1}");
Console.WriteLine($"spans: {spans.Count}, with error status: {spans.Count(s => s.Status == ActivityStatusCode.Error)}");
Console.WriteLine($"span name: {spans[0].OperationName}, trace id length: {spans[0].TraceId.ToString().Length}");
```

```text
activity without a listener: True
orders: 200, ok: 198, SLI = 99.0%
spans: 200, with error status: 2
span name: PlaceOrder, trace id length: 32
```

Walk-through. The first line shows that while there is no listener `StartActivity` returns `null` (`True`) and no span is created. After the listeners subscribe, data accumulates: the `shop.checkout.orders` counter saw 200 orders, 198 of them with the tag `outcome=ok`. The ratio 198 / 200 is the **SLI** (service level indicator), the share of successful requests: 99.0%. If the SLO is 99.9%, the goal is violated: the allowed errors per 200 requests are fewer than one, and there are two ([error budget, module 01](../01-design-process/basics.en.md#sli-slo-and-sla)). There are 200 spans, two of them marked as errors, and the `trace_id` is 32 hexadecimal characters that link spans into a trace.

## Percentiles and histograms

The average response time hides rare slow requests: 99 responses of 50 ms and one of 5 seconds give an average of about 100 ms although one user in a hundred waited five seconds. That is why latency is described with **percentiles**: p99 is the value that 99% of requests do not exceed. Storing every measurement is expensive, so a histogram metric stores only the number of values in **buckets** (ranges: up to 0.1 s, up to 0.25 s, ...). A percentile is computed from the buckets, and the result is known only to the precision of a bucket boundary.

A second reason to use histograms: buckets of different service instances can be added together, while ready-made percentiles computed per instance cannot be added or averaged. The file `Ex02_Histogram.cs` shows both ideas:

```csharp
// Example: percentiles from histogram buckets are estimates, but buckets can be merged.
// Module: system-design/14-observability-and-slo (advanced, expert)
// Tests: dotnet test --filter "FullyQualifiedName~Histogram"
namespace Observability.Examples;

public sealed class Histogram(params double[] upperBounds)
{
    private readonly long[] _counts = new long[upperBounds.Length + 1]; // the last bucket is "larger than all"

    public void Record(double value)
    {
        int i = 0;
        while (i < upperBounds.Length && value > upperBounds[i]) i++;
        _counts[i]++;
    }

    public void Merge(Histogram other)
    {
        for (int i = 0; i < _counts.Length; i++) _counts[i] += other._counts[i];
    }

    // The upper bound of the bucket that holds the requested rank.
    public double QuantileUpperBound(double q)
    {
        long rank = (long)Math.Ceiling(q * _counts.Sum()), seen = 0;
        for (int i = 0; i < upperBounds.Length; i++)
        {
            seen += _counts[i];
            if (seen >= rank) return upperBounds[i];
        }
        return double.PositiveInfinity;
    }
}
```

`Record` puts a value in the first bucket whose upper bound is not less than the value; the last bucket collects everything above all bounds. `QuantileUpperBound` returns the upper bound of the bucket that holds the request of the needed rank. The end of `Program.cs`:

```csharp
// 3. Percentiles from histogram buckets.
var histogram = new Histogram(0.1, 0.25, 0.5, 1, 2.5);
foreach (double d in durations) histogram.Record(d);
Console.WriteLine($"p50 <= {histogram.QuantileUpperBound(0.50)} s, p95 <= {histogram.QuantileUpperBound(0.95)} s, p99 <= {histogram.QuantileUpperBound(0.99)} s");

// buckets of two instances merge; percentiles do not
var second = new Histogram(0.1, 0.25, 0.5, 1, 2.5);
for (int i = 0; i < 100; i++) second.Record(2.0);
histogram.Merge(second);
Console.WriteLine($"after merging a slow instance: p50 <= {histogram.QuantileUpperBound(0.50)} s, p99 <= {histogram.QuantileUpperBound(0.99)} s");
```

```text
p50 <= 0.1 s, p95 <= 0.25 s, p99 <= 0.25 s
after merging a slow instance: p50 <= 0.25 s, p99 <= 2.5 s
```

Walk-through. The first line reads: half of the requests took up to 0.1 s, and 95% and 99% up to 0.25 s. The exact value is unknown: p95 could be 0.14 or 0.25 because the histogram knows only the bucket. The two 0.9 s requests (1%) did not reach p99: for 200 measurements that is the 198th in order, which is still in a fast bucket. Slow requests show up only at higher percentiles or in the error share. The second line: after adding another instance's buckets with 100 slow responses p99 became 2.5 s and p50 moved to 0.25 s. The buckets add exactly, while averaging two ready p99 values would give a meaningless number. Bucket bounds should be placed around the SLO threshold ([advanced theory](advanced.en.md#histograms)), otherwise the share of "fast" requests is determined coarsely.

## When to use

| Situation | What to take |
|---|---|
| Watch service health, build alerts and SLOs | metrics: rate, errors, duration |
| Find which part of a call chain loses time | tracing |
| Investigate a particular failure and its details | logs linked to a trace by `trace_id` |
| Investigate an unexpected problem without prepared dashboards | all three signals together |
| The exact cost of each request is needed | spans or logs, not high-cardinality metrics |
| Low traffic, a single service | logs and a couple of metrics suffice; full tracing is not needed |

| Criterion | Metrics | Traces | Logs |
|---|---|---|---|
| Data volume | small, independent of traffic | large, often sampled | large |
| Detail | an aggregate | one request | one event |
| Alerts | the main tool | rarely | possible but expensive |
| Finding the cause | points at the problem | shows the segment | explains |
| Effect of tags | more series | larger spans | larger records |

Monitoring without observability answers only questions asked in advance ("is the CPU busy"), while observability lets you ask new ones. For Prometheus, Grafana and OpenTelemetry see the [Observability track](../../../observability/overview.en.md), for instrumentation in .NET see [Observability in C#](../../../csharp/modules/22-observability/overview.en.md); for SLOs in practice see the [SLO module](../../../observability/modules/10-slo/overview.en.md).

## Try it yourself

<details>
<summary>1. What changes if the <code>ActivitySource.AddActivityListener</code> subscription is removed?</summary>

The `spans` list stays empty and `StartActivity` inside `Place` returns `null`; the metrics keep being collected through the `MeterListener`. Spans and metrics are subscribed independently, and the `activity?.` check in `Place` guards against `null`.

</details>

<details>
<summary>2. What happens to the metric's series if a tag <code>orderId</code> is added?</summary>

Each value produces a separate time series: with a million orders a day there would be a million series, and the metrics store would quickly be overloaded. The order id goes into a span or log, while the metric keeps tags with few values (`outcome`, `region`).

</details>

<details>
<summary>3. Why can the p99 of two service instances not be averaged?</summary>

A percentile does not add up. If one instance served 10 requests and the other 10,000, their p99 values have different weight and the average means nothing. Histogram buckets are added, and the percentile is computed from the sum.

</details>

## Common beginner mistakes

- ❌ Writing everything to logs and treating them as metrics → ✅ collect metrics separately: they are cheap and suit alerts.
- ❌ `activity.SetTag` without a `null` check → ✅ `activity?.SetTag`: without a listener there is no span.
- ❌ Watching only CPU and memory → ✅ rate, errors and latency from the user's point of view.
- ❌ Average response time instead of percentiles → ✅ p95 and p99 from a histogram.
- ❌ A user or order id in a metric tag → ✅ the id goes into a span or log.
- ❌ Secrets and personal data in tags and logs → ✅ hide them before writing.

## Summary

- The three signals complement each other: metrics show what is bad, a trace where, a log what exactly happened; a shared `trace_id` links them.
- In .NET metrics are created with `Meter` and instruments, spans with `ActivitySource`; data is collected only when a listener exists.
- An SLI is computed from metrics (the share of successful requests) and compared with the SLO from [module 01](../01-design-process/basics.en.md#sli-slo-and-sla).
- Metric tags must take few values, otherwise cardinality explodes.
- Latency is described with percentiles from a histogram; buckets add up, ready percentiles do not, and precision is limited by the bucket bounds.

**Next:** a service that can be measured must also be protected. [Security architecture](../15-security-architecture/basics.en.md) covers trust boundaries, authentication between services and data protection.

## Related materials

- Next level: [advanced theory](advanced.en.md): trace context, histograms, cardinality, SLO alerts
- Before: [13 · Event sourcing and CQRS](../13-event-sourcing-and-cqrs/basics.en.md)
- Next module: [15 · Security architecture](../15-security-architecture/basics.en.md)
- Analog: [Observability in C#](../../../csharp/modules/22-observability/overview.en.md)
- Analog: [Observability (track)](../../../observability/overview.en.md)

## Sources

- [.NET: metrics instrumentation](https://learn.microsoft.com/dotnet/core/diagnostics/metrics-instrumentation)
- [.NET: distributed tracing instrumentation](https://learn.microsoft.com/dotnet/core/diagnostics/distributed-tracing-instrumentation-walkthroughs)
