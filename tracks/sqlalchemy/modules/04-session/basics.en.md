---
title: "04 · The session: basics"
lang: en
track: sqlalchemy
kind: module
doc: basics
slug: 04-session
part: 1
tags: [sqlalchemy, session, unit-of-work, identity-map, transactions]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 04 · The session: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 03](../03-orm-mapping/basics.en.md), [transactions](../01-engine-and-connections/basics.en.md) · **Time:** ~2 h

## What this module is about

In [module 03](../03-orm-mapping/basics.en.md) "Tea Stall" objects were added to a `Session` and saved with `commit`. Questions follow: when exactly the SQL goes out, why two queries returned one object, what happens to an object after an error. The answers are in how the session works. By the end of the module the reader can:

- tell the state of an object;
- distinguish `flush`, `commit` and `rollback`;
- limit the lifetime of a session properly.

## Model: a draft and a fair copy

A **unit of work** is accumulating changes and then writing them at once. The session is a draft: objects are created, changed and deleted in it, and everything is moved to the database in the right order.

```mermaid
stateDiagram-v2
  [*] --> transient: Product()
  transient --> pending: add
  pending --> persistent: flush
  persistent --> deleted: delete + flush
  persistent --> detached: close
  detached --> persistent: add
```

| State | Meaning |
|---|---|
| transient | an ordinary object, the session does not know it |
| pending | added, there is no row yet |
| persistent | tied to a row and a session |
| deleted | deleted in a not yet committed transaction |
| detached | there is a row, no session |

## Setup

The `db.py` file: the model, the `engine`, printing of the sent SQL and recreation of tables.

```python
from sqlalchemy import create_engine, event, inspect
from sqlalchemy.orm import DeclarativeBase, Mapped, mapped_column


class Base(DeclarativeBase):
    pass


class Product(Base):
    __tablename__ = "product"

    id: Mapped[int] = mapped_column(primary_key=True)
    name: Mapped[str] = mapped_column(unique=True)
    stock: Mapped[int] = mapped_column(default=0)


# autocommit=False makes the sqlite3 driver open real transactions (savepoints need it)
engine = create_engine("sqlite:///shop.db", connect_args={"autocommit": False})


@event.listens_for(engine, "before_cursor_execute")
def show_sql(conn, cursor, statement, parameters, context, executemany):
    if not statement.lstrip().startswith(("PRAGMA", "CREATE", "DROP")):
        print("    SQL:", statement.split()[0], tuple(parameters))


def state(obj) -> str:
    info = inspect(obj)
    return next(s for s in ("transient", "pending", "persistent", "deleted", "detached") if getattr(info, s))


def reset():
    Base.metadata.drop_all(engine)
    Base.metadata.create_all(engine)
```

## From a new object to a record

```python
from sqlalchemy.orm import Session

from db import Product, engine, reset, state

reset()
with Session(engine) as session:
    sencha = Product(name="Sencha", stock=5)
    print("new:", state(sencha), sencha.id)
    session.add(sencha)
    print("added:", state(sencha), sencha.id)
    session.flush()
    print("flushed:", state(sencha), sencha.id)
    session.commit()
    print("committed; reading name")
    print(sencha.name)
    sencha.stock -= 1
    print("changed, dirty:", sencha in session.dirty)
    session.commit()
print("closed:", state(sencha))
```

```bash
python states.py
```

```text
new: transient None
added: pending None
    SQL: INSERT ('Sencha', 5)
flushed: persistent 1
committed; reading name
    SQL: SELECT (1,)
Sencha
changed, dirty: True
    SQL: UPDATE (4, 1)
closed: detached
```

Walkthrough:

- `add` sent no SQL: the object is only queued, there is no `id` yet.
- `flush` executed an `INSERT`, and `id` became known. The transaction is still open: other connections do not see the row.
- `commit` committed the transaction and marked the attributes **expired**: reading `name` caused a `SELECT`.
- The attribute change got into `dirty`; the `UPDATE` went out at `commit`.
- After leaving `with` the object is detached.

A `flush` also runs by itself before a query (**autoflush**), so that the query sees unsaved changes.

## One row, one object

