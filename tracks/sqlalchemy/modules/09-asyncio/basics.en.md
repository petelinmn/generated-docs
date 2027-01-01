---
title: "09 · Asynchronous access: basics"
lang: en
track: sqlalchemy
kind: module
doc: basics
slug: 09-asyncio
part: 2
tags: [sqlalchemy, asyncio, async-await, asyncpg, streaming]
versions: "SQLAlchemy 2.1, asyncpg 0.31, aiosqlite; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 09 · Asynchronous access: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [the session](../04-session/basics.en.md), [loading strategies](../06-loading-strategies/basics.en.md), [asyncio](../../../python/modules/14-asyncio/basics.en.md) · **Time:** ~1 h

## What this module is about

A web server on `asyncio` serves hundreds of clients in one thread. An ordinary database query would stop them all at once: while the database thinks, the thread waits. By the end of the module the reader can:

- connect with an asynchronous driver;
- load relationships so as not to get an error;
- run several queries at once.

## Model: a waiter and a kitchen

A waiter (the **thread**) took an order and gave it to the kitchen (the **database**). A bad waiter stands at the window while the dish is cooked. A good one goes to other tables and comes back at the bell. `await` is the moment when it is possible to walk away. If the kitchen could call without warning at every glance at the menu, the waiter would get confused; so a trip to the database must be explicit.

```mermaid
sequenceDiagram
  participant A as task A
  participant L as event loop
  participant D as database
  A->>D: await session.scalars(...)
  Note over L: other tasks work
  D-->>A: rows
```

## Setup

```bash
python -m pip install "sqlalchemy[asyncio]" aiosqlite asyncpg
```

The file `db.py`:

```python
from sqlalchemy import ForeignKey
from sqlalchemy.ext.asyncio import AsyncAttrs, async_sessionmaker, create_async_engine
from sqlalchemy.orm import DeclarativeBase, Mapped, mapped_column, relationship


class Base(AsyncAttrs, DeclarativeBase):
    pass


class Order(Base):
    __tablename__ = "orders"

    id: Mapped[int] = mapped_column(primary_key=True)
    customer: Mapped[str]
    lines: Mapped[list["Line"]] = relationship(cascade="all, delete-orphan")


class Line(Base):
    __tablename__ = "line"

    id: Mapped[int] = mapped_column(primary_key=True)
    order_id: Mapped[int] = mapped_column(ForeignKey("orders.id"))
    tea: Mapped[str]


engine = create_async_engine("sqlite+aiosqlite:///shop.db")
new_session = async_sessionmaker(engine, expire_on_commit=False)


async def prepare():
    async with engine.begin() as connection:
        await connection.run_sync(Base.metadata.drop_all)
        await connection.run_sync(Base.metadata.create_all)
    async with new_session.begin() as session:
        session.add(Order(customer="Anna", lines=[Line(tea="Sencha"), Line(tea="Assam")]))
        session.add(Order(customer="Boris", lines=[Line(tea="Sencha")]))
```

- The driver is given in the address: `sqlite+aiosqlite`, `postgresql+asyncpg`.
- `create_all` is an ordinary function, so `run_sync` runs it.
- `AsyncAttrs` will be needed below.

## Reading and writing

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

```bash
python first.py
```

```text
Anna ['Sencha', 'Assam']
Boris ['Sencha']
Boris I.
```

Walkthrough:

- `await` stands before every trip to the database; `session.add` does not go to the database, so it needs no `await`.
- `new_session.begin()` commits the changes at the end of the block.
- `selectinload` loaded the lines at once: accessing `order.lines` does not touch the database.
- `engine.dispose()` closes the connections while the event loop is still alive.

## Why lazy loading is forbidden

```python
import asyncio

from sqlalchemy.exc import SQLAlchemyError
from sqlalchemy.ext.asyncio import async_sessionmaker

from db import Order, engine, new_session, prepare


async def main():
    await prepare()
    async with new_session() as session:
        order = await session.get(Order, 1)
        try:
            order.lines
        except SQLAlchemyError as error:
            print("lazy loading:", str(error).split(";")[0])
        lines = await order.awaitable_attrs.lines  # an explicit query
        print("awaitable_attrs:", [line.tea for line in lines])

    expiring = async_sessionmaker(engine)  # expire_on_commit=True by default
    async with expiring() as session:
        order = await session.get(Order, 1)
        await session.commit()
        try:
            order.customer
        except SQLAlchemyError:
            print("after a commit even a column is a query")
        await session.refresh(order)
        print("refresh:", order.customer)
    await engine.dispose()


asyncio.run(main())
```

```bash
python lazy.py
```

```text
lazy loading: (sqlalchemy.exc.MissingGreenlet) greenlet_spawn has not been called
awaitable_attrs: ['Sencha', 'Assam']
after a commit even a column is a query
refresh: Anna
<sys>:0: RuntimeWarning: coroutine 'Connection.cursor' was never awaited
RuntimeWarning: Enable tracemalloc to get the object allocation traceback
```

- `order.lines` is a plain attribute access, there is nowhere to write `await`. SQLAlchemy cannot wait for the database and reports `greenlet_spawn has not been called`. With `asyncpg` you see `MissingGreenlet`, with `aiosqlite` it is wrapped into `StatementError`.
- `awaitable_attrs` gives the same loading explicitly. For a list of objects it is [N+1](../06-loading-strategies/basics.en.md) again, use `selectinload` there.
- After a `commit` an ordinary session marks columns as stale, and even the name needs a query. That is why `db.py` has `expire_on_commit=False`.

## When to use

| Criterion | `AsyncSession` | `Session` in a thread | Plain `asyncpg` |
|---|---|---|---|
| thousands of waiting clients | yes | limited by the thread pool | yes |
| lazy loading | no | yes | no ORM |
| libraries | async versions are needed | any | its own tools |
| speed of one query | the same | the same | higher |

## Try it yourself

<details>
<summary>Remove `await` before `session.get`.</summary>


You get a coroutine and not an order: `AttributeError: 'coroutine' object has no attribute 'customer'`.


</details>

<details>
<summary>Remove `selectinload` in the first example.</summary>


The very first access to `order.lines` gives the `MissingGreenlet` error.


</details>

## Beginner mistakes

- ❌ A synchronous `Session` inside `async def` → ✅ `AsyncSession` or a `def` handler.
- ❌ A global session → ✅ a session per request.
- ❌ Returning an object with an unloaded relationship → ✅ load explicitly or build the response inside the session.

## Summary

- Every trip to the database is marked with `await`.
- Relationships are loaded in advance.
- `expire_on_commit=False` removes hidden queries.

**Next:** how to check code with a database without tests disturbing each other: [module 10](../10-testing/overview.en.md).

## Related materials

- [The session](../04-session/overview.en.md)
- [Loading strategies](../06-loading-strategies/overview.en.md)
- [Databases in FastAPI](../../../fastapi/modules/07-database/overview.en.md)
- [asyncio](../../../python/modules/14-asyncio/overview.en.md)
- [sqlx basics](../../../rust-databases/modules/01-sqlx-basics/overview.en.md)

## Sources

- [Asynchronous I/O](https://docs.sqlalchemy.org/en/21/orm/extensions/asyncio.html)
- [Preventing implicit IO](https://docs.sqlalchemy.org/en/21/orm/extensions/asyncio.html#preventing-implicit-io-when-using-asyncsession)
