---
title: "Web with FastAPI: advanced"
lang: en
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

# Web with FastAPI: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). The examples were run on Python 3.15.2, FastAPI 0.165.

## Dependencies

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

`Depends(f)` calls `f` before the handler; FastAPI parses the parameters of `f` the same way as the handler's parameters (query, headers, other dependencies). An `Annotated[..., Depends(...)]` type alias lets you reuse a dependency across routes. A dependency can raise `HTTPException` — this is how authentication is done.

## Dependencies with yield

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

The code before `yield` is setup, after it — cleanup. This is how a DB session per request is opened and closed ([20 · Databases](../20-databases/overview.en.md)).

## async def and def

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

| Handler | Where it runs | What is allowed inside |
|---|---|---|
| `async def` | on the event loop | only non-blocking `await` (httpx.AsyncClient, asyncpg, `asyncio.sleep`) |
| `def` | in a thread pool | blocking calls (requests, synchronous DB drivers, files) |

A blocking call in `async def` stalls **all** requests of the process. If unsure, write `def`.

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

Routes are grouped into routers by module (`users.py`, `orders.py`) and included with `include_router` with a prefix, tags and shared dependencies.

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

`lifespan` is an async context manager: before `yield` — startup (connection pools, clients, ML models), after it — shutdown. `TestClient` runs the lifespan only inside `with`.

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

Middleware wraps every request: logging, timing, headers, CORS, compression (`GZipMiddleware`). Order matters: the last one added runs first.

## Background tasks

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

`BackgroundTasks` runs a function after the response is sent, in the same process — for short actions (an email, a log record). Long and important jobs go to a queue (background tasks recipe).

## Tests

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

`dependency_overrides` replaces a dependency — an external service, the DB, the current user. Async tests use `httpx.AsyncClient` with `ASGITransport`:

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

- Structure: `routers/`, `schemas/` (Pydantic), `services/`, `dependencies.py`, `main.py` with `lifespan`.
- Separate models for input, output and the DB; no ORM objects out without a response model.
- Settings through pydantic-settings (config management recipe).
- Blocking libraries in `def` handlers or through `asyncio.to_thread`.
- Tests for every route with external dependencies replaced.

## Related materials

- [Basic theory](basics.en.md) · [Expert theory](expert.en.md)
- [13 · Advanced testing](../13-testing-advanced/overview.en.md)
- [C#: ASP.NET Core Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.en.md)

## Sources

- [FastAPI: Dependencies](https://fastapi.tiangolo.com/tutorial/dependencies/)
- [FastAPI: Dependencies with yield](https://fastapi.tiangolo.com/tutorial/dependencies/dependencies-with-yield/)
- [FastAPI: Concurrency and async / await](https://fastapi.tiangolo.com/async/)
- [FastAPI: Bigger Applications](https://fastapi.tiangolo.com/tutorial/bigger-applications/)
- [FastAPI: Lifespan Events](https://fastapi.tiangolo.com/advanced/events/)
- [FastAPI: Middleware](https://fastapi.tiangolo.com/tutorial/middleware/)
- [FastAPI: Background Tasks](https://fastapi.tiangolo.com/tutorial/background-tasks/)
- [FastAPI: Testing Dependencies with Overrides](https://fastapi.tiangolo.com/advanced/testing-dependencies/)
- [FastAPI: Async Tests](https://fastapi.tiangolo.com/advanced/async-tests/)
