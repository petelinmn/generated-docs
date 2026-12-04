---
title: "Databases: expert"
lang: en
track: python
kind: module
doc: expert
slug: 20-databases
part: 3
tags: [databases,sql,sqlite,sqlalchemy,orm,alembic,migrations,transactions]
versions: "SQLAlchemy 2.1, Alembic 1.20, Python 3.15"
status: draft
updated: 2026-12-04
---

# Databases: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The examples were run on Python 3.15.2, SQLAlchemy 2.1.

## Reference

| `select` construct | Example |
|---|---|
| filter | `.where(User.age > 18, User.name.ilike("a%"))` |
| `IN`, `IS NULL` | `User.id.in_([1, 2])`, `User.name.is_(None)` |
| join | `.join(User.posts)`, `.outerjoin(...)` |
| grouping | `.group_by(...)`, `.having(func.count() > 1)` |
| sorting, pages | `.order_by(User.id.desc()).limit(10).offset(20)` |
| subquery | `select(...).subquery()`, `.scalar_subquery()`, `exists()` |
| CTE | `.cte()` |

| Session method | Purpose |
|---|---|
| `add`, `add_all`, `delete` | change state |
| `flush()` | send SQL without finishing the transaction |
| `commit()`, `rollback()` | finish the transaction |
| `get(Model, pk)` | by key, from the identity map first |
| `execute`, `scalars`, `scalar` | run a query |
| `refresh(obj)`, `expire(obj)` | reload attributes |
| `merge(obj)` | copy the state of a detached object |

| Connection string | Driver |
|---|---|
| `sqlite:///app.db`, `sqlite://` | `sqlite3` |
| `postgresql+psycopg://user:pass@host/db` | psycopg 3 |
| `postgresql+asyncpg://…` | asyncpg (async) |
| `mssql+pyodbc://…` | pyodbc |
| `mysql+pymysql://…` | PyMySQL |

## Internals

### Core and ORM

```python
from sqlalchemy import Column, Integer, MetaData, String, Table, create_engine, insert, select, update

metadata = MetaData()
items = Table("items", metadata, Column("id", Integer, primary_key=True), Column("name", String), Column("qty", Integer))
engine = create_engine("sqlite://")
metadata.create_all(engine)

with engine.begin() as conn:                       # Core: SQL expressions without objects
    conn.execute(insert(items), [{"name": "pen", "qty": 3}, {"name": "cup", "qty": 0}])
    conn.execute(update(items).where(items.c.qty == 0).values(qty=10))
    print(conn.execute(select(items.c.name, items.c.qty).order_by(items.c.name)).all())
```

```text
[('cup', 10), ('pen', 3)]
```

Core is `Table`, expressions and `Connection`; the ORM builds on top of it. For bulk operations and reports Core is simpler and faster, for business logic with objects — the ORM. Both generate SQL for the dialect of a specific DB:

```python
from sqlalchemy import create_engine, select
from sqlalchemy.dialects import postgresql

from models import User

stmt = select(User).where(User.email.ilike("%@x.io")).limit(10)
print(stmt.compile(dialect=postgresql.dialect()))
```

```text
SELECT users.id, users.email, users.name, users.created_at 
FROM users 
WHERE users.email ILIKE %(email_1)s::VARCHAR 
 LIMIT %(param_1)s::INTEGER
```

### The session inside

```python
from sqlalchemy import create_engine, select
from sqlalchemy.orm import Session

from models import Base, User

engine = create_engine("sqlite://")
Base.metadata.create_all(engine)
with Session(engine) as s:
    s.add(User(email="ann@x.io"))
    s.commit()
    a = s.get(User, 1)
    b = s.scalars(select(User).where(User.email == "ann@x.io")).one()
    print(a is b)                                  # identity map: one object per row per session
    a.name = "Ann"
    print(s.dirty)                                 # pending change, not yet flushed
    print(s.scalar(select(User.name).where(User.id == 1)))   # autoflush before the query
```

