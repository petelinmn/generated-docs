---
title: "Distributed transactions: advanced"
lang: en
track: databases-internals
kind: module
doc: advanced
slug: 13-distributed-transactions
part: 3
tags: [distributed-transactions, two-phase-commit, saga, prepared-transactions, outbox-pattern, truetime, commit-wait, calvin, idempotency, atomic-commit]
versions: "PostgreSQL 17.5, SQLite 3.50.4"
status: draft
updated: 2026-12-28
---

# Distributed transactions: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## An alternative: the saga

2PC is expensive: it blocks, requires all participants to support preparation and holds locks for long. A **saga** does without a common atomic commit: a long operation is split into **local transactions**, and each has a **compensating action** that undoes its meaning. If a step fails, the completed steps are compensated in reverse order. An order: 5 units in stock, shipping the parcel fails.

```mermaid
flowchart LR
    A["reserve stock"] --> B["charge card"] --> C["ship parcel"]
    C -->|failure| B2["refund"] --> A2["release stock"]
```

| Step | Action | Stock | Charges | Shipped |
|---|---|---|---|---|
| 0 | start | 5 | 0 | 0 |
| 1 | reserve stock | 4 | 0 | 0 |
| 2 | charge card | 4 | 1 | 0 |
| 3 | ship parcel: **failure** | 4 | 1 | 0 |
| 4 | compensate the charge | 4 | 0 | 0 |
| 5 | compensate the reservation | 5 | 0 | 0 |

In the successful case all three steps run (stock 4, 1 charge, 1 shipped). When shipping fails, the compensations run in reverse order and the state returns to the initial one. But between the steps **the intermediate state is visible** to others (money already charged, stock reserved), so a saga is not isolated: isolation has to be provided by yourself (for example with application-level locks or "in progress" statuses). The compensation must be possible and idempotent.


## Consistent event delivery: the outbox pattern

Often you need to change the database and send a message to another system (a queue, [Kafka](../../../kafka/overview.en.md)). "Save and send" as two actions is unreliable: a failure between them loses or duplicates the event. **Outbox**: the event is written **in the same local transaction** as the data, and a separate process delivers it to the consumer and marks it as sent. Delivery happens "at least once", and the consumer makes processing **idempotent** (by key):

```sql
CREATE TABLE orders (id INTEGER PRIMARY KEY, item TEXT);
CREATE TABLE outbox (id INTEGER PRIMARY KEY, key TEXT UNIQUE, payload TEXT, sent INTEGER DEFAULT 0);
-- ONE local transaction: the order and the event commit together
BEGIN;
INSERT INTO orders VALUES (1, 'book');
INSERT INTO outbox (key, payload) VALUES ('order-1-created', 'order 1 created');
COMMIT;
-- the relay process: read unsent events, deliver, mark
SELECT id, key, payload FROM outbox WHERE sent = 0;
UPDATE outbox SET sent = 1 WHERE id = 1;
```

```mermaid
sequenceDiagram
    participant DB as Database (outbox)
    participant R as Relay
    participant C as Consumer
    R->>DB: read unsent
    DB-->>R: order-1-created
    R->>C: deliver
    Note over C: a new key: process
    Note over R: crash before marking sent
    R->>DB: read unsent
    DB-->>R: order-1-created (still sent = 0)
    R->>C: deliver again
    Note over C: the key was seen: skip
    R->>DB: sent = 1
```

The event is delivered twice and processed once. "Exactly once" in practice means "at least once" plus idempotency.


## Time and order: Spanner

If transactions on different servers have to be ordered by time, the clock problem arises: clocks diverge. Google Spanner uses **TrueTime**, a time API that returns not one value but an **interval** `[earliest, latest]` guaranteed to contain the real time. The commit timestamp is chosen as `latest`, and then the server **waits** (commit wait) until that timestamp is surely in the past, that is until `earliest` exceeds it.

The worst case with an uncertainty ε = 7 ms: the clock of node A runs ahead by ε, that of node B behind by ε. T1 commits on A at real time 1000, T2 starts on B 1 ms after T1 was acknowledged.

| | Without waiting | With waiting |
|---|---|---|
| timestamp of T1 (`latest` on A) | 1014 | 1014 |
| T1 acknowledged (real time) | 1000 | 1015 |
| T2 started | 1001 | 1016 |
| timestamp of T2 (`latest` on B) | 1001 | 1016 |
| timestamp order matches the real one | no: 1001 < 1014 | yes |

```mermaid
sequenceDiagram
    participant C as Client
    participant A as Node A (+ε)
    participant B as Node B (−ε)
    C->>A: commit T1 (time 1000)
    Note over A: s1 = 1014, wait until earliest > 1014
    A-->>C: T1 done (time 1015)
    C->>B: commit T2 (time 1016)
    Note over B: s2 = 1016 > s1
```

Without waiting, T2, which started **after** T1 was acknowledged, got a smaller timestamp than T1: the order is broken. With waiting T1 is acknowledged later (after ≈ 2ε) and T2's timestamp is guaranteed to be larger. The price is a commit latency of about 2ε; the gain is **external consistency**: the order of timestamps matches the order in real time. Accurate clocks (GPS and atomic clocks) reduce ε, so the delay is small.


## Deterministic transactions: Calvin

Another idea: agree not on the outcome but on the **order**. A **sequencer** orders transactions into a log once; every replica applies the log the same way, and the transactions are **deterministic** (the outcome depends only on the state and the transaction itself), so all copies reach the same result without 2PC. A transfer runs if the account has enough money; initial balances `a = 100`, `b = 50`, `c = 0`:

| Step in the log | Transaction | Outcome | `a` | `b` | `c` |
|---|---|---|---|---|---|
| 1 | `a → b`, 70 | commit | 30 | 120 | 0 |
| 2 | `a → c`, 50 | abort: `a` has only 30 | 30 | 120 | 0 |
| 3 | `b → c`, 100 | commit | 30 | 20 | 100 |

```mermaid
flowchart LR
    T["transactions"] --> S["sequencer: log 1, 2, 3"]
    S --> R0["replica 0"]
    S --> R1["replica 1"]
    S --> R2["replica 2"]
    R0 --> Q["a=30, b=20, c=100"]
    R1 --> Q
    R2 --> Q
```

Three replicas apply one log and get the same state; the commit/abort decisions coincide too. Swapping the first two transactions gives another result: `a → c` passes while `a → b` and `b → c` abort (`a = 50`, `b = 50`, `c = 50`). So the order is exactly what has to be agreed on. The price: a transaction must be known in full in advance (no interactive dialogues).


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
