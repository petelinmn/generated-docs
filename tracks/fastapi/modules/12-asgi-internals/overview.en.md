---
title: "12 · ASGI and FastAPI internals"
lang: en
track: fastapi
kind: module
doc: overview
slug: 12-asgi-internals
part: 3
levels: [1, 2, 3, 4]
tags: [fastapi, asgi, starlette, dependency-injection, introspection]
versions: "FastAPI 0.170, Starlette 1.11; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 12 · ASGI and FastAPI internals

🌐 [Русский](overview.ru.md) · **English**

> An ASGI application is a function with three arguments: `scope`, `receive`, `send`. Starlette adds routes and middleware to it, and FastAPI adds signature parsing, validation and documentation.

## In short

The module calls an application without a server, builds a mini-FastAPI in a hundred lines and shows what happens to a request inside the real one.

## Key ideas

- A server and an application exchange message dictionaries.
- A signature is read once, at import, and is turned into a plan.
- For a request the plan is only executed.
- A `def` handler goes to a thread pool, an `async def` one runs in the loop.
- Middleware is the same ASGI function around another.

## Minimal example

```python
import asyncio
import json


async def app(scope, receive, send):
    """A complete web application without any framework."""
    if scope["type"] != "http":
        return
    message = await receive()
    body = json.loads(message["body"] or "null")
    answer = json.dumps({"method": scope["method"], "path": scope["path"], "body": body}).encode()
    await send({"type": "http.response.start", "status": 200, "headers": [(b"content-type", b"application/json")]})
    await send({"type": "http.response.body", "body": answer})


async def main():
    """Plays the role of the server."""
    scope = {"type": "http", "method": "POST", "path": "/orders", "query_string": b"", "headers": []}

    async def receive():
        return {"type": "http.request", "body": b'{"tea": "Sencha"}', "more_body": False}

    async def send(message):
        print(message)

    await app(scope, receive, send)


if __name__ == "__main__":
    asyncio.run(main())
```

## When to use it and when not

| Task | Level |
|---|---|
| an ordinary API | FastAPI |
| a proxy, web sockets without schemas | Starlette |
| middleware without overhead | pure ASGI |
| understanding strange behaviour | reading ASGI messages |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | the ASGI protocol by hand: scope, receive, send |
| [2. Advanced](advanced.en.md) | your own mini-FastAPI: a signature, validation, routes |
| [3. Expert](expert.en.md) | the path of a request inside, lifespan, the price of layers, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn fastapi 12-asgi-internals level 5` |
| 6. Tests | not created yet — `/learn fastapi 12-asgi-internals level 6` |

## Related materials

- [Errors and middleware](../05-errors-and-middleware/overview.en.md)
- [Asynchrony and concurrency](../06-async-and-concurrency/overview.en.md)
- [Asynchrony in Django](../../../django/modules/12-async-and-tasks/overview.en.md)
- [axum, hyper and tower](../../../rust-web/modules/01-axum-hyper-tower/overview.en.md)
