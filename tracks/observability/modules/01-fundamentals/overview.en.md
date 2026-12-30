---
title: "Observability fundamentals"
lang: en
track: observability
kind: module
doc: overview
slug: 01-fundamentals
part: 1
levels: [1, 2, 3, 4]
tags: [observability, monitoring, metrics, logs, traces, red-method, use-method, golden-signals, cardinality]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-30
---

# Observability fundamentals

🌐 [Русский](overview.ru.md) · **English**

> Module: what data observability is built from, how it differs from monitoring, and which questions to ask a system.

## In a nutshell

**Monitoring** answers questions known in advance ("is the service alive?"). **Observability** lets you ask a question you did not anticipate ("why is this particular order slow?") from the data the system exposes. The data comes in three main kinds: **metrics** (numbers over time), **logs** (records of events) and **traces** (the path of one request across services). Shared identifiers and labels tie them together.

## Key ideas

- A metric is cheap and good for alerts and trends; a log is expensive but detailed; a trace shows a request's path.
- The three signals complement each other: a metric says "something is wrong", a trace says "where", a log says "why".
- The RED method (Rate, Errors, Duration) is for services; USE (Utilization, Saturation, Errors) is for resources; the "four golden signals" are latency, traffic, errors, saturation.
- Prometheus **pulls** metrics itself from an HTTP endpoint `/metrics`; other systems accept pushed data.
- Cardinality (the number of unique label combinations) is the main enemy of metrics.
- Structured logs (JSON) and a trace id in every record make logs searchable and linkable.

## Minimal example

```text
# HELP http_requests_total Total HTTP requests.
# TYPE http_requests_total counter
http_requests_total{method="GET",code="200"} 9
http_requests_total{method="GET",code="500"} 1
# HELP app_queue_length Items waiting in the queue.
# TYPE app_queue_length gauge
app_queue_length 4
```

This is the Prometheus text format: a metric name, labels in braces and a value. Prometheus polls the endpoint every few seconds.

## When to use it and when not

| Task | Signal |
|---|---|
| "How many errors per second?" | a metric |
| "Why did this particular request fail?" | a log or a trace |
| "Which service in the chain is slow?" | a trace |
| "Is disk usage growing?" | a metric |
| Auditing user actions | a log (not a metric) |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | three signals, the metrics format, structured logs |
| [2. Advanced](advanced.en.md) | RED, USE, golden signals, cardinality, pull and push |
| [3. Expert](expert.en.md) | reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn observability 01-fundamentals level 5` |
| 6. Tests | not generated yet — `/learn observability 01-fundamentals level 6` |
| [Practicum](practice.en.md) | all commands of the module in order: from an empty terminal to cleanup |

## Related materials

- Track: [Observability](../../overview.en.md)
- Environment: [Linux](../../../linux/overview.en.md), [Kubernetes](../../../kubernetes/overview.en.md)
- Reliability: [System design](../../../system-design/overview.en.md)
- Next: [02 · Prometheus](../02-prometheus/overview.en.md)
