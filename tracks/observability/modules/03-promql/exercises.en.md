---
title: "Exercises: PromQL"
lang: en
track: observability
kind: module
doc: exercises
slug: 03-promql
part: 1
tags: [observability, promql, prometheus, rate, aggregation, histogram-quantile, vector-matching, query]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-15
---

# Exercises: PromQL

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; hints and solutions are under spoilers.

## 1. 🟢 Select and filter

**Task:** select rooms with a temperature above 20 and exclude room `c`.

**Expected result:** rooms a and b.

<details><summary>Hint</summary>

A comparison and a regular expression on a label.

</details>

<details><summary>Solution</summary>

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

</details>

## 2. 🟡 Error share

**Task:** compute the share of 5xx responses per service.

**Expected result:** 0.1 for api and for web.

<details><summary>Hint</summary>

Two `sum by (service) (rate(...))` and a division.

</details>

<details><summary>Solution</summary>

```promql
sum by (service) (rate(http_requests_total[10s]))
  {service="api"} 50   {service="web"} 25
sum by (service) (rate(http_requests_total{code="500"}[10s]))
  / sum by (service) (rate(http_requests_total[10s]))
  {service="api"} 0.1   {service="web"} 0.1
topk(1, sum by (service) (rate(http_requests_total[10s])))
  {service="api"} 50
```

</details>

## 3. 🟡 Percentile and mean

**Task:** find the 90th percentile and the mean latency.

**Expected result:** 0.5 and 0.25 seconds.

<details><summary>Hint</summary>

`histogram_quantile` and the sum divided by the count.

</details>

<details><summary>Solution</summary>

```promql
histogram_quantile(0.9, sum by (le) (rate(http_request_duration_seconds_bucket[10s])))
  {} 0.5
rate(http_request_duration_seconds_sum[10s]) / rate(http_request_duration_seconds_count[10s])
  {service="api"} 0.25            # mean latency
```

</details>

## 4. 🔴 A service's share of the flow

**Task:** express each service's share of the total flow.

**Expected result:** api 0.667, web 0.333.

<details><summary>Hint</summary>

`group_left` and `ignoring(service)` or `on()`.

</details>

<details><summary>Solution</summary>

```promql
sum by (service) (http_requests_total) / ignoring(service) group_left sum(http_requests_total)
  {service="api"} 0.667   {service="web"} 0.333     # share of each service
sum(rate(http_requests_total[10s])) by (service) / on() group_left sum(rate(http_requests_total[10s]))
  {service="api"} 0.667   {service="web"} 0.333     # the same through rate
temperature * on(room) group_left() temperature     # many-to-one join by the room label
```

</details>

## 5. 🔴 Diagnosing an empty result

**Task:** explain why the three queries below behave differently, and fix the faulty one.

**Expected result:** understanding of the type error, the parenthesis error and the empty result.

<details><summary>Hint</summary>

Argument type, balanced parentheses, common labels.

</details>

<details><summary>Solution</summary>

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

</details>
