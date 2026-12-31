---
title: "12 · ASGI and FastAPI internals: expert"
lang: en
track: fastapi
kind: module
doc: expert
slug: 12-asgi-internals
part: 3
tags: [fastapi, asgi, starlette, dependency-injection, introspection]
versions: "FastAPI 0.170, Starlette 1.11; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 12 · ASGI and FastAPI internals: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## Lifespan is messages too

```python
import asyncio
from contextlib import asynccontextmanager

from fastapi import FastAPI


@asynccontextmanager
async def lifespan(app):
    print("  opening")
    yield {"pool": "a pool"}
    print("  closing")


app = FastAPI(lifespan=lifespan)


async def server():
    incoming, state = asyncio.Queue(), {}

    async def send(message):
        print(message["type"], "state:", state)

    task = asyncio.create_task(app({"type": "lifespan", "state": state}, incoming.get, send))
    await incoming.put({"type": "lifespan.startup"})
    await asyncio.sleep(0.05)
    print("... serving requests ...")
    await incoming.put({"type": "lifespan.shutdown"})
    await task


asyncio.run(server())
```

```text
  opening
lifespan.startup.complete state: {'pool': 'a pool'}
... serving requests ...
  closing
lifespan.shutdown.complete state: {'pool': 'a pool'}
```

The server calls the application once with the type `lifespan` and keeps the call until the stop. The dictionary from `yield` got into `state`, and the server copies it into the `scope` of every request: hence `request.state`. If the start raises an exception, the server gets `lifespan.startup.failed` and does not start accepting requests.

## The price of layers

```python
import asyncio
import time

from fastapi import FastAPI
from pydantic import BaseModel
from starlette.applications import Starlette
from starlette.responses import JSONResponse, Response
from starlette.routing import Route


async def bare(scope, receive, send):
    await send({"type": "http.response.start", "status": 200, "headers": []})
    await send({"type": "http.response.body", "body": b'{"id": 1}'})


async def home(request):
    return JSONResponse({"id": 1})


class Tea(BaseModel):
    id: int


fast = FastAPI(telemetry={"tracing": False, "metrics": False, "logs": False})


@fast.get("/")
async def tea() -> Tea:
    return Tea(id=1)


async def receive():
    return {"type": "http.request", "body": b"", "more_body": False}


async def send(message): ...


async def measure(app, count=3000):
    for _ in range(300):  # warm up
        await app(new_scope(), receive, send)
    best = float("inf")
    for _ in range(3):
        started = time.perf_counter()
        for _ in range(count):
            await app(new_scope(), receive, send)
        best = min(best, (time.perf_counter() - started) / count)
    return best * 1e6


def new_scope():
    return {"type": "http", "method": "GET", "path": "/", "query_string": b"", "headers": [], "http_version": "1.1"}


for name, app in (("bare ASGI", bare), ("Starlette", Starlette(routes=[Route("/", home)])), ("FastAPI", fast)):
    print(f"{name}: about {asyncio.run(measure(app)):.0f} µs per request")
```

```text
bare ASGI: about 1 µs per request
Starlette: about 14 µs per request
FastAPI: about 55 µs per request
```

A measurement on one computer without a network; the order matters and not the numbers. The layers cost tens or hundreds of microseconds, a database query milliseconds. Speeding the framework up makes sense when the rest is already fast.

## A reference of messages

| `scope` type | Incoming | Outgoing |
|---|---|---|
| `http` | `http.request`, `http.disconnect` | `http.response.start`, `http.response.body` |
| `websocket` | `websocket.connect`, `.receive`, `.disconnect` | `websocket.accept`, `.send`, `.close` |
| `lifespan` | `lifespan.startup`, `.shutdown` | `….complete`, `….failed` |

## The path of a request in FastAPI

1. Uvicorn parses HTTP and creates an asyncio task;
2. the middleware stack;
3. the router goes over the routes in order;
4. reading the body if the plan demands it;
5. `solve_dependencies`: walking the tree, `def` goes to a thread, results are remembered per request;
6. the handler;
7. validating and serializing the response;
8. sending, then the code of dependencies after `yield`.

## Gotchas

- Headers in `scope` are a list of pairs of bytes in lower case: equal names may repeat.
- A body that has been read cannot be read again: middleware that took it must replace `receive`.
- `from __future__ import annotations` turns annotations into strings: FastAPI may not find models declared **inside a function**.
- Routes are tried linearly: `/teas/{id}` before `/teas/new` intercepts the request.
- A decorator without `functools.wraps` hides the signature, and FastAPI sees `*args, **kwargs`.
- `contextvars` set in a `def` dependency are not visible in the handler: a thread has its own copy of the context.
- A handler that returned a `Response` bypasses the `response_model` validation.

## Interview questions

<details>
<summary>What is ASGI?</summary>


An agreement: `app(scope, receive, send)` and message dictionaries.


</details>

<details>
<summary>How is it better than WSGI?</summary>


Waiting takes no thread, there are long connections and WebSocket.


</details>

<details>
<summary>How does FastAPI know where to take a parameter from?</summary>


By the name in the path, the type and explicit `Query`, `Body`, `Header`, `Depends`.


</details>

<details>
<summary>When is a signature read?</summary>


When a route is registered, once.


</details>

<details>
<summary>What does Starlette do and what does FastAPI?</summary>


Starlette does routes, the request and response, middleware; FastAPI parameters, validation, dependencies, OpenAPI.


</details>

<details>
<summary>How does a `def` handler run?</summary>


In the AnyIO thread pool, so as not to stop the loop.


</details>

<details>
<summary>Why is pure ASGI middleware faster?</summary>


There is no extra task and no `Request`, `Response` objects, a stream is not interrupted.


</details>

<details>
<summary>How does the server report that a client left?</summary>


With the message `http.disconnect` in `receive`.


</details>

<details>
<summary>Which is faster, Starlette or FastAPI?</summary>


Starlette, but the difference is small next to a database and a network.


</details>

<details>
<summary>What is `lifespan` for?</summary>


To prepare resources before the first request and close them after the last.


</details>

## Code review checklist

- Middleware passes `websocket` and `lifespan` on.
- A body that was read is given back.
- Your own decorators use `wraps`.
- Specific routes stand before general ones.
- Internal FastAPI functions are not used.

## Related materials

- [Errors and middleware](../05-errors-and-middleware/overview.en.md)
- [Asynchrony and concurrency](../06-async-and-concurrency/overview.en.md)
- [Asynchrony in Django](../../../django/modules/12-async-and-tasks/overview.en.md)
- [axum, hyper and tower](../../../rust-web/modules/01-axum-hyper-tower/overview.en.md)

## Sources

- [ASGI specification: lifespan](https://asgi.readthedocs.io/en/latest/specs/lifespan.html)
- [Starlette: middleware](https://www.starlette.io/middleware/#pure-asgi-middleware)
