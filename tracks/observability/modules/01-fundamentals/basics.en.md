---
title: "Observability fundamentals: basics"
lang: en
track: observability
kind: module
doc: basics
slug: 01-fundamentals
part: 1
tags: [observability, monitoring, metrics, logs, traces, red-method, use-method, golden-signals, cardinality]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-15
---

# Observability fundamentals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked with Prometheus 3.17.0 and `promtool` in Docker containers, and Python 3.13 for the logs. The test "service" is a small HTTP server on the Python standard library that serves `/metrics`.

## Three signals

| Signal | What it is | Example | Cost |
|---|---|---|---|
| Metric | a number with labels that changes over time | requests per second | low and constant |
| Log | a record of an event with context | "payment declined, order 42" | grows with traffic |
| Trace | the tree of operations of one request | HTTP → orders service → DB | depends on sampling |

```mermaid
flowchart LR
    A[Application] -->|/metrics| M[Prometheus]
    A -->|JSON to stdout| L[Log collector]
    A -->|OTLP| T[Trace store]
    M --> G[Grafana]
    L --> G
    T --> G
```

## The metrics format

```text
# HELP http_requests_total Total HTTP requests.
# TYPE http_requests_total counter
http_requests_total{method="GET",code="200"} 9
http_requests_total{method="GET",code="500"} 1
# HELP app_queue_length Items waiting in the queue.
# TYPE app_queue_length gauge
app_queue_length 4
```

- `# HELP` is a description, `# TYPE` is the type (`counter`, `gauge`, `histogram`, `summary`).
- A counter only grows, hence the `_total` in its name; its value is interesting as a rate (`rate`).
- A gauge can grow and fall (queue length, memory).
- Labels (`method="GET"`) split a metric into series; each combination of labels is a separate time series.

You can check the format with `promtool`:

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

`promtool check metrics` complains about a counter without the `_total` suffix and about a metric without `# HELP`, and reports a parse error on invalid text.

## Prometheus polls the service

```yaml
# prometheus.yml
global:
  scrape_interval: 2s
scrape_configs:
  - job_name: demo
    static_configs:
      - targets: ["learn-exp:8000"]
```

After starting, `up` shows whether the target is reachable:

```console
$ curl -s localhost:19090/api/v1/query --data-urlencode 'query=up'
{"status":"success","data":{"resultType":"vector","result":[{"metric":{"__name__":"up","instance":"learn-exp:8000","job":"demo"},"value":[1797326089.410,"1"]}]}}
$ # error ratio (RED: Errors) = 5xx rate / all requests rate
$ curl -s localhost:19090/api/v1/query --data-urlencode 'query=sum(rate(http_requests_total{code=~"5.."}[10s])) / sum(rate(http_requests_total[10s]))'
...  "value":[...,"0.1"]
```

`up` is 1 if the last scrape succeeded. The error ratio is the rate of 5xx requests divided by the rate of all requests; in the test service every tenth request fails, hence `0.1` (more about `rate` in later modules).

## Structured logs

A line "payment declined" is hard to search. A JSON record with fields is easy:

```json
{"duration_ms": 87, "level": "INFO", "msg": "order created", "order_id": 42, "trace_id": "4bf92f3577b34da6a3ce929d0e0e4736", "user": "ann"}
{"level": "ERROR", "msg": "payment failed", "order_id": 42, "reason": "card_declined", "trace_id": "4bf92f3577b34da6a3ce929d0e0e4736"}
```

The code that prints it (Python, standard library):

```python
import json, logging, sys

class J(logging.Formatter):
    def format(self, r):
        return json.dumps({"level": r.levelname, "msg": r.getMessage(),
                           **getattr(r, "ctx", {})}, sort_keys=True)

h = logging.StreamHandler(sys.stdout)
h.setFormatter(J())
log = logging.getLogger("app")
log.addHandler(h)
log.setLevel(logging.INFO)
log.info("order created", extra={"ctx": {"order_id": 42, "user": "ann", "duration_ms": 87,
                                         "trace_id": "4bf92f3577b34da6a3ce929d0e0e4736"}})
log.error("payment failed", extra={"ctx": {"order_id": 42, "reason": "card_declined",
                                           "trace_id": "4bf92f3577b34da6a3ce929d0e0e4736"}})
```

The `trace_id` field ties the log to a trace: having found an error in a log you can open the whole path of the request.

## Beginner mistakes

- ❌ Writing everything to logs as text with substitutions → ✅ write fields as JSON.
- ❌ Using labels with unbounded values (`user_id`, `url` with ids) → ✅ labels only with a small finite set of values.
- ❌ Building alerts on logs when a metric exists → ✅ alert on metrics, use logs for investigation.

## Related materials

- [Advanced](advanced.en.md)
- [Observability track](../../overview.en.md)

## Sources

- [Prometheus: Data model](https://prometheus.io/docs/concepts/data_model/)
- [Prometheus: Exposition formats](https://prometheus.io/docs/instrumenting/exposition_formats/)
- [Prometheus: promtool](https://prometheus.io/docs/prometheus/latest/command-line/promtool/)
- [OpenTelemetry: Observability primer](https://opentelemetry.io/docs/concepts/observability-primer/)
