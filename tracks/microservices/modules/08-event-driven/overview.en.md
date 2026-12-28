---
title: "Event-driven architecture"
lang: en
track: microservices
kind: module
doc: overview
slug: 08-event-driven
part: 2
levels: [1, 2, 3, 4]
tags: [event-sourcing, cqrs, projection, event-driven, upcasting, snapshot]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Event-driven architecture

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

An event is a fact that has already happened. An event-based system stores and passes facts, not just the current state. Event sourcing records changes as an immutable event log and obtains the state by folding the log. CQRS separates the write model from the read model: reads are built by projections from events. The price of the flexibility is eventual consistency and the handling of event versions.

## Key ideas

- An event is an immutable fact in the past tense (OrderPaid); a command is a request to do something.
- Event sourcing: the state is a fold of the event log; the log is append-only.
- From the log you can get the state at any moment and rebuild any views.
- CQRS: write and read are different models; the read side is built by projections of events.
- A projection is disposable: it can be deleted and rebuilt from the log.
- Events live for years, so schema evolution (upcasting) is needed.
- Event sourcing and CQRS are complex patterns: use them where history and different read models matter.

## Minimal example

An order log and the state after each event.

```mermaid
flowchart LR
    E1[1. OrderPlaced: book ×1] --> E2[2. ItemAdded: pen ×2] --> E3[3. OrderPaid]
```

| Events applied | Status | Items |
|---|---|---|
| 0 | no order | — |
| 1 | `placed` | book ×1 |
| 2 | `placed` | book ×1, pen ×2 |
| 3 | `paid` | book ×1, pen ×2 |


## When to use and when not

- ✅ A full change history and audit are needed (payments, orders).
- ✅ Reads and writes differ greatly in load and data shape.
- ❌ A simple reference table without history: an ordinary table is enough.
- ❌ The team is not ready for eventual consistency: reads lag behind writes.

## Levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | event and command, event sourcing, a CQRS projection step by step |
| [2. Advanced](advanced.en.md) | snapshots, event versions, idempotent projections, event kinds |
| [3. Expert](expert.en.md) | gotchas, GDPR and deletion, rebuilding, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: sagas and consistency](../07-sagas-and-consistency/overview.en.md)
- Next module: [09 · Observability](../09-observability/overview.en.md)
- [Kafka](../../../kafka/overview.en.md)
- [Architecture styles in system design](../../../system-design/modules/11-architecture-styles/overview.en.md)
- [Track glossary](../../glossary.en.md)
