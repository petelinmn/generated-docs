---
title: "Observability: expert"
lang: en
track: microservices
kind: module
doc: expert
slug: 09-observability
part: 2
tags: [observability, logging, metrics, tracing, correlation-id, slo, health-check]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Observability: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced](advanced.en.md) levels.

## Under the hood

A metric's **cardinality** is the number of unique label value combinations. A time-series store keeps a separate series per combination: a `user_id` label with a million values creates a million series and breaks the store. User and request identifiers belong in logs and traces, not in metric labels.

**Histograms** store the distribution of values in buckets, so percentiles are computed from them approximately; percentiles cannot be averaged across instances (the average of p99 is not the p99 of the whole system), histograms must be summed.

## Reference

| Concept | Meaning |
|---|---|
| span | an operation with a name, start, duration, parent |
| trace | the tree of spans of one request |
| baggage | key-value pairs passed along with the context |
| SLI / SLO / SLA | indicator / internal target / commitment to the customer |
| burn rate | how fast the error budget is consumed |
| cardinality | the number of unique metric series |
| exemplar | a link from a metric to a specific trace |

## Gotchas

### Averaging percentiles

The arithmetic mean of the p99 of two instances is not the p99 of the combined load. Aggregate histograms or raw values.

### A broken trace

A trace breaks at an asynchronous boundary, at an uninstrumented library, or on a lost header. Shared libraries and checks that the context is passed are needed.

### Clocks of different nodes

Spans are compared by timestamps from different machines; clock skew produces "negative" durations. Rely on durations within one node and on parent links for order.

### Logs with personal data

Logs often violate privacy requirements: passwords, tokens, card numbers. Masking at input and retention policies are needed.

### Observability itself fails

A metrics agent, an overflowing buffer or an unavailable backend must not break a business service: telemetry sending is asynchronous, dropping data under overload.

## Trade-offs and alternatives

| Approach | Strengths | Weaknesses |
|---|---|---|
| collect everything | the full picture | cost, noise |
| sampling | cheaper | part of the data is lost |
| aggregates (metrics) | cheap, trends | no request detail |
| detailed traces | the cause per request | expensive |

The trade-off: **completeness of data versus cost and noise**. In practice: metrics always, structured logs, sampled traces.

## Interview questions

## Observability checklist

1. Every request gets a correlation id at the entry and passes it on.
2. Logs are structured and contain the request id, service name and version.
3. Metrics: rate, errors, duration (percentiles), saturation.
4. Tracing covers calls between services and to the database.
5. Liveness and readiness are distinct and do not wrongly depend on external services.
6. SLOs are defined and alerts fire on symptoms visible to the user.
7. The cardinality of metric labels is bounded.

## Interview questions

<details><summary>1. How do logs, metrics and traces differ?</summary>

Logs are events with details; metrics are aggregated numbers over time (trends, thresholds); a trace is the path of a request through services with durations. They complement each other.

</details>

<details><summary>2. What is a correlation id and why is it needed?</summary>

A request identifier created at the entry and passed between services and into logs; it lets you gather the records of one request from different services.

</details>

<details><summary>3. Why not rely on the average response time?</summary>

A small share of very slow requests barely changes the average yet ruins the user experience; percentiles (p95, p99) are watched instead.

</details>

<details><summary>4. What are a span and a trace?</summary>

A span is one operation with a name, a start, a duration and a parent; a trace is the tree of spans of one request.

</details>

<details><summary>5. How does liveness differ from readiness?</summary>

Liveness checks whether the process is alive (on failure, a restart); readiness checks whether it is ready to accept traffic (on failure, traffic is withheld, no restart).

</details>

<details><summary>6. What are SLI, SLO and an error budget?</summary>

An SLI is a measured indicator, an SLO is the target for it, the error budget is the allowed share of violations; its consumption guides release decisions.

</details>

<details><summary>7. What is metric cardinality and why is it dangerous?</summary>

The number of unique label combinations; a high one (for example user_id) creates many series and overloads the store.

</details>

<details><summary>8. Why sampling, and why is tail better than head?</summary>

Storing all traces is expensive. Tail sampling decides after the trace completes and keeps erroneous and slow ones; head sampling decides at the entry.

</details>

<details><summary>9. Gotcha: can the p99 of different instances be averaged?</summary>

No: the average of percentiles is not the percentile of the combined load; histograms must be merged.

</details>

<details><summary>10. Gotcha: what happens if liveness checks an external database?</summary>

When the database fails the platform restarts all instances, worsening the problem; external dependencies are checked by readiness.

</details>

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
