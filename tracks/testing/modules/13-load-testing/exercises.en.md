---
title: "Exercises: load testing"
lang: en
track: testing
kind: module
doc: exercises
slug: 13-load-testing
part: 3
tags: [load-testing, k6, latency-percentiles, throughput, performance-testing]
status: draft
updated: 2026-12-16
---

# Exercises: load testing

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A percentile

Compute p99 for 99 requests of 10 ms and one of 500 ms.

<details><summary>Hint</summary>

`statistics.quantiles`.

</details>

<details><summary>Solution</summary>

p50 = 10, p99 lies between 10 and 500 (it depends on the interpolation method): one outlier in a hundred is at the boundary.

</details>

## 2. A threshold

Add a threshold p99 < 150 ms and explain the result on the server with 2% at 200 ms.

<details><summary>Hint</summary>

A 2% tail is more than 1%.

</details>

<details><summary>Solution</summary>

```javascript
http_req_duration: ['p(95)<100', 'p(99)<150'],
```

The p99 threshold fails: 2% of requests are slow, so p99 falls into the tail around 200 ms.

</details>

## 3. RPS

Switch the scenario to 100 requests per second.

<details><summary>Hint</summary>

An executor.

</details>

<details><summary>Solution</summary>

```javascript
export const options = {
  scenarios: {
    fixed: { executor: 'constant-arrival-rate', rate: 100, timeUnit: '1s', duration: '15s', preAllocatedVUs: 20 },
  },
};
```

</details>
