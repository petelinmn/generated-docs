---
title: "Distributed transactions: advanced"
lang: en
track: databases-internals
kind: module
doc: advanced
slug: 13-distributed-transactions
part: 3
tags: [distributed-transactions, two-phase-commit, saga, prepared-transactions, outbox-pattern, truetime, commit-wait, calvin, idempotency, atomic-commit]
versions: "PostgreSQL 17.5, Python 3.14, SQLite 3.50.4"
status: draft
updated: 2026-12-15
---

# Distributed transactions: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## An alternative: the saga

2PC is expensive: it blocks, requires all participants to support preparation, and holds locks for long. A **saga** goes without a common atomic commit: a long operation is split into **local transactions**, and each has a **compensating action** that undoes its meaning. If a step fails, the completed steps are compensated in reverse order:

```python
def saga(steps, fail_at=None):
    """Each step is (name, action, compensation). On a failure, completed steps are undone in reverse order."""
    done, log = [], []
    for i, (name, action, compensate) in enumerate(steps):
        if i == fail_at:
            log.append(f"{name}: FAILED")
            for done_name, comp in reversed(done):
                comp(); log.append(f"compensate {done_name}")
            return "rolled back", log
        action(); log.append(f"{name}: ok"); done.append((name, compensate))
    return "completed", log
```

```python
# (saga from above)
state = {"stock": 5, "paid": 0, "shipped": 0}
steps = [
    ("reserve stock", lambda: state.update(stock=state["stock"] - 1), lambda: state.update(stock=state["stock"] + 1)),
    ("charge card",   lambda: state.update(paid=state["paid"] + 1),   lambda: state.update(paid=state["paid"] - 1)),
    ("ship parcel",   lambda: state.update(shipped=1),                lambda: state.update(shipped=0)),
]
print(saga(steps, fail_at=None), state)
state.update(stock=5, paid=0, shipped=0)
result, log = saga(steps, fail_at=2)                   # shipping fails
print(result); print(*log, sep="\n"); print("state after compensation:", state)
```

```text
('completed', ['reserve stock: ok', 'charge card: ok', 'ship parcel: ok']) {'stock': 4, 'paid': 1, 'shipped': 1}
rolled back
reserve stock: ok
charge card: ok
ship parcel: FAILED
compensate charge card
compensate reserve stock
state after compensation: {'stock': 5, 'paid': 0, 'shipped': 0}
```

In the successful case all three steps ran. When shipping failed (`ship parcel: FAILED`), the compensations of the charge (`compensate charge card`) and the reservation (`compensate reserve stock`) ran and the state returned to the initial one. But between the steps **the intermediate state is visible** to others (money charged, goods reserved), so a saga is not isolated: isolation must be provided by hand (for example application-level locks or "in progress" statuses). A compensation must be possible and idempotent.

## Consistent event delivery: the outbox pattern

Often you need to change the database and send a message to another system (a queue, [Kafka](../../../kafka/overview.en.md)). "Save and send" as two actions is unreliable: a failure between them loses or duplicates the event. **Outbox**: the event is written **in the same local transaction** as the data, and a separate process delivers it to the consumer and marks it as sent. Delivery is "at least once" and the consumer makes processing **idempotent** (by key):

```python
import sqlite3
db = sqlite3.connect(":memory:")
db.executescript("""
CREATE TABLE orders (id INTEGER PRIMARY KEY, item TEXT);
CREATE TABLE outbox (id INTEGER PRIMARY KEY AUTOINCREMENT, key TEXT UNIQUE, payload TEXT, sent INTEGER DEFAULT 0);
""")
with db:                                                   # ONE local transaction: the order and the event commit together
    db.execute("INSERT INTO orders VALUES (1, 'book')")
    db.execute("INSERT INTO outbox (key, payload) VALUES ('order-1-created', 'order 1 created')")

received, calls = [], 0                                    # the consumer (another system)
def deliver(key, payload):
    global calls
    calls += 1
    if key not in {k for k, _ in received}:                # idempotent consumer: duplicates are ignored
        received.append((key, payload))

def relay(crash_after_send=False):
    for oid, key, payload in db.execute("SELECT id, key, payload FROM outbox WHERE sent = 0").fetchall():
        deliver(key, payload)
        if crash_after_send:
            return                                         # crash before marking as sent -> the event will be sent again
        with db:
            db.execute("UPDATE outbox SET sent = 1 WHERE id = ?", (oid,))

relay(crash_after_send=True)                               # first attempt: delivered, but not marked
relay()                                                    # retry: delivered again (at-least-once)
print("outbox rows:", db.execute("SELECT key, sent FROM outbox").fetchall())
print("deliver() calls:", calls, " events the consumer kept:", len(received))
```

```text
outbox rows: [('order-1-created', 1)]
deliver() calls: 2  events the consumer kept: 1
```

The first delivery attempt "crashed" after sending but before marking; the second sent the same event again (`deliver() calls: 2`), but the consumer kept it once by key. "Exactly once" in practice is "at least once" plus idempotency.

## Time and order: Spanner

If transactions on different servers must be ordered by time, the problem of clocks arises: they drift apart. Google Spanner uses **TrueTime** — a time API that returns not one value but an **interval** `[earliest, latest]` with a guarantee that the true time is inside. The commit timestamp is chosen as `latest`, and then the server **waits** (commit wait) until this timestamp is surely in the past:

