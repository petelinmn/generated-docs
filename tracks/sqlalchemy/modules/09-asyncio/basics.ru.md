---
title: "09 · Асинхронный доступ: базовая теория"
lang: ru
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

# 09 · Асинхронный доступ: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [сессия](../04-session/basics.ru.md), [стратегии загрузки](../06-loading-strategies/basics.ru.md), [asyncio](../../../python/modules/14-asyncio/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Веб-сервер на `asyncio` обслуживает сотни клиентов в одном потоке. Обычный запрос к базе остановил бы всех сразу: пока база думает, поток ждёт. К концу модуля читатель умеет:

- подключиться асинхронным драйвером;
- загружать связи так, чтобы не получить ошибку;
- выполнять несколько запросов одновременно.

## Модель: официант и кухня

Официант (**поток**) принял заказ и отдал на кухню (**база**). Плохой официант стоит у окна, пока блюдо готовят. Хороший отходит к другим столам и возвращается по звонку. `await` — момент, когда можно отойти. Если бы кухня звонила без предупреждения при любом взгляде на меню, официант бы запутался; поэтому обращение к базе должно быть явным.

```mermaid
sequenceDiagram
  participant A as task A
  participant L as event loop
  participant D as database
  A->>D: await session.scalars(...)
  Note over L: other tasks work
  D-->>A: rows
```

## Подготовка

```bash
python -m pip install "sqlalchemy[asyncio]" aiosqlite asyncpg
```

Файл `db.py`:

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

- Драйвер указан в адресе: `sqlite+aiosqlite`, `postgresql+asyncpg`.
- `create_all` — обычная функция, поэтому её выполняет `run_sync`.
- `AsyncAttrs` понадобится ниже.

## Чтение и запись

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

Разбор:

- `await` стоит перед каждым обращением к базе; `session.add` в базу не идёт, поэтому `await` ему не нужен.
- `new_session.begin()` фиксирует изменения в конце блока.
- `selectinload` загрузил позиции сразу: обращение к `order.lines` базу не трогает.
- `engine.dispose()` закрывает соединения, пока цикл событий ещё жив.

## Почему ленивая загрузка запрещена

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

- `order.lines` — простое обращение к атрибуту, `await` написать негде. SQLAlchemy не может подождать базу и сообщает `greenlet_spawn has not been called`. С `asyncpg` вы увидите `MissingGreenlet`, с `aiosqlite` он завёрнут в `StatementError`.
- `awaitable_attrs` даёт ту же загрузку явно. Для списка объектов это снова [N+1](../06-loading-strategies/basics.ru.md), там берите `selectinload`.
- После `commit` обычная сессия помечает столбцы устаревшими, и даже имя требует запроса. Поэтому в `db.py` стоит `expire_on_commit=False`.

## Когда использовать

| Критерий | `AsyncSession` | `Session` в потоке | Чистый `asyncpg` |
|---|---|---|---|
| тысячи ожидающих клиентов | да | упирается в пул потоков | да |
| ленивая загрузка | нет | да | нет ORM |
| готовность библиотек | нужны async-версии | любые | свои средства |
| скорость одного запроса | такая же | такая же | выше |

## Попробуйте сами

<details>
<summary>Уберите `await` перед `session.get`.</summary>


Вы получите корутину, а не заказ: `AttributeError: 'coroutine' object has no attribute 'customer'`.


</details>

<details>
<summary>Уберите `selectinload` в первом примере.</summary>


Первое же обращение к `order.lines` даст ошибку `MissingGreenlet`.


</details>

## Ошибки новичка

- ❌ Синхронный `Session` внутри `async def` → ✅ `AsyncSession` или обработчик `def`.
- ❌ Глобальная сессия → ✅ сессия на запрос.
- ❌ Возвращать объект с незагруженной связью → ✅ загружать явно или строить ответ внутри сессии.

## Итоги

- Каждый поход в базу помечен `await`.
- Связи загружаются заранее.
- `expire_on_commit=False` избавляет от скрытых запросов.

**Дальше:** как проверять код с базой, не мешая тестам друг другу, — [модуль 10](../10-testing/overview.ru.md).

## Связанные материалы

- [Сессия](../04-session/overview.ru.md)
- [Стратегии загрузки](../06-loading-strategies/overview.ru.md)
- [База данных в FastAPI](../../../fastapi/modules/07-database/overview.ru.md)
- [asyncio](../../../python/modules/14-asyncio/overview.ru.md)
- [Основы sqlx](../../../rust-databases/modules/01-sqlx-basics/overview.ru.md)

## Источники

- [Asynchronous I/O](https://docs.sqlalchemy.org/en/21/orm/extensions/asyncio.html)
- [Preventing implicit IO](https://docs.sqlalchemy.org/en/21/orm/extensions/asyncio.html#preventing-implicit-io-when-using-asyncsession)
