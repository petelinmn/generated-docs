---
title: "04 · The session"
lang: en
track: sqlalchemy
kind: module
doc: overview
slug: 04-session
part: 1
levels: [1, 2, 3, 4]
tags: [sqlalchemy, session, unit-of-work, identity-map, transactions]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 04 · The session

🌐 [Русский](overview.ru.md) · **English**

> The session is the ORM's workspace: it tracks objects, accumulates changes and writes them in one transaction.

## In short

The module covers object states, the difference between `flush` and `commit`, the identity map, rollback and attribute expiration.

## Key ideas

- Object changes accumulate and are written at `flush` — this is the unit of work.
- `commit` does a `flush` and commits the transaction.
- In one session one row is one object.
- After a `flush` error a `rollback` is needed.
- After `commit` attributes are read from the database again.

## Minimal example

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

## When to use it and when not

| Task | Tool |
|---|---|
| Work with objects and rules | the ORM session |
| A bulk change of many rows | `update` and `delete` with a condition |
| A read-only report | `select` of columns, Core will do |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | object states, `flush`, `commit`, `rollback` |
| [2. Advanced](advanced.en.md) | the identity map, attribute expiration, `merge`, savepoints |
| [3. Expert](expert.en.md) | write order, concurrent changes, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn sqlalchemy 04-session level 5` |
| 6. Tests | not created yet — `/learn sqlalchemy 04-session level 6` |

## Related materials

- [ORM mapping](../03-orm-mapping/overview.en.md)
- [Relationships](../05-relationships/overview.en.md)
- [Change tracking in EF Core](../../../entity-framework-core/modules/08-change-tracking/overview.en.md)
- [06 · SeaORM (Rust databases)](../../../rust-databases/modules/06-sea-orm/overview.en.md)
- [07 · The database (FastAPI)](../../../fastapi/modules/07-database/overview.en.md)
- [10 · Testing (SQLAlchemy)](../10-testing/overview.en.md)
- [12 · Concurrency (SQLAlchemy)](../12-concurrency/overview.en.md)
