---
title: "Databases: advanced"
lang: en
track: python
kind: module
doc: advanced
slug: 20-databases
part: 3
tags: [databases,sql,sqlite,sqlalchemy,orm,alembic,migrations,transactions]
versions: "SQLAlchemy 2.1, Alembic 1.20, Python 3.15"
status: draft
updated: 2026-12-04
---

# Databases: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). The examples were run on Python 3.15.2, SQLAlchemy 2.1, Alembic 1.20, aiosqlite; the models are from the [basic theory](basics.en.md#sqlalchemy-orm-models).

## Relationships and the N+1 problem

```python
from sqlalchemy import create_engine, event, select
from sqlalchemy.orm import Session, selectinload

from models import Base, Post, User

engine = create_engine("sqlite://")
Base.metadata.create_all(engine)
queries: list[str] = []
event.listen(engine, "before_cursor_execute", lambda *a: queries.append(a[2]))

with Session(engine) as s:
    s.add_all([User(email=f"u{i}@x.io", posts=[Post(title=f"p{i}")]) for i in range(5)])
    s.commit()

with Session(engine) as s:
    queries.clear()
    for user in s.scalars(select(User)):
        _ = user.posts                                  # lazy loading: a query per user
    print("lazy:", len(queries), "queries")

with Session(engine) as s:
    queries.clear()
    for user in s.scalars(select(User).options(selectinload(User.posts))):
        _ = user.posts
    print("selectinload:", len(queries), "queries")
```

```text
lazy: 6 queries
selectinload: 2 queries
```

By default a relationship is loaded **lazily** — on first access, with a separate query. In a loop this gives N+1 queries. Eager loading solves the problem:

| Strategy | How it works | When |
|---|---|---|
| `selectinload` | a second query `WHERE id IN (...)` | collections (one-to-many) |
| `joinedload` | a `LEFT OUTER JOIN` in the same query | many-to-one references |
| `lazyload` | a query on access (the default) | rarely needed relationships |
| `raiseload` | an error on access | protection against accidental N+1 |

```python
from sqlalchemy import create_engine, select
from sqlalchemy.orm import Session, raiseload

from models import Base, Post, User

engine = create_engine("sqlite://")
Base.metadata.create_all(engine)
with Session(engine) as s:
    s.add(User(email="ann@x.io", posts=[Post(title="a")]))
    s.commit()
    user = s.scalars(select(User).options(raiseload(User.posts))).one()
    try:
        user.posts
    except Exception as e:
        print(type(e).__name__ + ":", str(e).split(";")[0])
```

```text
InvalidRequestError: 'User.posts' is not available due to lazy='raise'
```

## A session per request

```python
from sqlalchemy import create_engine, select
from sqlalchemy.exc import IntegrityError
from sqlalchemy.orm import sessionmaker

from models import Base, User

engine = create_engine("sqlite://")
Base.metadata.create_all(engine)
SessionLocal = sessionmaker(engine, expire_on_commit=False)

with SessionLocal.begin() as s:                    # commit on success, rollback on exception
    s.add(User(email="ann@x.io"))

try:
    with SessionLocal.begin() as s:
        s.add(User(email="bob@x.io"))
        s.add(User(email="ann@x.io"))              # violates UNIQUE
except IntegrityError:
    print("rolled back the whole transaction")

with SessionLocal() as s:
    print(s.scalars(select(User.email)).all())
```

```text
rolled back the whole transaction
['ann@x.io']
```

`sessionmaker` is a session factory with shared settings, `SessionLocal.begin()` is a session with a transaction: commit on success, rollback on an exception. In FastAPI the session is created by a dependency with `yield`:

```python
from typing import Annotated

from fastapi import Depends, FastAPI
from fastapi.testclient import TestClient
from pydantic import BaseModel, ConfigDict
from sqlalchemy import create_engine, select
from sqlalchemy.orm import Session, sessionmaker
from sqlalchemy.pool import StaticPool

from models import Base, User

engine = create_engine("sqlite://", connect_args={"check_same_thread": False}, poolclass=StaticPool)
Base.metadata.create_all(engine)
SessionLocal = sessionmaker(engine)


def get_session():
    with SessionLocal() as session:                # one session per request
        yield session


DB = Annotated[Session, Depends(get_session)]


class UserOut(BaseModel):
    model_config = ConfigDict(from_attributes=True)    # read from ORM attributes
    id: int
    email: str


app = FastAPI()


@app.post("/users")
def create(email: str, db: DB) -> UserOut:
    user = User(email=email)
    db.add(user)
    db.commit()
    db.refresh(user)
    return user


@app.get("/users")
def list_users(db: DB) -> list[UserOut]:
    return db.scalars(select(User)).all()


c = TestClient(app)
c.post("/users?email=ann@x.io")
print(c.get("/users").json())
```

```text
[{'id': 1, 'email': 'ann@x.io'}]
```

`ConfigDict(from_attributes=True)` lets a Pydantic model read the attributes of an ORM object. `StaticPool` is needed here only for in-memory SQLite: all queries go through one connection.

## Alembic migrations

`migrations/versions/0002_name.py`:

```python
"""add users.name"""
import sqlalchemy as sa
from alembic import op

revision = "0002"
down_revision = "0001"


def upgrade() -> None:
    op.add_column("users", sa.Column("name", sa.String(100), nullable=True))


def downgrade() -> None:
    op.drop_column("users", "name")
```

