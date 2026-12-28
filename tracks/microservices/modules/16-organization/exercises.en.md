---
title: "Exercises: Organisation and Conway's law"
lang: en
track: microservices
kind: module
doc: exercises
slug: 16-organization
part: 3
tags: [conways-law, team-topologies, ownership, cognitive-load, platform-team, organization]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Exercises: Organisation and Conway's law

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Handoffs

**Task:** There are 5 features and three layers, each layer with its own team. Count the handoffs between teams if every feature touches all layers, and compare with feature teams.

**Expected result:** 10 handoffs against 0.

<details><summary>Hint</summary>

Handoffs per feature are one fewer than the number of teams.

</details>

<details><summary>Solution</summary>

```mermaid
flowchart LR
    F[feature] --> A[UI team] -->|handoff 1| B[backend team] -->|handoff 2| C[database team]
```

| Structure | Teams per feature | Handoffs per feature | Handoffs for 5 features |
|---|---|---|---|
| by layer | 3 | 2 | 10 |
| by feature | 1 | 0 | 0 |

Each handoff is a queue and an approval.

</details>


## 2. 🟡 The load limit

**Task:** Keeping a service costs 2.5 units of work, and no more than 3 per person is acceptable. Derive the rule for how many services a team can hold and apply it to a team of 5. What if it has 8 services?

**Expected result:** no more than 6 services.

<details><summary>Hint</summary>

The load per person is services × 2.5 / team size.

</details>

<details><summary>Solution</summary>

From `services × 2.5 / people ≤ 3` it follows that there are at most `3 × people / 2.5` services, rounded down. For five people that is 6.

| Services | Load per person | Assessment |
|---|---|---|
| 6 | 3.0 | at the limit |
| 7 | 3.5 | overloaded |
| 8 | 4.0 | overloaded |

```mermaid
flowchart TD
    X[8 services for a team of 5] --> A{do services change together?}
    A -->|yes| M[merge them]
    A -->|no| T[hand some to another team<br/>or lower the cost with a platform]
```

The numbers are arbitrary: real load is measured from incidents and changes.

</details>


## 3. 🔴 Team boundaries

**Task:** An online shop: orders, payment, stock, shipping, reviews. Propose teams and justify which services to merge into one team.

<details><summary>Hint</summary>

Think about what changes together.

</details>

<details><summary>Solution</summary>

For example two or three value stream teams: **Checkout** (orders and payment: they change together, a shared business process and consistency, [07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md)), **Fulfilment** (stock and shipping: shared logistics), **Engagement** (reviews and mailings: weakly coupled to the rest, suitable for the first extraction, [13 · Migration from a monolith](../13-migration/overview.en.md)). A platform team provides the pipeline, observability and security ([09 · Observability](../09-observability/overview.en.md), [10 · Security](../10-security/overview.en.md), [12 · Deployment and releases](../12-deployment/overview.en.md)). The boundaries match bounded contexts ([02 · Decomposition](../02-decomposition/overview.en.md)): typical changes touch one team.

</details>
