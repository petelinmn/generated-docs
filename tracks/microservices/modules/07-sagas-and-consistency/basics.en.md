---
title: "Sagas and consistency: basics"
lang: en
track: microservices
kind: module
doc: basics
slug: 07-sagas-and-consistency
part: 2
tags: [saga, outbox, inbox, compensation, choreography, orchestration, idempotency]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Sagas and consistency: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

In a monolith, placing an order is one transaction: all or nothing ([01 · What microservices are](../01-what-are-microservices/overview.en.md)). When stock, orders and payment are separate services with separate databases ([04 · Data in microservices](../04-data-management/overview.en.md)), there is no shared transaction, and every step can fail ([06 · Resilience](../06-resilience/overview.en.md)). This module teaches how to perform such operations consistently: undo them with compensating actions and publish events reliably.

The module relies on database per service ([04 · Data in microservices](../04-data-management/overview.en.md)), asynchronous messages and idempotency ([03 · Service communication](../03-communication/overview.en.md)) and call resilience ([06 · Resilience](../06-resilience/overview.en.md)). By the end the reader can:

- describe a saga, its steps and compensations, and run one on a model;
- explain how choreography differs from orchestration;
- use a transactional outbox so events are not lost, and understand why idempotent consumers are needed.

## Why there is no "one transaction" across services

An analogy: a wedding agency. It must book a hall, a restaurant and a photographer. Bookings go one after another; if the photographer refuses, the hall and restaurant are cancelled (with a deposit refund). There is no "single transaction" across the three companies: each decides for itself.

Formally one can use **two-phase commit**: the coordinator asks all participants "are you ready?", then orders "commit". But participants hold locks for the whole polling time, the coordinator is a single point of failure, and the protocol tolerates network failures badly. Microservices rarely use it ([distributed transactions](../../../distributed-systems/modules/10-distributed-transactions/overview.en.md)). A **saga** is used instead.

## A saga: steps and compensations

A **saga** is a sequence of local transactions, one in each service. If a step fails, **compensations** are executed: actions that undo the results of earlier steps, in reverse order.

```mermaid
flowchart LR
    A[reserve stock] --> B[create order] --> C[charge payment]
    C -. failure .-> CB[cancel order]
    CB --> CA[release reservation]
```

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

### Walkthrough

- Two steps ran (`do reserve stock`, `do create order`), the third failed (`FAIL charge card: card declined`).
- Then the compensations in reverse order: first `undo create order`, then `undo reserve stock`. The order is reversed because steps may depend on each other.
- Final state: stock 5 (the reservation is returned), order `cancelled`. The order did not vanish: a compensation is a **new business action** (cancellation), not a rollback. While the saga ran, the system had visible intermediate states (a reservation without payment).
- Difference from a database transaction: a transaction has no "visible" gap, a saga does. Hence the business needs statuses such as "awaiting payment" and protection from parallel operations on the same entity.
- A compensation can itself fail, so it must be idempotent and retried until it succeeds.

## Choreography and orchestration

A saga can be coordinated in two ways.

**Choreography**: there is no centre, each service listens to events and publishes its own.

```python
# Choreography: no coordinator, services react to each other's events.
from collections import defaultdict

CARD_OK = True
handlers = defaultdict(list)
log = []
def on(event):
    def deco(fn): handlers[event].append(fn); return fn
    return deco
def publish(event, **data):
    log.append(event)
    for h in handlers[event]: h(**data)

@on("OrderPlaced")
def stock_reserve(order_id):
    publish("StockReserved", order_id=order_id)

@on("StockReserved")
def billing_charge(order_id):
    publish("PaymentTaken" if CARD_OK else "PaymentFailed", order_id=order_id)

@on("PaymentFailed")
def stock_release(order_id):
    publish("StockReleased", order_id=order_id)

@on("PaymentTaken")
def shipping_start(order_id):
    publish("ShipmentCreated", order_id=order_id)

publish("OrderPlaced", order_id=1)
print("happy path:", " -> ".join(log)); log.clear()

CARD_OK = False                      # the card is declined
publish("OrderPlaced", order_id=2)
print("card declined:", " -> ".join(log))
```

Output:

```text
happy path: OrderPlaced -> StockReserved -> PaymentTaken -> ShipmentCreated
card declined: OrderPlaced -> StockReserved -> PaymentFailed -> StockReleased
```

### Walkthrough

- Happy path: `OrderPlaced → StockReserved → PaymentTaken → ShipmentCreated`. Nobody called another service directly: each service reacted to an event.
- Payment failure: `PaymentFailed → StockReleased`. The compensation (release the reservation) is triggered by an event, not by a coordinator.
- Plus: services are loosely coupled, and a subscriber (say, analytics) can be added without changing the others.
- Minus: the saga logic is spread over handlers, and from the logs it is hard to tell which step is current and what comes next. As steps grow, choreography turns into "event spaghetti".