```text
$ alembic upgrade head
$ alembic current
0002 (head)
columns: ['id', 'email', 'name']
$ alembic downgrade -1
columns: ['id', 'email']
$ alembic history
0001 -> 0002 (head), add users.name
<base> -> 0001, create users
```

| Command | What it does |
|---|---|
| `alembic init migrations` | create the migrations directory and `alembic.ini` |
| `alembic revision -m "msg"` | an empty migration |
| `alembic revision --autogenerate -m "msg"` | a draft from the difference between the models (`target_metadata`) and the DB |
| `alembic upgrade head` / `downgrade -1` | apply / roll back |
| `alembic current`, `history` | the current version, the history |
| `alembic upgrade head --sql` | print the SQL without running it (offline) |

Autogenerate does not see renames (they look like a drop + a create, losing data) and some other changes; a migration is always reviewed. Here `env.py` is cut to the minimum; `alembic init` creates the full version with offline mode and logging.

## Async access

```python
import asyncio

from sqlalchemy import select
from sqlalchemy.ext.asyncio import async_sessionmaker, create_async_engine
from sqlalchemy.orm import selectinload

from models import Base, Post, User


async def main() -> None:
    engine = create_async_engine("sqlite+aiosqlite://")       # e.g. "postgresql+asyncpg://..."
    async with engine.begin() as conn:
        await conn.run_sync(Base.metadata.create_all)
    Session = async_sessionmaker(engine, expire_on_commit=False)

    async with Session() as s:
        s.add(User(email="ann@x.io", posts=[Post(title="async")]))
        await s.commit()
        user = await s.scalar(select(User).options(selectinload(User.posts)))
        print(user, [p.title for p in user.posts])          # loaded eagerly: no implicit IO
    await engine.dispose()


asyncio.run(main())
```

```text
User(id=1, email='ann@x.io') ['async']
```

It needs the `sqlalchemy[asyncio]` install (the greenlet package). `create_async_engine`, `AsyncSession`, `await session.execute/scalar/commit`. Lazy loading is not available in async mode (it is implicit I/O) — relationships are loaded eagerly or through `await obj.awaitable_attrs.posts`. Async drivers: asyncpg, psycopg (async), aiosqlite, aiomysql.

## Testing with a DB

`conftest.py`:

```python
import pytest
from sqlalchemy import create_engine
from sqlalchemy.orm import Session

from models import Base


@pytest.fixture(scope="session")
def engine():
    # autocommit=False (Python 3.12+): pysqlite then emits BEGIN/SAVEPOINT correctly
    engine = create_engine("sqlite://", connect_args={"autocommit": False})
    Base.metadata.create_all(engine)
    return engine


@pytest.fixture
def session(engine):
    connection = engine.connect()
    transaction = connection.begin()
    session = Session(bind=connection, join_transaction_mode="create_savepoint")
    yield session                                  # the test may even call commit()
    session.close()
    transaction.rollback()                         # every test starts from a clean DB
    connection.close()
```

`test_users.py`:

```python
from sqlalchemy import func, select

from models import User


def test_create(session):
    session.add(User(email="ann@x.io"))
    session.commit()
    assert session.scalar(select(func.count()).select_from(User)) == 1


def test_isolated(session):
    assert session.scalar(select(func.count()).select_from(User)) == 0
```

```console
$ pytest -q
..                                                                       [100%]
2 passed in …s
```

Each test runs inside an outer transaction that is rolled back; `join_transaction_mode="create_savepoint"` turns `commit()` in the code into a savepoint. SQLite needs `connect_args={"autocommit": False}`: without it the pysqlite driver manages transactions itself, and the second test sees the data of the first (checked: `1 failed`). For PostgreSQL-specific features, test against a real PostgreSQL (Docker, testcontainers).

## Best practices

- One engine per application, one session per request or unit of work.
- `expire_on_commit=False` for web applications where an object is returned after the commit.
- Eager loading of relationships where they are needed; `raiseload` by default in critical places.
- Migrations live in the repository and are applied in CI/CD before the new version starts.
- Integrity constraints (UNIQUE, FK, CHECK) belong in the DB, not only in code.

## Related materials

- [Basic theory](basics.en.md) · [Expert theory](expert.en.md)
- [19 · Web with FastAPI: dependencies with yield](../19-web-fastapi/advanced.en.md#dependencies-with-yield)
- [C#: EF Core](../../../csharp/modules/15-ef-core/overview.en.md)

## Sources

- [SQLAlchemy: Relationship Loading Techniques](https://docs.sqlalchemy.org/en/21/orm/queryguide/relationships.html)
- [SQLAlchemy: Session Basics](https://docs.sqlalchemy.org/en/21/orm/session_basics.html)
- [SQLAlchemy: Asynchronous I/O (asyncio)](https://docs.sqlalchemy.org/en/21/orm/extensions/asyncio.html)
- [SQLAlchemy: Joining a Session into an External Transaction](https://docs.sqlalchemy.org/en/21/orm/session_transaction.html#joining-a-session-into-an-external-transaction-such-as-for-test-suites)
- [Alembic: Tutorial](https://alembic.sqlalchemy.org/en/latest/tutorial.html)
- [Alembic: Auto Generating Migrations](https://alembic.sqlalchemy.org/en/latest/autogenerate.html)
- [FastAPI: SQL (Relational) Databases](https://fastapi.tiangolo.com/tutorial/sql-databases/)
