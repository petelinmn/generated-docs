---
title: "Работа с БД: продвинутая теория"
lang: ru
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

# Работа с БД: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Примеры запускались на Python 3.15.2, SQLAlchemy 2.1, Alembic 1.20, aiosqlite; модели — из [базовой теории](basics.ru.md#sqlalchemy-orm-модели).

## Связи и проблема N+1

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

По умолчанию связь загружается **лениво** — при первом обращении, отдельным запросом. В цикле это даёт N+1 запросов. Жадная загрузка решает проблему:

| Стратегия | Как работает | Когда |
|---|---|---|
| `selectinload` | второй запрос `WHERE id IN (...)` | коллекции (один-ко-многим) |
| `joinedload` | `LEFT OUTER JOIN` в том же запросе | ссылки многие-к-одному |
| `lazyload` | запрос при обращении (по умолчанию) | редко нужные связи |
| `raiseload` | ошибка при обращении | защита от случайного N+1 |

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

## Сессия на запрос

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

`sessionmaker` — фабрика сессий с общими настройками, `SessionLocal.begin()` — сессия с транзакцией: коммит при успехе, откат при исключении. В FastAPI сессия создаётся зависимостью с `yield`:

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

`ConfigDict(from_attributes=True)` позволяет модели Pydantic читать атрибуты объекта ORM. `StaticPool` здесь нужен только для SQLite в памяти: все запросы идут через одно соединение.

## Миграции Alembic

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

| Команда | Что делает |
|---|---|
| `alembic init migrations` | создать каталог миграций и `alembic.ini` |
| `alembic revision -m "msg"` | пустая миграция |
| `alembic revision --autogenerate -m "msg"` | черновик по разнице моделей (`target_metadata`) и БД |
| `alembic upgrade head` / `downgrade -1` | применить / откатить |
| `alembic current`, `history` | текущая версия, история |
| `alembic upgrade head --sql` | вывести SQL без выполнения (offline) |

Автогенерация не видит переименования (их видно как удаление + создание с потерей данных) и часть изменений; миграцию всегда проверяют. Здесь `env.py` сокращён до минимума; `alembic init` создаёт полный вариант с режимом offline и логированием.

## Асинхронный доступ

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

Нужна установка `sqlalchemy[asyncio]` (пакет greenlet). `create_async_engine`, `AsyncSession`, `await session.execute/scalar/commit`. Ленивая загрузка в асинхронном режиме недоступна (это неявный ввод-вывод) — связи загружают жадно или через `await obj.awaitable_attrs.posts`. Асинхронные драйверы: asyncpg, psycopg (async), aiosqlite, aiomysql.

## Тестирование с БД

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

Каждый тест работает внутри внешней транзакции, которая откатывается; `join_transaction_mode="create_savepoint"` превращает `commit()` в коде в точку сохранения. Для SQLite нужен `connect_args={"autocommit": False}`: без него драйвер pysqlite управляет транзакциями сам, и второй тест видит данные первого (проверено: `1 failed`). Для PostgreSQL-специфичных возможностей тестируют на настоящем PostgreSQL (Docker, testcontainers).

## Best practices

- Один движок на приложение, одна сессия на запрос или единицу работы.
- `expire_on_commit=False` для веб-приложений, где объект отдают после коммита.
- Жадная загрузка связей там, где они нужны; `raiseload` по умолчанию в критичных местах.
- Миграции — в репозитории, применяются в CI/CD до запуска новой версии.
- Ограничения целостности (UNIQUE, FK, CHECK) — в БД, а не только в коде.

## Связанные материалы

- [Базовая теория](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [19 · Веб на FastAPI: зависимости с yield](../19-web-fastapi/advanced.ru.md#зависимости-с-yield)
- [C#: EF Core](../../../csharp/modules/15-ef-core/overview.ru.md)

## Источники

- [SQLAlchemy: Relationship Loading Techniques](https://docs.sqlalchemy.org/en/21/orm/queryguide/relationships.html)
- [SQLAlchemy: Session Basics](https://docs.sqlalchemy.org/en/21/orm/session_basics.html)
- [SQLAlchemy: Asynchronous I/O (asyncio)](https://docs.sqlalchemy.org/en/21/orm/extensions/asyncio.html)
- [SQLAlchemy: Joining a Session into an External Transaction](https://docs.sqlalchemy.org/en/21/orm/session_transaction.html#joining-a-session-into-an-external-transaction-such-as-for-test-suites)
- [Alembic: Tutorial](https://alembic.sqlalchemy.org/en/latest/tutorial.html)
- [Alembic: Auto Generating Migrations](https://alembic.sqlalchemy.org/en/latest/autogenerate.html)
- [FastAPI: SQL (Relational) Databases](https://fastapi.tiangolo.com/tutorial/sql-databases/)
