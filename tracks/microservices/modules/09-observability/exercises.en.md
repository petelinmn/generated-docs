---
title: "Exercises: Observability"
lang: en
track: microservices
kind: module
doc: exercises
slug: 09-observability
part: 2
tags: [observability, logging, metrics, tracing, correlation-id, slo, health-check]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Exercises: Observability

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Percentile

**Task:** For the list of durations `[10, 12, 11, 13, 500, 12, 11, 10, 14, 12]` compute the average and p90 (the value that 90% of requests do not exceed).

**Expected result:** average 60.5; p90 = 14.

<details><summary>Hint</summary>

Sort the list: there are 10 values, p90 is the ninth.

</details>

<details><summary>Solution</summary>

| Position | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 |
|---|---|---|---|---|---|---|---|---|---|---|
| Value | 10 | 10 | 11 | 11 | 12 | 12 | 12 | 13 | 14 | 500 |

The sum is 605, the average 60.5. Nine of the ten values do not exceed 14, so p90 = 14. One outlier (500) raised the average several times over, while p90 does not show the tail: p99 or the maximum is needed.

</details>


## 2. 🟡 Finding the slow span

**Task:** A trace has four spans: `POST /orders` 300 ms, inside it `orders.create` 280 ms, inside that `stock.reserve` 40 ms and `payment.charge` 210 ms. Find the operation to optimise first and compute each span's own time.

**Expected result:** `payment.charge`, 210 ms.

<details><summary>Hint</summary>

A parent's duration includes the time of its children; the calls here run one after another.

</details>

<details><summary>Solution</summary>

| Span | Duration | Time of children | Own time |
|---|---|---|---|
| `POST /orders` | 300 | 280 | 20 |
| `orders.create` | 280 | 250 | 30 |
| `stock.reserve` | 40 | — | 40 |
| `payment.charge` | 210 | — | 210 |

The parent spans are the longest, but almost all of their time is waiting for children. `payment.charge` has the most own time.

</details>


## 3. 🔴 What to check in readiness

**Task:** The orders service depends on a database and on an external email service. What goes into liveness and readiness?

<details><summary>Hint</summary>

Think about what happens when an external dependency fails.

</details>

<details><summary>Solution</summary>

**Liveness**: only the state of the process itself (for example whether the processing loop responds), with no external calls: otherwise a database failure would restart all instances. **Readiness**: the database connection (without it orders cannot be processed). The email service is not included in readiness: its failure must not take orders off traffic, emails are handled later with a retry ([06 · Resilience](../06-resilience/overview.en.md)).

</details>