```python
EPS = 7                                   # clock uncertainty, ms

class Node:
    def __init__(self, skew):
        self.skew = skew                  # the node's clock error, |skew| <= EPS
    def now(self, real):
        c = real + self.skew
        return (c - EPS, c + EPS)         # TrueTime-style interval [earliest, latest]

def commit(node, real, wait):
    """Pick the commit timestamp s = latest; with commit wait, hold the acknowledgement until s is surely in the past."""
    s = node.now(real)[1]
    if wait:
        while node.now(real)[0] <= s:     # TT.after(s) is false
            real += 1
    return s, real                        # (timestamp, real time of the acknowledgement)
```

```python
# (EPS, Node, commit from above)
a, b = Node(skew=+EPS), Node(skew=-EPS)             # the worst case: A runs fast, B runs slow
for wait in (False, True):
    s1, ack = commit(a, real=1000, wait=wait)         # T1 commits on A
    s2, _ = commit(b, real=ack + 1, wait=wait)        # T2 starts on B after T1 was acknowledged
    print(f"commit wait={wait!s:5}: ts1={s1}, ts2={s2}, T1 acknowledged at {ack}, T2 ordered after T1: {s2 > s1}")
```

```text
commit wait=False: ts1=1014, ts2=1001, T1 acknowledged at 1000, T2 ordered after T1: False
commit wait=True : ts1=1014, ts2=1016, T1 acknowledged at 1015, T2 ordered after T1: True
```

The worst case: node A's clock runs ahead by ε, node B's lags by ε. Without waiting, transaction T2, started **after** T1 was acknowledged, got the timestamp 1001 — **less** than T1's (1014): the order is broken. With waiting, T1 is acknowledged later (at 1015, i.e. after ≈ 2ε), and T2's timestamp (1016) is guaranteed greater. The price is a commit latency of about 2ε; the gain is **external consistency**: the timestamp order matches the real-time order. The accuracy of the clocks (GPS and atomic clocks) reduces ε, so the delay is small.

## Deterministic transactions: Calvin

Another idea: do not agree on the result but on the **order**. A **sequencer** orders transactions into a log once; each replica applies the log identically, and the transactions are **deterministic** (the result depends only on the state and the transaction itself), so all copies reach one result without 2PC:

```python
def apply(state, txn):
    """Deterministic transaction: the outcome depends only on the state and the transaction itself."""
    src, dst, amount = txn
    if state[src] >= amount:
        state[src] -= amount; state[dst] += amount
        return "commit"
    return "abort"

def run_replica(ordered_log):
    state = {"a": 100, "b": 50, "c": 0}
    outcomes = [apply(state, t) for t in ordered_log]
    return state, outcomes
```

```python
# (apply and run_replica from above)
log = [("a", "b", 70), ("a", "c", 50), ("b", "c", 100)]          # the order is fixed once, by the sequencer
results = [run_replica(log) for _ in range(3)]                    # three replicas apply the same log
for i, (state, outcomes) in enumerate(results):
    print(f"replica {i}: {state}  {outcomes}")
print("all replicas identical:", all(r == results[0] for r in results))
swapped = run_replica([log[1], log[0], log[2]])
print("another order gives:    ", swapped)
```

```text
replica 0: {'a': 30, 'b': 20, 'c': 100}  ['commit', 'abort', 'commit']
replica 1: {'a': 30, 'b': 20, 'c': 100}  ['commit', 'abort', 'commit']
replica 2: {'a': 30, 'b': 20, 'c': 100}  ['commit', 'abort', 'commit']
all replicas identical: True
another order gives:     ({'a': 50, 'b': 50, 'c': 50}, ['commit', 'abort', 'abort'])
```

Three replicas applied one log and got the same state; the "commit/abort" decisions (the transfer `a→c` of 50 was aborted because `a` had 30 left) also matched. Another order gives another result (`{'a': 50, 'b': 50, 'c': 50}`): so the order is exactly what needs to be agreed upon. The price: a transaction must be known entirely in advance (no interactive dialogs).

## Comparison of approaches

| Approach | Atomicity | Isolation | Price |
|---|---|---|---|
| 2PC | yes | yes (locks) | blocking if the coordinator fails, latency |
| Saga | through compensations | no (intermediate states are visible) | complexity: compensations and idempotency |
| Outbox + idempotency | event and data consistent | local | "at least once" delivery |
| Spanner (TrueTime + Paxos + 2PC) | yes | external consistency | a wait of ≈ 2ε, special clocks |
| Calvin | yes | serializability by the log | deterministic transactions |

## Operations checklist

- If possible, avoid distributed transactions: keep related data on one shard.
- For long processes use a saga with idempotent compensations; for events — an outbox.
- Monitor `pg_prepared_xacts`: forgotten prepared transactions hold locks and hinder cleanup.
- Make every repeatable operation idempotent (a request key).
- Do not use 2PC for external calls (payment, email): they cannot be rolled back.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL 17: PREPARE TRANSACTION](https://www.postgresql.org/docs/17/sql-prepare-transaction.html)
- [PostgreSQL 17: COMMIT PREPARED](https://www.postgresql.org/docs/17/sql-commit-prepared.html)
- [PostgreSQL 17: pg_prepared_xacts](https://www.postgresql.org/docs/17/view-pg-prepared-xacts.html)
- Corbett et al. Spanner: Google's Globally-Distributed Database, OSDI 2012
- Thomson et al. Calvin: Fast Distributed Transactions for Partitioned Database Systems, SIGMOD 2012
- Garcia-Molina, Salem. Sagas, SIGMOD 1987
- Gray, Lamport. Consensus on Transaction Commit, ACM TODS 2006
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 9 (O'Reilly)
