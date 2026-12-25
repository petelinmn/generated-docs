---
title: "SQLAlchemy: expert"
lang: en
track: postgresql
kind: library
doc: expert
slug: sqlalchemy
part: 2
tags: [sqlalchemy,orm,python,n-plus-one,unit-of-work]
versions: "SQLAlchemy 2.1.9, psycopg 3.3.9, PostgreSQL 17"
status: draft
updated: 2026-12-25
---

# SQLAlchemy: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

`Session` implements the unit of work pattern with an identity map: one row is one object within a session. Changes accumulate and are sent at `flush` (automatically before queries and on `commit`) in dependency order.

```mermaid
stateDiagram-v2
  transient --> pending: add
  pending --> persistent: flush
  persistent --> deleted: delete + flush
  persistent --> detached: close
```

## Reference

| Area | What there is |
|---|---|
| declaration | `DeclarativeBase`, `Mapped`, `mapped_column`, `relationship`, `ForeignKey` |
| queries | `select`, `where`, `join`, `outerjoin`, `group_by`, `having`, `order_by`, `limit`, CTEs, subqueries, window functions |
| results | `scalars`, `scalar`, `one`, `one_or_none`, `first`, `all`, `unique` |
| loading | `lazy`, `selectinload`, `joinedload`, `subqueryload`, `raiseload`, `contains_eager` |
| session | `add`, `delete`, `flush`, `commit`, `rollback`, `begin_nested`, `refresh`, `merge`, `get` |
| locks | `with_for_update(skip_locked=..., nowait=...)` |
| PostgreSQL | `postgresql.insert().on_conflict_do_update/nothing`, `JSONB`, `ARRAY`, `returning` |
| optimistic locking | `version_id_col` |
| async | `sqlalchemy.ext.asyncio`: `create_async_engine`, `AsyncSession` |
| pool | `pool_size`, `max_overflow`, `pool_timeout`, `pool_pre_ping`, `pool_recycle` |

```python
with Session(engine) as s:
    queries.clear()
    book = s.scalars(select(Book).where(Book.title == "B1").with_for_update()).one()
    print(book.title, queries[-1].split()[-2:])
```

```text
B1 ['FOR', 'UPDATE']
```

(`queries` is the list from [advanced theory](advanced.en.md).)

## Versioning, upsert, forbidding lazy loads and async

```python
from sqlalchemy.dialects.postgresql import JSONB, insert as pg_insert
from sqlalchemy.orm import raiseload

class Doc(Base):
    __tablename__ = "docs"
    id: Mapped[int] = mapped_column(primary_key=True)
    slug: Mapped[str] = mapped_column(unique=True)
    meta: Mapped[dict] = mapped_column(JSONB, default=dict)
    version: Mapped[int] = mapped_column(nullable=False)
    __mapper_args__ = {"version_id_col": version}

Doc.__table__.drop(engine, checkfirst=True)
Doc.__table__.create(engine)
with Session(engine) as s, s.begin():
    s.add(Doc(slug="a"))

first, second = Session(engine), Session(engine)
d1 = first.scalars(select(Doc)).one()
d2 = second.scalars(select(Doc)).one()
d1.slug = "b"; first.commit()
d2.slug = "c"
try:
    second.commit()
except Exception as e:
    print(type(e).__name__)
first.close(); second.close()

stmt = pg_insert(Doc).values(slug="b", meta={"n": 1}, version=1)
stmt = stmt.on_conflict_do_update(index_elements=["slug"], set_={"meta": stmt.excluded.meta})
with engine.begin() as c:
    print(c.execute(stmt.returning(Doc.meta)).scalar())

with Session(engine) as s:
    a = s.scalars(select(Author).options(raiseload(Author.books)).limit(1)).one()
    try:
        a.books
    except Exception as e:
        print(type(e).__name__)

import asyncio
from sqlalchemy.ext.asyncio import async_sessionmaker, create_async_engine

async def main():
    aengine = create_async_engine(os.environ["DATABASE_URL"])
    async with async_sessionmaker(aengine)() as s:
        print(await s.scalar(select(func.count()).select_from(Doc)))
    await aengine.dispose()

asyncio.run(main(), loop_factory=asyncio.SelectorEventLoop)
```

