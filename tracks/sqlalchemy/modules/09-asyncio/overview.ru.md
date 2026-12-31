---
title: "09 · Асинхронный доступ"
lang: ru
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

# 09 · Асинхронный доступ

🌐 **Русский** · [English](overview.en.md)

> `AsyncSession` — та же сессия, но каждый поход в базу виден: перед ним стоит `await`. Поэтому незаметная ленивая загрузка здесь запрещена.

## Коротко

Модуль переносит заказы лавки на `asyncio`: драйвер, сессия, явная загрузка связей, три запроса одновременно и чтение большой таблицы порциями.

## Ключевые идеи

- Нужен асинхронный драйвер: `asyncpg`, `psycopg`, `aiosqlite`.
- Связи загружаются заранее: `selectinload` или `awaitable_attrs`.
- `expire_on_commit=False` — обычная настройка для async.
- Одна сессия — одна задача.
- Асинхронность не ускоряет один запрос, она освобождает поток на время ожидания.

## Минимальный пример

Модели и подключение — в [базовой теории](basics.ru.md):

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

## Когда использовать и когда нет

| Задача | Решение |
|---|---|
| FastAPI, много одновременных запросов | `AsyncSession` |
| скрипт, отчёт, миграции | обычная `Session` |
| Django | свой ORM |
| тяжёлые вычисления | процессы, а не async |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `AsyncSession`, явная загрузка, `MissingGreenlet` |
| [2. Продвинутая теория](advanced.ru.md) | параллельные запросы, потоковое чтение, `run_sync` |
| [3. Экспертная теория](expert.ru.md) | greenlet, отмена, драйверы, справочник, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn sqlalchemy 09-asyncio level 5` |
| 6. Тесты | пока не создан — `/learn sqlalchemy 09-asyncio level 6` |

## Связанные материалы

- [Сессия](../04-session/overview.ru.md)
- [Стратегии загрузки](../06-loading-strategies/overview.ru.md)
- [База данных в FastAPI](../../../fastapi/modules/07-database/overview.ru.md)
- [asyncio](../../../python/modules/14-asyncio/overview.ru.md)
- [Основы sqlx](../../../rust-databases/modules/01-sqlx-basics/overview.ru.md)
