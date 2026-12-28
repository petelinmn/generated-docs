---
title: "Exercises: what microservices are"
lang: en
track: microservices
kind: module
doc: exercises
slug: 01-what-are-microservices
part: 1
tags: [microservices, availability, coupling, exercises]
status: draft
updated: 2026-12-28
---

# Exercises: what microservices are

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Chain length for an availability target

**Task:** how many services called in sequence can a chain have while its availability stays at or above the target? Solve for the pairs "target / service availability": 99.9% / 99.95%; 99.5% / 99.9%; 99% / 99.9%.

<details><summary>Hint</summary>

The availability of a chain of `n` services is `a ^ n`. You need the largest `n` for which it is not below the target: solve the inequality with logarithms.

</details>

<details><summary>Solution</summary>

From `a ^ n ≥ target` follows `n ≤ ln(target) / ln(a)`; take the integer part.

| Target | Service | Answer |
|---|---|---|
| 99.9% | 99.95% | 2 |
| 99.5% | 99.9% | 5 |
| 99% | 99.9% | 10 |

</details>


## 2. 🟡 Find the "stars" of a graph

**Task:** from the graph of synchronous calls find the services that the most others depend on. Such services are points of failure and bottlenecks.

```mermaid
flowchart LR
    gateway --> orders & catalog & customers
    orders --> stock & payment & customers
    stock --> catalog
    payment --> customers
```

<details><summary>Hint</summary>

Count the incoming arrows for each service.

</details>

<details><summary>Solution</summary>

| Service | How many services call it |
|---|---|
| customers | 3 |
| catalog | 2 |
| orders, stock, payment | 1 |

An outage of `customers` hits three consumers at once. It is a candidate for a copy of the needed data at the consumers or for splitting reads from writes ([data management](../04-data-management/overview.en.md)).

</details>


## 3. 🔴 Classify the coupling

**Task:** for each situation name the kind of coupling from the expert level (runtime, deploy, data, temporal, semantic, organizational) and suggest a way to loosen it.

1. The orders service fails when the recommendations service is unavailable.
2. Two services use one library with the classes `Order` and `Customer`; updating the library requires releasing both.
3. The shipping service reads the `orders` table from the orders service's database.
4. Two teams agree every release at a shared Friday meeting.

<details><summary>Hint</summary>

Ask what exactly prevents independence: a failure at runtime, releasing a version, data, the meaning of fields or people.

</details>

<details><summary>Solution</summary>

1. **Runtime.** Recommendations are optional: add a timeout and a fallback answer (an empty list), make the call optional (resilience).
2. **Deploy and semantic.** A shared domain model couples releases. Instead of a library, define each service's contracts separately and version them.
3. **Data.** Reading another's table. Instead, get the data through the owner's API or subscribe to events and keep an own copy.
4. **Organizational.** Release coordination points to coupling that is invisible in code: most often a sign of shared data or unstable contracts. Fix the cause rather than introducing regular meetings.

</details>
