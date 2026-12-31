---
title: "11 · Reliability: expert"
lang: en
track: rust-databases
kind: module
doc: expert
slug: 11-reliability
part: 3
tags: [rust, sqlx, resilience, timeout, retry, idempotency, postgresql]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 11 · Reliability: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~40 min

## A lost answer to COMMIT

The connection broke after `COMMIT` was sent. Whether the transaction is committed the program does not know. A retry without a key creates a second order. The options: an idempotency key in the same transaction; or `pg_current_xact_id()` before the commit and `pg_xact_status(id)` after reconnecting.

## A restart and a server failover

- The pool checks a connection before giving it out (`test_before_acquire(true)` by default): an extra exchange, but a dead connection is replaced.
- The first queries after a restart fail with `57P01`, `57P03` or an I/O error: a retry with a pause smooths out seconds of unavailability.
- On a failover to a replica the old DNS address lives on in the connections: limit `max_lifetime` (30 minutes by default).
- A replica lags: an order just created is not visible on it. Read your own writes from the primary server.

## Starting without a database

If a service requires the database at the start, it falls together with it. `connect_lazy` postpones the connection until the first query, and [`/ready`](../../../rust-web/modules/10-reliability/basics.en.md) reports readiness.

## Gotchas

- After a future is cancelled in the middle of a query, the connection holds an unread answer. SQLx reads it to the end on the next use: the next query waits for the abandoned one to finish.
- An error inside a transaction makes it unusable: `25P02` to everything but `ROLLBACK`. A partial failure needs a savepoint.
- `lock_timeout` does not act on waiting for a connection, nor `acquire_timeout` on a query.
- `statement_timeout` hinders migrations and reports: they need a separate role or `SET LOCAL`.
- Retries at `SERIALIZABLE` under high contention eat the gain: `UPDATE … SET n = n + 1` is simpler.
- `ON CONFLICT DO NOTHING` spends a sequence number even without an insertion.

## Interview questions

<details>
<summary>Why is a timeout in the program alone not enough?</summary>


The server goes on executing the query and holding locks.


</details>

<details>
<summary>Which PostgreSQL errors are retried?</summary>


`40001`, `40P01`, breaks and a restart; constraint violations are not.


</details>

<details>
<summary>Why is the whole transaction repeated?</summary>


The decisions were made on data that has already changed.


</details>

<details>
<summary>How to make an `INSERT` idempotent?</summary>


A unique key of the intention and `ON CONFLICT`.


</details>

<details>
<summary>What to do on a break at `COMMIT`?</summary>


Check by the key whether the action was done, and do not guess.


</details>

<details>
<summary>How does `SKIP LOCKED` work?</summary>


It skips rows locked by others instead of waiting.


</details>

<details>
<summary>Is "exactly once" possible?</summary>


Delivery no; the effect yes, with an idempotent receiver.


</details>

<details>
<summary>A queue in a table or a broker?</summary>


A table for up to hundreds of jobs per second and a shared transaction; a broker for a larger flow and many consumers.


</details>

<details>
<summary>Why did the service not come back after the database restarted?</summary>


It kept dead connections without a check or used up its attempts at the start.


</details>

<details>
<summary>What is dangerous about reading from a replica?</summary>


The lag: your own write may be invisible.


</details>

## Code review checklist

- `statement_timeout`, `lock_timeout`, `acquire_timeout` are set.
- Only temporary errors are retried, with a limit and a pause.
- Changing operations have a key.
- There are no external actions in a repeated block.
- Background jobs survive a crash of the process.

## Related materials

- [Transactions](../03-transactions/overview.en.md)
- [Reliability of a web service](../../../rust-web/modules/10-reliability/overview.en.md)
- [PostgreSQL transactions](../../../postgresql/modules/06-transactions/overview.en.md)
- [Reliability patterns](../../../system-design/modules/09-reliability-patterns/overview.en.md)

## Sources

- [PoolOptions: max_lifetime](https://docs.rs/sqlx/0.9.1/sqlx/pool/struct.PoolOptions.html#method.max_lifetime)
- [PostgreSQL: serialization failure handling](https://www.postgresql.org/docs/17/mvcc-serialization-failure-handling.html)
- [PostgreSQL: pg_xact_status](https://www.postgresql.org/docs/17/functions-info.html#FUNCTIONS-INFO-SNAPSHOT)
