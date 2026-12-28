---
title: "Exercises: Microservices anti-patterns"
lang: en
track: microservices
kind: module
doc: exercises
slug: 17-antipatterns
part: 3
tags: [anti-patterns, distributed-monolith, nanoservices, chatty-services, shared-database, microservice-premium]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Exercises: Microservices anti-patterns

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Chain availability

**Task:** Compute the availability of a chain of 8 sequential calls, each 99.9% available, and of 2 calls.

**Expected result:** about 99.20% and 99.80%.

<details><summary>Hint</summary>

Multiply the availabilities.

</details>

<details><summary>Solution</summary>

```mermaid
flowchart LR
    A[link 99.9%] --> B[link 99.9%] --> C[... n links in total]
```

| Links | Calculation | Availability | Downtime in 30 days |
|---|---|---|---|
| 2 | 0.999² | 99.80% | about 1.4 hours |
| 8 | 0.999⁸ | 99.20% | about 5.7 hours |

Every added dependency multiplies availability: coarser services mean fewer links in the chain. The calculation assumes independent failures.

</details>


## 2. 🟡 Finding a shared database

**Task:** Services and their databases: `orders` uses `db1`, `payment` uses `db1`, `stock` uses `db2`. Find the databases used by more than one service and plan the split.

**Expected result:** `db1` is shared by `orders` and `payment`.

<details><summary>Hint</summary>

Group services by database, then decide who owns each table.

</details>

<details><summary>Solution</summary>

| Database | Services | Verdict |
|---|---|---|
| `db1` | `orders`, `payment` | shared |
| `db2` | `stock` | its own |

```mermaid
flowchart LR
    A[decide the owner<br/>of each table] --> B[replace foreign reads<br/>with API or events] --> C[remove foreign writes] --> D[split the databases]
```

Such databases are candidates for splitting: a database per service ([04 · Data in microservices](../04-data-management/overview.en.md)). If it turns out the services keep needing one shared transaction, the boundary is wrong and it is better to merge them.

</details>


## 3. 🔴 Diagnosis

**Task:** A team complains: every price change needs edits in five services and a coordinated release; the order scenario makes 14 calls. Name the likely anti-patterns and a treatment plan.

<details><summary>Hint</summary>

Coupling, chattiness, boundaries.

</details>

<details><summary>Solution</summary>

Likely a **distributed monolith** with wrong boundaries (one business change touches five services, change coupling is high) and **chattiness** (14 calls per scenario). Plan: measure joint changes ([02 · Decomposition](../02-decomposition/overview.en.md)), find shared databases and cycles; merge services that change together around the "pricing" business capability; reduce the number of calls by aggregation or a data replica ([04 · Data in microservices](../04-data-management/overview.en.md)); check that boundaries match teams ([16 · Organization and ownership](../16-organization/overview.en.md)). Do not add infrastructure (caches, retries, a mesh) before revising the boundaries.

</details>
