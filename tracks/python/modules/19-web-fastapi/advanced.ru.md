---
title: "Веб на FastAPI: продвинутая теория"
lang: ru
track: python
kind: module
doc: advanced
slug: 19-web-fastapi
part: 3
tags: [fastapi,web-api,pydantic,dependency-injection,openapi,asgi]
versions: "FastAPI 0.165, Pydantic 2.14, Python 3.15"
status: draft
updated: 2026-12-04
---

# Веб на FastAPI: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Примеры запускались на Python 3.15.2, FastAPI 0.165.

## Зависимости

```python
from typing import Annotated

from fastapi import Depends, FastAPI, Header, HTTPException
from fastapi.testclient import TestClient

app = FastAPI()


def pagination(skip: int = 0, limit: int = 10) -> dict[str, int]:
    return {"skip": skip, "limit": min(limit, 100)}


def current_user(x_token: Annotated[str | None, Header()] = None) -> str:
    if x_token != "secret-token":
        raise HTTPException(status_code=401, detail="Invalid token")
    return "ann"


Page = Annotated[dict[str, int], Depends(pagination)]
User = Annotated[str, Depends(current_user)]


@app.get("/orders")
def list_orders(page: Page, user: User) -> dict:
    return {"user": user, **page}


client = TestClient(app)
print(client.get("/orders?limit=500", headers={"X-Token": "secret-token"}).json())
print(client.get("/orders").status_code)
```

```text
{'user': 'ann', 'skip': 0, 'limit': 100}
401
```

`Depends(f)` вызывает `f` перед обработчиком; параметры `f` FastAPI разбирает так же, как параметры обработчика (запрос, заголовки, другие зависимости). Тип-псевдоним `Annotated[..., Depends(...)]` позволяет переиспользовать зависимость в разных маршрутах. Зависимость может поднять `HTTPException` — так делают аутентификацию.

## Зависимости с yield

```python
from typing import Annotated

from fastapi import Depends, FastAPI
from fastapi.testclient import TestClient

app = FastAPI()
log: list[str] = []


class Session:
    def query(self) -> list[int]:
        return [1, 2, 3]


def get_session():
    session = Session()
    log.append("open")
    try:
        yield session                           # the value injected into the endpoint
    finally:
        log.append("close")                     # runs after the endpoint finishes


@app.get("/numbers")
def numbers(session: Annotated[Session, Depends(get_session)]) -> list[int]:
    log.append("handler")
    return session.query()


print(TestClient(app).get("/numbers").json(), log)
```

```text
[1, 2, 3] ['open', 'handler', 'close']
```

Код до `yield` — подготовка, после — очистка. Так открывают и закрывают сессию БД на запрос ([20 · Работа с БД](../20-databases/overview.ru.md)).

## async def и def

```python
import asyncio
import threading
import time

from fastapi import FastAPI
from fastapi.testclient import TestClient

app = FastAPI()


@app.get("/sync")
def sync_endpoint() -> dict:
    time.sleep(0.01)                         # blocking is fine: runs in a thread pool
    return {"thread": threading.current_thread().name.split("_")[0]}


@app.get("/async")
async def async_endpoint() -> dict:
    await asyncio.sleep(0.01)                # must not block: runs on the event loop
    return {"thread": threading.current_thread().name.split("_")[0]}


client = TestClient(app)
sync_thread = client.get("/sync").json()["thread"]
async_thread = client.get("/async").json()["thread"]
print("different threads:", sync_thread != async_thread)
```

```text
different threads: True
```

| Обработчик | Где выполняется | Что можно внутри |
|---|---|---|
| `async def` | в цикле событий | только неблокирующие `await` (httpx.AsyncClient, asyncpg, `asyncio.sleep`) |
| `def` | в пуле потоков | блокирующие вызовы (requests, синхронные драйверы БД, файлы) |

Блокирующий вызов в `async def` останавливает **все** запросы процесса. Если не уверены — пишите `def`.

## APIRouter

```python
from fastapi import APIRouter, FastAPI
from fastapi.testclient import TestClient

users = APIRouter(prefix="/users", tags=["users"])


@users.get("/")
def list_users() -> list[str]:
    return ["ann", "bob"]


@users.get("/{name}")
def get_user(name: str) -> dict:
    return {"name": name}


app = FastAPI()
app.include_router(users, prefix="/api/v1")

client = TestClient(app)
print(client.get("/api/v1/users/").json(), client.get("/api/v1/users/ann").json())
print(list(app.openapi()["paths"]))
```

```text
['ann', 'bob'] {'name': 'ann'}
['/api/v1/users/', '/api/v1/users/{name}']
```

Маршруты группируют в роутеры по модулям (`users.py`, `orders.py`) и подключают через `include_router` с префиксом, тегами и общими зависимостями.

## lifespan

```python
from contextlib import asynccontextmanager

from fastapi import FastAPI, Request
from fastapi.testclient import TestClient


@asynccontextmanager
async def lifespan(app: FastAPI):
    print("startup: open the connection pool")
    app.state.pool = {"connections": 5}
    yield
    print("shutdown: close the pool")


app = FastAPI(lifespan=lifespan)


@app.get("/pool")
def pool(request: Request) -> dict:
    return request.app.state.pool


with TestClient(app) as client:               # `with` runs the lifespan
    print(client.get("/pool").json())
```

