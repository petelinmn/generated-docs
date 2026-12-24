---
title: "Event-driven architecture: advanced"
lang: en
track: microservices
kind: module
doc: advanced
slug: 08-event-driven
part: 2
tags: [event-sourcing, cqrs, projection, event-driven, upcasting, snapshot]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Event-driven architecture: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md): event, event sourcing, CQRS, projection, upcasting.

## Snapshots

Folding a long log in full is expensive. A **snapshot** stores the state as of event N; to get the current state, take the latest snapshot and apply the events after it. A snapshot is an optimisation: it can be discarded and recomputed.

## Idempotent projections

A projection can receive an event twice (redelivery, a restart before the checkpoint is written). So that a repeat does not distort the data, the position and the result are written in one transaction, and updates are made idempotent (by event id).

## Kinds of events

| Kind | What it carries | Example |
|---|---|---|
| domain event | a business fact, internal shape | `OrderPaid` |
| integration event | a contract for other services, stable schema | `OrderPaid v1` |
| notification event | only the fact, details are requested | `OrderPaid(id)` |
| state-carrying event | all the needed data | `OrderPaid(id, items, amount)` |

Internal domain events are not published outward as they are: a separate integration contract lets the internal model change ([03 · Service communication](../03-communication/overview.en.md)).

## Event versions

Techniques: upcasting on read, adding optional fields, a new event version beside the old one. Renaming and removing fields breaks consumers: first add, then remove after all consumers have migrated.

## Rebuilding projections

A new projection is created by replaying the log from the start. For large logs this takes long, so a new projection is built beside the old one and reads are switched when it catches up.

## When to use

| Situation | Approach |
|---|---|
| the log is large, the fold is slow | snapshots |
| a projection receives repeats | idempotency by event id and a checkpoint |
| events go to other services | a separate integration contract |
| a new projection is needed | rebuild beside the old one and switch |
| not suitable: publishing internal events outward "as is" | consumers get tied to the internal model |

## Try it yourself

1. Why a snapshot if the log stores everything anyway?
2. How do you make a projection tolerant of repeats?
3. How does an integration event differ from a domain event?

<details><summary>Answers</summary>

1. So that the whole log is not folded on every read: take the latest snapshot and add the events after it.
2. Write the checkpoint and the result in one transaction and make updates idempotent by event id.
3. An integration event is a stable contract for other services; a domain event is an internal shape that may change.

</details>

## Common mistakes

- ❌ Publishing internal events as a public contract.
- ❌ A snapshot as the only source of truth.
- ❌ Renaming event fields without migrating consumers.

## Related materials

- [Previous module: sagas and consistency](../07-sagas-and-consistency/overview.en.md)
- Next module: [09 · Observability](../09-observability/overview.en.md)
- [Kafka](../../../kafka/overview.en.md)
- [Architecture styles in system design](../../../system-design/modules/11-architecture-styles/overview.en.md)

## Sources

- [Microsoft. Event Sourcing pattern](https://learn.microsoft.com/azure/architecture/patterns/event-sourcing)
- [Microsoft. CQRS pattern](https://learn.microsoft.com/azure/architecture/patterns/cqrs)
- [Martin Fowler. Event Sourcing](https://martinfowler.com/eaaDev/EventSourcing.html)
- [Martin Fowler. CQRS](https://martinfowler.com/bliki/CQRS.html)
