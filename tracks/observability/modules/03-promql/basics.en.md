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
updated: 2026-12-24
---

# PromQL: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

[Module 02](../02-prometheus/basics.en.md) gathered metrics into a time-series database. PromQL is the language used to query them: for charts, alerts and SLO calculation. By the end of the module the reader can:

- select series with selectors and filter by value and labels;
- compute the rate of counters (`rate`, `increase`) and aggregate (`sum`, `avg`, `topk`, `by`);
- compute an error share and histogram percentiles;
- test queries without a running server.

## The model: a spreadsheet with a time axis and a label axis

In PromQL each expression has a **type**. An **instant vector** is a set of series, each with one value “now”; `http_requests_total{service="api"}` is one. A **range vector** is, for each series, the values over a window, for example `[1m]`; functions such as `rate` turn it into an instant vector. A **scalar** is a single number. The analogy is a table where rows are series (label combinations) and columns are moments of time: a selector chooses rows, `[1m]` takes the columns of the last minute, `rate` reduces them to a number, `sum by (service)` glues rows with the same `service`. A counter only grows (and resets on restart), so its **rate** is interesting: `rate(x[1m])` is the average growth per second, `increase(x[1m])` is the growth over the window, both account for resets.

```mermaid
flowchart LR
  S["http_requests_total{...}<br/>instant vector"] --> W["[1m]<br/>range vector"]
  W --> R["rate(...)<br/>instant vector"]
  R --> A["sum by (service)(...)"]
  A --> D["division: error share"]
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

## Preparation for the scenario

Docker is needed: the image `prom/prometheus:v3.17.0` contains `promtool`, which runs the test. The test needs no running Prometheus and no network. The data interval (`interval: 15s`) and `eval_time` set at which moment an expression is evaluated; series are written in the short notation `start+stepxcount` (`0+90x40` — 41 values with a step of 90).

## A scenario: PromQL queries as tests on given series

Queries are checked on artificial data without a running server: `promtool test rules` loads the series described in `input_series`, evaluates expressions at given moments and compares with the expected values. The series: request counters of two services (every 15 seconds `api` gets 90 successful and 10 failed requests, `web` — 45 and 5), a job counter with a reset, the temperature of three rooms and a response time histogram. Such a file is both an example and a regression test for queries and rules.

`promql_test.yml`:

```yaml
evaluation_interval: 15s
tests:
  - interval: 15s
    input_series:
      - series: 'http_requests_total{service="api",code="200"}'
        values: '0+90x40'
      - series: 'http_requests_total{service="api",code="500"}'
        values: '0+10x40'
      - series: 'http_requests_total{service="web",code="200"}'
        values: '0+45x40'
      - series: 'http_requests_total{service="web",code="500"}'
        values: '0+5x40'
      - series: 'jobs_total{queue="mail"}'
        values: '0 10 20 30 40 0 10 20 30 40 50'
      - series: 'temperature{room="a"}'
        values: '21x40'
      - series: 'temperature{room="b"}'
        values: '25x40'
      - series: 'temperature{room="c"}'
        values: '19x40'
      - series: 'http_request_duration_seconds_bucket{service="api",le="0.1"}'
        values: '0+60x40'
      - series: 'http_request_duration_seconds_bucket{service="api",le="0.5"}'
        values: '0+90x40'
      - series: 'http_request_duration_seconds_bucket{service="api",le="1"}'
        values: '0+100x40'
      - series: 'http_request_duration_seconds_bucket{service="api",le="+Inf"}'
        values: '0+100x40'
    promql_expr_test:
      - expr: temperature > 20
        eval_time: 5m
        exp_samples:
          - labels: 'temperature{room="a"}'
            value: 21
          - labels: 'temperature{room="b"}'
            value: 25
      - expr: sum by (service) (rate(http_requests_total[1m]))
        eval_time: 5m
        exp_samples:
          - labels: '{service="api"}'
            value: 6.666666666666666
          - labels: '{service="web"}'
            value: 3.333333333333333
      - expr: sum by (service) (rate(http_requests_total{code="500"}[1m])) / sum by (service) (rate(http_requests_total[1m]))
        eval_time: 5m
        exp_samples:
          - labels: '{service="api"}'
            value: 0.1
          - labels: '{service="web"}'
            value: 0.1
      - expr: increase(jobs_total[2m])
        eval_time: 2m
        exp_samples:
          - labels: '{queue="mail"}'
            value: 68.57142857142857
      - expr: histogram_quantile(0.95, sum by (le) (rate(http_request_duration_seconds_bucket[1m])))
        eval_time: 5m
        exp_samples:
          - value: 0.7499999999999997
      - expr: avg(temperature)
        eval_time: 5m
        exp_samples:
          - value: 21.666666666666668
      - expr: absent(nonexistent_metric)
        eval_time: 5m
        exp_samples:
          - labels: '{}'
            value: 1
