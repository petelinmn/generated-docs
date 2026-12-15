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
updated: 2026-12-15
---

# Distributed transactions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Consensus and Raft](../08-consensus-and-raft/basics.en.md), [Replication basics](../05-replication-basics/basics.en.md) · **Time:** ~3 h

A transaction touching **several nodes** must end identically everywhere: either all applied the changes or none did. This is the **atomic commit** problem. The physical 2PC mechanisms in databases (`PREPARE TRANSACTION`, TrueTime, Calvin) are covered in ["Database internals"](../../../databases-internals/modules/13-distributed-transactions/basics.en.md); here — protocol models and service-level approaches. Output is copied from Python 3.14 runs.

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

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- Gray, Lamport. Consensus on Transaction Commit, TODS 2006
- Skeen. Nonblocking Commit Protocols, SIGMOD 1981
- Garcia-Molina, Salem. Sagas, SIGMOD 1987
- Richardson. Pattern: Transactional outbox, microservices.io
- Kleppmann. Designing Data-Intensive Applications, глава 9 / chapter 9
