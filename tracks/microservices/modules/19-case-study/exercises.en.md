---
title: "Exercises: A whole-system walkthrough"
lang: en
track: microservices
kind: module
doc: exercises
slug: 19-case-study
part: 3
tags: [case-study, architecture, saga, outbox, idempotency, modular-monolith]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Exercises: A whole-system walkthrough

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 An idempotent request

**Task:** The balance is 0. Three top-up requests arrive: key `a` for 10, key `a` for 10 again, key `b` for 5. Design the handling so that the repeat does not change the balance, and give the result.

**Expected result:** balance 15.

<details><summary>Hint</summary>

The service must remember processed keys together with the response.

</details>

<details><summary>Solution</summary>

```mermaid
flowchart TD
    R[request with a key] --> K{key already processed?}
    K -->|yes| O[return the stored response]
    K -->|no| T["one transaction:<br/>change the balance, store key and response"]
```

| Request | Key known | Balance after | Response |
|---|---|---|---|
| `a`, 10 | no | 10 | 10 |
| `a`, 10 again | yes | 10 | 10 (stored) |
| `b`, 5 | no | 15 | 15 |

The key and the change are saved together, and the database guarantees the key's uniqueness: otherwise two simultaneous repeats would both pass the check.

</details>


## 2. 🟡 A two-step saga

**Task:** A two-step saga: reserve and charge, the reservation has a compensation. Describe the action log when the charge is declined, and explain why nothing is compensated for the charge here.

**Expected result:** reserve, charge declined, reservation released.

<details><summary>Hint</summary>

Only completed steps are compensated.

</details>

<details><summary>Solution</summary>

```mermaid
sequenceDiagram
    participant O as Orchestrator
    participant S as Stock
    participant P as Payment
    O->>S: reserve
    S-->>O: done
    O->>P: charge
    P-->>O: declined
    O->>S: release the reservation
```

| # | Saga log entry |
|---|---|
| 1 | reservation done |
| 2 | charge declined |
| 3 | reservation released |

Only completed steps are compensated: no money was taken, so there is nothing to return. A different case is when the payment response never arrives: the outcome is then unknown and is established by the idempotency key before compensating.

</details>


## 3. 🔴 Choosing an architecture

**Task:** A company: 3 teams, the domain is still unclear, there is no platform, the whole application is released once a week. Which architecture and order of actions do you recommend?

<details><summary>Hint</summary>

Use the questions of the selection heuristic.

</details>

<details><summary>Solution</summary>

Recommendation: a **modular monolith**, not microservices. The domain is unclear (boundaries have not been found yet), there is no platform (no automated release or observability), and the current weekly release works. Plan: define modules by business capability in the monolith ([02 · Decomposition](../02-decomposition/overview.en.md)); build the platform (automated release, logs, metrics, on-call, [09 · Observability](../09-observability/overview.en.md), [12 · Deployment and releases](../12-deployment/overview.en.md)); measure joint changes; when boundaries settle and a need for independent releases appears, extract parts gradually (strangler fig, [13 · Migration from a monolith](../13-migration/overview.en.md)), starting with the least coupled one.

</details>
