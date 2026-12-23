---
title: "Exercises: Observability"
lang: en
track: microservices
kind: module
doc: exercises
slug: 09-observability
part: 2
tags: [observability, logging, metrics, tracing, correlation-id, slo, health-check]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Exercises: Observability

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Percentile

**Task:** For the duration list `[10, 12, 11, 13, 500, 12, 11, 10, 14, 12]` compute the average and p90 (the value at position `int(n*0.9)-1` in the sorted list).

**Expected result:**

avg = 60.5, p90 = 14

<details><summary>Hint</summary>

Sort the list; n = 10, index 8.

</details>

<details><summary>Solution</summary>

```python
lat = [10, 12, 11, 13, 500, 12, 11, 10, 14, 12]
s = sorted(lat)
avg = sum(lat) / len(lat)
p90 = s[int(len(s) * 0.9) - 1]
print(f"avg = {avg}, p90 = {p90}")
```

```text
avg = 60.5, p90 = 14
```

One outlier (500) raised the average to 60.5 while p90 stayed 14: p90 does not show the tail, p99 or the maximum is needed.

</details>

## 2. 🟡 Finding the slow span

**Task:** Given a list of spans (name, duration), print the leaf span with the greatest duration.

**Expected result:**

slowest: payment.charge 210

<details><summary>Hint</summary>

Exclude the root and intermediate spans, take the maximum.

</details>

<details><summary>Solution</summary>

```python
spans = [("POST /orders", 300, False), ("orders.create", 280, False),
         ("stock.reserve", 40, True), ("payment.charge", 210, True)]   # (name, ms, is_leaf)
name, ms, _ = max((s for s in spans if s[2]), key=lambda s: s[1])
print("slowest:", name, ms)
```

```text
slowest: payment.charge 210
```

Parent spans include the time of their children, so the slow place is searched among the leaves.

</details>

## 3. 🔴 What to check in readiness

**Task:** The orders service depends on a database and on an external email service. What goes into liveness and readiness?

<details><summary>Hint</summary>

Think about what happens when an external dependency fails.

</details>

<details><summary>Solution</summary>

**Liveness**: only the state of the process itself (for example whether the processing loop responds), with no external calls: otherwise a database failure would restart all instances. **Readiness**: the database connection (without it orders cannot be processed). The email service is not included in readiness: its failure must not take orders off traffic, emails are handled later with a retry ([06 · Resilience](../06-resilience/overview.en.md)).

</details>
