---
title: "Event-driven architecture: expert"
lang: en
track: microservices
kind: module
doc: expert
slug: 08-event-driven
part: 2
tags: [event-sourcing, cqrs, projection, event-driven, upcasting, snapshot]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Event-driven architecture: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced](advanced.en.md) levels.

## Under the hood

Event sourcing rests on two properties: the log is **append-only** and the `apply` function is **pure**. Then the state is a deterministic function of the log: any node that replays the same events obtains the same state. Concurrent changes to one aggregate are protected by **optimistic locking**: the command states the expected aggregate version, and the write is rejected if the log has already moved on.

CQRS does not require event sourcing: the read model can be built from any changes (for example, from a database transaction log). But together they fit well: an event log is a natural source of projections.

## Reference

| Concept | Meaning |
|---|---|
| aggregate | a consistency boundary: events of one aggregate are ordered |
| event stream | the events of one aggregate |
| snapshot | a saved state at version N |
| projection | a read model built from events |
| checkpoint | the position up to which the projection has processed the log |
| upcaster | a converter of an old event version |
| optimistic locking | checking the expected version on write |

## Gotchas

### Data deletion and GDPR

The log is immutable, but the law requires deleting personal data. Techniques: keep personal data outside events (the event holds a reference), or encrypt data with the subject's key and delete the key (crypto-shredding).

### Reordering and lag

Projections of different streams catch up differently; a read can see the new state of one part and the old state of another. The user interface must tolerate lag (show the write result at once, optimistically).

### Changing the meaning of an event

If the meaning of an event changed under the same name, old events are interpreted wrongly. A new meaning is a new event or a new version.

### The log as a queue

An event store log and a broker topic are different things: a topic may have a retention period and not be the source of truth. If the log is needed forever, build the event store separately and use the broker for delivery ([07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md)).

### Referential integrity

The log has no foreign keys: an event can reference a non-existent entity. Checks move into command handling.

## Trade-offs and alternatives

| Approach | Strengths | Weaknesses |
|---|---|---|
| event sourcing | history, audit, new projections | complexity, event versions, deletion |
| CRUD with an audit log | simpler, history kept separately | no retroactive projections |
| CQRS without event sourcing | separate read/write models | projections built from database changes |
| event exchange without storage | loose coupling | no history or rebuild |

The trade-off: **history and flexibility versus simplicity**. It is better to start with an ordinary model and choose event sourcing selectively for aggregates where history is valuable.

## Interview questions

## Event-driven architecture checklist

1. Events are named in the past tense and describe a business fact.
2. The event log is immutable: corrections are new events.
3. Projections are idempotent and store a position (checkpoint).
4. There is a way to rebuild a projection from scratch.
5. Old events have upcasting or schema versions.
6. The acceptable lag of reads behind writes is known.
7. Personal data in events is thought through (encryption, deletion).

## Interview questions

<details><summary>1. How does an event differ from a command?</summary>

An event is a fact that has already happened (past tense) and cannot be rejected or undone. A command is a request to do something and can be rejected.

</details>

<details><summary>2. What is event sourcing?</summary>

Storing changes as an immutable event log; the state is obtained by folding the log. It gives history and the ability to rebuild views.

</details>

<details><summary>3. What is CQRS and why is it needed?</summary>

Separating the write model (commands) from the read model (queries). It lets them be optimised independently: data shape, storage, scaling.

</details>

<details><summary>4. What is a projection and can it be rebuilt?</summary>

A view of data built from an event stream. It can be deleted and rebuilt by replaying the log, so new queries are supported without data migration.

</details>

<details><summary>5. Why can reads lag behind writes in CQRS?</summary>

The projection updates asynchronously after an event is appended. This is eventual consistency; the interface must tolerate it.

</details>

<details><summary>6. How is the event versioning problem solved?</summary>

Upcasting on read, optional new fields, new event versions; removing and renaming fields is done in stages after consumers migrate.

</details>

<details><summary>7. Why snapshots?</summary>

So the whole log is not folded: take the latest snapshot and apply the events after it. It is an optimisation and can be recomputed.

</details>

<details><summary>8. How to protect an aggregate from concurrent changes?</summary>

With optimistic locking: the command states the expected version, and the write is rejected if the log has already changed.

</details>

<details><summary>9. Gotcha: how to delete personal data from an immutable log?</summary>

Keep the data outside events (by reference) or encrypt it with the subject's key and delete the key (crypto-shredding).

</details>

<details><summary>10. Gotcha: is event sourcing needed for CQRS?</summary>

No. The read model can be built from database changes or other sources; event sourcing is just a convenient source of projections.

</details>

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
