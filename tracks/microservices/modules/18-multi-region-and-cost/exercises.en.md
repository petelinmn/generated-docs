---
title: "Exercises: Multiple regions and cost"
lang: en
track: microservices
kind: module
doc: exercises
slug: 18-multi-region-and-cost
part: 3
tags: [multi-region, replication, rpo-rto, active-active, finops, data-residency]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Exercises: Multiple regions and cost

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Loss on failure

**Task:** Replication lag is 2 seconds and the write rate 150 writes per second. How many writes can be lost when the primary region fails, and what does it mean for payment data?

**Expected result:** up to 300 writes.

<details><summary>Hint</summary>

Multiply the write rate by the lag.

</details>

<details><summary>Solution</summary>

```mermaid
flowchart LR
    W[150 writes per second] --> L[2 s lag] --> X[up to 300 writes never reached the copy]
```

`150 × 2 = 300`. This is an RPO estimate in writes. For payment data the loss must be zero, so synchronous replication is used there, paid for with latency on every write. Lag grows under load, so the estimate uses the worst measured value and a metric watches it.

</details>


## 2. 🟡 The nearest live region

**Task:** Latencies from the US: 110 ms to `eu`, 180 ms to `asia`. Describe the region selection rule and say where a US user goes when `us` fails. What else must be checked before switching?

**Expected result:** to `eu`.

<details><summary>Hint</summary>

Take the minimum latency among live regions, but latency alone is not enough.

</details>

<details><summary>Solution</summary>

```mermaid
flowchart TD
    A[live regions by health checks] --> B[keep those with capacity and the user's data]
    B --> C[take the lowest latency]
    C --> D{is there one?}
    D -->|no| E[degraded mode]
```

| Region | State | Latency from the US | Chosen |
|---|---|---|---|
| `us` | failed | — | no |
| `eu` | alive | 110 ms | yes |
| `asia` | alive | 180 ms | no |

Before switching, check spare capacity and quotas, replica lag and data residency requirements: the law may forbid serving the user in another jurisdiction.

</details>


## 3. 🔴 Is a second region needed

**Task:** A company's internal reporting service: 200 users in one city, up to an hour of unavailability a year is acceptable. Is a second region needed?

<details><summary>Hint</summary>

Compare the availability requirement with the price.

</details>

<details><summary>Solution</summary>

Most likely **no**. The users are in one place, latency is not a problem, an hour of downtime a year is acceptable. Several availability zones in one region and regular backups with tested restoration are enough. A second region would double costs and add the complexity of replication and drills without proportional benefit.

</details>
