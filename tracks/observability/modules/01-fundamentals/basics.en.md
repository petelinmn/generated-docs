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
updated: 2026-12-24
---

# Observability fundamentals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

The module introduces the basic notions of observability and a shared example on which the next modules build; Docker and the ability to read simple Python code are needed. By the end of the module the reader can:

- name the three signals (metrics, logs, traces) and say which question each answers;
- read the Prometheus metrics format and choose a metric type;
- ask about availability, the error share and latency;
- write structured logs with a trace identifier.

## The model: an aircraft instrument panel and a flight recorder

**Observability** is the ability to understand what happens inside a system from what it gives out. The analogy is an aircraft: the instrument panel shows numbers (altitude, speed) — these are **metrics**; the flight recorder records events (“left engine: pressure dropped”) — these are **logs**; the map of one flight with all its legs is a **trace**. Metrics are cheap and answer “is something wrong?”, logs — “what exactly happened?”, traces — “where in the chain of services was time lost?”. A metric is a number with **labels**, changing in time; each combination of labels is a separate **time series**. Types: a **counter** (only grows), a **gauge** (grows and falls), a **histogram** (the number of measurements in buckets). Prometheus polls services itself (**pull**) at the address `/metrics` and stores the series.

```mermaid
flowchart LR
    A[Application] -->|/metrics| M[Prometheus]
    A -->|JSON to stdout| L[Log collector]
    A -->|OTLP| T[Trace store]
    M --> G[Grafana]
    L --> G
    T --> G
```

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

## A scenario: metrics of an order service and questions about them

An order service has handled 100 requests: 90 successful and 10 with a 500 error, each with its own response time. It publishes a request counter, a queue length gauge and a response time histogram in the Prometheus format. Prometheus polls the service once a second, and a script asks it questions over the HTTP API: whether the target is available, what the error share is, what the median and the 95th percentile of the response time are. The values come from fixed data, so the result repeats; the service and Prometheus run in containers of one network.

`Dockerfile`:

```dockerfile
FROM python:3.13-slim
RUN pip install --no-cache-dir prometheus-client==0.22.1 requests
```

`app.py`:

```python
"""Order service model: fixed traffic is recorded at start-up, /metrics stays up."""
import time
from prometheus_client import Counter, Gauge, Histogram, start_http_server, generate_latest

REQUESTS = Counter("http_requests", "Total HTTP requests.", ["method", "code"])
QUEUE = Gauge("app_queue_length", "Items waiting in the queue.")
LATENCY = Histogram("http_request_duration_seconds", "Request latency.",
                    buckets=(0.05, 0.1, 0.25, 0.5, 1.0))

# 100 requests: 90 succeed, 10 fail; durations are fixed so the output is repeatable
for i in range(100):
    code = "500" if i % 10 == 9 else "200"
    REQUESTS.labels("GET", code).inc()
    LATENCY.observe(0.03 + (i % 10) * 0.04 + (0.5 if code == "500" else 0))
QUEUE.set(4)

text = generate_latest().decode()
print("\n".join(l for l in text.splitlines()
                if not l.startswith(("python_", "process_", "# HELP python_", "# TYPE python_",
                                     "# HELP process_", "# TYPE process_")) and "_created" not in l),
      flush=True)
start_http_server(8000)
while True:
    time.sleep(1)
```

`prometheus.yml`:

```yaml
global:
  scrape_interval: 1s
scrape_configs:
  - job_name: orders
    static_configs:
      - targets: ["learn-obs-app:8000"]
```

`queries.py`:

```python
import sys
import time
import requests

BASE = "http://learn-obs-prom:9090/api/v1/query"

def q(expr):
    r = requests.get(BASE, params={"query": expr}, timeout=5).json()
    return r["data"]["result"]

for _ in range(30):                     # wait until the first scrape has landed
    try:
        if q("up"):
            break
    except requests.RequestException:
        pass
    time.sleep(1)
time.sleep(3)

up = q("up")[0]
print("up:", up["metric"]["job"], up["metric"]["instance"], "=", up["value"][1])
for row in q("sum by (code) (http_requests_total)"):
    print("requests with code", row["metric"]["code"], "=", row["value"][1])
ratio = q('sum(http_requests_total{code=~"5.."}) / sum(http_requests_total)')[0]["value"][1]
print("error ratio (RED: errors):", ratio)
print("queue length:", q("app_queue_length")[0]["value"][1])
p50 = q("histogram_quantile(0.5, sum by (le) (http_request_duration_seconds_bucket))")[0]["value"][1]
p95 = q("histogram_quantile(0.95, sum by (le) (http_request_duration_seconds_bucket))")[0]["value"][1]
print(f"p50 = {float(p50):.3f} s, p95 = {float(p95):.3f} s")
print("average:", f"{float(q('http_request_duration_seconds_sum / http_request_duration_seconds_count')[0]['value'][1]):.3f}", "s")
series = q('count({__name__=~"http_requests_total|app_queue_length|http_request_duration_seconds.*"})')[0]["value"][1]
print("time series for these metrics:", series)
```

