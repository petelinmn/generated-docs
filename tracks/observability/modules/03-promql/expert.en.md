---
title: "PromQL: expert"
lang: en
track: observability
kind: module
doc: expert
slug: 03-promql
part: 1
tags: [observability, promql, prometheus, rate, aggregation, histogram-quantile, vector-matching, query]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-15
---

# PromQL: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

A query is evaluated for a set of points in time. For an instant selector Prometheus takes the series' last value not older than the "staleness" window (5 minutes by default); a series that disappeared at the last scrape is marked stale and vanishes at once. For a range selector all values in the window `[w]` are taken.

`rate` takes the first and last values in the window, accounts for counter resets (a value that decreased means a reset to zero) and **extrapolates** the result to the window's edges. So on small windows values can be fractional even for a "flat" flow.

Expression types: instant vector, range vector, scalar, string. A function accepts strictly defined types: `rate` only a range vector.

## Reference

### Label selectors

| Operator | Meaning |
|---|---|
| `=` | equal |
| `!=` | not equal |
| `=~` | matches the regular expression (anchored) |
| `!~` | does not match |

### Aggregations

| Operator | Result |
|---|---|
| `sum`, `avg`, `min`, `max` | sum, mean, minimum, maximum |
| `count`, `count_values` | number of series, count by values |
| `topk`, `bottomk` | the k largest, the k smallest |
| `quantile` | a quantile of the values |
| `stddev`, `stdvar` | spread |
| `by (...)` / `without (...)` | which labels to keep / remove |

### Functions

| Function | What for |
|---|---|
| `rate`, `irate`, `increase` | speed and growth of a counter |
| `delta`, `deriv`, `predict_linear` | change, derivative and forecast of a gauge |
| `avg_over_time`, `max_over_time` and others | an aggregate over a window |
| `histogram_quantile` | a quantile from buckets |
| `absent`, `absent_over_time` | checking that a series disappeared |
| `label_replace`, `label_join` | label transformation |
| `clamp_min`, `clamp_max`, `round`, `abs` | clamping and rounding |
| `sort`, `sort_desc` | ordering |
| `vector`, `scalar`, `time` | type conversion, time |

### Binary operators

| Group | Operators |
|---|---|
| Arithmetic | `+ - * / % ^` |
| Comparison | `== != > < >= <=` (with `bool` they return 0/1) |
| Set logic | `and`, `or`, `unless` |

## Gotchas

### An empty result instead of an error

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

`temperature + http_requests_total` gives no error: the series have no labels in common and there is nothing to match. The result is empty.

### Argument type

`rate(http_requests_total)` causes a parse error: a range vector was expected and an instant vector was given.

### Averaging percentiles

```promql
histogram_quantile(0.9, sum by (le) (rate(http_request_duration_seconds_bucket[10s])))
  {} 0.5
rate(http_request_duration_seconds_sum[10s]) / rate(http_request_duration_seconds_count[10s])
  {service="api"} 0.25            # mean latency
```

`avg(histogram_quantile(...))` over several instances gives a wrong percentile. The correct way: first `sum by (le) (rate(...bucket...))`, then `histogram_quantile`.

### `rate` on a gauge

`rate` is for counters and "heals" resets; on a gauge it gives nonsense. For a gauge use `delta`, `deriv`, `avg_over_time`.

### A window smaller than two scrapes

If the window has fewer than two values, `rate` returns nothing. With a 2-second scrape the window `[1s]` is empty.

### Boolean comparisons

`temperature > 20` filters series (keeps those where it is true); `temperature > bool 20` returns 0 or 1 for all series. Alerts need the filter, calculations need `bool`.

## Trade-offs and alternatives

| Approach | Plus | Minus |
|---|---|---|
| PromQL | powerful, built in | a steep learning curve |
| Recording rules | fast dashboards | must be maintained |
| SQL-like languages (LogQL for logs, TraceQL for traces) | more natural for their data | a different language per signal |
| VictoriaMetrics MetricsQL | PromQL extensions | not a standard |

> ⚠️ Verify: the MetricsQL notes come from general knowledge and were not checked in the lab.

## Interview questions

**1. How does `rate` differ from `increase` and `irate`?**

<details><summary>Answer</summary>

`rate` is the average per-second speed over the window; `increase` is the growth over the window; `irate` is the instantaneous speed from the last two points.

</details>

**2. Why can't percentiles be averaged?**

<details><summary>Answer</summary>

The percentile of an aggregate is not the mean of the parts' percentiles. Sum the buckets and compute the quantile over the sum.

</details>

**3. What do `by` and `without` do?**

<details><summary>Answer</summary>

`by` keeps only the listed labels, `without` keeps all except the listed ones.

</details>

**4. What does `group_left` give?**

<details><summary>Answer</summary>

It lets many series on the left match one on the right (many-to-one), carrying labels over.

</details>

**5. What is `absent()` for?**

<details><summary>Answer</summary>

It detects that a series disappeared: it returns 1 if there are no matching series.

</details>

**6. Gotcha: `rate(x[1s])` returned nothing. Why?**

<details><summary>Answer</summary>

Fewer than two values fell into the window at the given scrape interval.

</details>

**7. How do you compute the error share?**

<details><summary>Answer</summary>

`sum(rate(req{code=~"5.."}[5m])) / sum(rate(req[5m]))`.

</details>

**8. What is staleness?**

<details><summary>Answer</summary>

If a series disappeared at a scrape, Prometheus marks it stale and an instant query stops returning the old value.

</details>

**9. How does the filter `> 20` differ from `> bool 20`?**

<details><summary>Answer</summary>

The first drops series, the second returns 0/1 for all.

</details>

**10. How do you see the value "10 minutes ago"?**

<details><summary>Answer</summary>

The `offset 10m` modifier.

</details>

**11. How do you find the top 3 services by traffic?**

<details><summary>Answer</summary>

`topk(3, sum by (service) (rate(http_requests_total[5m])))`.

</details>

**12. Why can't you conclude from an empty response that the metric is missing?**

<details><summary>Answer</summary>

Labels may not have matched in an operation, the window may be too small or the values stale; check the selector on its own.

</details>

## Cheat sheet

```promql
rate(http_requests_total[5m])
sum by (service) (rate(http_requests_total[5m]))
sum(rate(req{code=~"5.."}[5m])) / sum(rate(req[5m]))
histogram_quantile(0.95, sum by (le) (rate(duration_bucket[5m])))
topk(3, sum by (service) (rate(http_requests_total[5m])))
absent(up{job="app"})
metric offset 1h
```

## Related materials

- [Quiz](quiz.en.md)
- [02 · Prometheus](../02-prometheus/expert.en.md)

## Sources

- [PromQL: Query functions](https://prometheus.io/docs/prometheus/latest/querying/functions/)
- [PromQL: Basics (staleness)](https://prometheus.io/docs/prometheus/latest/querying/basics/#staleness)
- [PromQL: Operators](https://prometheus.io/docs/prometheus/latest/querying/operators/)
- [Prometheus: Query best practices](https://prometheus.io/docs/practices/rules/)