```text
True
IdentitySet([User(id=1, email='ann@x.io')])
Ann
```

- **Identity map**: within a session one row = one object.
- **Unit of Work**: changes accumulate (`new`, `dirty`, `deleted`) and are written on `flush`, in the right order considering foreign keys.
- **Autoflush**: before a query the session sends the accumulated changes so the query sees them.
- **The engine's connection pool** (`QueuePool` by default for server DBs): `pool_size`, `max_overflow`, `pool_pre_ping`, `pool_recycle`.

### Upsert

```python
from sqlalchemy import create_engine, select
from sqlalchemy.dialects.sqlite import insert
from sqlalchemy.orm import Session

from models import Base, User

engine = create_engine("sqlite://")
Base.metadata.create_all(engine)
with Session(engine) as s:
    for name in ["Ann", "Annie"]:
        stmt = insert(User).values(email="ann@x.io", name=name)
        stmt = stmt.on_conflict_do_update(index_elements=[User.email], set_={"name": stmt.excluded.name})
        s.execute(stmt)
    s.commit()
    print(s.execute(select(User.email, User.name)).all())
```

```text
[('ann@x.io', 'Annie')]
```

`INSERT … ON CONFLICT` is a dialect construct (`sqlalchemy.dialects.postgresql.insert`, `...sqlite.insert`); `excluded` holds the values that were being inserted.

## Gotchas

### expire_on_commit

```python
from sqlalchemy import create_engine
from sqlalchemy.orm import Session

from models import Base, User

engine = create_engine("sqlite://")
Base.metadata.create_all(engine)
with Session(engine) as s:
    user = User(email="ann@x.io")
    s.add(user)
    s.commit()                     # expire_on_commit=True: attributes are reloaded on access
try:
    print(user.email)              # the session is closed: nothing can reload it
except Exception as e:
    print(type(e).__name__)
```

```text
DetachedInstanceError
```

After `commit()` the attributes are marked stale. A closed session cannot reload them → `DetachedInstanceError`. Solutions: `sessionmaker(expire_on_commit=False)`, reading the data before closing, a response model filled inside the session.

### More

- **Changing a mutable JSON field in place** (`obj.data["k"] = 1`) is not tracked without `MutableDict`.
- **`session.query` and `Query`** are the 1.x legacy; 2.x uses `select()` and `session.execute()`.
- **Implicit transactions in `sqlite3` before 3.12** (`isolation_level`) behave differently from what PEP 249 suggests; use `autocommit=False`.
- **SQLite** does not check column types strictly (without `STRICT`) and does not check foreign keys by default (`PRAGMA foreign_keys = ON`).
- **Long transactions** hold locks and pool connections — do not make network calls inside a transaction.

## Trade-offs and alternatives

- **ORM or SQL**: the ORM speeds up CRUD development and protects against injection, but complex queries read better in SQL; SQLAlchemy lets you mix them (`text()`, Core).
- **SQLAlchemy / SQLModel / Django ORM / Tortoise / Peewee**: SQLModel combines SQLAlchemy and Pydantic models; the Django ORM is part of Django.
- **Sync or async access**: async helps in an async web service with high concurrency; in scripts and under CPU load sync is simpler.
- **Alembic migrations or SQL files** (Flyway, sqitch): Alembic is convenient together with SQLAlchemy models, SQL migrations — for DBs shared by several languages.

## Interview questions

<details><summary>1. How do you protect against SQL injection?</summary>

Always pass values as parameters (`?`, `:name`, SQLAlchemy parameters), never put input into the SQL string with f-strings or `%`.

