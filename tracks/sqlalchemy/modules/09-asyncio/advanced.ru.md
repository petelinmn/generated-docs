---
title: "09 · Асинхронный доступ: продвинутая теория"
lang: ru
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

# 09 · Асинхронный доступ: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1,5 ч

## Несколько запросов одновременно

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

- Подряд — сумма ожиданий, в трёх сессиях — время самого долгого. Каждая сессия занимает своё соединение.
- Одна сессия на две задачи не ускоряет: у соединения один разговор за раз. Хуже то, что результат зависит от случая. Когда в пуле было свободное соединение, всё прошло, а с пустым пулом вторая задача получила ошибку. Такой код проходит тесты и падает под нагрузкой.

> ⚠️ Три параллельных запроса на один HTTP-запрос втрое быстрее расходуют пул. Часто лучше один `JOIN`.

## Большие выборки и старый код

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

- `scalars` загружает всё в память. `stream_scalars` с `yield_per` держит серверный курсор и отдаёт порции.
- `run_sync` выполняет обычную функцию с обычной `Session`, внутри которой ленивая загрузка снова работает. Так переносят старый код постепенно.

## Связанные материалы

- [Сессия](../04-session/overview.ru.md)
- [Стратегии загрузки](../06-loading-strategies/overview.ru.md)
- [База данных в FastAPI](../../../fastapi/modules/07-database/overview.ru.md)
- [asyncio](../../../python/modules/14-asyncio/overview.ru.md)
- [Основы sqlx](../../../rust-databases/modules/01-sqlx-basics/overview.ru.md)

## Источники

- [Using AsyncSession with concurrent tasks](https://docs.sqlalchemy.org/en/21/orm/extensions/asyncio.html#using-asyncsession-with-concurrent-tasks)
- [Streaming results](https://docs.sqlalchemy.org/en/21/orm/extensions/asyncio.html#synopsis-core)
