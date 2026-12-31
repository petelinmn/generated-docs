---
title: "09 · Asynchronous access: expert"
lang: en
track: sqlalchemy
kind: module
doc: expert
slug: 09-asyncio
part: 2
tags: [sqlalchemy, asyncio, async-await, asyncpg, streaming]
versions: "SQLAlchemy 2.1, asyncpg 0.31, aiosqlite; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 09 · Asynchronous access: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## How it works

The ORM is written with ordinary functions. To avoid rewriting it SQLAlchemy runs them in a **greenlet**, a light stack that can be suspended from inside an ordinary function. `await session.execute()` creates such a stack; the driver, having reached the network, gives control to the event loop, and then the stack goes on. Accessing `order.lines` happens outside a greenlet, there is nothing to suspend, hence `MissingGreenlet`.

## Cancellation and a timeout

```python
import asyncio

from sqlalchemy import text
from sqlalchemy.ext.asyncio import create_async_engine

engine = create_async_engine("postgresql+asyncpg://postgres:postgres@127.0.0.1:5432/postgres", pool_size=1, max_overflow=0)


async def main():
    try:
        async with asyncio.timeout(0.2), engine.connect() as connection:
            await connection.execute(text("SELECT pg_sleep(10)"))
    except TimeoutError:
        print("cancelled in 0.2 s")
    async with engine.connect() as connection:
        print("the pool works:", await connection.scalar(text("SELECT 1")))
        active = "SELECT count(*) FROM pg_stat_activity WHERE query LIKE '%pg_sleep(10)%' AND pid <> pg_backend_pid()"
        print("abandoned queries on the server:", await connection.scalar(text(active)))
    await engine.dispose()


asyncio.run(main())
```

```text
cancelled in 0.2 s
the pool works: 1
abandoned queries on the server: 0
```

`asyncio.timeout` interrupted the wait, the driver cancelled the query on the server, the connection was not left broken: a pool of one place works on. An additional protection is `statement_timeout` on the database side: it fires even if the application died.

## Drivers

| Driver | Address | Features |
|---|---|---|
| `asyncpg` | `postgresql+asyncpg` | fast; prepared statements get in PgBouncer's way |
| `psycopg` 3 | `postgresql+psycopg` | one driver for both modes; needs `SelectorEventLoop` on Windows |
| `aiosqlite` | `sqlite+aiosqlite` | threads inside, for tests |
| `asyncmy`, `aiomysql` | `mysql+asyncmy` | MySQL |

## Reference

| Ordinary session | Asynchronous |
|---|---|
| `session.scalars(q)` | `await session.scalars(q)` |
| `session.get(M, 1)` | `await session.get(M, 1)` |
| `session.add(o)` | `session.add(o)` |
| `session.delete(o)` | `await session.delete(o)` |
| `session.commit()` | `await session.commit()` |
| `order.lines` | `await order.awaitable_attrs.lines` |
| `create_all(engine)` | `await connection.run_sync(create_all)` |
| `Session` events | on `session.sync_session` |

## Gotchas

- `session.delete` needs `await`: it may load relationships for a cascade.
- A session closed before the response is serialized leaves objects unable to load more.
- One `engine` for several event loops breaks: connections are bound to a loop. In tests `NullPool` helps.
- `async_scoped_session` needs `remove()`, otherwise sessions pile up.
- `lazy="raise"` on relationships finds forgotten loading in synchronous tests too.
- With PgBouncer in transaction mode the prepared statement cache is turned off for `asyncpg`.

## Interview questions

<details>
<summary>Why does `order.lines` fail?</summary>


Lazy loading needs input-output where there is no `await`.


</details>

<details>
<summary>Does async speed queries up?</summary>


No, it allows serving others during the wait.


</details>

<details>
<summary>Can an `AsyncSession` be shared between tasks?</summary>


No: it has one connection and shared state.


</details>

<details>
<summary>What is `expire_on_commit=False` for?</summary>


Otherwise after a commit reading any column needs a hidden query.


</details>

<details>
<summary>What does `run_sync` do?</summary>


Runs an ordinary function in a greenlet, an ordinary session is available inside.


</details>

<details>
<summary>How do you read a million rows?</summary>


`stream_scalars` with `yield_per`.


</details>

<details>
<summary>What is a greenlet?</summary>


A stack that can be suspended from inside an ordinary function.


</details>

<details>
<summary>When is synchronous code better?</summary>


Scripts, background workers, a small load: simpler and without the loading limits.


</details>

<details>
<summary>What happens when a task is cancelled in the middle of a query?</summary>


The driver cancels the query or closes the connection; the transaction is rolled back.


</details>

<details>
<summary>How do you run Alembic migrations?</summary>


The `async` template or an ordinary driver only for migrations.


</details>

## Code review checklist

- A session is created per request and not passed into `gather`.
- Relationships are loaded explicitly, models have `lazy="raise"`.
- `expire_on_commit=False` is set.
- `engine.dispose()` is called at the stop.
- There are no synchronous database calls in `async def`.

## Related materials

- [The session](../04-session/overview.en.md)
- [Loading strategies](../06-loading-strategies/overview.en.md)
- [Databases in FastAPI](../../../fastapi/modules/07-database/overview.en.md)
- [asyncio](../../../python/modules/14-asyncio/overview.en.md)
- [sqlx basics](../../../rust-databases/modules/01-sqlx-basics/overview.en.md)

## Sources

- [asyncio: API documentation](https://docs.sqlalchemy.org/en/21/orm/extensions/asyncio.html#engine-api-documentation)
- [Using multiple asyncio event loops](https://docs.sqlalchemy.org/en/21/orm/extensions/asyncio.html#using-multiple-asyncio-event-loops)
