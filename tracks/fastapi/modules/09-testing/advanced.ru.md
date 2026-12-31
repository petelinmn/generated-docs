---
title: "09 · Тестирование: продвинутая теория"
lang: ru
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

# 09 · Тестирование: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md), [база данных](../07-database/basics.ru.md) · **Время:** ~1 ч

## База с откатом

Приложение `main.py`:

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

Разбор:

- Три теста добавили по строке, и каждый насчитал **одну**: изменения предыдущего откатились.
- Обработчик вызывает настоящий `commit()`. `join_transaction_mode="create_savepoint"` превращает его в точку сохранения внутри внешней транзакции, которую тест откатывает.
- `autocommit=False` (Python 3.12+) нужен именно SQLite: в старом режиме модуль `sqlite3` не открывает транзакцию перед точкой сохранения, и `commit` записал бы данные насовсем. Без этого параметра второй тест насчитает две строки.
- Таблицы создаются один раз на весь прогон.
- SQLite здесь для скорости. Если в работе PostgreSQL, тестируйте на нём: иначе не заметите разницу в типах, блокировках и `ON CONFLICT`. Базу поднимает контейнер (`testcontainers`).

## Асинхронный тест и внешний сервис

`TestClient` запускает приложение в своём цикле событий. Когда тест сам использует асинхронные ресурсы, цикл должен быть общим: берут `httpx.AsyncClient`. Приложение спрашивает курс у другого сервиса:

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

- `ASGITransport` передаёт запрос приложению напрямую, `MockTransport` отвечает вместо внешнего сервиса.
- Проверен и сбой: сервис сломан, а клиент получает понятный `503`.
- `ASGITransport` **не запускает** `lifespan`. Здесь это не мешает, потому что клиент подменён; иначе нужен пакет `asgi-lifespan`.
- Плагин `anyio` установлен вместе с FastAPI, отдельный `pytest-asyncio` не нужен.

## Связанные материалы

- [Внедрение зависимостей](../04-dependencies/overview.ru.md)
- [База данных](../07-database/overview.ru.md)
- [Продвинутое тестирование в Python](../../../python/modules/13-testing-advanced/overview.ru.md)
- [Тестирование в Django](../../../django/modules/08-testing/overview.ru.md)

## Источники

- [FastAPI: async tests](https://fastapi.tiangolo.com/advanced/async-tests/)
- [SQLAlchemy: joining a session into an external transaction](https://docs.sqlalchemy.org/en/21/orm/session_transaction.html#joining-a-session-into-an-external-transaction-such-as-for-test-suites)
- [HTTPX: transports](https://www.python-httpx.org/advanced/transports/)
