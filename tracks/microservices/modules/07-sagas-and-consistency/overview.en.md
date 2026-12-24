---
title: "Sagas and consistency"
lang: en
track: microservices
kind: module
doc: overview
slug: 07-sagas-and-consistency
part: 2
levels: [1, 2, 3, 4]
tags: [saga, outbox, inbox, compensation, choreography, orchestration, idempotency]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Sagas and consistency

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

An operation that changes data in several services cannot be one transaction. A saga splits it into local transactions with compensating actions: when a step fails, the completed steps are undone in reverse order. Choreography builds a saga on events with no centre, orchestration on a coordinator. A transactional outbox guarantees that an event is not lost between the database write and publication; idempotent consumers absorb duplicates.

## Key ideas

- A saga is a sequence of local transactions; a failed step triggers compensations of the completed steps.
- A compensation is a new business action (cancel, refund), not a rollback: intermediate states are visible.
- Choreography: services react to each other's events; orchestration: a coordinator drives the steps.
- A dual write (database and broker) loses events; a transactional outbox writes the event in the same transaction.
- Publishing from the outbox gives "at least once": the consumer must be idempotent (inbox).
- Two-phase commit between services is rarely used: it blocks and tolerates failures badly.
- Sagas give eventual consistency, not isolation: semantic countermeasures are needed.

## Minimal example

```python
class SagaFailed(Exception): pass

def run_saga(steps, log):
    """steps: list of (name, action, compensation). On failure undo completed steps in reverse order."""
    done = []
    for name, action, compensate in steps:
        try:
            action()
            log.append(f"do   {name}")
            done.append((name, compensate))
        except Exception as e:
            log.append(f"FAIL {name}: {e}")
            for done_name, comp in reversed(done):
                comp()
                log.append(f"undo {done_name}")
            raise SagaFailed(name) from e
    return "completed"

state = {"stock": 5, "order": None, "paid": False}
def reserve():   state["stock"] -= 1
def release():   state["stock"] += 1
def create():    state["order"] = "created"
def cancel():    state["order"] = "cancelled"
def charge():    raise RuntimeError("card declined")
def refund():    state["paid"] = False

steps = [("reserve stock", reserve, release), ("create order", create, cancel), ("charge card", charge, refund)]
log = []
try:
    run_saga(steps, log)
except SagaFailed as e:
    print("saga failed at:", e)
print("\n".join(log))
print("final state:", state)
```

Output:

```text
saga failed at: charge card
do   reserve stock
do   create order
FAIL charge card: card declined
undo create order
undo reserve stock
final state: {'stock': 5, 'order': 'cancelled', 'paid': False}
```

## When to use and when not

- ✅ An operation touches several services and each step can be undone by an action.
- ✅ Events must be published reliably after a data change: outbox.
- ❌ If the operation must be strictly atomic and isolated: keep it in one service.
- ❌ Two-phase commit for ordinary microservices: locks and dependence on the coordinator.

## Levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | a saga with compensations, outbox and idempotency on models |
| [2. Advanced](advanced.en.md) | choreography and orchestration, inbox, isolation, stuck sagas |
| [3. Expert](expert.en.md) | compensation failures, semantic locks, gotchas, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: resilience](../06-resilience/overview.en.md)
- Next module: [08 · Event-driven architecture](../08-event-driven/overview.en.md)
- [Distributed transactions in system design](../../../system-design/modules/10-distributed-transactions/overview.en.md)
- [Distributed transactions (theory)](../../../distributed-systems/modules/10-distributed-transactions/overview.en.md)
- [Kafka](../../../kafka/overview.en.md), [RabbitMQ](../../../rabbitmq/overview.en.md)
- [Track glossary](../../glossary.en.md)
