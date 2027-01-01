---
title: "07 · The database: basics"
lang: en
track: fastapi
kind: module
doc: basics
slug: 07-database
part: 2
tags: [fastapi, sqlalchemy, database-session, transactions, connection-pool]
versions: "FastAPI 0.170, SQLAlchemy 2.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 07 · The database: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [dependencies](../04-dependencies/basics.en.md), [the SQLAlchemy session](../../../sqlalchemy/modules/04-session/basics.en.md) · **Time:** ~1 h

## What this module is about

So far the catalogue of the "Tea Stall" lived in a Python list and disappeared on a restart. By the end of the module the reader can:

- give every request its own database session;
- separate a table model from a response schema;
- turn database errors into clear responses.

## Model: an archivist's desk

The **engine** is an archive with several windows: it is one and keeps connections open. A **session** is a desk at a window. A visitor lays papers out, makes edits and says "save" (`commit`). When they leave, the desk is cleared and what was not saved is thrown away. Two visitors at one desk would mix the papers up, so every request has its own.

```mermaid
sequenceDiagram
  participant C as client
  participant F as FastAPI
  participant D as get_session
  participant B as database
  C->>F: POST /teas
  F->>D: open a session
  F->>B: INSERT, COMMIT
  F-->>C: 201
  F->>D: close the session
```

## Setup

```bash
python -m pip install fastapi httpx sqlalchemy
```

## Tables and a session

The file `db.py`:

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

A dependency with `yield` opens a session before the handler and closes it after. `with` rolls back everything that was not committed, even on an exception.

## Handlers

The file `main.py`:

```python
from contextlib import asynccontextmanager

from fastapi import FastAPI, HTTPException
from pydantic import BaseModel, ConfigDict, Field
from sqlalchemy import select
from sqlalchemy.exc import IntegrityError

from db import Base, Db, Tea, engine


@asynccontextmanager
async def lifespan(app):
    Base.metadata.create_all(engine)  # in a project: Alembic migrations
    yield
    engine.dispose()


app = FastAPI(lifespan=lifespan)


class TeaIn(BaseModel):
    name: str = Field(max_length=50)
    price: int = Field(gt=0)


class TeaOut(TeaIn):
    model_config = ConfigDict(from_attributes=True)
    id: int


@app.post("/teas", status_code=201)
def create_tea(data: TeaIn, db: Db) -> TeaOut:
    tea = Tea(**data.model_dump(), cost=data.price // 2)
    db.add(tea)
    try:
        db.commit()
    except IntegrityError:
        db.rollback()
        raise HTTPException(409, "this name is already taken")
    return tea


@app.get("/teas")
def list_teas(db: Db, max_price: int = 10_000, offset: int = 0, limit: int = 20) -> list[TeaOut]:
    query = select(Tea).where(Tea.price <= max_price).order_by(Tea.id).offset(offset).limit(limit)
    return db.scalars(query).all()


@app.get("/teas/{tea_id}")
def get_tea(tea_id: int, db: Db) -> TeaOut:
    tea = db.get(Tea, tea_id)
    if tea is None:
        raise HTTPException(404, "no such tea")
    return tea
```

The file `calls.py`:

```python
from fastapi.testclient import TestClient

from main import app

with TestClient(app) as client:  # "with" runs lifespan
    for name, price in (("Sencha", 450), ("Assam", 390), ("Sencha", 500)):
        response = client.post("/teas", json={"name": name, "price": price})
        print(response.status_code, response.json())
    print(client.get("/teas", params={"max_price": 400}).json())
    print(client.get("/teas/7").status_code)
```

```bash
python calls.py
```

```text
201 {'name': 'Sencha', 'price': 450, 'id': 1}
201 {'name': 'Assam', 'price': 390, 'id': 2}
409 {'detail': 'this name is already taken'}
[{'name': 'Assam', 'price': 390, 'id': 2}]
404
```

Walkthrough:

- Two classes for one entity are not a repetition. `Tea` describes a table, `TeaOut` a response. The purchase price `cost` did **not get** into the response: it is not in the schema.
- `from_attributes=True` allows a schema to read the fields of an object and not only of a dictionary.
- After `commit` the database gave an `id`, and it was returned to the client.
- The repeated name was caught by the **database** and not by a preliminary check: another request could wedge in between a check and a write. The answer is `409 Conflict`.
- The handlers are declared with `def`: a synchronous session blocks a thread, and FastAPI runs them in a [thread pool](../06-async-and-concurrency/basics.en.md).

## When to use

| Criterion | SQLAlchemy | SQLModel | Django ORM |
|---|---|---|---|
| model and schema | separate | a shared ancestor | a serializer |
| complex queries | yes | through SQLAlchemy | partly |
| link with FastAPI | through a dependency | through a dependency | not meant for it |

## Try it yourself

<details>
<summary>Remove `db.commit()`. What does `POST` return and what does `GET` show afterwards?</summary>


The response fails with a `500`: `id` is still empty, and the response schema does not match. Nothing appears in the database.


</details>

<details>
<summary>Add `cost` to `TeaOut`. What changes?</summary>


The purchase price becomes visible to everyone: a response schema is a decision about what to publish.


</details>

## Beginner mistakes

- ❌ One global session → ✅ a dependency with `yield`.
- ❌ `async def` with a synchronous session → ✅ `def` or `AsyncSession`.
- ❌ A list without a `limit` → ✅ pages.

## Summary

- The engine is shared, the session is per request.
- The response schema protects from leaking columns.
- The database guarantees uniqueness.

**Next:** who has the right to change the catalogue: [module 08](../08-security/overview.en.md).

## Related materials

- [Dependency injection](../04-dependencies/overview.en.md)
- [Asynchrony and concurrency](../06-async-and-concurrency/overview.en.md)
- [The SQLAlchemy session](../../../sqlalchemy/modules/04-session/overview.en.md)
- [Loading strategies](../../../sqlalchemy/modules/06-loading-strategies/overview.en.md)

## Sources

- [FastAPI: SQL databases](https://fastapi.tiangolo.com/tutorial/sql-databases/)
- [SQLAlchemy: session basics](https://docs.sqlalchemy.org/en/21/orm/session_basics.html)