→ [basics](basics.en.md#parameters-and-sql-injection)

</details>

<details><summary>2. What is the DB-API?</summary>

The PEP 249 standard for drivers: `connect`, a cursor, `execute`, `fetchall`, `commit`, `rollback`. It is implemented by `sqlite3`, psycopg, mysqlclient and others.

→ [basics](basics.en.md#sqlite3-and-the-db-api)

</details>

<details><summary>3. How does SQLAlchemy Core differ from the ORM?</summary>

Core is a SQL expression builder working with result rows; the ORM on top of Core maps rows to class objects and tracks changes and relationships (Unit of Work, identity map).

→ [expert](expert.en.md#core-and-orm)

</details>

<details><summary>4. What is the N+1 problem?</summary>

One query for a list and one more query per item with lazy loading of a relationship. The solution is eager loading: `selectinload`, `joinedload`.

→ [advanced](advanced.en.md#relationships-and-the-n1-problem)

</details>

<details><summary>5. What does a SQLAlchemy session do?</summary>

Unit of Work: it accumulates object changes and writes them on `flush`/`commit` in one transaction; the identity map guarantees one object per row within a session.

→ [expert](expert.en.md#the-session-inside)

</details>

<details><summary>6. Why is an object attribute unavailable after `commit` and closing the session?</summary>

By default `expire_on_commit=True`: after a commit attributes are marked stale and reloaded on access, and a closed session cannot do that. Solutions are `expire_on_commit=False` or reading the data before closing.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>7. How do you organize the session in a web application?</summary>

One session per request through a dependency with `yield`; the engine and the `sessionmaker` — one per application.

→ [advanced](advanced.en.md#a-session-per-request)

</details>

<details><summary>8. Why migrations?</summary>

The DB schema changes together with the code: migrations are versioned `upgrade`/`downgrade` scripts that reproducibly bring any DB to the needed version. In Python — Alembic.

→ [advanced](advanced.en.md#alembic-migrations)

</details>

<details><summary>9. Can you rely on Alembic autogenerate?</summary>

As a draft: it does not see renames (it sees a drop and a create), some type and constraint changes. A migration is always read and edited.

→ [advanced](advanced.en.md#alembic-migrations)

</details>

<details><summary>10. How does an async session differ when working with relationships?</summary>

Implicit lazy loading is I/O, which is not allowed outside `await`: relationships are loaded eagerly (`selectinload`) or through `awaitable_attrs`.

→ [advanced](advanced.en.md#async-access)

</details>

<details><summary>11. How do you isolate tests with a DB?</summary>

Each test runs in an outer transaction that is rolled back at the end; the session uses savepoints, so `commit` in the code does not interfere.

→ [advanced](advanced.en.md#testing-with-a-db)

</details>

<details><summary>12. What is an upsert and how do you do it?</summary>

Insert or update on a key conflict: `INSERT … ON CONFLICT DO UPDATE` (PostgreSQL, SQLite), in SQLAlchemy — `insert(...).on_conflict_do_update` from the dialect.

→ [expert](expert.en.md#upsert)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [PostgreSQL track](../../../postgresql/overview.en.md)
- [C#: EF Core](../../../csharp/modules/15-ef-core/overview.en.md)

## Sources

- [SQLAlchemy: SQL Expression Language (Core) tutorial](https://docs.sqlalchemy.org/en/21/tutorial/data_select.html)
- [SQLAlchemy: State Management (identity map, expire)](https://docs.sqlalchemy.org/en/21/orm/session_state_management.html)
- [SQLAlchemy: Connection Pooling](https://docs.sqlalchemy.org/en/21/core/pooling.html)
- [SQLAlchemy: PostgreSQL INSERT…ON CONFLICT (Upsert)](https://docs.sqlalchemy.org/en/21/dialects/postgresql.html#insert-on-conflict-upsert)
- [SQLAlchemy: SQLite INSERT…ON CONFLICT (Upsert)](https://docs.sqlalchemy.org/en/21/dialects/sqlite.html#insert-on-conflict-upsert)
- [SQLAlchemy: Mutation Tracking](https://docs.sqlalchemy.org/en/21/orm/extensions/mutable.html)
- [SQLite: STRICT Tables](https://www.sqlite.org/stricttables.html)
