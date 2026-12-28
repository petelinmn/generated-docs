---
title: "Exercises: Sagas and consistency"
lang: en
track: microservices
kind: module
doc: exercises
slug: 07-sagas-and-consistency
part: 2
tags: [saga, outbox, inbox, compensation, choreography, orchestration, idempotency]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Exercises: Sagas and consistency

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 An idempotent compensation

**Task:** The "release reservation" compensation can arrive again. Before it the stock is 4 and there is one active reservation, `r1`. Design the release so that a repeated call with the same id does not increase the stock.

**Expected result:** after two `release r1` calls the stock is 5.

<details><summary>Hint</summary>

The service must remember the state of each reservation, not just the stock.

</details>

<details><summary>Solution</summary>

A reservation has an id and a status, and the stock changes only together with a status transition.

```mermaid
stateDiagram-v2
    [*] --> Active: reserve, stock −1
    Active --> Released: release, stock +1
    Released --> Released: repeated release, nothing changes
```

| Call | Status of `r1` before | Action | Stock |
|---|---|---|---|
| `release r1` | active | release | 4 → 5 |
| `release r1` | released | nothing | 5 |
| `release r9` | does not exist | nothing (and log it) | 5 |

The status change and the stock increase run in one transaction, and the condition "only from status active" is part of the update statement itself. Then the compensation can be retried until it succeeds.

</details>


## 2. 🟡 An inbox in the database

**Task:** Design a consumer with an `inbox` table: a message crediting 100 is delivered twice with the same id `m1`, and the balance must grow once.

**Expected result:** balance 100, 1 of 2 deliveries processed. Explain what happens if the service crashes in the middle of processing.

<details><summary>Hint</summary>

Recording the id and changing the balance must be saved together or not at all.

</details>

<details><summary>Solution</summary>

```mermaid
sequenceDiagram
    participant B as Broker
    participant C as Consumer
    participant DB as Database
    B->>C: m1: credit 100
    C->>DB: BEGIN, insert m1 into inbox, balance +100, COMMIT
    C-->>B: acknowledgement lost
    B->>C: m1 again
    C->>DB: BEGIN, insert m1 into inbox
    DB-->>C: this key already exists
    C->>DB: change nothing
    C-->>B: acknowledge
    Note over DB: balance 100
```

| Where the consumer crashed | What is in the database | What redelivery does |
|---|---|---|
| before `COMMIT` | neither the `inbox` row nor the credit | processed again |
| after `COMMIT`, before the acknowledgement | both the row and the credit | recognised as a repeat |

The id is the primary key of `inbox`, so the database itself rejects the repeat, not a "read first, then write" check.

</details>


## 3. 🔴 Choreography or orchestration

**Task:** For an "order checkout" process of six steps with branching and timeouts, choose the saga coordination style and justify it.

<details><summary>Hint</summary>

Think about process visibility, the number of steps and the need for timeouts.

</details>

<details><summary>Solution</summary>

**Orchestration** is better: six steps with branching and timeouts turn into a tangled web of events in choreography, where it is hard to tell at which step the saga hung. An orchestrator stores the state, sees the whole process, sets timeouts and starts compensations. Choreography would suit two or three steps, where it is convenient for services to react to each other's events and the process is simple.

</details>
