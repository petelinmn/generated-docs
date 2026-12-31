---
title: "13 · Performance and pooling: expert"
lang: en
track: sqlalchemy
kind: module
doc: expert
slug: 13-performance-and-pooling
part: 3
tags: [sqlalchemy, performance, connection-pool, bulk-insert, caching]
versions: "SQLAlchemy 2.1, psycopg 3.3; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 13 · Performance and pooling: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## The size of the pool

The total of connections: `servers × processes × (pool_size + max_overflow)`. In PostgreSQL each is a separate process, and the limit `max_connections` is 100 by default.

The needed number is estimated with Little's law: `requests per second × the time a connection is taken`. With 200 requests per second and 20 ms of work with the database 4 connections are taken on average. If 40 are needed, a connection is most likely held during an external call.

## Settings

| Parameter | Default | Meaning |
|---|---|---|
| `pool_size` | 5 | permanent connections |
| `max_overflow` | 10 | temporary ones above that |
| `pool_timeout` | 30 s | how long to wait for a free one |
| `pool_recycle` | -1 | the largest age |
| `pool_pre_ping` | `False` | a check before giving out |
| `pool_use_lifo` | `False` | take the last one: extra ones stay idle and are closed |
| `query_cache_size` | 500 | the compilation cache |
| `insertmanyvalues_page_size` | 1000 | rows in one `INSERT` |

| Pool class | When |
|---|---|
| `QueuePool` | the usual case |
| `NullPool` | PgBouncer in front; migrations; tests with asyncio |
| `StaticPool` | one SQLite in memory for all threads |
| `AsyncAdaptedQueuePool` | set by `create_async_engine` itself |

## The order of searching

1. Count the queries per page: N+1 is visible at once.
2. Find the most expensive ones in `pg_stat_statements`.
3. Check the plan: [EXPLAIN](../../../postgresql/modules/09-performance-explain/overview.en.md).
4. Only then profile Python: creating objects, serialization.

## Gotchas

- Connections must not be shared after a `fork`: call `engine.dispose(close=False)` in every process or create its own engine.
- A session takes a connection from the first query to a `commit` or `close`. Serializing a response inside the session makes it longer.
- `expire_on_commit` rereads every object after a commit.
- A bulk insert of dictionaries bypasses relationships and ORM events but applies column `default`s.
- `lambda_stmt` rarely pays off: the ordinary cache is enough.
- `yield_per` is incompatible with `joinedload` of collections, `selectinload` works in portions.

## Interview questions

<details>
<summary>What is a pool for?</summary>


Opening a connection is expensive; a pool reuses ready ones and limits their number.


</details>

<details>
<summary>What is `max_overflow`?</summary>


How many temporary connections may be opened above `pool_size`.


</details>

<details>
<summary>The application reports `QueuePool limit … reached`. What do you do?</summary>


Look for who holds connections for long and not enlarge the pool at once.


</details>

<details>
<summary>How do you insert a million rows fast?</summary>


`COPY`; otherwise an `insert` with a list of dictionaries in portions.


</details>

<details>
<summary>Why are objects more expensive than tuples?</summary>


State, tracking changes, the identity map.


</details>

<details>
<summary>How does the compilation cache work?</summary>


It keeps the SQL text by the structure of a query, values are supplied separately.


</details>

<details>
<summary>What does `pool_pre_ping` do?</summary>


Checks a connection before giving it out and replaces a dead one.


</details>

<details>
<summary>When is `NullPool` needed?</summary>


When PgBouncer manages the pool or the process lives briefly.


</details>

<details>
<summary>How do you calculate the needed pool size?</summary>


Multiply the flow of requests by the time a connection is taken.


</details>

<details>
<summary>Where do you start speeding up?</summary>


From the number of queries, then plans, then Python.


</details>

## Code review checklist

- There are no queries in a loop.
- Only the needed columns are read, there is a `LIMIT`.
- Network calls do not hold a connection.
- The total of connections is below the database limit.
- There are no values glued into SQL text.
- The claim "faster" is confirmed by a measurement.

## Related materials

- [Engine and connections](../01-engine-and-connections/overview.en.md)
- [Loading strategies](../06-loading-strategies/overview.en.md)
- [Performance and EXPLAIN](../../../postgresql/modules/09-performance-explain/overview.en.md)
- [Django ORM performance](../../../django/modules/11-orm-performance/overview.en.md)
- [EF Core performance](../../../entity-framework-core/modules/13-performance/overview.en.md)
- [Database performance in Rust](../../../rust-databases/modules/09-performance/overview.en.md)

## Sources

- [Pool API](https://docs.sqlalchemy.org/en/21/core/pooling.html#api-documentation-available-pool-implementations)
- [Insert many values behaviour](https://docs.sqlalchemy.org/en/21/core/connections.html#insert-many-values-behavior-for-insert-statements)
- [Using pools with multiprocessing](https://docs.sqlalchemy.org/en/21/core/pooling.html#using-connection-pools-with-multiprocessing-or-os-fork)
