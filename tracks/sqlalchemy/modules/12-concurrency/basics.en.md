---
title: "12 · Concurrency: basics"
lang: en
track: sqlalchemy
kind: module
doc: basics
slug: 12-concurrency
part: 3
tags: [sqlalchemy, concurrency, locking, isolation-levels, optimistic-locking, transactions]
versions: "SQLAlchemy 2.1, psycopg 3.3; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 12 · Concurrency: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [the session](../04-session/basics.en.md), [PostgreSQL transactions](../../../postgresql/modules/06-transactions/basics.en.md) · **Time:** ~1 h

## What this module is about

While there is one program, everything is right. But the stall has two sellers, and both opened the card "Sencha: 10". Each sold a pack and wrote "9". Two are sold and one is written off. By the end of the module the reader can:

- see a lost update;
- choose a protection: computing in the database, a lock or a version;
- not hold a lock longer than needed.

## Model: a journal on the counter

- A **lost update**: both copied the number from the journal to a slip and later wrote their own.
- A **pessimistic lock**: one took the journal in their hands, the other waits.
- An **optimistic lock**: nobody holds the journal, but the page has an edition number. When writing, check that the number is the same.
- **Computing in the database**: not "write 9" but "subtract one".

```mermaid
sequenceDiagram
  participant A as seller A
  participant D as count
  participant B as seller B
  A->>D: read 10
  B->>D: read 10
  A->>D: write 9
  B->>D: write 9 (A's sale is lost)
```

## Setup

An empty PostgreSQL database `teas_locks` and `pip install sqlalchemy "psycopg[binary]"` are needed. SQLite does not suit: it lets one writer into the whole database and does not know `FOR UPDATE`.

The file `db.py`:

```python
import threading

from sqlalchemy import create_engine
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, mapped_column

engine = create_engine("postgresql+psycopg://postgres:postgres@127.0.0.1:5432/teas_locks", pool_size=10)


class Base(DeclarativeBase):
    pass


class Stock(Base):
    __tablename__ = "stock"

    tea: Mapped[str] = mapped_column(primary_key=True)
    count: Mapped[int]


class Page(Base):
    __tablename__ = "page"

    id: Mapped[int] = mapped_column(primary_key=True)
    text: Mapped[str]
    version: Mapped[int] = mapped_column()

    __mapper_args__ = {"version_id_col": version}


def prepare(**counts):
    Base.metadata.drop_all(engine)
    Base.metadata.create_all(engine)
    with Session(engine) as session, session.begin():
        session.add_all([Stock(tea=tea, count=count) for tea, count in counts.items()])
        session.add(Page(id=1, text="Sencha"))


def run_together(function, *arguments):
    """Runs the function in one thread per argument and waits for all."""
    threads = [threading.Thread(target=function, args=(a,)) for a in arguments]
    [t.start() for t in threads]
    [t.join() for t in threads]
```

## A lost update and two protections

```python
from threading import Barrier

from sqlalchemy import select, update
from sqlalchemy.orm import Session

from db import Stock, engine, prepare, run_together

both_have_read = Barrier(2)


def careless(_):
    with Session(engine) as session, session.begin():
        stock = session.get(Stock, "Sencha")
        both_have_read.wait()  # both sellers saw the same number
        stock.count -= 1


def locking(_):
    with Session(engine) as session, session.begin():
        stock = session.get(Stock, "Sencha", with_for_update=True)
        stock.count -= 1


def in_database(_):
    with Session(engine) as session, session.begin():
        session.execute(update(Stock).where(Stock.tea == "Sencha").values(count=Stock.count - 1))


for function in (careless, locking, in_database):
    prepare(Sencha=10)
    run_together(function, 1, 2)
    with Session(engine) as session:
        print(f"{function.__name__}: sold 2, left", session.scalar(select(Stock.count)))
```

```bash
python lost.py
```

```text
careless: sold 2, left 9
locking: sold 2, left 8
in_database: sold 2, left 8
```

Walkthrough:

- `careless`: `Barrier` made both read before the write. Each wrote 9.
- `locking`: `SELECT … FOR UPDATE` locked the row. The second waited for the first one's commit and read 9 already.
- `in_database`: `Stock.count - 1` is a SQL expression and not a number. The database took the fresh value itself.

## A version number

An administrator opened a tea's description and edits it for ten minutes. A lock cannot be held all this time. The column `version` helps:

```python
from sqlalchemy.orm import Session
from sqlalchemy.orm.exc import StaleDataError

from db import Page, engine, prepare

prepare()
with Session(engine) as anna, Session(engine) as boris:
    page_a, page_b = anna.get(Page, 1), boris.get(Page, 1)
    page_a.text = "Sencha: a green tea"
    anna.commit()
    page_b.text = "Sencha: from Japan"  # written over an outdated text
    try:
        boris.commit()
    except StaleDataError as error:
        print("StaleDataError:", str(error).split(";")[0])
        boris.rollback()
    page = boris.get(Page, 1)
    print("in the database:", page.text, "| version", page.version)
```

```bash
python version.py
```

```text
StaleDataError: UPDATE statement on table 'page' expected to update 1 row(s)
in the database: Sencha: a green tea | version 2
```

SQLAlchemy added the condition `WHERE version = 1` to the `UPDATE` and increased the number. The second one's version is stale, zero rows were changed, hence `StaleDataError`. Anna's edit is intact, and Boris should be shown the new text and offered to repeat.

## When to use

| Criterion | In the database | `FOR UPDATE` | A version |
|---|---|---|---|
| waiting | short | until the end of the other transaction | none |
| a conflict | impossible | impossible | an error, the code decides |
| between HTTP requests | — | not allowed | allowed |
| frequent conflicts | good | good | many retries |

## Try it yourself

<details>
<summary>Remove `barrier.wait()` from `careless`.</summary>


Sometimes it is 8, sometimes 9: the error becomes random. Such errors are the ones that get into production.


</details>

<details>
<summary>What does `careless` write if the remainder was 1?</summary>


Zero, twice. Two packs are sold, and `CHECK (count >= 0)` noticed nothing.


</details>

## Beginner mistakes

- ❌ "But we have a transaction" → ✅ `READ COMMITTED` does not protect from a lost update.
- ❌ A lock for the time of a request to a payment system → ✅ a short transaction before and after.
- ❌ Catching `StaleDataError` and saving over → ✅ reread and decide again.

## Summary

- A read before a write must be protected.
- Simple changes go right into SQL.
- Short work is `FOR UPDATE`, a long edit is a version.

**Next:** right code must also be fast: [module 13](../13-performance-and-pooling/overview.en.md).

## Related materials

- [The session](../04-session/overview.en.md)
- [Testing](../10-testing/overview.en.md)
- [PostgreSQL transactions](../../../postgresql/modules/06-transactions/overview.en.md)
- [MVCC and VACUUM](../../../postgresql/modules/06a-mvcc-and-vacuum/overview.en.md)
- [Concurrency in EF Core](../../../entity-framework-core/modules/09-concurrency/overview.en.md)

## Sources

- [with_for_update](https://docs.sqlalchemy.org/en/21/core/selectable.html#sqlalchemy.sql.expression.GenerativeSelect.with_for_update)
- [Configuring a version counter](https://docs.sqlalchemy.org/en/21/orm/versioning.html)
