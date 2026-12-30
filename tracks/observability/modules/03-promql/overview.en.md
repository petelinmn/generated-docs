---
title: "PromQL"
lang: en
track: observability
kind: module
doc: overview
slug: 03-promql
part: 1
levels: [1, 2, 3, 4]
tags: [observability, promql, prometheus, rate, aggregation, histogram-quantile, vector-matching, query]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-30
---

# PromQL

🌐 [Русский](overview.ru.md) · **English**

> Module: the PromQL query language: selectors, rate, aggregations, vector matching, quantiles from histograms.

## In a nutshell

PromQL is the Prometheus query language designed for time series. A query is evaluated at a **point in time** and returns an instant vector (one value per series), a range vector (all values over a window) or a scalar. Graphs, recording rules and alerts are built from it.

## Key ideas

- A selector `metric{label="x"}` picks series; the operators `=`, `!=`, `=~`, `!~` match labels.
- A counter is read through `rate(metric[window])`: per-second speed, resets handled.
- `sum`, `avg`, `max`, `count` and others aggregate series; `by (...)` keeps labels, `without (...)` removes them.
- Operations between vectors match series by labels; `on`, `ignoring`, `group_left` control the matching.
- `histogram_quantile` computes percentiles from histogram buckets.
- A type error (an instant vector passed where a range vector is needed) is the most common beginner error.
- Labels that do not match in an operation give an empty result with no error.

## Minimal example

```promql
sum by (service) (rate(http_requests_total[10s]))
  {service="api"} 50   {service="web"} 25
sum by (service) (rate(http_requests_total{code="500"}[10s]))
  / sum by (service) (rate(http_requests_total[10s]))
  {service="api"} 0.1   {service="web"} 0.1
topk(1, sum by (service) (rate(http_requests_total[10s])))
  {service="api"} 50
```

## When to use it and when not

| Task | Choice |
|---|---|
| Rate and error share | `rate` + `sum by` |
| A latency percentile | `histogram_quantile` over a histogram |
| An exact list of events | logs, not PromQL |
| A heavy query on every dashboard | a recording rule |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | selectors, rate, aggregations |
| [2. Advanced](advanced.en.md) | vector matching, histograms, functions, windows |
| [3. Expert](expert.en.md) | function reference, types, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn observability 03-promql level 5` |
| 6. Tests | not generated yet — `/learn observability 03-promql level 6` |
| [Practicum](practice.en.md) | all commands of the module in order: from an empty terminal to cleanup |

## Related materials

- Earlier: [02 · Prometheus](../02-prometheus/overview.en.md), [01 · Observability fundamentals](../01-fundamentals/overview.en.md)
- Track: [Observability](../../overview.en.md)
- Next: [04 · Grafana](../04-grafana/overview.en.md)
