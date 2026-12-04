---
title: "Web with FastAPI: expert"
lang: en
track: python
kind: module
doc: expert
slug: 19-web-fastapi
part: 3
tags: [fastapi,web-api,pydantic,dependency-injection,openapi,asgi]
versions: "FastAPI 0.165, Pydantic 2.14, Python 3.15"
status: draft
updated: 2026-12-04
---

# Web with FastAPI: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The examples were run on Python 3.15.2, FastAPI 0.165, Starlette 1.10, Pydantic 2.14.

## Reference

| Parameter source | Declaration |
|---|---|
| path | a name in the template, `Path(...)` |
| query string | a simple type, `Query(...)` |
| JSON body | a Pydantic model, `Body(...)` |
| form, files | `Form(...)`, `File(...)`, `UploadFile` (needs `python-multipart`) |
| header, cookie | `Header(...)`, `Cookie(...)` |
| dependency | `Depends(...)`, `Security(...)` |
| the whole request | `request: Request` |

| Route decorator parameter | Purpose |
|---|---|
| `status_code` | the success code |
| `response_model`, `response_model_exclude_unset` | the response model and filtering |
| `response_class` | `JSONResponse`, `PlainTextResponse`, `HTMLResponse`, `StreamingResponse`, `FileResponse`, `RedirectResponse` |
| `tags`, `summary`, `description`, `deprecated` | OpenAPI |
| `dependencies` | dependencies without a value (for example, a permission check) |
| `responses` | additional responses in the schema |

```python
from fastapi import FastAPI
from fastapi.responses import PlainTextResponse, RedirectResponse
from fastapi.testclient import TestClient

app = FastAPI()


@app.get("/text", response_class=PlainTextResponse)
def text() -> str:
    return "plain"


@app.get("/old")
def old() -> RedirectResponse:
    return RedirectResponse("/text", status_code=308)


client = TestClient(app)
r = client.get("/text")
print(r.text, r.headers["content-type"])
r = client.get("/old", follow_redirects=False)
print(r.status_code, r.headers["location"])
```

```text
plain text/plain; charset=utf-8
308 /text
```

## Internals

- **ASGI**: an application is `async def app(scope, receive, send)`. A server (Uvicorn, Hypercorn, Granian) accepts connections and calls the application; FastAPI is Starlette + a layer of dependencies and validation.
- **Signature analysis**: when a route is registered, FastAPI analyzes the handler's parameters and builds the dependency tree and Pydantic models for input and output — once, not on every request.
- **def handlers** run through `anyio.to_thread.run_sync` in a thread pool (40 threads by default in anyio).
- **Dependency cache**: the same dependency is computed once per request even if several places require it (`use_cache=False` turns this off):

```python
from typing import Annotated

from fastapi import Depends, FastAPI
from fastapi.testclient import TestClient

app = FastAPI()
calls = {"n": 0}


def settings() -> dict:
    calls["n"] += 1
    return {"env": "test"}


def repo(cfg: Annotated[dict, Depends(settings)]) -> str:
    return f"repo({cfg['env']})"


@app.get("/")
def handler(cfg: Annotated[dict, Depends(settings)], r: Annotated[str, Depends(repo)]) -> dict:
    return {"repo": r, "settings_calls_this_request": calls["n"]}


print(TestClient(app).get("/").json())
```

```text
{'repo': 'repo(test)', 'settings_calls_this_request': 1}
```

## Gotchas

### Route order

```python
from fastapi import FastAPI
from fastapi.testclient import TestClient

app = FastAPI()


@app.get("/users/{user_id}")
def get_user(user_id: str) -> dict:
    return {"user_id": user_id}


@app.get("/users/me")              # never reached: the route above matches first
def me() -> dict:
    return {"user_id": "the current user"}


print(TestClient(app).get("/users/me").json())
```

```text
{'user_id': 'me'}
```

Routes are checked in declaration order: `/users/me` must be declared before `/users/{user_id}`.

### Partial update

```python
from fastapi import FastAPI
from fastapi.testclient import TestClient
from pydantic import BaseModel


class Patch(BaseModel):
    name: str | None = None
    price: float | None = None


app = FastAPI()
item = {"name": "Pen", "price": 1.5}


@app.patch("/item")
def patch_item(patch: Patch) -> dict:
    item.update(patch.model_dump(exclude_unset=True))     # only fields the client sent
    return item


client = TestClient(app)
print(client.patch("/item", json={"price": 2.0}).json())
print(client.patch("/item", json={"name": None}).json())
```

```text
{'name': 'Pen', 'price': 2.0}
{'name': None, 'price': 2.0}
```

`exclude_unset=True` distinguishes "the field was not sent" from "`null` was sent".

### Blocking the event loop

```python
import time

from fastapi import FastAPI
from fastapi.testclient import TestClient

app = FastAPI()


@app.get("/bad")
async def bad() -> dict:
    time.sleep(0.2)          # blocks the event loop: every other request waits
    return {"ok": True}


@app.get("/good")
def good() -> dict:
    time.sleep(0.2)          # a plain def runs in the thread pool
    return {"ok": True}


print(TestClient(app).get("/bad").json(), TestClient(app).get("/good").json())
```

