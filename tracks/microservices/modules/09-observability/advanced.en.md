---
title: "Observability: advanced"
lang: en
track: microservices
kind: module
doc: advanced
slug: 09-observability
part: 2
tags: [observability, logging, metrics, tracing, correlation-id, slo, health-check]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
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

Instances expose not ready-made percentiles but **histograms**: counts of values in buckets with identical bounds. Such buckets can be added. Example: one instance served 990 requests of 40 ms, another 10 requests of 2 s; the bucket bounds are 0.05, 0.1, 0.25, 0.5, 1 and 2.5 s.

```mermaid
flowchart LR
    A["instance A<br/>≤0.05 s: 990"] --> M["sum of buckets<br/>≤0.05 s: 990<br/>≤2.5 s: 10"]
    B["instance B<br/>≤2.5 s: 10"] --> M
    M --> P["p99 = 0.05 s<br/>p99.9 = 2.5 s"]
```

| Calculation | p99 |
|---|---|
| instance A | 0.05 s |
| instance B | 2.5 s |
| average of the two p99 | 1.275 s — no request had such a latency |
| merged histogram | 0.05 s; the slow instance shows only at p99.9 |

Slow requests are 1% of the total. A percentile from a histogram is known only up to the bucket bound, so bounds are placed around the SLO threshold.

**Burn rate** is the ratio of the error rate to the allowed one: with an SLO of 99.9%, 0.1% is allowed. The alert fires only if the threshold is exceeded in two windows at once, a long and a short one. With a threshold of 14.4:

| Situation | Errors in the long window | Errors in the short window | Burn rate | Alert |
|---|---|---|---|---|
| the outage is ongoing | 2% | 2% | 20 and 20 | yes |
| the outage is over | 2% | 0.05% | 20 and 0.5 | no |
| a short blip | 0.3% | 3% | 3 and 30 | no |

A burn rate of 1 means the budget runs out exactly at the end of the SLO period; 14.4 over an hour means 2% of a monthly budget is gone. The long window filters out short spikes, and the short one quickly clears the alert once the outage is over.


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