```python
from sqlalchemy import select
from sqlalchemy.orm import Session

from db import Product, engine, reset

reset()
with Session(engine) as session, session.begin():
    session.add_all([Product(name="Sencha", stock=5), Product(name="Assam", stock=2)])

with Session(engine) as session:
    first = session.get(Product, 1)
    second = session.get(Product, 1)
    print("same object:", first is second)
    third = session.scalars(select(Product).where(Product.name == "Sencha")).one()
    print("after query:", third is first)

with Session(engine) as other:
    print("other session:", other.get(Product, 1) is first)
```

```bash
python identity.py
```

```text
    SQL: INSERT ('Sencha', 5)
    SQL: INSERT ('Assam', 2)
    SQL: SELECT (1,)
same object: True
    SQL: SELECT ('Sencha',)
after query: True
    SQL: SELECT (1,)
other session: False
```

The **identity map** is the session's dictionary "primary key → object". The second `get` did not go to the database. The query by name sent a `SELECT` but returned the already known object. So two parts of code in one session will not get two diverging copies. Another session has its own dictionary and its own object.

## Errors and rollback

```python
from sqlalchemy import func, select
from sqlalchemy.exc import IntegrityError, PendingRollbackError
from sqlalchemy.orm import Session

from db import Product, engine, reset

reset()
with Session(engine) as session, session.begin():
    session.add(Product(name="Sencha", stock=5))

with Session(engine) as session:
    session.add(Product(name="Sencha"))
    try:
        session.flush()
    except IntegrityError as error:
        print(type(error).__name__, error.orig)
    try:
        session.get(Product, 1)
    except PendingRollbackError:
        print("PendingRollbackError")
    session.rollback()
    print(session.scalar(select(func.count()).select_from(Product)))

try:
    with Session(engine) as session, session.begin():
        session.add(Product(name="Assam"))
        session.flush()
        raise RuntimeError("payment failed")
except RuntimeError as error:
    print(error)

with Session(engine) as session:
    print(session.scalars(select(Product.name)).all())
```

```bash
python rollback.py
```

```text
    SQL: INSERT ('Sencha', 5)
    SQL: INSERT ('Sencha', 0)
IntegrityError UNIQUE constraint failed: product.name
PendingRollbackError
    SQL: SELECT ()
1
    SQL: INSERT ('Assam', 0)
payment failed
    SQL: SELECT ()
['Sencha']
```

- After a failed `flush` the session refuses to work until `rollback` is called.
- The `with Session(engine) as session, session.begin()` construct commits on success and rolls back on any exception. `Assam` was not saved.

## When to use

The usual rule: **one session per operation** — a web request, a command, a task. A session is not meant to be used from several threads or asyncio tasks at once.

| Approach | Fits | Does not fit |
|---|---|---|
| a session per operation | web, background tasks | — |
| one session for the whole application | — | accumulates objects and old data |
| a Core connection | bulk operations, reports | changes of related objects |

## Try it yourself

<details>
<summary>Call `session.rollback()` before `session.commit()` in `states.py`. Will the product remain?</summary>


No. `flush` wrote the row inside the transaction, and the rollback undid it; the object returns to the transient state.


</details>

<details>
<summary>What does `identity.py` print if `session.expunge_all()` is called between the two `get`?</summary>


`same object: False`: the dictionary is cleared, the second `get` sends a `SELECT` and creates a new object.


</details>

## Beginner mistakes

- ❌ Treating `flush` as saving → ✅ without `commit` there is no data.
- ❌ Catching a `flush` error and going on → ✅ `rollback`.
- ❌ A global session → ✅ a session per operation.
- ❌ `commit` inside every function → ✅ the caller sets the transaction boundary.

## Summary

- The session accumulates changes and writes them at `flush`.
- `commit` commits, `rollback` undoes.
- The identity map gives one object per row within a session.
- After `commit` data is read again.

**Next:** a product belongs to a category, an order consists of lines. How the session handles related objects is [module 05](../05-relationships/overview.en.md).

## Related materials

- [ORM mapping](../03-orm-mapping/overview.en.md)
- [Relationships](../05-relationships/overview.en.md)
- [Change tracking in EF Core](../../../entity-framework-core/modules/08-change-tracking/overview.en.md)

## Sources

- [Session basics](https://docs.sqlalchemy.org/en/21/orm/session_basics.html)
- [Object states](https://docs.sqlalchemy.org/en/21/orm/session_state_management.html)
- [Transactions and connection management](https://docs.sqlalchemy.org/en/21/orm/session_transaction.html)
