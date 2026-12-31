---
title: "10 · Testing: advanced"
lang: en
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

# 10 · Testing: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md), [N+1](../06-loading-strategies/basics.en.md) · **Time:** ~1 h

## The number of queries

The `queries` fixture listens to the event `before_cursor_execute`. The file `test_queries.py`:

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

The second test is written to fail: five orders gave six queries. Such a check is put on lists and reports: N+1 appears from a harmless edit in a template or a response schema.

## Why not SQLite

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

- SQLite accepted a string longer than declared and ignored the case in `LIKE`.
- Comparing a string with a number is acceptable for it, PostgreSQL answers with an error.

SQLite also has neither `FOR UPDATE` nor the isolation levels of PostgreSQL. Green tests on another DBMS prove less than it seems.

## Asynchronous tests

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

The technique is the same: a connection, an outer transaction, a savepoint. `NullPool` leaves no connections bound to the event loop of the previous test. The `anyio` mark works with the installed package `anyio`.

## Related materials

- [The session](../04-session/overview.en.md)
- [Alembic migrations](../08-alembic/overview.en.md)
- [Testing FastAPI](../../../fastapi/modules/09-testing/overview.en.md)
- [Testing Django](../../../django/modules/08-testing/overview.en.md)
- [Testing with EF Core](../../../entity-framework-core/modules/14-testing/overview.en.md)

## Sources

- [Core events](https://docs.sqlalchemy.org/en/21/core/events.html#sqlalchemy.events.ConnectionEvents.before_cursor_execute)
- [AnyIO: testing](https://anyio.readthedocs.io/en/stable/testing.html)
