---
title: "PromQL: basics"
lang: en
track: observability
kind: module
doc: basics
slug: 03-promql
part: 1
tags: [observability, promql, prometheus, rate, aggregation, histogram-quantile, vector-matching, query]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-15
---

# PromQL: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The queries were checked on Prometheus 3.17.0 through the HTTP API. The data came from a Python test service: each scrape (every 2 s) increases the counters by a fixed number, so the rates come out round.

```text
# data exposed by the test service (one scrape adds 100 requests to api and 50 to web)
http_requests_total{service="api",code="200"}  90 per scrape
http_requests_total{service="api",code="500"}  10 per scrape
http_requests_total{service="web",code="200"}  45 per scrape
http_requests_total{service="web",code="500"}   5 per scrape
temperature{room="a"} 21
temperature{room="b"} 25
temperature{room="c"} 19
http_request_duration_seconds_bucket{service="api",le="0.1"|"0.5"|"1"|"+Inf"}  60 | 90 | 100 | 100 per scrape
```

## Selectors

```promql
temperature                          # an instant vector: one value per series
  {room="a"} 21   {room="b"} 25   {room="c"} 19
temperature > 20                     # filtering by value
  {room="a"} 21   {room="b"} 25
temperature{room=~"a|b"}             # a regular expression on a label
  {room="a"} 21   {room="b"} 25
temperature unless temperature > 20  # set operation: what is left
  {room="c"} 19
```

- A metric name and labels in `{}` pick series.
- `=` is equal, `!=` not equal, `=~` a regular expression (anchored), `!~` does not match.
- A comparison (`> 20`) filters series by value; the result is the series for which the condition holds.

## rate and aggregations

```promql
sum by (service) (rate(http_requests_total[10s]))
  {service="api"} 50   {service="web"} 25
sum by (service) (rate(http_requests_total{code="500"}[10s]))
  / sum by (service) (rate(http_requests_total[10s]))
  {service="api"} 0.1   {service="web"} 0.1
topk(1, sum by (service) (rate(http_requests_total[10s])))
  {service="api"} 50
```

- `rate(http_requests_total[10s])` is the average per-second growth rate of the counter over a 10 s window.
- `sum by (service) (...)` adds series up, keeping the `service` label. The `code` label disappears.
- Dividing two aggregates with the same labels gives the error share: 0.1 means every tenth request fails.
- `topk(1, ...)` keeps the one series with the highest value.

Other aggregations:

```promql
avg(temperature)                     # 21.667
count(temperature)                   # 3
quantile(0.5, temperature)           # 21
max by (room) (temperature)          # one series per room
sort_desc(temperature)               # b, a, c
count by (code) (http_requests_total)
  {code="200"} 2   {code="500"} 2
clamp_min(temperature - 20, 0)       # a 1, b 5, c 0
```

## Result types

Through the HTTP API a result has a type: `vector` (instant vector), `matrix` (range vector), `scalar`, `string`. The query `metric[4s]` returns a range vector, all values over 4 seconds:

```promql
temperature{room="a"}[4s]            # a range vector: all samples of the last 4 s (2 samples at a 2 s scrape)
avg_over_time(temperature{room="a"}[10s])   # 21
temperature offset 10s               # the value 10 seconds ago
delta(temperature[10s])              # change of a gauge: 0 for all rooms
absent(nonexistent_metric)           # {} 1: the series does not exist
vector(1) or temperature             # 4 series: the left side plus those not matched
```

## Beginner mistakes

- ❌ `rate(metric)` without a window → ✅ `rate(metric[5m])`.
- ❌ `avg(rate(...))` instead of `sum` for the total flow → ✅ the total rate needs `sum`.
- ❌ Expecting an error when labels do not match → ✅ the result will be empty, check the labels.

```console
$ rate(http_requests_total)
bad_data | invalid parameter "query": 1:6: parse error: expected type range vector in call to function "rate", got instant vector
$ sum(rate(http_requests_total[10s])
bad_data | invalid parameter "query": 1:35: parse error: unclosed left parenthesis
$ http_requests_total[10s]            # via the HTTP API the result type is a matrix, not a vector
resultType: matrix
$ temperature + http_requests_total   # the label sets do not match: an empty vector, no error
resultType: vector, 0 series
```

## Related materials

- [Advanced](advanced.en.md)
- [02 · Prometheus](../02-prometheus/basics.en.md)

## Sources

- [PromQL: Basics](https://prometheus.io/docs/prometheus/latest/querying/basics/)
- [PromQL: Operators](https://prometheus.io/docs/prometheus/latest/querying/operators/)
- [PromQL: Functions](https://prometheus.io/docs/prometheus/latest/querying/functions/)
- [HTTP API](https://prometheus.io/docs/prometheus/latest/querying/api/)