```

```console
docker run --rm --entrypoint promtool -v "$PWD:/w" -w /w prom/prometheus:v3.17.0 test rules promql_test.yml
# a deliberately wrong expectation to see how a failure looks
sed 's/value: 21.666666666666668/value: 22/' promql_test.yml > promql_bad.yml
docker run --rm --entrypoint promtool -v "$PWD:/w" -w /w prom/prometheus:v3.17.0 test rules promql_bad.yml
```

```text
Processing test file: promql_test.yml
  SUCCESS
Processing test file: promql_bad.yml
  FAILED:
    expr: "avg(temperature)", time: 5m,
        exp: {} 2.2E+01
        got: {} 2.1666666666666668E+01
```

### Walkthrough

- `temperature > 20` keeps the series where the condition is true: rooms `a` (21) and `b` (25); `c` (19) is excluded. A comparison in PromQL is a filter, not a boolean value.
- `sum by (service) (rate(http_requests_total[1m]))` gives 6.67 requests per second for `api` and 3.33 for `web`: in 15 seconds `api` gets 100 requests (90 + 10), and `rate` is the average growth rate of a counter over the window. The label `code` disappears on summing, `service` stays.
- Dividing two aggregates with the same labels gives an error share of 0.1 for both services: this is the standard way to write the “errors” metric in RED. The result does not depend on the absolute rate.
- `increase(jobs_total[2m])` returned about 68.6 for a growth 0→40, a reset to 0 and a growth 0→30: `increase` accounts for the counter reset (otherwise a negative number would result), and the value is extrapolated to the window edges, so it is not an integer.
- `histogram_quantile(0.95, ...)` equals 0.75: the 95th percentile lies in the bucket from 0.5 to 1 s and is computed by linear interpolation. The rates of the buckets are summed by `le`, not by all labels, otherwise the function would not get the buckets.
- `avg(temperature)` = 21.67, and `absent(nonexistent_metric)` equals 1: the function returns one when the series does not exist, and alerts “the metric disappeared” are built on it.
- A deliberately wrong expectation (22 instead of 21.67) gives `FAILED` with both values: this is how the check catches a change of a query. Numbers in a test are compared exactly, so the file contains full floating-point values.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| rate of requests, errors | `rate` over a counter in a window | the value of the counter itself |
| error share of a service | `sum(rate(5xx)) / sum(rate(all))` | ratio of raw counters over all time |
| latency for users | `histogram_quantile` over `rate` of buckets | `avg` of latency |
| a total per service | `sum by (service)` | `avg` of rates |
| the current value of a gauge | the series itself, `avg_over_time` for smoothing | `rate` over a gauge |
| the alert “metric disappeared” | `absent(...)` | comparison with zero |
| checking queries and rules | `promtool test rules` | manual checking by charts |

Comparison with analogues: `rate` smooths bursts with the window, while `irate` looks at the last two values and suits fast-changing charts but not alerts. `increase` is the same as `rate` · window: more convenient for people (“per hour”) but not an integer. The aggregation `by` keeps the listed labels, `without` removes the listed ones. Gauges are compared and averaged, counters are differentiated. The languages of other systems resemble SQL (logs — LogQL in [module 05](../05-logging/overview.en.md)); PromQL works over time series, not over tables ([SQL](../../../sql/overview.en.md)). Panels are built from queries ([module 04](../04-grafana/overview.en.md)).

## Try it yourself

1. Replace the window `[1m]` with `[30s]` in the rate query. Does the result change for steadily growing counters?
2. Remove `sum by (le)` and compute `histogram_quantile(0.95, rate(http_request_duration_seconds_bucket[1m]))`. What does the query return?
3. How does `increase(jobs_total[2m])` differ from the difference `jobs_total - jobs_total offset 2m` and why?

<details>
<summary>Answers</summary>

1. In essence no: the result is the same (only the last digits of the floating-point number differ) because the counter grows evenly (6.67 per second), and the average rate does not depend on the size of the window. The window affects smoothing and sensitivity to bursts; it must include at least two polls.
2. In this example the result is the same (0.75): there is one series, already with the needed label `le`. With several services and without summing by `le` an answer per service results, not a common one.
3. The difference with `offset` does not account for the counter reset and in the example would give 30 instead of about 70; `increase` adds the growths after the reset. So for counters `rate` and `increase` are used.

</details>

## Summary

- A PromQL expression has a type: an instant vector, a range vector, a scalar.
- Counters are viewed through `rate` or `increase`: they account for resets and give a rate.
- `sum by (...)` adds series and keeps the listed labels; dividing aggregates gives an error share.
- Histogram percentiles are computed by `histogram_quantile` from bucket rates summed by `le`.
- Queries can be tested on synthetic series: `promtool test rules`.

**Next:** how to show query results on panels and dashboards — Grafana — is in [module 04](../04-grafana/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [02 · Prometheus](../02-prometheus/basics.en.md)

## Sources

- [PromQL: Basics](https://prometheus.io/docs/prometheus/latest/querying/basics/)
- [PromQL: Operators](https://prometheus.io/docs/prometheus/latest/querying/operators/)
- [PromQL: Functions](https://prometheus.io/docs/prometheus/latest/querying/functions/)
- [HTTP API](https://prometheus.io/docs/prometheus/latest/querying/api/)
