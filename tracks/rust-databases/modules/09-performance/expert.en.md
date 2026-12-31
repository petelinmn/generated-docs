---
title: "09 · Performance: expert"
lang: en
track: rust-databases
kind: module
doc: expert
slug: 09-performance
part: 3
tags: [rust, sqlx, performance, bulk-insert, n-plus-one, connection-pool, explain]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 09 · Performance: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~40 min

## Prepared statements

SQLx prepares every query once per connection and keeps up to 100 of them (`statement_cache_capacity`). A repeated call sends only the parameters. The consequences:

- A query assembled from different text (`IN ($1, $2, …)` of varying length) is new every time and pushes useful ones out. `= ANY($1)` is one.
- After five executions PostgreSQL may switch to a generic plan that does not depend on the parameters. With uneven data it may be bad: `plan_cache_mode = force_custom_plan` helps.
- PgBouncer in transaction mode needs a version supporting protocol-level prepared statements (1.21+) or `.persistent(false)`.

## Where time is lost

| Place | How to see it |
|---|---|
| waiting for a connection | `pool.num_idle()`, the time of `acquire` |
| exchanges | the SQLx log at the `debug` level, a query counter |
| the work of the database | `pg_stat_statements` |
| locks | `pg_stat_activity`, `log_lock_waits` |
| parsing rows in Rust | a profiler |

SQLx itself logs long queries at the `warn` level: `log_slow_statements`, from one second by default.

## Not at the same time on one connection

A `join!` of two queries through a pool takes two connections, and in a transaction it does not build: a second `&mut` is needed. SQLx has no pipelining; `tokio-postgres` and `diesel-async` have it: several futures polled together leave in one batch.

## Gotchas

- `fetch_one` without `LIMIT 1` does not ask the database to stop: it still prepares the extra rows.
- The order of rows with `= ANY($1)` does not match the order of the array: `ORDER BY array_position($1, id)`.
- `count(*)` over a large table is a full scan: for a page "is there more" through `LIMIT n + 1` is enough.
- An index on `lower(email)` does not work for `WHERE email = …`, and vice versa.
- A streaming `fetch` holds the connection until the reader finishes: a slow HTTP client occupies a place in the pool.
- Measuring in a debug build exaggerates parsing rows.

## Interview questions

<details>
<summary>What is N+1?</summary>


A query for a list and one more for every element.


</details>

<details>
<summary>How to fix N+1 without a `JOIN`?</summary>


A second query with `= ANY(ids)` and sorting out in memory.


</details>

<details>
<summary>Why is inserting one by one slow?</summary>


An exchange and a commit to disk for every row.


</details>

<details>
<summary>`UNNEST` or `COPY`?</summary>


`UNNEST` for thousands of rows and `ON CONFLICT`, `COPY` for hundreds of thousands.


</details>

<details>
<summary>How to choose the pool size?</summary>


From the abilities of the database divided between the instances; then measure.


</details>

<details>
<summary>What is bad about `OFFSET`?</summary>


Rows read and discarded, gaps and repeats on insertions.


</details>

<details>
<summary>Why is an index not used?</summary>


A small table, an unselective condition, a function over the column, another order of columns.


</details>

<details>
<summary>What does `EXPLAIN` without `ANALYZE` show?</summary>


Only the planner's assumptions, the query is not run.


</details>

<details>
<summary>Why is `IN` with a varying number of parameters harmful?</summary>


Every length is a new prepared statement.


</details>

<details>
<summary>How to find the most expensive queries?</summary>


`pg_stat_statements` by total time.


</details>

## Code review checklist

- No queries inside loops.
- Lists have a limit.
- A new query over a large table comes with a plan.
- The number of connections of all instances is below the database limit.
- A bulk write is divided into sensible portions.

## Related materials

- [SQLx basics](../01-sqlx-basics/overview.en.md)
- [EXPLAIN and performance](../../../postgresql/modules/09-performance-explain/overview.en.md)
- [PostgreSQL indexes](../../../postgresql/modules/05-indexes/overview.en.md)
- [Loading strategies (SQLAlchemy)](../../../sqlalchemy/modules/06-loading-strategies/overview.en.md)

## Sources

- [PostgreSQL: prepared statements](https://www.postgresql.org/docs/17/sql-prepare.html)
- [pg_stat_statements](https://www.postgresql.org/docs/17/pgstatstatements.html)
- [PgConnectOptions](https://docs.rs/sqlx/0.9.1/sqlx/postgres/struct.PgConnectOptions.html)
