---
title: "09 · Asynchronous access: advanced"
lang: en
track: sqlalchemy
kind: module
doc: advanced
slug: 09-asyncio
part: 2
tags: [sqlalchemy, asyncio, async-await, asyncpg, streaming]
versions: "SQLAlchemy 2.1, asyncpg 0.31, aiosqlite; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 09 · Asynchronous access: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1.5 h

## Several queries at once

```python
import asyncio
import time

from sqlalchemy import text
from sqlalchemy.ext.asyncio import AsyncSession, async_sessionmaker, create_async_engine

engine = create_async_engine("postgresql+asyncpg://postgres:postgres@127.0.0.1:5432/postgres", pool_size=5)
new_session = async_sessionmaker(engine)


async def report(session: AsyncSession, number: int) -> int:
    await session.execute(text("SELECT pg_sleep(0.3)"))
    return number


async def own_session(number: int) -> int:
    async with new_session() as session:
        return await report(session, number)


async def main():
    started = time.perf_counter()
    async with new_session() as session:
        for number in range(3):
            await report(session, number)
    print(f"one by one: {time.perf_counter() - started:.1f} s")

    started = time.perf_counter()
    async with asyncio.TaskGroup() as group:
        tasks = [group.create_task(own_session(number)) for number in range(3)]
    print(f"three sessions: {time.perf_counter() - started:.1f} s", [t.result() for t in tasks])

    for title in ("a free connection in the pool", "an empty pool"):
        started = time.perf_counter()
        async with new_session() as session:
            results = await asyncio.gather(*(report(session, n) for n in range(2)), return_exceptions=True)
        outcome = [str(r).split(";")[0] for r in results]
        print(f"one session for two tasks, {title}: {time.perf_counter() - started:.1f} s {outcome}")
        await engine.dispose()


asyncio.run(main())
```

```text
one by one: 1.1 s
three sessions: 0.5 s [0, 1, 2]
one session for two tasks, a free connection in the pool: 0.6 s ['0', '1']
one session for two tasks, an empty pool: 0.4 s ['0', 'This session is provisioning a new connection']
```

- One after another is the sum of the waits, in three sessions it is the time of the longest. Every session takes its own connection.
- One session for two tasks does not speed anything up: a connection has one conversation at a time. Worse, the result depends on chance. When the pool had a free connection, everything passed, and with an empty pool the second task got an error. Such code passes tests and fails under load.

> ⚠️ Three parallel queries per HTTP request use the pool up three times faster. One `JOIN` is often better.

## Large selections and old code

```python
import asyncio

from sqlalchemy import insert, select
from sqlalchemy.orm import Session

from db import Line, Order, engine, new_session, prepare


async def main():
    await prepare()
    async with new_session.begin() as session:
        await session.execute(insert(Line), [{"order_id": 1, "tea": f"tea {n}"} for n in range(10_000)])

    async with new_session() as session:
        result = await session.stream_scalars(select(Line.tea).execution_options(yield_per=1000))
        portions = [len(portion) async for portion in result.partitions()]
        print(len(portions), "portions of", portions[0])

    async with new_session() as session:
        def old_code(sync_session: Session):  # an ordinary session: lazy loading works here
            return [len(order.lines) for order in sync_session.scalars(select(Order).order_by(Order.id))]

        print("run_sync:", await session.run_sync(old_code))
    await engine.dispose()


asyncio.run(main())
```

```bash
python stream.py
```

```text
11 portions of 1000
run_sync: [10002, 1]
```

- `scalars` loads everything into memory. `stream_scalars` with `yield_per` keeps a server cursor and gives portions.
- `run_sync` runs an ordinary function with an ordinary `Session`, inside which lazy loading works again. This is how old code is moved gradually.

## Related materials

- [The session](../04-session/overview.en.md)
- [Loading strategies](../06-loading-strategies/overview.en.md)
- [Databases in FastAPI](../../../fastapi/modules/07-database/overview.en.md)
- [asyncio](../../../python/modules/14-asyncio/overview.en.md)
- [sqlx basics](../../../rust-databases/modules/01-sqlx-basics/overview.en.md)

## Sources

- [Using AsyncSession with concurrent tasks](https://docs.sqlalchemy.org/en/21/orm/extensions/asyncio.html#using-asyncsession-with-concurrent-tasks)
- [Streaming results](https://docs.sqlalchemy.org/en/21/orm/extensions/asyncio.html#synopsis-core)
