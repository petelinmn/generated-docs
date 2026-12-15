---
title: "Distributed transactions: expert"
lang: en
track: databases-internals
kind: module
doc: expert
slug: 13-distributed-transactions
part: 3
tags: [distributed-transactions, two-phase-commit, saga, prepared-transactions, outbox-pattern, truetime, commit-wait, calvin, idempotency, atomic-commit]
versions: "PostgreSQL 17.5, Python 3.14, SQLite 3.50.4"
status: draft
updated: 2026-12-15
---

# Distributed transactions: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**2PC failure analysis.** A participant fails before voting: the coordinator did not get a "yes" and aborts. A participant fails after "yes": on restart it knows from its log that it is prepared and asks the coordinator for the decision (verified: PostgreSQL's prepared transactions survive a crash restart). The coordinator fails before writing the decision: participants in `PREPARED` block; after recovery the coordinator reads its log: no decision record — abort, a record — resend. A coordinator failure **together with** a participant that knew the decision leaves the others without an answer (verified on the model: all in `PREPARED`).

**Optimizations.** "Presumed abort": the absence of a transaction record in the coordinator's log means abort, so aborts are cheaper. "Presumed commit" makes commits cheaper. A participant that only read can leave the protocol at the prepare phase. ⚠️ From literature.

**2PC and consensus.** 2PC is not fault tolerant: the coordinator is a single point of failure. If the coordinator and participants are replicated by **consensus** (Paxos/Raft), a node failure stops blocking the protocol: this is what Spanner does (each participant is a Paxos group, 2PC between groups) and "Paxos Commit" (Gray and Lamport, 2006). ⚠️ From literature.

**Isolation with sharding.** A consistent read over several shards needs a shared snapshot: a single timestamp (Spanner: TrueTime; hybrid logical clocks in CockroachDB; Percolator uses a central timestamp server), otherwise a read across shards may see half a transaction. ⚠️ From literature.

**Percolator.** Two-phase commit on top of a key–value store without a dedicated coordinator: the client picks a "primary" write, committing the primary is the atomicity point, and the other "secondary" locks are resolved lazily by other clients. ⚠️ From literature.

**XA.** The X/Open XA standard defines an interface between a transaction manager and resource managers (databases, queues) for 2PC; Java: JTA. PostgreSQL supports it through `PREPARE TRANSACTION`. ⚠️ From documentation.

**Prepared transactions in PostgreSQL.** The parameter `max_prepared_transactions` is 0 by default (verified). A prepared transaction keeps holding locks (verified: the waiting `UPDATE`) and, like any long transaction, hinders cleanup of row versions ([module 07](../07-mvcc/expert.en.md)); lost ones must be found in `pg_prepared_xacts` and finished manually. ⚠️ The cleanup part is from documentation.

> ⚠️ Verify: 2PC optimizations, Paxos Commit, the internals of Spanner/Percolator/CockroachDB, XA and the effect on cleanup are described from literature and documentation (Corbett et al., 2012; Thomson et al., 2012; Gray and Lamport, 2006); the 2PC, saga, outbox, commit wait and Calvin models, as well as `PREPARE TRANSACTION` with locks and a crash restart in PostgreSQL, were verified by running.

## Reference

| Participant state | Meaning | What it can do |
|---|---|---|
| `INIT` | work in progress | refuse (abort) |
| `PREPARED` | voted "yes", promise on disk | only wait for the decision |
| `COMMITTED` / `ABORTED` | the decision applied | — |

| PostgreSQL command | What it does |
|---|---|
| `PREPARE TRANSACTION 'gid'` | detach the transaction from the session, write it to disk, hold locks |
| `COMMIT PREPARED 'gid'` | commit the prepared one |
| `ROLLBACK PREPARED 'gid'` | abort the prepared one |
| `pg_prepared_xacts` | the list of prepared transactions |
| `max_prepared_transactions` | the limit; 0 by default (verified) |

| Indicator | Value (verified) |
|---|---|
| `ε` in the TrueTime model | 7 ms |
| commit wait | ≈ 2ε (acknowledged at 1015 instead of 1000) |
| Calvin: three replicas | the same state `{'a': 30, 'b': 20, 'c': 100}` |
| outbox | `deliver()` called 2 times, the consumer kept 1 event |

## Gotchas

### Gotcha 1. A prepared transaction holds locks

A third session waited until the shards took the decision (verified, twice).

### Gotcha 2. Prepared transactions survive a restart

After `pg_ctl stop -m immediate` both stayed, and so did the lock (verified); they must be finished explicitly.

### Gotcha 3. 2PC is off by default

`max_prepared_transactions = 0`: `PREPARE TRANSACTION` will return an error (the default was verified).

