---
title: "Observability: advanced"
lang: en
track: microservices
kind: module
doc: advanced
slug: 09-observability
part: 2
tags: [observability, logging, metrics, tracing, correlation-id, slo, health-check]
versions: "Python 3.13"
status: draft
updated: 2026-12-25
---

# Observability: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md): three signals, correlation id, percentiles, spans, health checks, SLO.

## Structured logs

A record in JSON with fields (`service`, `level`, `trace_id`, `msg`) is easy to search and aggregate; a free-form string has to be parsed with regular expressions. Levels (`INFO`, `ERROR`) help filtering, and personal data and secrets are not written to logs.

## RED and USE methods

| Method | For | Signals |
|---|---|---|
| RED | services that handle requests | Rate, Errors, Duration |
| USE | resources (CPU, disk, queue) | Utilization, Saturation, Errors |

For every service start with RED: request rate, error share, duration percentiles.

## Trace context

Tracing works if the trace id and the parent span id are passed into every call (the W3C Trace Context standard: the `traceparent` header) and through broker messages. OpenTelemetry libraries do this automatically for common clients.

## Sampling

Storing all traces is expensive. **Sampling**: keep a part. Head sampling decides at the entry (for example 1 %), tail sampling decides after the trace completes (keep all with errors and the slow ones). Tail sampling is more informative but requires buffering.

## SLOs and alerts

An alert on "CPU > 80 %" is noisy. It is better to alert when the error budget burns too fast (**burn rate**): for example, a noticeable share of the monthly budget spent in an hour. Then the alert is tied to the impact on users.

## Merging histograms and the burn rate

Instances report histograms, not ready percentiles: buckets with the same bounds add up. The same model computes the error budget burn rate over two windows.

```python
# Percentiles of two instances: merge histograms, do not average percentiles.
BOUNDS = [0.05, 0.1, 0.25, 0.5, 1, 2.5]     # seconds

def histogram(values):
    counts = [0] * len(BOUNDS)
    for v in values:
        counts[next(i for i, b in enumerate(BOUNDS) if v <= b)] += 1
    return counts

def quantile(counts, q):
    need, running = q * sum(counts), 0
    for bound, count in zip(BOUNDS, counts):
        running += count
        if running >= need:
            return bound

fast = histogram([0.04] * 990)
slow = histogram([2.0] * 10)
merged = [a + b for a, b in zip(fast, slow)]
print("p99 fast:", quantile(fast, 0.99), " p99 slow:", quantile(slow, 0.99))
print("average of p99:", (quantile(fast, 0.99) + quantile(slow, 0.99)) / 2)
print("merged p99    :", quantile(merged, 0.99), " merged p99.9:", quantile(merged, 0.999))

# Burn rate: how fast the error budget is spent. Page only if both windows agree.
def burn_rate(errors, total, slo=0.999):
    return (errors / total) / (1 - slo)

def page(long_window, short_window, threshold=14.4):
    return burn_rate(*long_window) > threshold and burn_rate(*short_window) > threshold

print("ongoing outage :", page((2_000, 100_000), (200, 10_000)))
print("already over   :", page((2_000, 100_000), (5, 10_000)))
print("short blip     :", page((300, 100_000), (300, 10_000)))
```

Output:

```text
p99 fast: 0.05  p99 slow: 2.5
average of p99: 1.275
merged p99    : 0.05  merged p99.9: 2.5
ongoing outage : True
already over   : False
short blip     : False
```

The average of the two p99 values is 1.275 s — no request had such a latency. By the merged histogram p99 is 0.05 s, and the slow instance shows only at p99.9: it has 1% of all requests. The result is known to the precision of a bucket bound, so bounds are placed around the SLO threshold.

A burn rate of 1 means the budget runs out exactly at the end of the SLO period; 14.4 over an hour means 2% of a monthly budget is spent. The long window cuts off short spikes, and the short one quickly clears the alert once the incident is over: in the model only the ongoing outage fires.

## When to use

| Situation | Approach |
|---|---|
| log search is slow | structured JSON logs |
| a trace breaks at the broker | pass the context in message headers |
| trace storage is expensive | sampling (tail for errors) |
| alerts are noisy | alert on SLO burn rate |
| not suitable: a label with a user id in metrics | cardinality explosion |

## Try it yourself

1. Which three indicators make up RED?
2. Why must the trace context be passed in broker messages?
3. What is the advantage of tail sampling?

<details><summary>Answers</summary>

1. Rate, Errors, Duration.
2. Otherwise the trace breaks at the broker: the consumer does not know the parent span.
3. It keeps traces with errors and slow ones, which can only be decided after the trace completes.

</details>

## Common mistakes

- ❌ Metric labels with an unbounded number of values.
- ❌ A trace broken at an asynchronous boundary.
- ❌ Alerts not tied to user impact.

## Related materials

- [Previous module: event-driven architecture](../08-event-driven/overview.en.md)
- Next module: [10 · Security](../10-security/overview.en.md)
- [The observability track](../../../observability/overview.en.md)
- [Resilience](../06-resilience/overview.en.md)

## Sources

- [OpenTelemetry. Observability primer](https://opentelemetry.io/docs/concepts/observability-primer/)
- [OpenTelemetry. Traces](https://opentelemetry.io/docs/concepts/signals/traces/)
- [Google SRE Book. Service Level Objectives](https://sre.google/sre-book/service-level-objectives/)
- [Microsoft. Health Endpoint Monitoring pattern](https://learn.microsoft.com/azure/architecture/patterns/health-endpoint-monitoring)
