---
title: "Observability: expert"
lang: en
track: csharp
kind: module
doc: expert
slug: 22-observability
part: 3
tags: [observability, activity-listener, meter-listener, sampling, cardinality, slo, tail-sampling, interview-questions]
versions: ".NET 11, C# 15; OpenTelemetry 1.22.0"
status: verified
updated: 2026-12-30
---

# Observability: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [5–6. Code and tests](code/)

**Prerequisites:** [basic](basics.en.md) and [advanced](advanced.en.md) theory. **Time:** ~1 h.

## The "source — listener" model

The .NET platform separates **emitting** signals from **collecting** them. Code creates an `ActivitySource` and a `Meter` and always writes to them; whether anyone needs this data is decided by **listeners**: `ActivityListener` (traces), `MeterListener` (metrics), `ILogger` providers. The OpenTelemetry SDK is just a sophisticated listener.

- **Zero cost without a listener.** While there is no listener, `StartActivity` returns `null` (verified), and `Counter.Add` is almost a no-op. That is why instrumentation is added to libraries freely.
- **Subscription by name.** A listener selects sources by name (`ShouldListenTo`, `AddSource("Demo.Shop")`, `AddMeter`). A forgotten `AddSource` is a frequent cause of "there are no spans".
- **The decision to record** is made by the listener's `Sample`. Verified: `None` → `null`; `PropagationData` → an activity is created but data is not collected (`IsAllDataRequested = False`); `AllData` → `IsAllDataRequested = True`; `AllDataAndRecorded` → also `Recorded = True` (the sampled flag `01` in the `traceparent` flags). Verified on .NET 11: `Activity.Id` ends in `-03` for a recorded activity and in `-02` otherwise: the bit `02` is the "random trace-id" flag of W3C Trace Context Level 2, which .NET sets because it generates random identifiers.
- **`Activity.Current`** is stored in an `AsyncLocal`, so it flows through `await` and `Task.Run` ([10 · Async/await](../10-async-await/expert.en.md#execution-context-executioncontext-and-asynclocalt)); child spans get their parent implicitly. After an `await` on a "foreign" thread (for example through your own pool) the context can be lost.
- **`MeterListener`** receives measurements synchronously on the recording thread (verified: `shop.orders=1 [region:eu]` arrived inside `Add`); an `ObservableGauge` is polled on `RecordObservableInstruments()`. So callbacks must be fast and thread-safe.

## Data subtleties

- **`Tags` and `TagObjects`.** `SetTag("order.id", 42)` puts a value of type `Int32` into `TagObjects`, while `Tags` holds only string tags (verified). Exporters use `TagObjects`.
- **Metric cardinality.** Each unique combination of tag values is a separate time series; `user_id` produces millions of series and the backend falls over. Large identifiers go in **traces and logs**, not in metric tags.
- **Aggregation.** Counters and histograms are aggregated on the SDK side over an interval (cumulatively or as a delta); raw measurements are not stored. For histograms the bucket boundaries matter: pick them for the expected latencies.
- **Exemplars.** Exemplars link a metric point to a specific trace — the "spike on the chart → trace" transition.
- **Baggage** is key-value pairs that travel with the context (the `baggage` header); it costs traffic and can leak — do not put secrets in it.

## Sampling

| Kind | How it works | Pros | Cons |
|---|---|---|---|
| Head (at the start) | decided when the root span is created, inherited (`ParentBased`) | cheap, simple | may miss interesting errors |
| Tail (at the end) | a collector sees the whole trace and keeps failed/slow ones | keeps what matters | needs a buffer and state on the collector |
| By ratio (`TraceIdRatioBased`) | deterministically by `TraceId` | the same on all services | ignores "importance" |

The decision must be made **consistently** across services — otherwise traces come out torn: the parent's decision is passed by flags in `traceparent`.

## SLI, SLO and alerts

- An **SLI** is a measurable quality indicator (the share of successful requests, p95 latency); an **SLO** is a target for an SLI ("99.9% successful over 30 days"); the **error budget** is the allowed share of failures, used to manage the pace of change.
- Alert on **symptoms the user sees** (errors, latency, saturation), not on every internal cause: less noise. Methods: RED (rate, errors, duration — for services), USE (utilization, saturation, errors — for resources), the "four golden signals".
- An alert must be **actionable**: a person knows what to do; otherwise it is switched off.

## Process diagnostics

Besides OpenTelemetry, .NET has low-level tools: **EventPipe/EventSource** (runtime counters and events: GC, thread pool, allocations) is read through `dotnet-counters`/`dotnet-trace`; dumps (`dotnet-dump`) and profilers give an "inside the process" picture ([19 · Performance](../19-performance/overview.en.md)). OpenTelemetry metrics show the symptom at the service level, while a profiler shows the cause in the code.

| Command | What it gives |
|---|---|
| `dotnet-counters ps` | the list of .NET processes |
| `dotnet-counters collect -p <pid> --counters System.Runtime,Demo.Shop --format csv -o c.csv --duration 00:00:00:04` | runtime metrics and your own `Meter` to a file |
| `dotnet-counters monitor -p <pid>` | the same live (needs an interactive console) |
| `dotnet-trace collect -p <pid> --duration 00:00:00:03 -o t.nettrace` | EventPipe events and CPU samples |
| `dotnet-dump collect -p <pid> -o d.dmp` | a full process dump |
| `dotnet-dump analyze d.dmp -c "clrthreads" -c "dumpheap -stat"` | SOS commands on the dump: threads, heap statistics |

Verified with the tools 10.0.750501 on a process that adds `shop.orders` in a loop: `collect` wrote `Demo.Shop,shop.orders ({order} / 1 sec)[region=eu],Rate,65` next to about thirty `System.Runtime` metrics (`dotnet.gc.collections`, `dotnet.thread_pool.queue.length`, `dotnet.process.cpu.time`…) — your own `Meter` is visible without OpenTelemetry; `dotnet-trace` wrote an 866 KB `.nettrace`; `dotnet-dump analyze` showed `ThreadCount: 6` and in `dumpheap -stat -min 1000` the leader `System.Byte[]` (2,416 objects, 2.49 MB) — the buffers that the loop keeps. More on the tools: [19 · Performance](../19-performance/advanced.en.md).

## Newer APIs

```csharp
// links and exceptions on a span
using (var a = src.StartActivity("Consume", ActivityKind.Consumer, parentContext: default, links: [new ActivityLink(linkCtx)]))
{
    try { throw new InvalidOperationException("boom"); }
    catch (Exception e) { a!.AddException(e); a.SetStatus(ActivityStatusCode.Error, e.Message); }
}

// histogram buckets: advice from the library or a view in the application
var h2 = meter.CreateHistogram<double>("shop.order.duration.advised", "s", null, null,
    new InstrumentAdvice<double> { HistogramBucketBoundaries = [0.01, 0.05, 0.1, 0.5, 1] });
Sdk.CreateMeterProviderBuilder().AddMeter("Demo.Shop")
    .AddView("shop.order.duration", new ExplicitBucketHistogramConfiguration { Boundaries = [10, 50, 100] });

// metrics in DI and in tests
public sealed class Shop(IMeterFactory f)
{
    private readonly Counter<long> _orders = f.Create("Demo.Shop").CreateCounter<long>("shop.orders");
    public void Place(string region) => _orders.Add(1, new KeyValuePair<string, object?>("region", region));
}
var collector = new MetricCollector<long>(sp.GetRequiredService<IMeterFactory>(), "Demo.Shop", "shop.orders");
```

Verified (OpenTelemetry 1.22.0, `Microsoft.Extensions.Diagnostics.Testing` 10.11.1):

- `AddException` (.NET 9) added the event `exception` with the tags `exception.message=boom`, `exception.stacktrace`, `exception.type=System.InvalidOperationException` — by the semantic conventions; the status is still set separately;
- an `ActivityLink` ties a span to another trace without making it a child (`links 1`, no parent) — the way to connect a message consumer with its producer in batch processing;
- `InstrumentAdvice` (.NET 9) gave the buckets `0.01,0.05,0.1,0.5,1,+inf`, and the application's `AddView` overrode the boundaries of another histogram to `10,50,100,+inf`;
- `IMeterFactory` (.NET 8, `AddMetrics()`) returns the same `Meter` for the same name within a container, and `MetricCollector<T>` collected both measurements with their tags (`1 region=eu, 1 region=us`) — a unit test of metrics without an SDK.

## Reference

| What | API / tool |
|---|---|
| Spans | `ActivitySource`, `Activity`, `ActivityKind`, `SetTag`, `AddEvent`, `SetStatus` |
| Metrics | `Meter`, `Counter<T>`, `UpDownCounter<T>`, `Histogram<T>`, `ObservableGauge<T>` |
| Listeners | `ActivityListener`, `MeterListener` |
| Context | W3C `traceparent`, `tracestate`, `baggage` |
| SDK | `OpenTelemetry.*`: `AddSource`, `AddMeter`, exporters (OTLP, console, in-memory) |
| Health | `AddHealthChecks`, `MapHealthChecks`, `HealthCheckResult` |
| Diagnostics | `dotnet-counters`, `dotnet-trace`, `dotnet-dump` |
| Newer APIs | `Activity.AddException` (.NET 9), `ActivityLink`, `InstrumentAdvice<T>` (.NET 9), `IMeterFactory` (.NET 8), `MetricCollector<T>` |
| OTLP configuration | `UseOtlpExporter()`, `OTEL_EXPORTER_OTLP_ENDPOINT`, `OTEL_EXPORTER_OTLP_PROTOCOL` (`grpc` / `http/protobuf`), `OTEL_SERVICE_NAME`, `OTEL_RESOURCE_ATTRIBUTES` |

## Gotchas

**1. `StartActivity` returns `null`.** Without a listener or with `None`: write `a?.SetTag(...)` (verified).

**2. Forgot `AddSource`/`AddMeter`.** The data is emitted but the SDK does not listen to it.

**3. `Tags` does not show non-string tags** (verified) — look at `TagObjects`.

**4. High tag cardinality** ruins the metrics backend.

**5. A liveness check with dependencies.** A database failure restarts all instances of the application; liveness must check only the process.

**6. `Degraded` is 200 by default** (verified): the orchestrator does not remove the instance from balancing; for 503 change `ResultStatusCodes`.

**7. Context loss.** Your own thread/pool without `Activity.Current` breaks the trace; instrument brokers and background tasks by hand.

**8. Secrets and PII in tags/logs** end up in external systems.

**9. Heavy `MeterListener`/`ObservableGauge` handlers** slow the application, since they run synchronously (verified: the measurement arrived in the callback on the same thread, before `Add` returned; the gauge is read only on `RecordObservableInstruments()`).

**10. `OTEL_*` variables affect every process.** When `OTEL_EXPORTER_OTLP_ENDPOINT` was set in the shell, the collector also received spans from the `dotnet` CLI itself (`dotnet run`, `parse`, `first-time-use`): set the variables for the application process, not globally.

**11. The in-memory exporter collects metrics more than once.** After `ForceFlush` and the provider's `Dispose` the list held `shop.orders,shop.queue.length,shop.orders,shop.queue.length` (verified): take the last point or count unique names in tests.

**12. A recorded `traceparent` ends in `03`, not `01`** (verified): parsers that compare the flags with `01` exactly break; check the bit `& 1`.

## Trade-offs and alternatives

| Approach | Pros | Cons |
|---|---|---|
| OpenTelemetry + OTLP | a standard, any backend | you must set up a collector and a backend |
| A vendor SDK (Application Insights, Datadog) | rich integrations out of the box | vendor lock-in |
| Logs only | simple | no metrics and end-to-end traces |
| Prometheus + Grafana, Jaeger/Tempo, Loki | an open stack | you operate it yourself |
| An on-demand profiler | the cause in code | does not replace monitoring |

## Code review checklist

- Are `ActivitySource`/`Meter` created once (static or through `IMeterFactory`) and named after the component; are they subscribed to (`AddSource`/`AddMeter`)?
- Is `StartActivity` used with `?.` and `using`, is an error marked with `SetStatus(Error)` and `AddException`?
- Do metric tags have low cardinality; do identifiers go to traces and logs instead?
- Are histograms used for latencies, with units in the name/`unit` and suitable buckets?
- Do logs use templates (`{OrderId}`) instead of interpolation and carry no secrets or personal data?
- Is liveness independent of external systems, is `Degraded` mapped to the needed HTTP code?
- Is the context carried through queues and background tasks by hand where instrumentation does not do it?

## Interview questions

<details><summary>1. What is observability and how does it differ from monitoring?</summary>

Monitoring answers known questions in advance (charts and alerts on known metrics); observability is the ability to figure out **unplanned** problems from logs, metrics and traces.

</details>

<details><summary>2. The three observability signals and when to use which?</summary>

Metrics — "something is wrong, how much" (alerts and trends), traces — "where time is lost/where the error is in a chain of services", logs — "what exactly happened" (details). They are tied together by shared identifiers.

</details>

<details><summary>3. What is OpenTelemetry?</summary>

A vendor-neutral standard of APIs, an SDK and the OTLP protocol for logs, metrics and traces. In .NET the sources are part of the platform (`ActivitySource`, `Meter`), and the SDK subscribes to them and exports.

</details>

<details><summary>4. How are `Activity` and an OpenTelemetry span related?</summary>

They are the same thing: `Activity` is the .NET implementation of a span; `ActivitySource` is the source, `ActivityKind` the kind (Server, Client, Internal...).

</details>

<details><summary>5. How does a trace pass from service to service?</summary>

Through the W3C `traceparent` header (`00-<trace-id>-<span-id>-<flags>`): client instrumentation adds it, server instrumentation reads it and creates a child span. Verified: five spans in one trace when `/outer` calls `/inner`.

</details>

<details><summary>6. What is metric cardinality and why does it matter?</summary>

The number of unique combinations of tag values; each is a separate series. `user_id` as a tag gives millions of series and breaks the backend.

</details>

<details><summary>7. How do Counter, UpDownCounter, Histogram and ObservableGauge differ?</summary>

A Counter is a monotonic counter; an UpDownCounter rises and falls; a Histogram is a distribution of values (percentiles); an ObservableGauge is the current value read on demand.

</details>

<details><summary>8. How does liveness differ from readiness?</summary>

Liveness — the process is alive (no external dependencies; on failure a restart), readiness — ready to accept traffic (checks dependencies; on failure removed from balancing). Verified: when the database fails, `/health/live` is 200 and `/health/ready` is 503.

</details>

<details><summary>9. What is trace sampling and what kinds are there?</summary>

Choosing which traces to keep: head (a decision at the start, `ParentBased`/by ratio) and tail (on the collector by outcome, keeping errors and slow ones). The decision must be consistent across services.

</details>

<details><summary>10. What are SLI, SLO and an error budget?</summary>

An SLI is a measurable indicator, an SLO is a target for it, an error budget is the allowed share of failures; the release pace is managed with it.

</details>

<details><summary>11. Trick question: `activity.Tags` is empty although you called `SetTag("order.id", 42)`. Why?</summary>

`Tags` holds only string tags; the number is in `TagObjects` (verified).

</details>

<details><summary>12. Trick question: spans exist in the code, but the exporter receives nothing. Why?</summary>

You did not subscribe to the source (`AddSource("Demo.Shop")`) or the sampler returned `None` — then `StartActivity` gives `null` (verified).

</details>

<details><summary>13. Trick question: a health check returned `Degraded`, yet the load balancer keeps sending traffic. Why?</summary>

By default `Degraded` answers HTTP 200 (verified); for 503 you need to configure `ResultStatusCodes`.

</details>

<details><summary>14. How are logs tied to traces?</summary>

A log record written inside an activity carries its `TraceId` and `SpanId`; when logs are exported through OpenTelemetry (`WithLogging()`), the backend links them to the span. Verified on a collector: the record `Order {OrderId} placed` had the same Trace ID as the span `Checkout`.

</details>

<details><summary>15. How do you test that code writes a metric?</summary>

Create meters through `IMeterFactory` and in the test subscribe with `MetricCollector<T>` (or a `MeterListener`): it gives the measurements with tags without an SDK and an exporter (verified: `1 region=eu, 1 region=us`).

</details>

<details><summary>16. Trick question: what is a span link for if there is a parent?</summary>

A parent is one, a link can be many and can point to another trace: a consumer that processes a batch of messages from different producers links to all of them while staying the root of its own trace (verified: `links 1`, no parent).

</details>

## Related materials

- Back: [advanced theory](advanced.en.md). Check yourself: [quiz](quiz.en.md) and [exercises](exercises.en.md).
- [19 · Performance](../19-performance/overview.en.md) — profiling and runtime counters.
- [21 · Application architecture](../21-architecture/overview.en.md) — tracing between services and Outbox.
- [10 · Async/await](../10-async-await/overview.en.md) — the execution context.
- [Kubernetes](../../../kubernetes/overview.en.md) — probes and cluster monitoring.

## Sources

- [`ActivityListener`](https://learn.microsoft.com/dotnet/api/system.diagnostics.activitylistener)
- [`MeterListener`](https://learn.microsoft.com/dotnet/api/system.diagnostics.metrics.meterlistener)
- [Sampling in OpenTelemetry](https://opentelemetry.io/docs/concepts/sampling/)
- [Google SRE Book: SLOs](https://sre.google/sre-book/service-level-objectives/)
- [OTLP exporter for .NET: configuration](https://github.com/open-telemetry/opentelemetry-dotnet/blob/main/src/OpenTelemetry.Exporter.OpenTelemetryProtocol/README.md)
- [`dotnet-counters`](https://learn.microsoft.com/dotnet/core/diagnostics/dotnet-counters) and [`dotnet-dump`](https://learn.microsoft.com/dotnet/core/diagnostics/dotnet-dump)
- [Unit testing metrics (`MetricCollector`)](https://learn.microsoft.com/dotnet/core/diagnostics/metrics-instrumentation#test-custom-metrics)
- [W3C Trace Context Level 2: flags](https://www.w3.org/TR/trace-context-2/#trace-flags)
