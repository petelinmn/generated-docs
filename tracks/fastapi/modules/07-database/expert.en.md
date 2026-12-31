---
title: "07 · The database: expert"
lang: en
track: fastapi
kind: module
doc: expert
slug: 07-database
part: 2
tags: [fastapi, sqlalchemy, database-session, transactions, connection-pool]
versions: "FastAPI 0.170, SQLAlchemy 2.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 07 · The database: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~40 min

## The pool and threads

Synchronous handlers run in a pool of 40 threads, while the SQLAlchemy connection pool is by default 5 plus 10 temporary ones. With an influx, 25 handlers wait for a connection and after 30 seconds get a `TimeoutError`.

| Parameter | Default | Meaning |
|---|---|---|
| `pool_size` | 5 | permanent connections |
| `max_overflow` | 10 | temporary ones above them |
| `pool_timeout` | 30 s | how long to wait |
| `pool_pre_ping` | off | check a connection before giving it out |
| `pool_recycle` | −1 | replace an old connection |

A connection is busy from the first query until the commit or closing the session. So a long external call in the middle of a transaction holds both a connection and locks. The total of connections: processes × (`pool_size` + `max_overflow`).

An influx can be stopped before the pool: `Depends(get_session, max_concurrency=15)` does not let the sixteenth request in until one of the first finishes, and waiting takes no thread. The limit acts within one process.

## Where to keep queries

| Approach | When |
|---|---|
| a query in the handler | a small service |
| functions `create_tea(db, data)` | shared logic, tests without HTTP |
| a repository and a unit of work | a complex domain |

An extra layer that only retells `session.get` gives no benefit.

## Migrations

`create_all` creates missing tables but does not change existing ones. [Alembic](../../../sqlalchemy/modules/08-alembic/overview.en.md) serves that. Migrations are run once at a release and not in `lifespan`: with several processes they would run at the same time.

## Gotchas

- In-memory SQLite without `StaticPool` gives every thread an **empty** database.
- An ORM object cannot be kept in a cache or passed to a background task: the session is closed. Pass the `id`.
- `Tea(**data.model_dump())` with extra schema fields is a way to write `is_admin`: list the fields of the input schema strictly.
- A partial change needs `model_dump(exclude_unset=True)`, otherwise the omitted fields are reset.
- A `response_model` with an ORM object validates the data again: noticeable on large lists.
- After an `IntegrityError` a session demands `rollback()`, otherwise the next query fails.

## Interview questions

<details>
<summary>Why a session per request?</summary>


It keeps state and is not meant for simultaneous use.


</details>

<details>
<summary>How does an engine differ from a session?</summary>


The engine is a connection pool for the whole application, a session is a unit of work.


</details>

<details>
<summary>Why separate schemas and models?</summary>


Less leaves than is stored; the API format changes independently of the tables.


</details>

<details>
<summary>`def` or `async def` for a database?</summary>


`def` with a synchronous driver, `async def` only with an asynchronous one.


</details>

<details>
<summary>Where to commit a transaction?</summary>


In the handler or a service, before the response.


</details>

<details>
<summary>Why is uniqueness not checked with a query beforehand?</summary>


Two requests pass the check at the same time; the database constraint decides.


</details>

<details>
<summary>Why `expire_on_commit=False`?</summary>


In asynchronous code a field cannot be implicitly reread after a commit.


</details>

<details>
<summary>Where does N+1 come from after `return`?</summary>


The response schema reads lazy relationships.


</details>

<details>
<summary>How to choose the pool size?</summary>


By the number of processes and the database limit, checking the time of waiting for a connection.


</details>

<details>
<summary>When is a repository needed?</summary>


When the logic is complex and is tested without a database; otherwise functions are enough.


</details>

## Code review checklist

- The session comes from a dependency and is not stored.
- The commit happens before the response.
- Relationships are loaded explicitly.
- Conflicts are turned into `409`.
- External calls are moved out of the transaction.

## Related materials

- [Dependency injection](../04-dependencies/overview.en.md)
- [Asynchrony and concurrency](../06-async-and-concurrency/overview.en.md)
- [The SQLAlchemy session](../../../sqlalchemy/modules/04-session/overview.en.md)
- [Loading strategies](../../../sqlalchemy/modules/06-loading-strategies/overview.en.md)

## Sources

- [SQLAlchemy: connection pooling](https://docs.sqlalchemy.org/en/21/core/pooling.html)
- [FastAPI: body updates](https://fastapi.tiangolo.com/tutorial/body-updates/)
