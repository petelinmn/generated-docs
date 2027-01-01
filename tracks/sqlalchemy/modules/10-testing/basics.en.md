---
title: "10 · Testing: basics"
lang: en
track: sqlalchemy
kind: module
doc: basics
slug: 10-testing
part: 2
tags: [sqlalchemy, testing, pytest, fixtures, transactions, n-plus-one]
versions: "SQLAlchemy 2.1, pytest 9; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 10 · Testing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [the session](../04-session/basics.en.md), [testing in Python](../../../python/modules/12-testing-pytest/basics.en.md) · **Time:** ~1 h

## What this module is about

Code that writes to a database is hard to check twice: the first test left an order, the second counts rows and finds an extra one. Tables can be recreated every time, but a hundred tests become minutes of waiting. By the end of the module the reader can:

- connect tests to a real database;
- cancel everything a test did, including a `commit`;
- check the constraints of the database.

## Model: a draft in pencil

A test writes in pencil over a printed form, and at the end everything is erased. The form (the tables) is printed once. The eraser is the rollback of the **outer transaction**. The difficulty is that the code under test itself says "done" (`commit`). So it is given an inner draft, a **savepoint**: it commits that, and the outer transaction stays open.

```mermaid
flowchart TB
  subgraph O[outer transaction]
    S1[savepoint 1: test data] --> C[place_order: commit] --> S2[savepoint 2: checks]
  end
  O --> R[rollback: nothing is left]
```

## Setup

A separate empty database is needed. In a project it is usually provided by a container:

```bash
docker run --rm -d --name teas-test -e POSTGRES_PASSWORD=postgres -e POSTGRES_DB=teas_test \
  -p 127.0.0.1:5432:5432 postgres:17-alpine
python -m pip install pytest sqlalchemy "psycopg[binary]"
```

> ⚠️ Verify: the container was not run; the output below was obtained on an installed PostgreSQL 17.

The code under test, `shop.py`:

```python
from sqlalchemy import CheckConstraint, ForeignKey, select
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, mapped_column, relationship


class Base(DeclarativeBase):
    pass


class Stock(Base):
    __tablename__ = "stock"
    __table_args__ = (CheckConstraint("count >= 0", name="ck_stock_count"),)

    tea: Mapped[str] = mapped_column(primary_key=True)
    count: Mapped[int]


class Order(Base):
    __tablename__ = "orders"

    id: Mapped[int] = mapped_column(primary_key=True)
    tea: Mapped[str] = mapped_column(ForeignKey("stock.tea"))
    count: Mapped[int]
    stock: Mapped[Stock] = relationship()


class OutOfStock(Exception):
    pass


def place_order(session: Session, tea: str, count: int) -> Order:
    stock = session.get(Stock, tea, with_for_update=True)
    if stock is None or stock.count < count:
        raise OutOfStock(tea)
    stock.count -= count
    order = Order(tea=tea, count=count)
    session.add(order)
    session.commit()  # the code under test commits by itself
    return order


def popular(session: Session) -> list[str]:
    return list(session.scalars(select(Order.tea).distinct().order_by(Order.tea)))
```

## Fixtures

The file `conftest.py`:

```python
import os

import pytest
from sqlalchemy import create_engine, event
from sqlalchemy.orm import Session

from shop import Base, Stock


@pytest.fixture(scope="session")
def engine():
    engine = create_engine(os.environ["TEST_DATABASE_URL"])
    Base.metadata.drop_all(engine)
    Base.metadata.create_all(engine)  # in a project: the migrations
    yield engine
    engine.dispose()


@pytest.fixture
def session(engine):
    with engine.connect() as connection:
        outer = connection.begin()
        with Session(connection, join_transaction_mode="create_savepoint") as session:
            session.add(Stock(tea="Sencha", count=10))
            session.flush()
            yield session
        outer.rollback()  # everything the test did disappears


@pytest.fixture
def queries(engine):
    seen = []

    def record(conn, cursor, statement, *args):
        if not statement.startswith("SAVEPOINT"):
            seen.append(statement)

    event.listen(engine, "before_cursor_execute", record)
    yield seen
    event.remove(engine, "before_cursor_execute", record)
```

