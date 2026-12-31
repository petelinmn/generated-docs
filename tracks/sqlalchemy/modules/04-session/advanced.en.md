---
title: "04 · The session: advanced"
lang: en
track: sqlalchemy
kind: module
doc: advanced
slug: 04-session
part: 1
tags: [sqlalchemy, session, unit-of-work, identity-map, transactions]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 04 · The session: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## Stale data and `expire_on_commit`

```python
from sqlalchemy import update
from sqlalchemy.orm import Session
from sqlalchemy.orm.exc import DetachedInstanceError

from db import Product, engine, reset

reset()
with Session(engine) as session, session.begin():
    session.add(Product(name="Sencha", stock=5))

with Session(engine) as session:
    product = session.get(Product, 1)
    session.execute(
        update(Product).values(stock=Product.stock - 2),
        execution_options={"synchronize_session": False},
    )
    print("stale:", product.stock)
    session.refresh(product)
    print("refreshed:", product.stock)

with Session(engine) as session:
    product = session.get(Product, 1)
    session.commit()
try:
    print(product.stock)
except DetachedInstanceError:
    print("DetachedInstanceError")

with Session(engine, expire_on_commit=False) as session:
    product = session.get(Product, 1)
    session.commit()
print("kept:", product.stock)
```

```bash
python expire.py
```

```text
    SQL: INSERT ('Sencha', 5)
    SQL: SELECT (1,)
    SQL: UPDATE (2,)
stale: 5
    SQL: SELECT (1,)
refreshed: 3
    SQL: SELECT (1,)
DetachedInstanceError
    SQL: SELECT (1,)
kept: 5
```

- A bulk `update` with synchronisation turned off bypassed the object: memory holds the old value until `refresh` is called.
- A detached object with expired attributes cannot load them: `DetachedInstanceError`.
- `expire_on_commit=False` keeps the values after `commit` — they may differ from the database.

By default the ORM itself tries to synchronise objects on `update` and `delete` through the session.

## `merge` and savepoints

```python
from sqlalchemy import select
from sqlalchemy.exc import IntegrityError
from sqlalchemy.orm import Session

from db import Product, engine, reset

reset()
with Session(engine) as session, session.begin():
    session.add(Product(name="Sencha", stock=5))

incoming = Product(id=1, name="Sencha", stock=50)
with Session(engine) as session, session.begin():
    managed = session.merge(incoming)
    print("merge returns another object:", managed is not incoming)

with Session(engine) as session, session.begin():
    for name in ("Assam", "Sencha", "Puer"):
        try:
            with session.begin_nested():
                session.add(Product(name=name))
        except IntegrityError:
            print("skipped", name)

with Session(engine) as session:
    print(session.scalars(select(Product.name)).all())
```

```bash
python merge.py
```

```text
    SQL: INSERT ('Sencha', 5)
    SQL: SELECT (1,)
merge returns another object: True
    SQL: UPDATE (50, 1)
    SQL: SAVEPOINT ()
    SQL: INSERT ('Assam', 0)
    SQL: RELEASE ()
    SQL: SAVEPOINT ()
    SQL: INSERT ('Sencha', 0)
    SQL: ROLLBACK ()
skipped Sencha
    SQL: SAVEPOINT ()
    SQL: INSERT ('Puer', 0)
    SQL: RELEASE ()
    SQL: SELECT ()
['Assam', 'Puer', 'Sencha']
```

- `merge` copies the state of an outside object into an object of this session and returns **that one**: if the row exists you get an `UPDATE`, otherwise an `INSERT`.
- `begin_nested` creates a **savepoint** — a rollback point inside a transaction: an error on one row does not cancel the others.

For SQLite this needs the `connect_args={"autocommit": False}` from `db.py`: in the older mode of the `sqlite3` driver a transaction is not opened before every statement, and savepoints misbehave.

## Related materials

- [ORM mapping](../03-orm-mapping/overview.en.md)
- [Relationships](../05-relationships/overview.en.md)
- [Change tracking in EF Core](../../../entity-framework-core/modules/08-change-tracking/overview.en.md)

## Sources

- [Refreshing / expiring](https://docs.sqlalchemy.org/en/21/orm/session_state_management.html#refreshing-expiring)
- [Merging](https://docs.sqlalchemy.org/en/21/orm/session_state_management.html#merging)
- [SQLite: savepoints and transactional DDL](https://docs.sqlalchemy.org/en/21/dialects/sqlite.html#serializable-isolation-savepoints-transactional-ddl)
