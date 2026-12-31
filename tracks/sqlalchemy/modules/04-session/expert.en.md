---
title: "04 · The session: expert"
lang: en
track: sqlalchemy
kind: module
doc: expert
slug: 04-session
part: 1
tags: [sqlalchemy, session, unit-of-work, identity-map, transactions]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 04 · The session: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## What `flush` does

The session builds a dependency graph: parent rows are inserted before child rows and deleted after them. Unchanged objects are skipped; only changed columns get into an `UPDATE`. Similar inserts are combined into batches.

## Concurrent changes

Two sessions read one row and both wrote — the last overwrites the first. A version counter detects this:

```python
from sqlalchemy import create_engine
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, mapped_column
from sqlalchemy.orm.exc import StaleDataError


class Base(DeclarativeBase):
    pass


class Item(Base):
    __tablename__ = "item"

    id: Mapped[int] = mapped_column(primary_key=True)
    stock: Mapped[int]
    version: Mapped[int] = mapped_column()
    __mapper_args__ = {"version_id_col": version}


engine = create_engine("sqlite:///version.db")
Base.metadata.drop_all(engine)
Base.metadata.create_all(engine)
with Session(engine) as session, session.begin():
    session.add(Item(stock=5))

with Session(engine) as anna, Session(engine) as boris:
    first = anna.get(Item, 1)
    second = boris.get(Item, 1)
    first.stock = 4
    anna.commit()
    second.stock = 3
    try:
        boris.commit()
    except StaleDataError:
        print("StaleDataError: the row was changed by someone else")

with Session(engine) as session:
    item = session.get(Item, 1)
    print(item.stock, item.version)
```

```bash
python version.py
```

```text
StaleDataError: the row was changed by someone else
4 2
```

The `UPDATE` contains a condition on the previous version; if 0 rows were changed, `StaleDataError`. Other ways: changing by an SQL expression (`stock = stock - 1`) and the `with_for_update()` lock in databases that support it.

## Gotchas

- `session.query(...)` is the old style; new code uses `select` and `session.scalars`.
- Autoflush may raise `IntegrityError` on the line with a query rather than on `add`; turn it off for a section with `session.no_autoflush`.
- A change inside a value (`obj.tags.append` for a JSON column) is not noticed without `MutableList` or `flag_modified`.
- `session.delete` and cascades work through objects; `delete()` with a condition does not run ORM cascades.
- `AsyncSession` does not allow implicit lazy loading: access to an expired attribute needs `await`, so `expire_on_commit=False` is usually set.

## Interview questions

<details>
<summary>What is a unit of work?</summary>


Accumulating changes and writing them consistently.


</details>

<details>
<summary>`flush` and `commit`?</summary>


SQL without committing; committing with a `flush` first.


</details>

<details>
<summary>What is an identity map?</summary>


One object per primary key in a session.


</details>

<details>
<summary>Why `rollback` after an error?</summary>


The transaction is invalid.


</details>

<details>
<summary>What is autoflush?</summary>


A `flush` before a query.


</details>

<details>
<summary>Where does `DetachedInstanceError` come from?</summary>


Loading an attribute of an object with no session.


</details>

<details>
<summary>`add` and `merge`?</summary>


Attach this object; copy its state into an object of the session.


</details>

<details>
<summary>May a session be shared between threads?</summary>


No.


</details>

<details>
<summary>How to detect a lost update?</summary>


A version counter.


</details>

<details>
<summary>What does `begin_nested` do?</summary>


A savepoint.


</details>

## Code review checklist

- The session is closed (`with`).
- There is one visible transaction boundary.
- No continuing after an error without `rollback`.
- Concurrent changes are protected.
- Detached objects do not trigger loads.

## Related materials

- [ORM mapping](../03-orm-mapping/overview.en.md)
- [Relationships](../05-relationships/overview.en.md)
- [Change tracking in EF Core](../../../entity-framework-core/modules/08-change-tracking/overview.en.md)

## Sources

- [Configuring a version counter](https://docs.sqlalchemy.org/en/21/orm/versioning.html)
- [Flushing](https://docs.sqlalchemy.org/en/21/orm/session_basics.html#flushing)
- [Asyncio ORM](https://docs.sqlalchemy.org/en/21/orm/extensions/asyncio.html)
