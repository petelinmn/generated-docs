---
title: "07 · The database"
lang: en
track: fastapi
kind: module
doc: overview
slug: 07-database
part: 2
levels: [1, 2, 3, 4]
tags: [fastapi, sqlalchemy, database-session, transactions, connection-pool]
versions: "FastAPI 0.170, SQLAlchemy 2.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 07 · The database

🌐 [Русский](overview.ru.md) · **English**

> Every request gets its own SQLAlchemy session from a dependency with `yield`, and tables and response schemas are described separately so that extra columns do not leak out.

## In short

The module connects a tea catalogue to a database: a session per request, writing with a uniqueness check, reading with pages, an asynchronous variant and two traps, a late commit and hidden queries.

## Key ideas

- One engine per application, one session per request.
- A table model and a Pydantic schema are different classes.
- Commit inside the handler and not after the response.
- Related data is loaded explicitly, otherwise the response gives birth to N+1.
- A uniqueness violation is a `409` and not a `500`.

## Minimal example

```python
from collections.abc import Iterator
from typing import Annotated

from fastapi import Depends
from sqlalchemy import ForeignKey, String, create_engine
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, mapped_column, relationship, sessionmaker

engine = create_engine("sqlite:///shop.db")  # one per application
SessionLocal = sessionmaker(engine)


class Base(DeclarativeBase):
    pass


class Tea(Base):
    __tablename__ = "teas"
    id: Mapped[int] = mapped_column(primary_key=True)
    name: Mapped[str] = mapped_column(String(50), unique=True)
    price: Mapped[int]
    cost: Mapped[int] = mapped_column(default=0)  # the purchase price, a secret
    reviews: Mapped[list["Review"]] = relationship(order_by="Review.id")


class Review(Base):
    __tablename__ = "reviews"
    id: Mapped[int] = mapped_column(primary_key=True)
    tea_id: Mapped[int] = mapped_column(ForeignKey("teas.id"))
    stars: Mapped[int]


def get_session() -> Iterator[Session]:
    with SessionLocal() as session:  # closes and rolls back what was not committed
        yield session


Db = Annotated[Session, Depends(get_session)]
```

## When to use it and when not

| Situation | Choice |
|---|---|
| an ordinary service | a synchronous session and `def` |
| many simultaneous waits | `AsyncSession` and `async def` |
| a couple of ready queries | SQLAlchemy Core without the ORM |
| an admin and everything at once are needed | Django |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a session per request, table models and schemas, creating and reading |
| [2. Advanced](advanced.en.md) | the moment of commit, conflicts, N+1 in a response, asynchronous access |
| [3. Expert](expert.en.md) | the pool and threads, migrations, repositories, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn fastapi 07-database level 5` |
| 6. Tests | not created yet — `/learn fastapi 07-database level 6` |

## Related materials

- [Dependency injection](../04-dependencies/overview.en.md)
- [Asynchrony and concurrency](../06-async-and-concurrency/overview.en.md)
- [The SQLAlchemy session](../../../sqlalchemy/modules/04-session/overview.en.md)
- [Loading strategies](../../../sqlalchemy/modules/06-loading-strategies/overview.en.md)
- [08 · Alembic migrations (SQLAlchemy)](../../../sqlalchemy/modules/08-alembic/overview.en.md)
- [09 · Asynchronous access (SQLAlchemy)](../../../sqlalchemy/modules/09-asyncio/overview.en.md)