Walkthrough:

- `engine` is created once for the whole run, together with the tables.
- `session` opens a connection and a transaction, then builds a session on top of this connection.
- `join_transaction_mode="create_savepoint"` turns a `commit` inside the code into committing a savepoint.
- `outer.rollback()` erases everything.
- `queries` records queries, it will be needed later.

## Tests

```python
import pytest
from sqlalchemy import func, select
from sqlalchemy.exc import IntegrityError

from shop import Order, OutOfStock, Stock, place_order, popular


def test_order_reduces_the_stock(session):
    order = place_order(session, "Sencha", 3)

    assert order.id is not None
    assert session.get(Stock, "Sencha").count == 7


def test_previous_test_left_nothing(session):
    assert session.scalar(select(func.count()).select_from(Order)) == 0
    assert session.get(Stock, "Sencha").count == 10


def test_not_enough_tea(session):
    with pytest.raises(OutOfStock):
        place_order(session, "Sencha", 11)
    assert popular(session) == []


def test_database_protects_the_count(session):
    session.get(Stock, "Sencha").count = -1
    with pytest.raises(IntegrityError, match="ck_stock_count"):
        session.commit()
```

```bash
export TEST_DATABASE_URL=postgresql+psycopg://postgres:postgres@127.0.0.1:5432/teas_test
python -m pytest -q test_shop.py
```

```text
....                                                                     [100%]
4 passed in 0.78s
```

- The second test proves isolation: the order of the first test is not there, although `place_order` called `commit`.
- The last test checks the database and not the code: a negative remainder is impossible even if the code is wrong.

> ⚠️ `drop_all` deletes tables. The address is taken from a separate variable `TEST_DATABASE_URL` so as not to hit the production database.

## When to use

| Way | Speed | Similar to production |
|---|---|---|
| rolling a transaction back | high | yes, except for a real `commit` |
| `TRUNCATE` after a test | medium | yes |
| recreating tables | low | yes |
| SQLite instead of PostgreSQL | high | no |
| a stub of the session | high | no |

## Try it yourself

<details>
<summary>Remove `join_transaction_mode`.</summary>


The default is `conditional_savepoint`: since no savepoint is open outside, `commit` does not commit the outer transaction, but a `rollback` inside the code rolls it back too, together with the test's data.


</details>

<details>
<summary>Run only the second test: `pytest -k previous`.</summary>


It passes: the order of tests does not matter.


</details>

## Beginner mistakes

- ❌ Tests in the production database → ✅ a separate database and a separate variable.
- ❌ A test relies on the data of the previous one → ✅ each prepares its own.
- ❌ A stub of `session.query` → ✅ a real database: a stub does not check the query.

## Summary

- Tables are created once, data lives until the end of a test.
- A savepoint lets the `commit` of the code under test through.
- The constraints of the database are checked too.

**Next:** models more complex than tables: inheritance, custom types, computed fields: [module 11](../11-inheritance-and-custom-types/overview.en.md).

## Related materials

- [The session](../04-session/overview.en.md)
- [Alembic migrations](../08-alembic/overview.en.md)
- [Testing FastAPI](../../../fastapi/modules/09-testing/overview.en.md)
- [Testing Django](../../../django/modules/08-testing/overview.en.md)
- [Testing with EF Core](../../../entity-framework-core/modules/14-testing/overview.en.md)

## Sources

- [Joining a session into an external transaction](https://docs.sqlalchemy.org/en/21/orm/session_transaction.html#joining-a-session-into-an-external-transaction-such-as-for-test-suites)
- [pytest: fixtures](https://docs.pytest.org/en/stable/how-to/fixtures.html)
