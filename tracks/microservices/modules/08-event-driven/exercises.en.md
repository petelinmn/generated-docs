---
title: "Exercises: Event-driven architecture"
lang: en
track: microservices
kind: module
doc: exercises
slug: 08-event-driven
part: 2
tags: [event-sourcing, cqrs, projection, event-driven, upcasting, snapshot]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Exercises: Event-driven architecture

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 State from events

**Task:** An account log holds two events: `Deposited(100)` and `Withdrawn(30)`. Define the fold rule for each event kind and compute the balance step by step.

**Expected result:** balance 70.

<details><summary>Hint</summary>

Start from zero and apply the events in order.

</details>

<details><summary>Solution</summary>

Rules: `Deposited(x)` adds `x` to the balance, `Withdrawn(x)` subtracts it.

| Step | Event | Balance |
|---|---|---|
| 0 | — | 0 |
| 1 | `Deposited(100)` | 100 |
| 2 | `Withdrawn(30)` | 70 |

The balance is not stored, it is computed from the log.

</details>


## 2. 🟡 Optimistic locking

**Task:** Two writers have read an empty order log (version 0) and both append an event. Design the append with an expected-version check so that the second write is rejected.

**Expected result:** the first write is accepted, the second rejected: expected version 0, actual 1.

<details><summary>Hint</summary>

The version is the length of the aggregate's log; the comparison and the append must be one operation.

</details>

<details><summary>Solution</summary>

```mermaid
sequenceDiagram
    participant A as Writer A
    participant L as Order log
    participant B as Writer B
    A->>L: read
    L-->>A: version 0
    B->>L: read
    L-->>B: version 0
    A->>L: append, expecting 0
    L-->>A: accepted, version 1
    B->>L: append, expecting 0
    L-->>B: rejected, actual version 1
```

In a database this is a unique key on the pair "aggregate id, event number": the second insert with the same number violates the key. The rejected writer reads the log again, rechecks the rules on the new state and retries the command or refuses.

</details>


## 3. 🔴 Choosing an approach

**Task:** For a country reference table that changes once a year and for a payment account, choose a storage approach (CRUD or event sourcing) and justify it.

<details><summary>Hint</summary>

Think about whether history and audit are needed.

</details>

<details><summary>Solution</summary>

Country reference: **plain CRUD**: no history is needed, changes are rare, the complexity of event sourcing does not pay off. Payment account: **event sourcing** is justified: a full audit of operations is needed, the ability to restore the balance at any moment and to build new reports retroactively.

</details>
