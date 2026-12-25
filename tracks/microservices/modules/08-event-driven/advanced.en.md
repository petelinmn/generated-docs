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
updated: 2026-12-25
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

## A projection that survives redelivery and old versions

A read model is built from a log holding events of different years, and delivery may repeat. A projection needs two things: a position and a conversion of the old shape on read (upcasting).

```python
# A projection that survives redelivery and reads old event versions.
def upcast(event):
    if event["version"] == 1:               # v1 had no currency
        event = {**event, "version": 2, "currency": "EUR"}
    return event

class Totals:
    def __init__(self):
        self.position, self.by_currency = 0, {}

    def apply(self, position, event):
        if position <= self.position:       # already applied
            return False
        event = upcast(event)
        total = self.by_currency.get(event["currency"], 0)
        self.by_currency[event["currency"]] = total + event["amount"]
        self.position = position            # saved together with the data
        return True

log = [
    {"version": 1, "amount": 100},
    {"version": 2, "amount": 50, "currency": "USD"},
    {"version": 2, "amount": 30, "currency": "EUR"},
]

view = Totals()
for position, event in [(1, log[0]), (2, log[1]), (2, log[1]), (3, log[2])]:
    print(position, "applied" if view.apply(position, event) else "skipped")
print("view   :", view.by_currency)

rebuilt = Totals()
for position, event in enumerate(log, start=1):
    rebuilt.apply(position, event)
print("rebuilt:", rebuilt.by_currency)
print("stored v1 event is unchanged:", log[0])
```

Output:

```text
1 applied
2 applied
2 skipped
3 applied
view   : {'EUR': 130, 'USD': 50}
rebuilt: {'EUR': 130, 'USD': 50}
stored v1 event is unchanged: {'version': 1, 'amount': 100}
```

The repeat of position 2 was skipped, so the sum was not doubled. The version-one event received a currency on read and stayed as it was in the log. The model rebuilt from scratch matched the accumulated one — this is the check worth keeping in tests: if they differ, the projection depends on something besides the log.

The position is saved in the same transaction as the model's data. Otherwise a crash between two writes gives a gap or double counting. The default in the upcaster (`EUR`) is a statement about the past: it must be true for all old events.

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
