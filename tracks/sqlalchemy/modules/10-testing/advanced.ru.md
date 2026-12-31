---
title: "10 · Тестирование: продвинутая теория"
lang: ru
track: sqlalchemy
kind: module
doc: advanced
slug: 10-testing
part: 2
tags: [sqlalchemy, testing, pytest, fixtures, transactions, n-plus-one]
versions: "SQLAlchemy 2.1, pytest 9; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 10 · Тестирование: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md), [N+1](../06-loading-strategies/basics.ru.md) · **Время:** ~1 ч

## Число запросов

Приспособление `queries` слушает событие `before_cursor_execute`. Файл `test_queries.py`:

```python
from sqlalchemy import select
from sqlalchemy.orm import joinedload

from shop import Order, Stock


def fill(session):
    session.add_all([Stock(tea=f"tea {n}", count=5) for n in range(5)])
    session.add_all([Order(tea=f"tea {n}", count=1) for n in range(5)])
    session.commit()


def test_report_takes_one_query(session, queries):
    fill(session)
    queries.clear()
    orders = session.scalars(select(Order).options(joinedload(Order.stock))).all()
    assert [order.stock.count for order in orders] == [5] * 5
    assert len(queries) == 1


def test_careless_report(session, queries):
    fill(session)
    queries.clear()
    for order in session.scalars(select(Order)):
        order.stock.count
    assert len(queries) == 1, f"N+1: {len(queries)} queries"
```

```bash
export TEST_DATABASE_URL=postgresql+psycopg://postgres:postgres@127.0.0.1:5432/teas_test
python -m pytest -q test_queries.py | grep -E '^FAILED|passed'
```

```text
FAILED test_queries.py::test_careless_report - AssertionError: N+1: 6 queries
1 failed, 1 passed in 1.05s
```

Второй тест написан так, чтобы упасть: пять заказов дали шесть запросов. Такую проверку ставят на списки и отчёты: N+1 появляется от безобидной правки в шаблоне или схеме ответа.

## Почему не SQLite

```python
from sqlalchemy import CheckConstraint, String, create_engine, select, text
from sqlalchemy.exc import DBAPIError
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, mapped_column


class Base(DeclarativeBase):
    pass


class Tea(Base):
    __tablename__ = "tea_dialect"

    id: Mapped[int] = mapped_column(primary_key=True)
    code: Mapped[str] = mapped_column(String(5))


for url in ("sqlite:///:memory:", "postgresql+psycopg://postgres:postgres@127.0.0.1:5432/teas_test"):
    engine = create_engine(url)
    print("==", engine.dialect.name)
    with engine.connect() as connection, Session(connection) as session:
        Base.metadata.create_all(connection)
        try:
            session.add(Tea(code="a very long code"))
            session.flush()
            print("a long value: accepted")
        except DBAPIError as error:
            print("a long value:", type(error.orig).__name__)
            session.rollback()
            Base.metadata.create_all(connection)
        session.add_all([Tea(code="Oo"), Tea(code="assam")])
        session.flush()
        print("LIKE 'A%':", session.scalars(select(Tea.code).where(Tea.code.like("A%"))).all())
        try:
            print("text = number:", session.scalar(text("SELECT count(*) FROM tea_dialect WHERE code = 5")))
        except DBAPIError as error:
            print("text = number:", type(error.orig).__name__)
```

```text
== sqlite
a long value: accepted
LIKE 'A%': ['a very long code', 'assam']
text = number: 0
== postgresql
a long value: StringDataRightTruncation
LIKE 'A%': []
text = number: UndefinedFunction
```

- SQLite принял строку длиннее объявленной и не различил регистр в `LIKE`.
- Сравнение строки с числом для него допустимо, PostgreSQL отвечает ошибкой.

Нет в SQLite и `FOR UPDATE`, и уровней изоляции PostgreSQL. Зелёные тесты на другой СУБД доказывают меньше, чем кажется.

## Асинхронные тесты

```python
import os

import pytest
from sqlalchemy import func, select
from sqlalchemy.ext.asyncio import AsyncSession, create_async_engine
from sqlalchemy.pool import NullPool

from shop import Base, Stock

pytestmark = pytest.mark.anyio


@pytest.fixture
def anyio_backend():
    return "asyncio"


@pytest.fixture
async def session():
    engine = create_async_engine(os.environ["TEST_ASYNC_URL"], poolclass=NullPool)
    async with engine.connect() as connection:
        outer = await connection.begin()
        await connection.run_sync(Base.metadata.create_all)
        async with AsyncSession(connection, join_transaction_mode="create_savepoint") as session:
            yield session
        await outer.rollback()
    await engine.dispose()


@pytest.mark.parametrize("attempt", [1, 2])
async def test_isolated(session, attempt):
    session.add(Stock(tea="Sencha", count=1))
    await session.commit()
    assert await session.scalar(select(func.count()).select_from(Stock)) == 1
```

```bash
export TEST_ASYNC_URL=postgresql+asyncpg://postgres:postgres@127.0.0.1:5432/teas_test
python -m pytest -q test_async.py
```

```text
..                                                                       [100%]
2 passed in 1.51s
```

Приём тот же: соединение, внешняя транзакция, savepoint. `NullPool` не оставляет соединений, привязанных к циклу событий предыдущего теста. Метка `anyio` работает с установленным пакетом `anyio`.

## Связанные материалы

- [Сессия](../04-session/overview.ru.md)
- [Миграции Alembic](../08-alembic/overview.ru.md)
- [Тестирование FastAPI](../../../fastapi/modules/09-testing/overview.ru.md)
- [Тестирование Django](../../../django/modules/08-testing/overview.ru.md)
- [Тестирование с EF Core](../../../entity-framework-core/modules/14-testing/overview.ru.md)

## Источники

- [Core events](https://docs.sqlalchemy.org/en/21/core/events.html#sqlalchemy.events.ConnectionEvents.before_cursor_execute)
- [AnyIO: testing](https://anyio.readthedocs.io/en/stable/testing.html)
