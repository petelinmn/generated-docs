---
title: "Exercises: Logging"
lang: en
track: observability
kind: module
doc: exercises
slug: 05-logging
part: 1
tags: [observability, logging, loki, logql, structured-logs, labels, log-aggregation]
versions: "Loki 3.7"
status: draft
updated: 2026-12-15
---

# Exercises: Logging

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; hints and solutions are under spoilers.

## 1. 🟢 Send logs

**Task:** send several JSON records to Loki and make sure the labels appear.

**Expected result:** `204` and the labels `service`, `env` in `/labels`.

<details><summary>Hint</summary>

`POST /loki/api/v1/push`.

</details>

<details><summary>Solution</summary>

```python
import json, time, urllib.request

now = int(time.time() * 1e9)

def line(i, level, msg, **kw):
    # a log entry is [nanosecond timestamp, text]
    return [str(now - (100 - i) * 10**9), json.dumps({"level": level, "msg": msg, **kw})]

streams = [
  {"stream": {"service": "api", "env": "dev"}, "values": [      # labels identify the stream
     line(1, "info", "order created", order_id=1, duration_ms=40, trace_id="aaa1"),
     line(2, "info", "order created", order_id=2, duration_ms=95, trace_id="aaa2"),
     line(3, "error", "payment failed", order_id=2, reason="card_declined", trace_id="aaa2"),
     line(4, "info", "order created", order_id=3, duration_ms=60, trace_id="aaa3"),
     line(5, "error", "payment failed", order_id=3, reason="timeout", trace_id="aaa3"),
  ]},
  {"stream": {"service": "web", "env": "dev"}, "values": [
     line(6, "info", "page rendered", path="/", duration_ms=12),
     line(7, "warn", "slow query", duration_ms=800),
  ]},
]
req = urllib.request.Request("http://loki:3100/loki/api/v1/push",
    data=json.dumps({"streams": streams}).encode(),
    headers={"Content-Type": "application/json"}, method="POST")
print(urllib.request.urlopen(req).status)        # 204
```

```console
$ curl -s localhost:3100/ready
ready
$ curl -s localhost:3100/loki/api/v1/labels
{"status":"success","data":["env","service","service_name"]}
$ curl -s localhost:3100/loki/api/v1/label/service/values
{"status":"success","data":["api","web"]}
$ curl -s -G localhost:3100/loki/api/v1/series --data-urlencode 'match[]={env="dev"}'
{'env': 'dev', 'service': 'web', 'service_name': 'web'}
{'service': 'api', 'service_name': 'api', 'env': 'dev'}
```

</details>

## 2. 🟡 Find the errors

**Task:** find the payment-error records three ways: a substring, a regular expression, a JSON field.

**Expected result:** two records (orders 2 and 3).

<details><summary>Hint</summary>

`|=`, `|~`, `| json | level="error"`.

</details>

<details><summary>Solution</summary>

```logql
{service="api"}                       # a stream selector: all 5 lines of the api service
{service="api"} |= "failed"           # lines that contain the text
  {"level": "error", "msg": "payment failed", "order_id": 2, "reason": "card_declined", "trace_id": "aaa2"}
  {"level": "error", "msg": "payment failed", "order_id": 3, "reason": "timeout", "trace_id": "aaa3"}
{service="api"} |~ "card|timeout"     # a regular expression: the same two lines
{env="dev"} != "order"                # lines without the text: the two web lines
```

```logql
{service="api"} | json | level="error"
  # the fields became labels: level, msg, order_id, reason, trace_id
{service="api"} | json | duration_ms > 50
  # numeric comparison: order 3 (60) and order 2 (95)
{service="api"} | json | level="error" | line_format "{{.order_id}} {{.reason}}"
  2 card_declined
  3 timeout
{service="api"} | json | trace_id="aaa2"
  # both lines of one request: "order created" and "payment failed"
```

</details>

## 3. 🟡 Reconstruct a request

**Task:** find all records of the order with `trace_id="aaa2"` and print only `order_id` and the reason.

**Expected result:** two records of one request; for the error `2 card_declined`.

<details><summary>Hint</summary>

`| json | trace_id="..."` and `line_format`.

</details>

<details><summary>Solution</summary>

```logql
{service="api"} | json | level="error"
  # the fields became labels: level, msg, order_id, reason, trace_id
{service="api"} | json | duration_ms > 50
  # numeric comparison: order 3 (60) and order 2 (95)
{service="api"} | json | level="error" | line_format "{{.order_id}} {{.reason}}"
  2 card_declined
  3 timeout
{service="api"} | json | trace_id="aaa2"
  # both lines of one request: "order created" and "payment failed"
```

</details>

## 4. 🔴 Metrics from logs

**Task:** count records by service and by level, and compute the rate of payment errors.

**Expected result:** api 5, web 2; error 2, info 3; a rate of 2 records per 300 s.

<details><summary>Hint</summary>

`count_over_time`, `sum by`, `rate`.

</details>

<details><summary>Solution</summary>

```logql
sum by (service) (count_over_time({env="dev"}[10m]))
  {service="api"} 5     {service="web"} 2
sum by (level) (count_over_time({service="api"} | json [10m]))
  {level="error"} 2     {level="info"} 3
rate({service="api"} |= "failed" [5m])
  0.00667                # 2 lines per 300 seconds
avg_over_time({service="api"} | json | unwrap duration_ms [10m])
  # one value per stream after parsing: 40, 95, 60 (the fields are labels, so each line is its own series)
```

</details>

## 5. 🔴 Read the query errors

**Task:** explain the three parse errors and the empty result.

**Expected result:** the causes: an empty-compatible selector condition, a filter without a selector, an unquoted value, an unknown stream.

<details><summary>Hint</summary>

Read the error messages.

</details>

<details><summary>Solution</summary>

```console
$ {service=~".*"}
parse error : queries require at least one regexp or equality matcher that does not have an empty-compatible value. For instance, app=~".*" does not meet this requirement, but app=~".+" will
$ |= "failed"
parse error at line 0, col 1: syntax error: unexpected |=
$ {service="api"} | json | level=error
parse error at line 1, col 32: syntax error: unexpected IDENTIFIER
$ {service="nonexistent"}          # an unknown stream is not an error
{"status":"success","data":{"resultType":"streams","result":[], ...
```

</details>