```text
startup: open the connection pool
{'connections': 5}
shutdown: close the pool
```

`lifespan` — асинхронный контекстный менеджер: до `yield` — запуск (пулы соединений, клиенты, модели ML), после — остановка. `TestClient` выполняет lifespan только внутри `with`.

## Middleware

```python
import time

from fastapi import FastAPI, Request
from fastapi.middleware.cors import CORSMiddleware
from fastapi.testclient import TestClient

app = FastAPI()
app.add_middleware(CORSMiddleware, allow_origins=["https://shop.example"], allow_methods=["GET"])


@app.middleware("http")
async def timing(request: Request, call_next):
    start = time.perf_counter()
    response = await call_next(request)
    response.headers["X-Process-Time"] = f"{time.perf_counter() - start:.4f}"
    return response


@app.get("/ping")
def ping() -> str:
    return "pong"


r = TestClient(app).get("/ping", headers={"Origin": "https://shop.example"})
print(r.json(), "X-Process-Time" in r.headers, r.headers["access-control-allow-origin"])
```

```text
pong True https://shop.example
```

Middleware оборачивает каждый запрос: логирование, время, заголовки, CORS, сжатие (`GZipMiddleware`). Порядок важен: последний добавленный выполняется первым.

## Фоновые задачи

```python
from fastapi import BackgroundTasks, FastAPI
from fastapi.testclient import TestClient

app = FastAPI()
sent: list[str] = []


def send_email(to: str) -> None:
    sent.append(to)


@app.post("/signup")
def signup(email: str, tasks: BackgroundTasks) -> dict:
    tasks.add_task(send_email, email)           # runs after the response is sent
    return {"status": "registered"}


print(TestClient(app).post("/signup?email=ann@example.com").json(), sent)
```

```text
{'status': 'registered'} ['ann@example.com']
```

`BackgroundTasks` выполняет функцию после отправки ответа в том же процессе — для коротких действий (письмо, запись в лог). Долгие и важные задачи — в очередь (рецепт фоновых задач).

## Тесты

`app.py`:

```python
from typing import Annotated

from fastapi import Depends, FastAPI


class PriceService:
    def price(self, sku: str) -> float:
        raise RuntimeError("calls a real external API")


def get_prices() -> PriceService:
    return PriceService()


app = FastAPI()


@app.get("/price/{sku}")
def price(sku: str, prices: Annotated[PriceService, Depends(get_prices)]) -> dict:
    return {"sku": sku, "price": prices.price(sku)}
```

`test_app.py`:

```python
import pytest
from fastapi.testclient import TestClient

from app import app, get_prices


class FakePrices:
    def price(self, sku: str) -> float:
        return 9.99


@pytest.fixture
def client():
    app.dependency_overrides[get_prices] = FakePrices
    with TestClient(app) as c:
        yield c
    app.dependency_overrides.clear()


def test_price(client):
    assert client.get("/price/pen").json() == {"sku": "pen", "price": 9.99}


def test_unknown_route(client):
    assert client.get("/nope").status_code == 404
```

```console
$ pytest -q
..                                                                       [100%]
2 passed in …s
```

`dependency_overrides` подменяет зависимость — внешний сервис, БД, текущего пользователя. Для асинхронных тестов используют `httpx.AsyncClient` с `ASGITransport`:

```python
import asyncio

import httpx
from fastapi import FastAPI

app = FastAPI()


@app.get("/")
async def root() -> dict:
    return {"ok": True}


async def main() -> None:
    transport = httpx.ASGITransport(app=app)
    async with httpx.AsyncClient(transport=transport, base_url="http://test") as client:
        print((await client.get("/")).json())


asyncio.run(main())
```

```text
{'ok': True}
```

## Best practices

- Структура: `routers/`, `schemas/` (Pydantic), `services/`, `dependencies.py`, `main.py` с `lifespan`.
- Отдельные модели для входа, выхода и БД; никаких ORM-объектов наружу без модели ответа.
- Настройки — через pydantic-settings (рецепт управления конфигурацией).
- Блокирующие библиотеки — в `def`-обработчиках или через `asyncio.to_thread`.
- Тесты на каждый маршрут с подменой внешних зависимостей.

## Связанные материалы

- [Базовая теория](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [13 · Продвинутое тестирование](../13-testing-advanced/overview.ru.md)
- [C#: ASP.NET Core Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.ru.md)

## Источники

- [FastAPI: Dependencies](https://fastapi.tiangolo.com/tutorial/dependencies/)
- [FastAPI: Dependencies with yield](https://fastapi.tiangolo.com/tutorial/dependencies/dependencies-with-yield/)
- [FastAPI: Concurrency and async / await](https://fastapi.tiangolo.com/async/)
- [FastAPI: Bigger Applications](https://fastapi.tiangolo.com/tutorial/bigger-applications/)
- [FastAPI: Lifespan Events](https://fastapi.tiangolo.com/advanced/events/)
- [FastAPI: Middleware](https://fastapi.tiangolo.com/tutorial/middleware/)
- [FastAPI: Background Tasks](https://fastapi.tiangolo.com/tutorial/background-tasks/)
- [FastAPI: Testing Dependencies with Overrides](https://fastapi.tiangolo.com/advanced/testing-dependencies/)
- [FastAPI: Async Tests](https://fastapi.tiangolo.com/advanced/async-tests/)
