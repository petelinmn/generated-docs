---
title: "Databases"
lang: en
track: python
kind: module
doc: overview
slug: 20-databases
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [databases,sql,sqlite,sqlalchemy,orm,alembic,migrations,transactions]
versions: "SQLAlchemy 2.1, Alembic 1.20, Python 3.15"
status: draft
updated: 2026-12-09
---

# Databases

🌐 [Русский](overview.ru.md) · **English**

> Working with relational databases from Python: `sqlite3` and the DB-API, SQLAlchemy 2.x (Core and ORM), Alembic migrations, async access and tests.

## In short

All Python DB drivers follow the **DB-API** (PEP 249): a connection, `execute` with parameters, transactions. The built-in `sqlite3` is the simplest example. Applications usually take **SQLAlchemy**: Core builds SQL expressions, the ORM maps tables to classes with typed `Mapped[...]` attributes, and the session tracks changes and writes them in one transaction. The schema is versioned with **Alembic** migrations.

## Key ideas

- Values only as parameters, never through string formatting.
- A transaction: all or nothing; `commit`/`rollback`.
- ORM 2.x: `DeclarativeBase`, `Mapped`, `mapped_column`, `select()`.
- The session is a Unit of Work and an identity map; one per request.
- Lazy loading of relationships causes N+1 — use `selectinload`.
- Migrations go with the code; autogenerate is only a draft.

## Minimal example

```python
from sqlalchemy import create_engine, select
from sqlalchemy.orm import Session

from models import Base, Post, User

engine = create_engine("sqlite://")
Base.metadata.create_all(engine)

with Session(engine) as session:
    ann = User(email="ann@example.com", name="Ann")
    ann.posts.append(Post(title="Hello"))
    session.add_all([ann, User(email="bob@example.com")])
    session.commit()                                       # INSERTs for users and posts
    print(ann.id, ann.posts[0].author_id)

with Session(engine) as session:
    users = session.scalars(select(User).order_by(User.email)).all()
    print(users)
    bob = session.scalars(select(User).where(User.email == "bob@example.com")).one()
    bob.name = "Bob"                                       # change tracking: UPDATE on commit
    session.commit()
    print(session.get(User, 2).name)
```

```text
1 1
[User(id=1, email='ann@example.com'), User(id=2, email='bob@example.com')]
Bob
```

## When to use and when not

| Task | Choice |
|---|---|
| A script, local storage, tests | `sqlite3` |
| An application with models and relationships | SQLAlchemy ORM |
| Complex analytics, bulk operations | SQLAlchemy Core or plain SQL |
| An async web service | SQLAlchemy asyncio + asyncpg |
| Tables for data analysis | pandas/Polars (21) |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | the DB-API and `sqlite3`, query parameters, transactions, SQLAlchemy Core and ORM: models, the session, `select` queries |
| [2. Advanced theory](advanced.en.md) | relationships and loading (N+1), transactions and a session per request, Alembic migrations, async access, testing with a DB |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | examples and [exercise solutions](code/solutions/) |
| [6. Tests](code/tests/) | `uv run pytest` checks |

## Related materials

- Before: [19 · Web with FastAPI](../19-web-fastapi/overview.en.md)
- Next: [21 · Data analysis](../21-data-analysis/overview.en.md)
- Related tracks: [PostgreSQL](../../../postgresql/overview.en.md), [MS SQL Server](../../../mssql/overview.en.md)
- Analogues: [C#: EF Core](../../../csharp/modules/15-ef-core/overview.en.md)
- [Go databases](../../../golang/modules/13-databases/overview.en.md)
- [03 · Models and migrations (Django)](../../../django/modules/03-models-and-migrations/overview.en.md)
- [01 · Engine and connections (SQLAlchemy)](../../../sqlalchemy/modules/01-engine-and-connections/overview.en.md)
