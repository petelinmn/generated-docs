---
title: "Exercises: Observability fundamentals"
lang: en
track: observability
kind: module
doc: exercises
slug: 01-fundamentals
part: 1
tags: [observability, monitoring, metrics, logs, traces, red-method, use-method, golden-signals, cardinality]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-15
---

# Exercises: Observability fundamentals

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; hints and solutions are under spoilers.

## 1. 🟢 Read metrics

**Task:** start any HTTP service with `/metrics` (or use the text from the example) and determine which metrics are counters and which are gauges.

**Expected result:** `http_requests_total` is a counter, `app_queue_length` is a gauge.

<details><summary>Hint</summary>

Look at the `# TYPE` lines.

</details>

<details><summary>Solution</summary>

```text
# HELP http_requests_total Total HTTP requests.
# TYPE http_requests_total counter
http_requests_total{method="GET",code="200"} 9
http_requests_total{method="GET",code="500"} 1
# HELP app_queue_length Items waiting in the queue.
# TYPE app_queue_length gauge
app_queue_length 4
```

</details>

## 2. 🟡 Check the format

**Task:** check a metrics file with `promtool` and find the problems of a counter without the suffix.

**Expected result:** a warning about `_total` and a missing `# HELP`.

<details><summary>Hint</summary>

`promtool check metrics`.

</details>

<details><summary>Solution</summary>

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

</details>

## 3. 🟡 A structured log

**Task:** write a Python function that prints a log as JSON with a `trace_id`.

**Expected result:** two JSON lines with the fields `level`, `msg`, `order_id`, `trace_id`.

<details><summary>Hint</summary>

Override `logging.Formatter.format`.

</details>

<details><summary>Solution</summary>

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

Output:

```json
{"duration_ms": 87, "level": "INFO", "msg": "order created", "order_id": 42, "trace_id": "4bf92f3577b34da6a3ce929d0e0e4736", "user": "ann"}
{"level": "ERROR", "msg": "payment failed", "order_id": 42, "reason": "card_declined", "trace_id": "4bf92f3577b34da6a3ce929d0e0e4736"}
```

</details>

## 4. 🔴 Set up scraping

**Task:** describe scraping of your target in `prometheus.yml` and make sure `up` equals 1.

**Expected result:** an API response with `"1"`.

<details><summary>Hint</summary>

`scrape_configs` and `static_configs.targets`.

</details>

<details><summary>Solution</summary>

```yaml
# prometheus.yml
global:
  scrape_interval: 2s
scrape_configs:
  - job_name: demo
    static_configs:
      - targets: ["learn-exp:8000"]
```

```console
$ curl -s localhost:19090/api/v1/query --data-urlencode 'query=up'
{"status":"success","data":{"resultType":"vector","result":[{"metric":{"__name__":"up","instance":"learn-exp:8000","job":"demo"},"value":[1797326089.410,"1"]}]}}
$ # error ratio (RED: Errors) = 5xx rate / all requests rate
$ curl -s localhost:19090/api/v1/query --data-urlencode 'query=sum(rate(http_requests_total{code=~"5.."}[10s])) / sum(rate(http_requests_total[10s]))'
...  "value":[...,"0.1"]
```

</details>

## 5. 🔴 Estimate cardinality

**Task:** a metric has labels `method` (4 values), `code` (6 values) and `path` (200 values). How many series are there in the worst case, and what changes when you add `user_id` with 100,000 values?

**Expected result:** 4 × 6 × 200 = 4800; with `user_id`, 480,000,000.

<details><summary>Hint</summary>

Multiply the number of values of each label.

</details>

<details><summary>Solution</summary>

The worst case is the product: 4 × 6 × 200 = 4800 series. With `user_id`: 4800 × 100,000 = 480,000,000. That is why such labels are unacceptable: user ids belong in logs and traces.

</details>
