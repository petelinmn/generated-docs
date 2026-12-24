---
title: "Distributed transactions: basics"
lang: en
track: distributed-systems
kind: module
doc: basics
slug: 10-distributed-transactions
part: 2
tags: [distributed-transactions, two-phase-commit, three-phase-commit, saga, outbox, idempotency, blocking, compensation, atomic-commit]
versions: "Python 3.14"
status: draft
updated: 2026-12-24
---

# Distributed transactions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Consensus and Raft](../08-consensus-and-raft/basics.en.md), [Replication basics](../05-replication-basics/basics.en.md) · **Time:** ~3 h

A transaction touching **several nodes** must end identically everywhere: either all applied the changes or none did. This is the **atomic commit** problem. The physical 2PC mechanisms in databases (`PREPARE TRANSACTION`, TrueTime, Calvin) are covered in ["Database internals"](../../../databases-internals/modules/13-distributed-transactions/basics.en.md); here — protocol models and service-level approaches. Output is copied from Python 3.14 runs.

## What this module is about

Order checkout touches three services: payment, stock and shipping, each with its own database. If payment went through and shipping failed the money cannot be left charged. In one database a transaction solves this but between services there is no common transaction. The module shows atomic commit on several nodes: two-phase commit (2PC) and its weak spot, a saga as a sequence of local transactions with compensations and the "outbox" scheme for reliable event publishing. The running example is order checkout. It builds on [module 08](../08-consensus-and-raft/basics.en.md) (a coordinator's decision must be stored reliably) and [module 03](../03-communication/basics.en.md) (retries and idempotency); transaction internals in a database are in [Database internals](../../../databases-internals/overview.en.md).

By the end of the module the reader can:

- explain the atomic commit problem and when 2PC blocks;
- build a saga with compensations and explain what it does not guarantee;
- apply the outbox scheme so that a data write and event publishing do not diverge;
- make an event consumer idempotent.

## Two-phase commit (2PC)

A coordinator asks all participants "can you commit?" (phase 1, voting), and only if **all** answered "yes" sends "commit" (phase 2). A "yes" vote is a **promise**: the participant can no longer roll back on its own.

```python
class Participant:
    def __init__(self, name, can_commit=True):
        self.name, self.can_commit, self.state = name, can_commit, "init"   # init -> prepared -> committed | aborted
    def prepare(self):
        self.state = "prepared" if self.can_commit else "aborted"           # a "yes" vote is a promise: no way back without the coordinator
        return self.can_commit
    def decide(self, commit):
        self.state = "committed" if commit else "aborted"

def two_pc(parts, crash_before_decision=False):
    votes = [p.prepare() for p in parts]                                    # phase 1: voting
    if crash_before_decision:
        return None                                                         # the coordinator dies holding the decision
    decision = all(votes)
    for p in parts: p.decide(decision)                                      # phase 2: decision
    return "commit" if decision else "abort"
```

```python
class Participant:
    def __init__(self, name, can_commit=True):
        self.name, self.can_commit, self.state = name, can_commit, "init"   # init -> prepared -> committed | aborted
    def prepare(self):
        self.state = "prepared" if self.can_commit else "aborted"           # a "yes" vote is a promise: no way back without the coordinator
        return self.can_commit
    def decide(self, commit):
        self.state = "committed" if commit else "aborted"

def two_pc(parts, crash_before_decision=False):
    votes = [p.prepare() for p in parts]                                    # phase 1: voting
    if crash_before_decision:
        return None                                                         # the coordinator dies holding the decision
    decision = all(votes)
    for p in parts: p.decide(decision)                                      # phase 2: decision
    return "commit" if decision else "abort"

for label, flags in (("all vote yes", [True, True, True]), ("one votes no", [True, False, True])):
    parts = [Participant(f"P{i}", f) for i, f in enumerate(flags)]
    print(f"{label:13} ->", two_pc(parts), [p.state for p in parts])
```

```text
all vote yes  -> commit ['committed', 'committed', 'committed']
one votes no  -> abort ['aborted', 'aborted', 'aborted']
```

If all vote "yes" — commit everywhere; one "no" — abort everywhere. Atomicity is achieved.

## The weak spot: a coordinator crash

```python
class Participant:
    def __init__(self, name, can_commit=True):
        self.name, self.can_commit, self.state = name, can_commit, "init"   # init -> prepared -> committed | aborted
    def prepare(self):
        self.state = "prepared" if self.can_commit else "aborted"           # a "yes" vote is a promise: no way back without the coordinator
        return self.can_commit
    def decide(self, commit):
        self.state = "committed" if commit else "aborted"

def two_pc(parts, crash_before_decision=False):
    votes = [p.prepare() for p in parts]                                    # phase 1: voting
    if crash_before_decision:
        return None                                                         # the coordinator dies holding the decision
    decision = all(votes)
    for p in parts: p.decide(decision)                                      # phase 2: decision
    return "commit" if decision else "abort"

parts = [Participant(f"P{i}") for i in range(3)]
print("coordinator crashed before the decision:", two_pc(parts, crash_before_decision=True))
print("states:", [p.state for p in parts])

def ask_peers(me, peers):
    """What a participant can conclude by asking the others (the termination protocol)."""
    states = {p.state for p in peers}
    if "committed" in states: return "commit"
    if "aborted" in states or "init" in states: return "abort"             # someone has not promised anything, or already aborted
    return "BLOCKED"                                                        # everybody is prepared: only the coordinator knows

print("P0 asks peers (all prepared):", ask_peers(parts[0], parts[1:]))
parts2 = [Participant(f"P{i}") for i in range(3)]
parts2[0].prepare(); parts2[1].prepare()                                    # the coordinator died before asking P2
print("P0 asks peers (P2 never voted):", ask_peers(parts2[0], parts2[1:]))
```

```text
coordinator crashed before the decision: None
states: ['prepared', 'prepared', 'prepared']
P0 asks peers (all prepared): BLOCKED
P0 asks peers (P2 never voted): abort
```

The coordinator died between voting and the decision: all three participants are `prepared`. After asking each other, P0 **cannot decide**: only the coordinator knew the decision. The participant is **blocked** — it holds locks until the coordinator returns. But if someone has not voted yet (P2), a decision is possible — abort. This is why 2PC is called a **blocking** protocol.

## Sagas: transactions without locks

In microservices long locks across services are unacceptable. A **saga** is a chain of local transactions, each with a **compensation** (an undo in business terms). On failure the compensations of completed steps run **in reverse order**.

```python
def run_saga(steps, fail_at=None):
    """steps: list of (name, action, compensation). Compensations run in reverse order on failure."""
    log, done = [], []
    for i, (name, action, comp) in enumerate(steps):
        if i == fail_at:
            log.append(f"{name}: FAILED")
            for n, c in reversed(done):
                log.append(f"compensate {n}")
                c()
            return "rolled back", log
        action(); log.append(f"{name}: ok"); done.append((name, comp))
    return "completed", log
```

```python
def run_saga(steps, fail_at=None):
    """steps: list of (name, action, compensation). Compensations run in reverse order on failure."""
    log, done = [], []
    for i, (name, action, comp) in enumerate(steps):
        if i == fail_at:
            log.append(f"{name}: FAILED")
            for n, c in reversed(done):
                log.append(f"compensate {n}")
                c()
            return "rolled back", log
        action(); log.append(f"{name}: ok"); done.append((name, comp))
    return "completed", log

state = {"stock": 10, "paid": 0, "shipped": 0}
steps = [
    ("reserve stock", lambda: state.update(stock=state["stock"] - 1), lambda: state.update(stock=state["stock"] + 1)),
    ("charge card",   lambda: state.update(paid=state["paid"] + 50),  lambda: state.update(paid=state["paid"] - 50)),
    ("ship",          lambda: state.update(shipped=1),                lambda: state.update(shipped=0)),
]
for fail_at in (None, 2):
    state.update(stock=10, paid=0, shipped=0)
    result, log = run_saga(steps, fail_at)
    print(result, "|", "; ".join(log))
    print("   state:", state)
```

```text
completed | reserve stock: ok; charge card: ok; ship: ok
   state: {'stock': 9, 'paid': 50, 'shipped': 1}
rolled back | reserve stock: ok; charge card: ok; ship: FAILED; compensate charge card; compensate reserve stock
   state: {'stock': 10, 'paid': 0, 'shipped': 0}
```

When the saga failed at `ship`, it undid the payment and the reservation: the state returned to the original. But between steps **intermediate states are visible** (no isolation), and a compensation is not a rollback: charged money is returned by a new operation.

## Outbox: reliable event publishing

How to atomically write an order **and** send an event? A write to the DB and to the broker are two systems; there is no shared transaction. The **transactional outbox** pattern: the event is written to a table of the same DB in **one local transaction** with the order, and a separate "relay" publishes it to the broker and marks it sent.

```python
import random
def run(crash_prob, seed, orders=200):
    rng = random.Random(seed)
    db_orders, outbox, bus = [], [], []
    for oid in range(orders):                                               # one local transaction writes the order AND the event
        db_orders.append(oid); outbox.append({"id": oid, "sent": False})
    restarts = 0
    while not all(r["sent"] for r in outbox):                              # the relay may crash and start over
        restarts += 1
        for row in outbox:
            if row["sent"]: continue
            bus.append(row["id"])                                           # publish...
            if rng.random() < crash_prob: break                             # ...crash BEFORE marking as sent
            row["sent"] = True
    processed, seen = [], set()
    for oid in bus:                                                         # an idempotent consumer
        if oid in seen: continue
        seen.add(oid); processed.append(oid)
    return len(db_orders), len(bus), len(processed), len(set(processed)), restarts

orders, delivered, processed, distinct, restarts = run(0.05, 1)
print("relay runs (restarts included):", restarts)
print(f"orders {orders}, messages on the bus {delivered}, processed after dedup {processed}, distinct {distinct}")
print("duplicates on the bus:", delivered - orders)
print("lost orders:", orders - distinct)
```

```text
relay runs (restarts included): 20
orders 200, messages on the bus 219, processed after dedup 200, distinct 200
duplicates on the bus: 19
lost orders: 0
```

The relay crashed and restarted 20 times: 19 duplicates reached the bus, but **no order was lost**, and after deduplication by the consumer (idempotency) exactly 200 were processed. The guarantee is "at least once" + an idempotent consumer, not "exactly once".

## Key points

- 2PC: voting and decision; blocks when the coordinator crashes.
- Saga: local transactions + compensations in reverse order; no isolation.
- Outbox: the event in the same transaction, publishing "at least once", an idempotent consumer.
- Choice: strict atomicity needed → 2PC/consensus; availability and service independence needed → sagas.

## An analogy: organizing a trip from several bookings

To travel one must book a ticket, a hotel and a car in three different companies. The two-phase scheme: a travel agent asks all "ready to hold a booking?" and confirms only on three "yes"; while the agent is silent the bookings are frozen. A saga: you book one after another and if there is no car you cancel the hotel and the ticket (a compensation). Between a booking and a cancellation an intermediate state exists in the system which is visible to others. Outbox: you write into your diary the task "notify about the order" together with the order itself and a courier then delivers the tasks; if the courier fell he will deliver them again and the recipient must be able to ignore a repeat.

```mermaid
sequenceDiagram
    participant O as Orchestrator
    participant P as payment
    participant S as stock
    participant H as shipping
    O->>P: charge
    O->>S: reserve
    O->>H: ship
    H--xO: fails
    O->>S: release (compensation)
    O->>P: refund (compensation)
```

## A scenario: a checkout saga and an outbox

Part 1: the function `saga` executes the steps in order and on a failure of one compensates the already done ones in reverse order. The order `o-1` passes, for `o-2` shipping fails. Part 2: `place_order` writes an order and an event in one local transaction, then the process "falls" before publishing; `relay` publishes unsent events and a simulated failure before the "sent" mark gives a duplicate. The consumer remembers the identifiers of processed events. The script `checkout.py` uses only the standard library (Python 3.13):

```python
class Service:
    def __init__(self, name, fail_on=None):
        self.name, self.fail_on, self.state = name, fail_on, {}
    def do(self, order):
        if self.fail_on == order:
            raise RuntimeError(f"{self.name} failed for {order}")
        self.state[order] = "done"
    def undo(self, order):
        self.state[order] = "compensated"

def saga(order, steps):
    """Run the steps in order; if one fails, compensate the finished ones in reverse order."""
    done = []
    for s in steps:
        try:
            s.do(order)
            done.append(s)
        except RuntimeError as e:
            for d in reversed(done):
                d.undo(order)
            return f"{order}: aborted ({e}); compensated {[d.name for d in reversed(done)]}"
    return f"{order}: completed"

print("1. saga: the third step fails")
payment, stock, shipping = Service("payment"), Service("stock"), Service("shipping", fail_on="o-2")
for o in ("o-1", "o-2"):
    print(" ", saga(o, [payment, stock, shipping]))
print("  states:", {s.name: s.state for s in (payment, stock, shipping)})

print("2. outbox: the order and the event are written in ONE local transaction")
db = {"orders": [], "outbox": []}
def place_order(order, crash_after_commit=False):
    db["orders"].append(order)
    db["outbox"].append({"id": f"evt-{order}", "type": "OrderPlaced", "sent": False})   # same transaction
    if crash_after_commit:
        raise SystemExit("crash after commit, before publishing")

broker, delivered = [], 0
def relay():
    """Publishes unsent events; a crash between publish and mark-as-sent causes a duplicate (at-least-once)."""
    for e in db["outbox"]:
        if not e["sent"]:
            broker.append(e["id"])
            e["sent"] = True

try:
    place_order("o-3", crash_after_commit=True)
except SystemExit as e:
    print("  ", e)
print("  order stored:", db["orders"], "| event waiting in the outbox:", [e["id"] for e in db["outbox"] if not e["sent"]])
relay()
db["outbox"][0]["sent"] = False                      # simulate: crash before mark-as-sent -> will be sent again
relay()
print("  broker received:", broker)

processed, effects = set(), []
for evt in broker:                                   # an idempotent consumer
    if evt in processed:
        continue
    processed.add(evt)
    effects.append(evt)
print("  consumer applied each event once:", effects)
```

```text
1. saga: the third step fails
  o-1: completed
  o-2: aborted (shipping failed for o-2); compensated ['stock', 'payment']
  states: {'payment': {'o-1': 'done', 'o-2': 'compensated'}, 'stock': {'o-1': 'done', 'o-2': 'compensated'}, 'shipping': {'o-1': 'done'}}
2. outbox: the order and the event are written in ONE local transaction
   crash after commit, before publishing
  order stored: ['o-3'] | event waiting in the outbox: ['evt-o-3']
  broker received: ['evt-o-3', 'evt-o-3']
  consumer applied each event once: ['evt-o-3']
```

### Walkthrough

- The saga: the order `o-1` was done by all three steps. For `o-2` shipping failed and the saga cancelled stock and payment in reverse order (`compensated ['stock', 'payment']`). The final states show `compensated` for `o-2` in payment and stock and no record in shipping. There is no common lock: while the saga ran another request could see "paid but not shipped". This intermediate result is the price of a saga against 2PC where everything is frozen until the decision.
- A compensation is not a rollback: a refund is a new operation which itself can fail so it is made idempotent and repeated until success. Some actions cannot be compensated (a sent letter) and they are put at the end of a saga.
- Outbox: the order and the event are written by one local transaction so they cannot diverge. The process fell before publishing but the event stayed in the "box" (`event waiting in the outbox`) and will be published after a restart. Without this scheme an order could be saved without an event or an event without an order.
- Publishing gives "at least once": the event came to the broker twice. A consumer with a table of processed identifiers applied it once. This is how the "exactly once" effect is composed of retries and idempotency (see [module 03](../03-communication/basics.en.md)).

## When to use what

| Approach | Suits | Does not suit, better |
|---|---|---|
| one transaction in one database | data in a single store | data in different services |
| 2PC | one owner and short transactions, strict atomicity is needed | long operations, an unreliable coordinator |
| a saga | long business processes across services | an intermediate state cannot be tolerated |
| outbox | writing data and publishing an event together | events are not needed |
| one database for services | related data is inseparable | team independence matters more |

Comparison: 2PC is "all or nobody while the coordinator is alive", a saga is "all or a rollback but with intermediate states". In microservices a saga is more often chosen ([the module on sagas](../../../microservices/modules/07-sagas-and-consistency/basics.en.md)) and 2PC remains inside databases and between close systems ([distributed transactions in system design](../../../system-design/modules/10-distributed-transactions/basics.en.md)).

## Try it yourself

1. Make payment (the first step) fail. What is compensated?
2. Remove the `processed` check from the consumer. How many effects result?
3. Why can one not simply publish the event in the handler after the database write?

<details>
<summary>Answers</summary>

1. Nothing: the list of done steps is empty, `compensated []`. A failure of the first step needs no rollback.
2. Two identical effects: a repeated delivery is applied twice (for example two letters to the customer).
3. The process may fall between the write and publishing: the order is saved, there is no event and nobody will learn about it. Writing the event in the same transaction removes this gap.

</details>

## Summary

- Atomic commit on several nodes is 2PC: simple but blocks when the coordinator fails.
- A saga is a chain of local transactions with compensations; intermediate states are visible to others.
- Outbox writes the event together with the data and publishes it separately and repeats are possible.
- The consumer is idempotent: it remembers the processed identifiers.

**Next:** transactions work over data located on several nodes. How to divide data between nodes so the load is even is in the module [CRDT](../11-crdt/basics.en.md) about merging without coordination and then in the module [Partitioning and hashing](../12-partitioning-and-hashing/basics.en.md).

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- Gray, Lamport. Consensus on Transaction Commit, TODS 2006
- Skeen. Nonblocking Commit Protocols, SIGMOD 1981
- Garcia-Molina, Salem. Sagas, SIGMOD 1987
- Richardson. Pattern: Transactional outbox, microservices.io
- Kleppmann. Designing Data-Intensive Applications, глава 9 / chapter 9
