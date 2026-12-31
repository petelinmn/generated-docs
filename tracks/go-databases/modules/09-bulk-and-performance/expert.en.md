---
title: "09 · Bulk operations and performance: expert"
lang: en
track: go-databases
kind: module
doc: expert
slug: 09-bulk-and-performance
part: 3
tags: [go, postgresql, performance, bulk-insert, query-optimization, pagination]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 09 · Bulk operations and performance: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## How pgx runs queries

| The `DefaultQueryExecMode` mode | Behaviour |
|---|---|
| `QueryExecModeCacheStatement` | the default: prepares a query and keeps it on the connection |
| `QueryExecModeCacheDescribe` | keeps only types, without preparing on the server |
| `QueryExecModeDescribeExec` | learns the types every time, two trips |
| `QueryExecModeExec` | guesses types from Go, one trip |
| `QueryExecModeSimpleProtocol` | the text protocol |

PgBouncer since version 1.21 supports prepared queries in the transaction mode with `max_prepared_statements > 0`. With an old one choose `QueryExecModeExec`.

## A generic and a custom plan

After five executions of a prepared query PostgreSQL may switch to a **generic plan** that does not depend on parameters. If values are distributed unevenly (one customer made half of the orders), a generic plan may be bad: the query is fast in a console and slow from the program. The check is `EXPLAIN (GENERIC_PLAN)`, the cure is `plan_cache_mode = force_custom_plan` for this query.

## Fast loading

- Indexes and foreign keys are created after loading a new table.
- `CREATE UNLOGGED TABLE` does not write the log; after a crash such a table is empty.
- After loading, `ANALYZE`.
- Portions of 10–50 thousand rows: short transactions and a clear retry.
- `synchronous_commit = off` for a session: faster, but the last fractions of a second may be lost on a server crash.

## Gotchas

- A `Batch` without an explicit transaction runs in an implicit one: an error cancels all queries of the batch.
- `Close` of `SendBatch` is mandatory: otherwise the connection does not return.
- `CopyFrom` does not apply SQL casts: Go values must suit the columns.
- `ON CONFLICT DO UPDATE` twice for one key in one command is the error `21000`: remove duplicates earlier.
- `count(*)` for a page number is often more expensive than the page itself.
- `SELECT *` prevents an `Index Only Scan`.

## Interview questions

<details>
<summary>Why is inserting one by one slow?</summary>


A network trip and a `COMMIT` with a disk write for every row.


</details>

<details>
<summary>How does `Batch` differ from `COPY`?</summary>


A set of any queries against a stream of rows into one table.


</details>

<details>
<summary>What is N+1?</summary>


A query for a list and one more query for every element.


</details>

<details>
<summary>How do you notice it?</summary>


A query counter in a test, traces, `pg_stat_statements`.


</details>

<details>
<summary>What is bad about `OFFSET`?</summary>


It reads all skipped rows and shifts on inserts.


</details>

<details>
<summary>Why is a query fast in psql and slow from Go?</summary>


Another plan (generic), other parameters, waiting for the pool.


</details>

<details>
<summary>How do you update a million rows?</summary>


In portions by the key, in separate transactions.


</details>

<details>
<summary>How do you load replacing existing rows?</summary>


`COPY` into a temporary table, then `INSERT … ON CONFLICT`.


</details>

<details>
<summary>Is `Seq Scan` always bad?</summary>


No: for a small table or a large share of rows it is faster than an index.


</details>

<details>
<summary>Does a large pool increase the speed?</summary>


Up to the number of cores and disks of the database; then queries disturb each other.


</details>

## Code review checklist

- There are no queries in a loop.
- A bulk insert is `unnest` or `COPY`.
- A list is limited and paged by the key.
- A plan is shown for a new query.
- Long reading does not hold connections others need.

## Related materials

- [pgx](../02-pgx/overview.en.md)
- [The pool and context](../03-pool-and-context/overview.en.md)
- [PostgreSQL query plans](../../../postgresql/modules/09-performance-explain/overview.en.md)
- [Performance in Rust](../../../rust-databases/modules/09-performance/overview.en.md)

## Sources

- [pgx: QueryExecMode](https://pkg.go.dev/github.com/jackc/pgx/v5#QueryExecMode)
- [PostgreSQL: PREPARE](https://www.postgresql.org/docs/17/sql-prepare.html)
- [PgBouncer: max_prepared_statements](https://www.pgbouncer.org/config.html#max_prepared_statements)