**Orchestration**: a central component, the **orchestrator**, knows the steps, sends commands and decides what to do on failure (like `run_saga` above). Plus: the whole process is in one place, easy to change and observe. Minus: the orchestrator is one more component, and it is important not to put the services' business rules into it.

| Criterion | Choreography | Orchestration |
|---|---|---|
| service coupling | loose | services are coupled to the orchestrator |
| process visibility | spread across services | in one place |
| number of steps | suits 2–4 | suits long processes |
| risk | event cycles, "spaghetti" | a "god" orchestrator |
| process changes | in several services | in the orchestrator |

## Reliable event publication: outbox

A saga relies on events, but how do you guarantee that an event is published once the service has written its changes to the database? Naively: write to the database, then send to the broker. Between these two actions the process can crash, or the broker can be unavailable.

```python
import sqlite3

def make_db():
    db = sqlite3.connect(":memory:")
    db.executescript("""
        CREATE TABLE orders (id INTEGER PRIMARY KEY, status TEXT);
        CREATE TABLE outbox (id INTEGER PRIMARY KEY AUTOINCREMENT, event TEXT, sent INTEGER DEFAULT 0);
    """)
    return db

class Broker:
    def __init__(self): self.up = True; self.messages = []
    def publish(self, msg):
        if not self.up: raise ConnectionError("broker down")
        self.messages.append(msg)

# 1. Dual write: save the order, then publish. A crash in between loses the event.
db, broker = make_db(), Broker()
db.execute("INSERT INTO orders VALUES (1, 'placed')"); db.commit()
broker.up = False
try:
    broker.publish("OrderPlaced:1")
except ConnectionError:
    pass
print("dual write: order saved =", db.execute("SELECT COUNT(*) FROM orders").fetchone()[0],
      "| events published =", len(broker.messages), "(event lost)")

# 2. Outbox: the event is written in the same transaction as the order; a relay publishes it later.
db, broker = make_db(), Broker()
with db:
    db.execute("INSERT INTO orders VALUES (1, 'placed')")
    db.execute("INSERT INTO outbox (event) VALUES ('OrderPlaced:1')")
broker.up = False

def relay():
    for row_id, event in db.execute("SELECT id, event FROM outbox WHERE sent = 0").fetchall():
        try:
            broker.publish(event)
        except ConnectionError:
            return "broker down, will retry"
        db.execute("UPDATE outbox SET sent = 1 WHERE id = ?", (row_id,)); db.commit()
    return "relayed"

print("outbox, broker down:", relay(), "| published =", len(broker.messages))
broker.up = True
print("outbox, broker up:  ", relay(), "| published =", len(broker.messages))

# The relay may crash after publishing but before marking 'sent': the event is published twice.
db.execute("UPDATE outbox SET sent = 0"); db.commit()
relay()
print("after a relay crash and restart: published =", len(broker.messages), "(duplicate -> consumer must be idempotent)")
```

Output:

```text
dual write: order saved = 1 | events published = 0 (event lost)
outbox, broker down: broker down, will retry | published = 0
outbox, broker up:   relayed | published = 1
after a relay crash and restart: published = 2 (duplicate -> consumer must be idempotent)
```

### Walkthrough

- **Dual write**: the order is saved (`order saved = 1`), but publication failed and the event is lost (`events published = 0`). The data is in the database, but the other services learn nothing.
- **Transactional outbox**: the event is written to the `outbox` table in the same transaction as the order: both results are either saved or not. A separate process (the relay) reads unmarked records and publishes them.
- The broker is unavailable: the relay cannot send (`broker down, will retry`), and the record stays unsent. After recovery the event goes out (`published = 1`).
- If the relay crashed after publishing but before marking "sent", the event is sent again (`published = 2`). This is the "at least once" guarantee, so the consumer must be **idempotent**, for example by storing processed message ids in an inbox table in the same transaction as the result ([03 · Service communication](../03-communication/overview.en.md)).

## A scenario: checkout step by step

Consider an online shop order from the point of view of three services: stock, orders and payment. The customer presses "Pay", and the system must perform a chain of actions, each of which changes data in its own service.

| Step | Service | Action | Compensation |
|---|---|---|---|
| 1 | stock | reserve the goods | release the reservation |
| 2 | orders | create the order in the "awaiting payment" status | mark the order cancelled |
| 3 | payment | charge the money | refund the money |
| 4 | orders | confirm the order | — (the last step) |

The order is not accidental. Steps that are easy to undo (a reservation, an order in waiting) come first, then the step with real money. If payment is in the middle and steps that can fail follow it, money would have to be refunded, which is costlier and more unpleasant for the customer. The general rule: irreversible actions are placed as late as possible.

### What the customer and the system see between steps

