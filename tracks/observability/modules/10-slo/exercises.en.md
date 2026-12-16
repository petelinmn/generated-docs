---
title: "Exercises: SLI, SLO and error budgets"
lang: en
track: observability
kind: module
doc: exercises
slug: 10-slo
part: 2
tags: [observability, sli, slo, error-budget, burn-rate]
status: draft
updated: 2026-12-16
---

# Exercises: SLI, SLO and error budgets

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A calculation

SLO 99.5%, 2 million requests. How many failures are allowed?

<details><summary>Hint</summary>

Budget = 0.5%.

</details>

<details><summary>Solution</summary>

10,000.

</details>

## 2. Burn

3% of errors with an SLO of 99.9%. How soon will a 30-day budget burn?

<details><summary>Hint</summary>

burn = 30.

</details>

<details><summary>Solution</summary>

In one day: 30 / 30.

</details>

## 3. Latency

Write the SLI "faster than 0.5 s".

<details><summary>Hint</summary>

The `le="0.5"` bucket.

</details>

<details><summary>Solution</summary>

```promql
sum(rate(http_request_duration_seconds_bucket{le="0.5"}[5m]))
  / sum(rate(http_request_duration_seconds_count[5m]))
```

</details>
