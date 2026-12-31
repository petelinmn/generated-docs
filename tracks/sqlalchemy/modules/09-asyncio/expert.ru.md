---
title: "09 · Асинхронный доступ: экспертная теория"
lang: ru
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

# 09 · Асинхронный доступ: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Как это устроено

ORM написан обычными функциями. Чтобы не переписывать его, SQLAlchemy запускает их в **greenlet** — лёгком стеке, который можно приостановить изнутри обычной функции. `await session.execute()` создаёт такой стек; драйвер, дойдя до сети, отдаёт управление циклу событий, а потом стек продолжается. Обращение к `order.lines` происходит вне greenlet, приостанавливать нечего — отсюда `MissingGreenlet`.

## Отмена и таймаут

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

`asyncio.timeout` прервал ожидание, драйвер отменил запрос на сервере, соединение не осталось испорченным: пул из одного места работает дальше. Дополнительная защита — `statement_timeout` на стороне базы: он сработает, даже если приложение погибло.

## Драйверы

| Драйвер | Адрес | Особенности |
|---|---|---|
| `asyncpg` | `postgresql+asyncpg` | быстрый; подготовленные запросы мешают PgBouncer |
| `psycopg` 3 | `postgresql+psycopg` | один драйвер для обоих режимов; в Windows нужен `SelectorEventLoop` |
| `aiosqlite` | `sqlite+aiosqlite` | потоки внутри, для тестов |
| `asyncmy`, `aiomysql` | `mysql+asyncmy` | MySQL |

## Справочник

| Обычная сессия | Асинхронная |
|---|---|
| `session.scalars(q)` | `await session.scalars(q)` |
| `session.get(M, 1)` | `await session.get(M, 1)` |
| `session.add(o)` | `session.add(o)` |
| `session.delete(o)` | `await session.delete(o)` |
| `session.commit()` | `await session.commit()` |
| `order.lines` | `await order.awaitable_attrs.lines` |
| `create_all(engine)` | `await connection.run_sync(create_all)` |
| события `Session` | на `session.sync_session` |

## Подвохи

- `session.delete` требует `await`: он может загрузить связи для каскада.
- Сессия, закрытая до сериализации ответа, оставляет объекты без возможности догрузки.
- Один `engine` на несколько циклов событий ломается: соединения привязаны к циклу. В тестах помогает `NullPool`.
- `async_scoped_session` требует `remove()`, иначе сессии копятся.
- `lazy="raise"` на связях находит забытую загрузку и в синхронных тестах.
- С PgBouncer в режиме транзакций для `asyncpg` отключают кэш подготовленных запросов.

## Вопросы с собеседований

<details>
<summary>Почему `order.lines` падает?</summary>


Ленивая загрузка требует ввода-вывода там, где нет `await`.


</details>

<details>
<summary>Ускоряет ли async запросы?</summary>


Нет, он позволяет обслуживать других во время ожидания.


</details>

<details>
<summary>Можно ли делить `AsyncSession` между задачами?</summary>


Нет: у неё одно соединение и общее состояние.


</details>

<details>
<summary>Зачем `expire_on_commit=False`?</summary>


Иначе после фиксации чтение любого столбца потребует скрытого запроса.


</details>

<details>
<summary>Что делает `run_sync`?</summary>


Выполняет обычную функцию в greenlet, внутри доступна обычная сессия.


</details>

<details>
<summary>Как прочитать миллион строк?</summary>


`stream_scalars` с `yield_per`.


</details>

<details>
<summary>Что такое greenlet?</summary>


Стек, который умеет приостанавливаться изнутри обычной функции.


</details>

<details>
<summary>Когда лучше синхронный код?</summary>


Скрипты, фоновые обработчики, небольшая нагрузка: проще и без ограничений загрузки.


</details>

<details>
<summary>Что будет при отмене задачи посреди запроса?</summary>


Драйвер отменяет запрос или закрывает соединение; транзакция откатывается.


</details>

<details>
<summary>Как выполнять миграции Alembic?</summary>


Шаблон `async` или обычный драйвер только для миграций.


</details>

## Чек-лист code review

- Сессия создаётся на запрос и не передаётся в `gather`.
- Связи загружены явно, на моделях есть `lazy="raise"`.
- Задан `expire_on_commit=False`.
- `engine.dispose()` вызывается при остановке.
- Нет синхронных вызовов базы в `async def`.

## Связанные материалы

- [Сессия](../04-session/overview.ru.md)
- [Стратегии загрузки](../06-loading-strategies/overview.ru.md)
- [База данных в FastAPI](../../../fastapi/modules/07-database/overview.ru.md)
- [asyncio](../../../python/modules/14-asyncio/overview.ru.md)
- [Основы sqlx](../../../rust-databases/modules/01-sqlx-basics/overview.ru.md)

## Источники

- [asyncio: API documentation](https://docs.sqlalchemy.org/en/21/orm/extensions/asyncio.html#engine-api-documentation)
- [Using multiple asyncio event loops](https://docs.sqlalchemy.org/en/21/orm/extensions/asyncio.html#using-multiple-asyncio-event-loops)