While the saga runs, the order exists in an intermediate state. That is why an order needs a status ("awaiting payment") rather than "placed" at once: the "My orders" page and the shipping service must tell the finished from the unfinished. If shipping receives an order before payment is confirmed, the goods leave unpaid. So events that start further processes (for example `OrderConfirmed`) are published only at the end of the saga.

### What to do if a service is unavailable in the middle of a saga

A failing step is not the only problem. The payment service may accept a request, charge the money and not manage to answer. The orchestrator does not know what happened: was the payment made or not. Repeating the request without protection risks charging twice. So every step gets an **operation identifier**, and the receiving service remembers the ones already executed: a repeat with the same identifier returns the earlier result ([03 · Service communication](../03-communication/overview.en.md)). It is the combination of retries ([06 · Resilience](../06-resilience/overview.en.md)) and idempotency that makes a saga reliable.

### How to choose between orchestration and choreography for an order

For four steps with compensations both options fit. Choreography is convenient if the process is simple and other subscribers may join (analytics, mailing). Orchestration is convenient if you need to see the state of each order, set timeouts ("payment did not arrive in 15 minutes — cancel the order") and change the order of steps in one place. In practice shops often start with choreography and move to an orchestrator as the number of steps grows.

### What to observe

A running saga needs metrics: how many sagas were started, how many completed successfully, how many were compensated and how many "hung" longer than allowed. A growing number of compensations signals a problem in one of the services; a growing number of hung ones signals lost messages or a failed orchestrator ([09 · Observability](../09-observability/overview.en.md)).

## When to use

| Situation | Approach |
|---|---|
| an operation changes data in 2–4 services, steps are undoable | saga, choreography |
| a long process with branching | orchestration |
| an event must be published after a data change | transactional outbox |
| a step cannot be undone (an email was sent) | put such steps at the end of the saga |
| not suitable: the operation needs strict isolation and atomicity | keep it in one service |

Comparison of approaches:

| Criterion | Distributed transaction (2PC) | Saga | One operation in one service |
|---|---|---|---|
| atomicity | yes | no (compensations) | yes |
| isolation | yes | no (intermediate states are visible) | yes |
| locks | long | none | short |
| service independence | low | high | not needed |
| complexity | protocol and coordinator | compensations and states | minimal |

The theory of consistency is in [distributed systems](../../../distributed-systems/modules/10-distributed-transactions/overview.en.md) and [system design](../../../system-design/modules/10-distributed-transactions/overview.en.md).

## Try it yourself

1. In the saga model make the second step (`create order`) fail. Which compensations run?
2. What happens to an event if the relay first marks the record "sent" and then publishes and crashes between the two?
3. In the choreography add a subscriber that computes metrics from `PaymentTaken`. Do the other services need to change?

<details><summary>Answers</summary>

1. Only `undo reserve stock`: only completed steps are compensated; the failed step and the following ones did not run.
2. The event is lost: the record is already marked, but nothing was published. Hence the order is: publish first, then mark (with the risk of a duplicate, which an idempotent consumer absorbs).
3. No: the subscriber simply listens to the event. This is a strength of choreography.

</details>

## Common beginner mistakes

- ❌ Treating a compensation as a rollback: it is an action, and intermediate states are visible.
- ❌ A dual write "to the database, then to the broker" without an outbox.
- ❌ Non-idempotent compensations and consumers: a repeat breaks the data.
- ❌ Putting a non-undoable step at the start of the saga.
- ❌ An orchestrator that contains the services' business rules.

## Summary

- An operation across several services is run as a saga: local transactions plus compensations in reverse order.
- A compensation is a business action; intermediate states are visible, and there is no isolation.
- Choreography couples services loosely, orchestration makes the process visible.
- An outbox writes the event in the same transaction, and the relay publishes it "at least once".
- Consumers and compensations must be idempotent.

**Next:** how to build a whole system on events (event sourcing, CQRS) is in module [08 · Event-driven architecture](../08-event-driven/overview.en.md); how to observe a saga is in module [09 · Observability](../09-observability/overview.en.md).

## Related materials

- [Previous module: resilience](../06-resilience/overview.en.md)
- Next module: [08 · Event-driven architecture](../08-event-driven/overview.en.md)
- [Distributed transactions in system design](../../../system-design/modules/10-distributed-transactions/overview.en.md)
- [Distributed transactions (theory)](../../../distributed-systems/modules/10-distributed-transactions/overview.en.md)
- [Kafka](../../../kafka/overview.en.md), [RabbitMQ](../../../rabbitmq/overview.en.md)

## Sources

- [Microservices.io. Saga](https://microservices.io/patterns/data/saga.html)
- [Microservices.io. Transactional outbox](https://microservices.io/patterns/data/transactional-outbox.html)
- [Microsoft. Saga distributed transactions pattern](https://learn.microsoft.com/azure/architecture/patterns/saga)
- [Garcia-Molina, Salem. Sagas (1987)](https://www.cs.cornell.edu/andru/cs711/2002fa/reading/sagas.pdf)