### Gotcha 4. A saga is not isolated

Between steps the intermediate state is visible to others; compensations must be idempotent.

### Gotcha 5. "Exactly once" does not exist without idempotency

"At least once" delivery called `deliver()` twice and the consumer filtered the duplicate by key (verified).

### Gotcha 6. Clocks drift

Without waiting T2 got a timestamp smaller than T1's (1001 < 1014) although it started later (verified).

## Code review checklist

- [ ] Distributed transactions are avoided by the choice of shard key; the remaining ones are known and accounted for.
- [ ] Every 2PC has a monitor of prepared transactions and a procedure to finish them.
- [ ] Saga compensations are idempotent and "in progress" states are visible and handled.
- [ ] Events are sent through an outbox, consumers are idempotent.
- [ ] There are no external side effects inside a distributed transaction.
- [ ] Request retries use an idempotency key.

## Interview questions

**1. What does two-phase commit solve?**

<details><summary>Answer</summary>

Atomic commit across several servers: either all commit or all abort.

</details>

**2. Describe the two phases of 2PC.**

<details><summary>Answer</summary>

Voting ("can you commit?", a promise on disk), then a decision (commit on unanimity, otherwise abort).

</details>

**3. (Trick) (Trick) Why is 2PC called blocking?**

<details><summary>Answer</summary>

If the coordinator fails after voting, participants in `PREPARED` can neither commit nor abort and hold locks.

</details>

**4. What does `PREPARE TRANSACTION` do?**

<details><summary>Answer</summary>

Writes the transaction to disk, detaches it from the session and holds locks until `COMMIT PREPARED`/`ROLLBACK PREPARED`.

</details>

**5. (Trick) (Trick) What happens to a prepared transaction on a crash restart?**

<details><summary>Answer</summary>

It stays along with its locks (verified); the external coordinator finishes it.

</details>

**6. What is a saga?**

<details><summary>Answer</summary>

A chain of local transactions with compensating actions run in reverse order on failure; no isolation.

</details>

**7. What does the outbox pattern solve?**

<details><summary>Answer</summary>

Aligns the data write and event sending: the event is written in the same local transaction, delivery is at least once, the consumer is idempotent.

</details>

**8. What is commit wait in Spanner?**

<details><summary>Answer</summary>

The commit acknowledgement is delayed until the timestamp is surely in the past (≈ 2ε): it gives external consistency.

</details>

**9. (Trick) (Trick) Why did T2 get a timestamp smaller than T1 without waiting?**

<details><summary>Answer</summary>

The nodes' clocks drift: A runs ahead, B lags, so the timestamp order did not match the real order (1001 < 1014).

</details>

**10. What is Calvin's idea?**

<details><summary>Answer</summary>

Agree on the order of transactions (a sequencer), not the result; deterministic transactions give the same state on all replicas.

</details>

**11. How does 2PC differ from consensus?**

<details><summary>Answer</summary>

2PC requires unanimity and blocks on coordinator failure; consensus works when a minority fails. Spanner combines them. ⚠️ From literature.

</details>

**12. Why is a forgotten prepared transaction dangerous?**

<details><summary>Answer</summary>

It holds locks and hinders row version cleanup; it must be found in `pg_prepared_xacts`.

</details>

**13. What is idempotency and why is it needed on retries?**

<details><summary>Answer</summary>

A repeated operation gives the same result as one execution; "at least once" delivery without it leads to duplicates.

</details>

## Cheat sheet

```text
2PC: voting (a promise on disk) → decision; coordinator failure = blocking
PG: PREPARE TRANSACTION / COMMIT PREPARED / ROLLBACK PREPARED; pg_prepared_xacts; max_prepared_transactions=0 by default
saga: compensations in reverse order, no isolation; outbox + idempotency
Spanner: commit wait ≈ 2ε; Calvin: agree on the order, transactions are deterministic
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [PostgreSQL 17: PREPARE TRANSACTION](https://www.postgresql.org/docs/17/sql-prepare-transaction.html)
- [PostgreSQL 17: COMMIT PREPARED](https://www.postgresql.org/docs/17/sql-commit-prepared.html)
- [PostgreSQL 17: pg_prepared_xacts](https://www.postgresql.org/docs/17/view-pg-prepared-xacts.html)
- Corbett et al. Spanner: Google's Globally-Distributed Database, OSDI 2012
- Thomson et al. Calvin: Fast Distributed Transactions for Partitioned Database Systems, SIGMOD 2012
- Garcia-Molina, Salem. Sagas, SIGMOD 1987
- Gray, Lamport. Consensus on Transaction Commit, ACM TODS 2006
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 9 (O'Reilly)