```text
StaleDataError
{'n': 1}
InvalidRequestError
1
```

- In 2.1 a `postgresql://` URL without a driver uses psycopg 3; psycopg2 needs `postgresql+psycopg2://`.
- `version_id_col` does not apply to bulk `update()` and `delete()`.
- Async needs the `greenlet` package: `pip install "sqlalchemy[asyncio]"`.

## Gotchas

### commit and a second query

After `commit` inside the same session, `a.name` runs another `SELECT`.

### connect() without commit

The `NoCommit` insert is not saved: 2.x has no implicit commit.

### autoflush

A query can suddenly `INSERT` pending objects and raise a constraint error "on the SELECT line".

### ORM cascades are not database cascades

`cascade="all, delete-orphan"` works when the ORM deletes objects; a bulk `delete()` and other clients never see it. For guarantees use `ON DELETE` in [DDL](../../modules/03-data-modeling-ddl/overview.en.md).

### The async session

Implicit lazy loading fails in async code: load relationships explicitly.

## Trade-offs and alternatives

| Approach | Plus | Minus |
|---|---|---|
| ORM | domain objects, unit of work | hidden queries |
| Core | explicit composable SQL | manual mapping |
| Plain [psycopg](../psycopg/overview.en.md) | little magic | everything by hand |

## Interview questions

**1. Core versus ORM?**

<details><summary>Answer</summary>

Core builds and runs SQL; the ORM on top maps objects and keeps a unit of work.

</details>

**2. What is the identity map?**

<details><summary>Answer</summary>

The session's object cache by primary key.

</details>

**3. `flush` versus `commit`?**

<details><summary>Answer</summary>

`flush` sends SQL inside the transaction, `commit` makes it permanent.

</details>

**4. What is N+1 and how do you find it?**

<details><summary>Answer</summary>

A query per object; check the query log (`echo=True`) or count, and `raiseload` forbids lazy loading.

</details>

**5. `selectinload` versus `joinedload`?**

<details><summary>Answer</summary>

A separate `IN` query versus one `JOIN` query.

</details>

**6. Why `DetachedInstanceError`?**

<details><summary>Answer</summary>

A load is needed and the object is no longer in a session.

</details>

**7. Trick: you changed an object and closed the session without `commit`. What is in the database?**

<details><summary>Answer</summary>

Nothing changed.

</details>

**8. Is a session thread-safe?**

<details><summary>Answer</summary>

No: one session per thread or task.

</details>

**9. How do you do optimistic locking?**

<details><summary>Answer</summary>

`version_id_col`: the `UPDATE` checks the version.

</details>

**10. Why `pool_pre_ping`?**

<details><summary>Answer</summary>

Test a connection before handing it out and replace a dead one.

</details>

## Code review checklist

- Every relationship read in a loop has a chosen loading strategy.
- A session lives no longer than a request and is not shared between threads or tasks.
- ORM objects do not leave the session unloaded.
- Constraints exist in the database, not only ORM cascades and checks.
- Values in `text()` are passed as parameters.

## Cheat sheet

- `with Session(engine) as s, s.begin()`.
- `select(...).options(selectinload(...))`.
- After an error, `rollback`.

## Related materials

- [Schema migrations](../../recipes/schema-migrations/overview.en.md)
- [DDL and constraints](../../modules/03-data-modeling-ddl/overview.en.md)

## Sources

- [State Management](https://docs.sqlalchemy.org/en/21/orm/session_state_management.html)
- [Cascades](https://docs.sqlalchemy.org/en/21/orm/cascades.html)
- [Asynchronous I/O](https://docs.sqlalchemy.org/en/21/orm/extensions/asyncio.html)
- [Connection Pooling](https://docs.sqlalchemy.org/en/21/core/pooling.html)
