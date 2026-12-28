---
title: "Exercises: Migrating from a monolith"
lang: en
track: microservices
kind: module
doc: exercises
slug: 13-migration
part: 3
tags: [migration, strangler-fig, anti-corruption-layer, branch-by-abstraction, shadow-mode, monolith]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Exercises: Migrating from a monolith

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A percentage facade

**Task:** The facade must send 10% of users to the new service and the rest to the monolith. Define a routing rule such that the same user always reaches the same handler, and describe how the share grows.

**Expected result:** the route is determined by the user id; on rollback everyone returns to the monolith.

<details><summary>Hint</summary>

You need a stable user bucket from 0 to 99.

</details>

<details><summary>Solution</summary>

```mermaid
flowchart LR
    R[Request] --> H["bucket = stable hash of id mod 100"]
    H --> D{bucket < share?}
    D -->|yes| N[New service]
    D -->|no| M[Monolith]
```

| Share | User in bucket 5 | User in bucket 40 |
|---|---|---|
| 0% (rollback) | monolith | monolith |
| 10% | new | monolith |
| 50% | new | new |

The share grows in steps (1, 10, 50, 100%), comparing errors and latency at each. A random choice on every request would make the behaviour flicker.

</details>


## 2. 🟡 A translation layer

**Task:** The monolith returns the row `ORD_ST: "P", AMT_C: 2599`: status `P` is paid, `N` is new, the amount is in cents. Describe the mapping into the new service's model and the behaviour on an unknown status code.

**Expected result:** status `paid`, amount 25.99.

<details><summary>Hint</summary>

Make a mapping table for each field.

</details>

<details><summary>Solution</summary>

| Monolith field | Rule | New model field | Example |
|---|---|---|---|
| `ORD_ST` | `P` → `paid`, `N` → `new` | `status` | `paid` |
| `AMT_C` | cents ÷ 100, two decimals, decimal type | `amount` | `25.99` |

```mermaid
flowchart TD
    R[monolith row] --> S{status code known?}
    S -->|yes| O[new service model]
    S -->|no| E[explicit error and a log entry]
```

An unknown code is not replaced with a default: that would silently corrupt data. The knowledge of codes and scale lives in one place.

</details>


## 3. 🔴 A migration plan

**Task:** An online shop monolith has orders, stock, payment, reviews and mailings. Propose the order of extracting the first two parts and justify it.

<details><summary>Hint</summary>

Boundaries, change frequency, risk.

</details>

<details><summary>Solution</summary>

First **reviews** or **mailings**: clear boundaries, few links to the core, low risk, a good testing ground for the facade, observability and releases ([05 · Gateway and service discovery](../05-gateway-and-discovery/overview.en.md), [09 · Observability](../09-observability/overview.en.md), [12 · Deployment and releases](../12-deployment/overview.en.md)). Then **stock** (separate scaling requirements and its own data), with a shadow computation of stock levels and synchronisation by events ([07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md)). Orders and payment, as the business core, are left for later, when the infrastructure and the team's experience are ready.

</details>