```console
docker build -t learn-lab-obs:py .
docker network create learn-obsnet
docker run -d --name learn-obs-app --network learn-obsnet -v "$PWD:/w" -w /w learn-lab-obs:py python app.py
docker run -d --name learn-obs-prom --network learn-obsnet -v "$PWD/prometheus.yml:/etc/prometheus/prometheus.yml:ro" prom/prometheus:v3.17.0
docker run --rm --network learn-obsnet -v "$PWD:/w" -w /w learn-lab-obs:py python queries.py
# cleanup
docker rm -f learn-obs-app learn-obs-prom
docker network rm learn-obsnet
```

```text
up: orders learn-obs-app:8000 = 1
requests with code 200 = 90
requests with code 500 = 10
error ratio (RED: errors): 0.1
queue length: 4
p50 = 0.212 s, p95 = 0.750 s
average: 0.260 s
time series for these metrics: 12
```

### Walkthrough

- `up` is 1: Prometheus reached the target `learn-obs-app:8000` and parsed the response. If the service had failed, `up` would become 0, and this is the earliest sign of trouble ([module 06](../06-alerting/overview.en.md)).
- The counter split by the label `code` shows 90 and 10: a label turns one metric into several series. The error share is the ratio of the series with `5..` codes to the sum of all: 0.1. The number of requests, the error share and the latency are usually watched together (the RED method: Rate, Errors, Duration).
- The gauge `app_queue_length` is 4 and can change in both directions; for a counter it is not the value itself that is meaningful but the rate of growth ([module 03](../03-promql/overview.en.md)).
- A histogram stores not individual measurements but the number of requests in each “bucket” (`le` — “less than or equal”). The median 0.212 s and the 95th percentile 0.750 s are computed by linear interpolation inside a bucket: all ten slow requests took 0.89 s, and the estimate gave 0.75 s. The accuracy of the estimate is determined by the bucket boundaries, so they are chosen around target thresholds.
- The average 0.260 s lies near the median and hides the slow tail visible in the 95th percentile. So latency is assessed with percentiles, not the average.
- Six buckets plus `_count` and `_sum`, plus `_created` and the series of the counter and the gauge — 12 series for three metrics. Each combination of labels creates a new series, and the number of series determines the cost of storage ([module 13](../13-scaling-and-cost/overview.en.md)).

## When to use what

| Question | Which signal | Does not suit, better |
|---|---|---|
| is the service alive? how many requests, errors? | metrics (`up`, counters) | searching logs |
| what happened to order 42? | a structured log with fields | a metric with the label `order_id` |
| where in a chain of five services was time lost? | a trace | matching logs by hand |
| when to wake the on-call? | an alert on a metric ([module 06](../06-alerting/overview.en.md)) | an alert on a log line |
| how slow is it for the worst 5% of users? | a histogram and percentiles | the average value |
| limited storage and budget | metrics with few series | a label with unbounded values |

Comparison with analogues: Metrics are cheap and precise but aggregated; logs are detailed but expensive and hard to aggregate; traces show the path of a request but are usually sampled. Prometheus collects metrics itself (pull), other systems (StatsD, some cloud ones) accept them from the application (push). For logs a typical choice is Loki, for traces — Tempo or Jaeger ([module 07](../07-distributed-tracing/overview.en.md)), and a single way of instrumentation is given by OpenTelemetry ([module 08](../08-opentelemetry/overview.en.md)). Similar monitoring notions are in the [Kubernetes](../../../kubernetes/overview.en.md) and [Linux](../../../linux/overview.en.md) tracks.

## Try it yourself

1. Add a label `user` with 1000 different values to the counter. How many series does `http_requests_total` have?
2. Why is the 95th percentile shown in a panel instead of the average 0.260 s?
3. What does `up` show if the container `learn-obs-app` is stopped, and why is that better than a check by logs?

<details>
<summary>Answers</summary>

1. Up to 2000 series (1000 values × 2 codes for all combinations) instead of 2: the number of series is the product of the numbers of label values. Labels with an unbounded set of values (user ids, URLs with ids) must not be used.
2. The average 0.260 s is close to the median and hides the tail: ten of a hundred requests took 0.89 s. Percentiles show how the worst users fare, and goals are set on them ([module 10](../10-slo/overview.en.md)).
3. `up` becomes 0 after a failed poll: there is a signal even when the service itself is silent. In logs “nothing” cannot be told from “no messages”; the metric `up` is produced by Prometheus itself.

</details>

## Summary

- Metrics, logs and traces complement each other: something is wrong, what exactly, where in the chain.
- A metric is a number with labels; each combination of labels is a separate series, so labels must have a bounded set of values.
- A counter only grows and is interesting by its rate, a gauge changes both ways, a histogram gives percentiles.
- Prometheus polls `/metrics`; `up` shows whether the target is reachable.
- Structured logs with `trace_id` link a record to a trace.

**Next:** how Prometheus collects and stores metrics, what exporters there are and how to choose a metric type — is in [module 02](../02-prometheus/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [Observability track](../../overview.en.md)

## Sources

- [Prometheus: Data model](https://prometheus.io/docs/concepts/data_model/)
- [Prometheus: Exposition formats](https://prometheus.io/docs/instrumenting/exposition_formats/)
- [Prometheus: promtool](https://prometheus.io/docs/prometheus/latest/command-line/promtool/)
- [OpenTelemetry: Observability primer](https://opentelemetry.io/docs/concepts/observability-primer/)
