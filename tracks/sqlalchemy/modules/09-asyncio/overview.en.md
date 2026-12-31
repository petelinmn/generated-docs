---
title: "09 · Asynchronous access"
lang: en
track: sqlalchemy
kind: module
doc: overview
slug: 09-asyncio
part: 2
levels: [1, 2, 3, 4]
tags: [sqlalchemy, asyncio, async-await, asyncpg, streaming]
versions: "SQLAlchemy 2.1, asyncpg 0.31, aiosqlite; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 09 · Asynchronous access

🌐 [Русский](overview.ru.md) · **English**

> `AsyncSession` is the same session, but every trip to the database is visible: there is an `await` before it. So unnoticed lazy loading is forbidden here.

## In short

The module moves the stall's orders to `asyncio`: a driver, a session, explicit loading of relationships, three queries at once and reading a large table in portions.

## Key ideas

- An asynchronous driver is needed: `asyncpg`, `psycopg`, `aiosqlite`.
- Relationships are loaded in advance: `selectinload` or `awaitable_attrs`.
- `expire_on_commit=False` is the usual setting for async.
- One session, one task.
- Asynchrony does not speed one query up, it frees the thread during the wait.

## Minimal example

The models and the connection are in [the basics](basics.en.md):

```python
import asyncio

from sqlalchemy import select
from sqlalchemy.orm import selectinload

from db import Line, Order, engine, new_session, prepare


async def main():
    await prepare()
    async with new_session() as session:
        statement = select(Order).options(selectinload(Order.lines)).order_by(Order.id)
        for order in await session.scalars(statement):
            print(order.customer, [line.tea for line in order.lines])

    async with new_session.begin() as session:  # commit at the end, rollback on an exception
        order = await session.get(Order, 2)
        order.customer = "Boris I."
        session.add(Line(order_id=1, tea="Oolong"))

    async with new_session() as session:
        print(await session.scalar(select(Order.customer).where(Order.id == 2)))
    await engine.dispose()


asyncio.run(main())
```

## When to use it and when not

| Task | Solution |
|---|---|
| FastAPI, many simultaneous requests | `AsyncSession` |
| a script, a report, migrations | an ordinary `Session` |
| Django | its own ORM |
| heavy computing | processes and not async |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `AsyncSession`, explicit loading, `MissingGreenlet` |
| [2. Advanced](advanced.en.md) | parallel queries, streaming, `run_sync` |
| [3. Expert](expert.en.md) | greenlet, cancellation, drivers, a reference, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn sqlalchemy 09-asyncio level 5` |
| 6. Tests | not created yet — `/learn sqlalchemy 09-asyncio level 6` |

## Related materials

- [The session](../04-session/overview.en.md)
- [Loading strategies](../06-loading-strategies/overview.en.md)
- [Databases in FastAPI](../../../fastapi/modules/07-database/overview.en.md)
- [asyncio](../../../python/modules/14-asyncio/overview.en.md)
- [sqlx basics](../../../rust-databases/modules/01-sqlx-basics/overview.en.md)
