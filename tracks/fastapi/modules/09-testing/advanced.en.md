---
title: "09 · Testing: advanced"
lang: en
track: fastapi
kind: module
doc: advanced
slug: 09-testing
part: 2
tags: [fastapi, testing, pytest, test-client, async-testing]
versions: "FastAPI 0.170, pytest 9; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 09 · Testing: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md), [the database](../07-database/basics.en.md) · **Time:** ~1 h

## A database with a rollback

The application `main.py`:

```python
from typing import Annotated

from fastapi import Depends, FastAPI
from sqlalchemy import create_engine, func, select
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, mapped_column

engine = create_engine("sqlite:///real.db")


class Base(DeclarativeBase):
    pass


class Tea(Base):
    __tablename__ = "teas"
    id: Mapped[int] = mapped_column(primary_key=True)
    name: Mapped[str]


def get_session():
    with Session(engine) as session:
        yield session


app = FastAPI()
Db = Annotated[Session, Depends(get_session)]


@app.post("/teas")
def create(name: str, db: Db):
    db.add(Tea(name=name))
    db.commit()
    return {"count": db.scalar(select(func.count(Tea.id)))}
```

`test_database.py`:

```python
import pytest
from fastapi.testclient import TestClient
from sqlalchemy import create_engine
from sqlalchemy.orm import Session
from sqlalchemy.pool import StaticPool

from main import Base, app, get_session


@pytest.fixture(scope="session")
def engine():
    options = {"check_same_thread": False, "autocommit": False}  # real transactions in sqlite3
    engine = create_engine("sqlite://", poolclass=StaticPool, connect_args=options)
    Base.metadata.create_all(engine)
    return engine


@pytest.fixture
def client(engine):
    with engine.connect() as connection:
        outer = connection.begin()
        session = Session(connection, join_transaction_mode="create_savepoint")
        app.dependency_overrides[get_session] = lambda: session
        yield TestClient(app)
        app.dependency_overrides.clear()
        session.close()
        outer.rollback()  # even what the application committed


@pytest.mark.parametrize("name", ["Sencha", "Assam", "Keemun"])
def test_every_test_starts_empty(client, name):
    assert client.post("/teas", params={"name": name}).json() == {"count": 1}
```

```bash
python -m pytest -q
```

```text
...                                                                      [100%]
3 passed in 1.22s
```

Walkthrough:

- Three tests added a row each, and every one counted **one**: the changes of the previous were rolled back.
- The handler calls a real `commit()`. `join_transaction_mode="create_savepoint"` turns it into a savepoint inside the outer transaction, which the test rolls back.
- `autocommit=False` (Python 3.12+) is needed for SQLite in particular: in the old mode the module `sqlite3` does not open a transaction before a savepoint, and `commit` would write the data for good. Without this parameter the second test counts two rows.
- The tables are created once per run.
- SQLite is here for speed. If production has PostgreSQL, test on it: otherwise you will not notice the difference in types, locks and `ON CONFLICT`. A container brings the database up (`testcontainers`).

## An asynchronous test and an external service

`TestClient` runs the application in its own event loop. When a test itself uses asynchronous resources, the loop must be shared: `httpx.AsyncClient` is taken. The application asks another service for a rate:

```python
from contextlib import asynccontextmanager
from typing import Annotated

import httpx
from fastapi import Depends, FastAPI, HTTPException, Request


@asynccontextmanager
async def lifespan(app):
    async with httpx.AsyncClient(base_url="https://rates.example", timeout=2) as client:
        yield {"rates": client}


app = FastAPI(lifespan=lifespan)


def rates(request: Request) -> httpx.AsyncClient:
    return request.state.rates


@app.get("/price/{rubles}")
async def price(rubles: int, client: Annotated[httpx.AsyncClient, Depends(rates)]):
    try:
        response = await client.get("/usd")
        response.raise_for_status()
    except httpx.HTTPError:
        raise HTTPException(503, "the rate is unknown")
    return {"usd": round(rubles / response.json()["rate"], 2)}
```

```python
import httpx
import pytest

from main import app, rates

pytestmark = pytest.mark.anyio


@pytest.fixture
def anyio_backend():
    return "asyncio"


def fake_service(answer):
    transport = httpx.MockTransport(answer)
    return httpx.AsyncClient(transport=transport, base_url="https://rates.example")


@pytest.mark.parametrize(("answer", "status", "body"), [
    (lambda request: httpx.Response(200, json={"rate": 80}), 200, {"usd": 5.62}),
    (lambda request: httpx.Response(500), 503, {"detail": "the rate is unknown"}),
], ids=["works", "is broken"])
async def test_price_when_the_service(answer, status, body):
    app.dependency_overrides[rates] = lambda: fake_service(answer)
    transport = httpx.ASGITransport(app)
    async with httpx.AsyncClient(transport=transport, base_url="http://test") as client:
        response = await client.get("/price/450")
    app.dependency_overrides.clear()
    assert (response.status_code, response.json()) == (status, body)
```

```bash
python -m pytest -q
```

```text
..                                                                       [100%]
2 passed in 0.67s
```

- `ASGITransport` passes a request to the application directly, `MockTransport` answers instead of the external service.
- A failure is checked too: the service is broken, and the client gets a clear `503`.
- `ASGITransport` does **not run** `lifespan`. Here this does no harm because the client is replaced; otherwise the package `asgi-lifespan` is needed.
- The `anyio` plugin is installed together with FastAPI, a separate `pytest-asyncio` is not needed.

## Related materials

- [Dependency injection](../04-dependencies/overview.en.md)
- [The database](../07-database/overview.en.md)
- [Advanced testing in Python](../../../python/modules/13-testing-advanced/overview.en.md)
- [Testing in Django](../../../django/modules/08-testing/overview.en.md)

## Sources

- [FastAPI: async tests](https://fastapi.tiangolo.com/advanced/async-tests/)
- [SQLAlchemy: joining a session into an external transaction](https://docs.sqlalchemy.org/en/21/orm/session_transaction.html#joining-a-session-into-an-external-transaction-such-as-for-test-suites)
- [HTTPX: transports](https://www.python-httpx.org/advanced/transports/)
