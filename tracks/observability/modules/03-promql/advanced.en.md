---
title: "PromQL: advanced"
lang: en
track: observability
kind: module
doc: advanced
slug: 03-promql
part: 1
tags: [observability, promql, prometheus, rate, aggregation, histogram-quantile, vector-matching, query]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-15
---

# PromQL: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Vector matching

Operations between two vectors match series with the same set of labels. `on(...)`, `ignoring(...)` and the `group_left` / `group_right` modifiers (for many-to-one matching) control this:

```promql
sum by (service) (http_requests_total) / ignoring(service) group_left sum(http_requests_total)
  {service="api"} 0.667   {service="web"} 0.333     # share of each service
sum(rate(http_requests_total[10s])) by (service) / on() group_left sum(rate(http_requests_total[10s]))
  {service="api"} 0.667   {service="web"} 0.333     # the same through rate
temperature * on(room) group_left() temperature     # many-to-one join by the room label
```

A service's share of the total flow: the numerator has a `service` label and the denominator does not, so `ignoring(service)` / `on()` with `group_left` matches each series on the left with the single one on the right. The result: api 0.667, web 0.333.

## Histograms

```promql
histogram_quantile(0.9, sum by (le) (rate(http_request_duration_seconds_bucket[10s])))
  {} 0.5
rate(http_request_duration_seconds_sum[10s]) / rate(http_request_duration_seconds_count[10s])
  {service="api"} 0.25            # mean latency
```

- The 90th percentile is 0.5 s: nine of ten requests fit in the bucket up to 0.5 s.
- Mean latency is the rate of the sum divided by the rate of the count: 0.25 s.
- You must aggregate the **buckets** (`sum by (le)`), not ready quantiles: averaging percentiles is mathematically wrong.

## Windows and functions

```promql
temperature{room="a"}[4s]            # a range vector: all samples of the last 4 s (2 samples at a 2 s scrape)
avg_over_time(temperature{room="a"}[10s])   # 21
temperature offset 10s               # the value 10 seconds ago
delta(temperature[10s])              # change of a gauge: 0 for all rooms
absent(nonexistent_metric)           # {} 1: the series does not exist
vector(1) or temperature             # 4 series: the left side plus those not matched
```

- `avg_over_time`, `max_over_time` and similar work on a range vector.
- `offset 10s` shifts the evaluation into the past: handy for comparing "now" and "ten minutes ago".
- `delta` is the change of a gauge, `rate` and `increase` are only for counters.
- `absent(metric)` returns 1 if there are no series: the basis of "the metric disappeared" alerts.

## Queries through the API

```console
$ curl -s localhost:9090/api/v1/query --data-urlencode 'query=avg(temperature)'
{"status":"success","data":{"resultType":"vector","result":[{"metric":{},"value":[1797326400.1,"21.666666666666668"]}]}}
$ curl -s localhost:9090/api/v1/query_range --data-urlencode 'query=avg(temperature)' \
    --data-urlencode start=2026-12-15T09:20:00Z --data-urlencode end=2026-12-15T09:20:10Z --data-urlencode step=5s
```

`/api/v1/query` evaluates at a point in time, `/api/v1/query_range` a set of points with a step (for graphs).

## Best practices

- Choose a `rate` window of at least four scrape intervals.
- `rate` first, then `sum`, not the other way round: a sum of counters loses information about resets of individual series.
- Move heavy expressions into recording rules.
- Check the labels: an empty result often means a mismatch.

## Related materials

- [Expert](expert.en.md)
- [02 · Prometheus](../02-prometheus/advanced.en.md)

## Sources

- [PromQL: Vector matching](https://prometheus.io/docs/prometheus/latest/querying/operators/#vector-matching)
- [PromQL: histogram_quantile](https://prometheus.io/docs/prometheus/latest/querying/functions/#histogram_quantile)
- [PromQL: Aggregation operators](https://prometheus.io/docs/prometheus/latest/querying/operators/#aggregation-operators)
- [Prometheus: Histograms and summaries](https://prometheus.io/docs/practices/histograms/)
