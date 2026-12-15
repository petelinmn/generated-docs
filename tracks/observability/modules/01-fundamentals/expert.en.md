---
title: "Observability fundamentals: expert"
lang: en
track: observability
kind: module
doc: expert
slug: 01-fundamentals
part: 1
tags: [observability, monitoring, metrics, logs, traces, red-method, use-method, golden-signals, cardinality]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-15
---

# Observability fundamentals: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

A time series is a unique combination of a metric name and a set of labels. Prometheus keeps series in its own TSDB: recent data lives in memory and is written to a journal (the WAL), then every two hours flushed into blocks on disk. Memory grows with the number of **active** series, not with the number of requests, so cardinality is the main cost factor.

Scraping works like this: Prometheus makes an HTTP request to the target on a schedule (`scrape_interval`), parses the text and stores the values with the scrape timestamp. It adds the `job` and `instance` labels and service series (`up`, `scrape_duration_seconds`).

## Reference

### Signals and their properties

| Property | Metrics | Logs | Traces |
|---|---|---|---|
| Unit | a series of numbers | an event | a span in a tree |
| Volume | depends on cardinality | depends on traffic | depends on sampling |
| Best for | alerts, trends | event details | where a request is slow |
| Weak spot | no detail of a particular request | costly and noisy | needs context across all services |

### Prometheus metric types

| Type | Behaviour | Example |
|---|---|---|
| counter | only grows (resets on restart) | `http_requests_total` |
| gauge | grows and falls | `app_queue_length` |
| histogram | counters by value buckets | request latencies |
| summary | quantiles on the application side | a fading alternative to histogram |

### Scrape service series

| Series | Meaning |
|---|---|
| `up` | 1 if the last scrape succeeded |
| `scrape_duration_seconds` | scrape time |
| `scrape_samples_scraped` | how many values were received |

## Gotchas

### No `_total`, no convention

```console
$ promtool check metrics < metrics.txt
$ echo $?
0
$ printf '# TYPE http_requests counter\nhttp_requests 1\n' | promtool check metrics
http_requests counter metrics should have "_total" suffix
http_requests no help text
$ echo $?
3
$ printf 'bad_metric 1\nBad-Name 2\n' | promtool check metrics
error while linting: text format parsing error in line 2: expected float as value, got "-Name"
```

A counter metric without `_total` and without `# HELP` is scraped fine, but `promtool` warns: names affect the readability of queries.

### A counter resets

After an application restart the counter's value returns to zero. So the value is taken through `rate()`, which handles resets correctly, not as a "current value".

### `up` is 1 but the application is broken

`up` only shows that the endpoint is reachable. An application may serve metrics and still not process requests. To check you need metrics of the work itself (RED).

### Logs without structure

```json
{"duration_ms": 87, "level": "INFO", "msg": "order created", "order_id": 42, "trace_id": "4bf92f3577b34da6a3ce929d0e0e4736", "user": "ann"}
{"level": "ERROR", "msg": "payment failed", "order_id": 42, "reason": "card_declined", "trace_id": "4bf92f3577b34da6a3ce929d0e0e4736"}
```

A record with fields can be filtered by `order_id` or `trace_id`; a string record only by full-text search.

### High cardinality

A `user_id` label with a million values gives a million series per metric and can exhaust Prometheus memory. There will be no direct error: the system just slows down.

## Trade-offs and alternatives

| Approach | Plus | Minus |
|---|---|---|
| Metrics + logs + traces | the full picture | three systems, much data |
| Metrics only | cheap | no detail |
| Logs as metrics (counting from logs) | no code changes | expensive and slow |
| Paid SaaS | nothing to operate | price, vendor lock-in |
| OpenTelemetry | one standard for all signals | maturity differs by signal |

## Interview questions

**1. How does observability differ from monitoring?**

<details><summary>Answer</summary>

Monitoring answers questions known in advance; observability lets you explore unexpected ones from rich data about the system's behaviour.

</details>

**2. What are the three main signals and the role of each?**

<details><summary>Answer</summary>

Metrics say what is wrong (aggregates), traces say where (the request's path), logs say why (event details).

</details>

**3. What is RED?**

<details><summary>Answer</summary>

Rate, Errors, Duration: metrics for a service that handles requests.

</details>

**4. What is USE?**

<details><summary>Answer</summary>

Utilization, Saturation, Errors: metrics for resources.

</details>

**5. What is the difference between pull and push?**

<details><summary>Answer</summary>

In pull the server polls the target; in push the application sends data. Pull is handy for availability checks (`up`), push for short jobs.

</details>

**6. What is cardinality and why does it matter?**

<details><summary>Answer</summary>

The number of unique label combinations. Each makes a separate series, so memory and cost grow with it.

</details>

**7. Why is a counter read through `rate`?**

<details><summary>Answer</summary>

The absolute value resets on restart and says little; `rate` gives the speed and handles the reset.

</details>

**8. Gotcha: `up == 1`. Does that mean the service is healthy?**

<details><summary>Answer</summary>

No. It only means the scrape succeeded; health is shown by RED metrics.

</details>

**9. Which data must not go into labels?**

<details><summary>Answer</summary>

Anything with an unbounded number of values: user and order ids, full URLs, error messages.

</details>

**10. Why a `trace_id` in logs?**

<details><summary>Answer</summary>

To jump from a log record to the trace of the same request and back.

</details>

**11. How does a gauge differ from a counter?**

<details><summary>Answer</summary>

A gauge can decrease (memory, a queue); a counter only grows.

</details>

**12. Name the four golden signals.**

<details><summary>Answer</summary>

Latency, traffic, errors, saturation.

</details>

## Cheat sheet

```bash
curl -s localhost:8000/metrics               # look at the metrics
promtool check metrics < metrics.txt         # check the format
promtool check config prometheus.yml         # check the configuration
# queries: up; rate(http_requests_total[5m]); sum by (code) (rate(...))
```

## Related materials

- [Quiz](quiz.en.md)
- [Observability track](../../overview.en.md)

## Sources

- [Prometheus: Concepts](https://prometheus.io/docs/concepts/data_model/)
- [Prometheus: Storage](https://prometheus.io/docs/prometheus/latest/storage/)
- [Prometheus: Jobs and instances](https://prometheus.io/docs/concepts/jobs_instances/)
- [OpenTelemetry: Signals](https://opentelemetry.io/docs/concepts/signals/)