```text
{'ok': True} {'ok': True}
```

Both handlers "work", but under load `/bad` stalls the whole process: while `time.sleep` runs, the event loop serves no other requests. Tests with a single request will not show this — a load test is needed.

### More

- `TestClient` without `with` does not run the lifespan — resources from `app.state` will be missing.
- Several Uvicorn workers are several processes: global variables and in-memory caches are separate in each.
- `BackgroundTasks` delays releasing the resources of `yield` dependencies until the task finishes.
- Read large uploads as a stream (`UploadFile`, `request.stream()`), not entirely into memory.

## Trade-offs and alternatives

- **FastAPI / Django REST framework / Flask / Litestar**: FastAPI — types and async; Django — "batteries" (ORM, admin, auth); Litestar — a similar approach with more built-in functionality.
- **Validation in Pydantic or in the DB**: Pydantic checks the shape of data; integrity constraints (uniqueness) — only the DB.
- **A sync or async stack**: async wins with many slow external calls; with CPU load and synchronous drivers `def` is simpler and not slower.
- **REST or GraphQL/gRPC**: FastAPI is for REST/JSON; for other protocols there are Strawberry (GraphQL) and grpcio.

## Interview questions

<details><summary>1. What is FastAPI and what is it built on?</summary>

An ASGI framework for HTTP APIs: routing and requests come from Starlette, validation and schemas from Pydantic. The types of function parameters describe both validation and the OpenAPI documentation.

→ [basics](basics.en.md#the-first-application)

</details>

<details><summary>2. How does FastAPI know where to take a parameter from?</summary>

A name from the path template → a path parameter; a simple type → a query parameter; a Pydantic model → the request body; `Header`, `Cookie`, `Depends` — explicitly.

→ [basics](basics.en.md#path-and-query-parameters)

</details>

<details><summary>3. What does FastAPI return for an invalid request?</summary>

422 Unprocessable Content with a list of `detail` errors: `type`, `loc`, `msg`, `input`.

→ [basics](basics.en.md#path-and-query-parameters)

</details>

<details><summary>4. Why `response_model` or a return type?</summary>

Validation and **filtering** of the response: extra fields (for example, a password hash) do not get into the JSON; the model is visible in OpenAPI.

→ [basics](basics.en.md#the-response-model)

</details>

<details><summary>5. When do you write `async def` and when `def`?</summary>

`async def` — if inside there are only non-blocking `await` calls. Blocking code (synchronous drivers, `time.sleep`, heavy computation) goes in `def`: FastAPI runs it in a thread pool. A blocking call in `async def` stalls all requests.

→ [advanced](advanced.en.md#async-def-and-def)

</details>

<details><summary>6. What is a dependency in FastAPI?</summary>

A function (or a class) whose result FastAPI computes before the handler and passes as a parameter: a DB session, the current user, pagination. Dependencies nest and are cached within a request.

→ [advanced](advanced.en.md#dependencies)

</details>

<details><summary>7. How do you release a resource after a request?</summary>

A dependency with `yield`: the code after `yield` runs after the handler (in `finally` — even on an error).

→ [advanced](advanced.en.md#dependencies-with-yield)

</details>

<details><summary>8. How do you replace a dependency in tests?</summary>

`app.dependency_overrides[original] = fake` and `TestClient`; after the test — `clear()`.

→ [advanced](advanced.en.md#tests)

</details>

<details><summary>9. Why is lifespan better than `@app.on_event`?</summary>

One context manager for startup and shutdown: resources are created and closed in one place; `on_event` is deprecated.

→ [advanced](advanced.en.md#lifespan)

</details>

<details><summary>10. Is `BackgroundTasks` suitable for heavy jobs?</summary>

No: the task runs in the same process after the response and is lost on restart. Reliable and long jobs need a queue (Celery, arq, RQ).

→ [advanced](advanced.en.md#background-tasks)

</details>

<details><summary>11. Why may the `/users/me` route not fire?</summary>

Routes are checked in declaration order: if `/users/{user_id}` is declared earlier, it captures `me`. Specific paths are declared before parameterized ones.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>12. How do you implement PATCH with a partial update?</summary>

All model fields are optional, and on update — `model_dump(exclude_unset=True)`: this distinguishes "not sent" from "sent null".

→ [expert](expert.en.md#gotchas)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [14 · Asyncio](../14-asyncio/expert.en.md)
- [C#: ASP.NET Core Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.en.md)

## Sources

- [FastAPI: Path Operation Configuration](https://fastapi.tiangolo.com/tutorial/path-operation-configuration/)
- [FastAPI: Custom Response](https://fastapi.tiangolo.com/advanced/custom-response/)
- [FastAPI: Sub-dependencies (using the cache)](https://fastapi.tiangolo.com/tutorial/dependencies/sub-dependencies/)
- [FastAPI: Body - Updates (partial updates)](https://fastapi.tiangolo.com/tutorial/body-updates/)
- [FastAPI: Path Parameters (order matters)](https://fastapi.tiangolo.com/tutorial/path-params/#order-matters)
- [ASGI specification](https://asgi.readthedocs.io/en/latest/specs/main.html)
- [Starlette: Thread pool](https://www.starlette.io/threadpool/)
