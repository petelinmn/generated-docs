---
title: "12 · ASGI and FastAPI internals: basics"
lang: en
track: fastapi
kind: module
doc: basics
slug: 12-asgi-internals
part: 3
tags: [fastapi, asgi, starlette, dependency-injection, introspection]
versions: "FastAPI 0.170, Starlette 1.11; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 12 · ASGI and FastAPI internals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [asynchrony](../06-async-and-concurrency/basics.en.md), [middleware](../05-errors-and-middleware/expert.en.md) · **Time:** ~1 h

## What this module is about

The handler `def tea(tea_id: int)` somehow gets a number from the address, and Uvicorn somehow can run both FastAPI and Django. There is no magic: there is an agreement on three arguments. By the end of the module the reader can:

- explain how a server talks to an application;
- call an application without a server.

## Model: a post office window

**ASGI** (Asynchronous Server Gateway Interface) is the rules of a window between a server and an application. For every request the server passes an envelope with the return address (`scope`), a slot to take letters from (`receive`) and a slot to drop them into (`send`). The server does not know what happens behind the window. So servers and frameworks are interchangeable.

```mermaid
sequenceDiagram
  participant U as Uvicorn
  participant A as application
  U->>A: app(scope, receive, send)
  A->>U: await receive()
  U-->>A: http.request, body
  A->>U: send http.response.start, 200
  A->>U: send http.response.body
```

## Setup

```bash
python -m pip install fastapi
```

## An application without a framework

The file `raw.py`:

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

```bash
python raw.py
```

```text
{'type': 'http.response.start', 'status': 200, 'headers': [(b'content-type', b'application/json')]}
{'type': 'http.response.body', 'body': b'{"method": "POST", "path": "/orders", "body": {"tea": "Sencha"}}'}
```

Walkthrough:

- `scope` describes the request: the method, the path, the query string, the headers. All network values are bytes.
- The body comes separately, through `receive`, and may come in parts: then `more_body` is `True`.
- A response is two messages: a start with the status and a body. There may be many body parts, [streams](../11-websockets-and-streaming/basics.en.md) are built on this.
- This is a real application: `uvicorn raw:app` runs it.

## FastAPI is such a function too

The file `fast.py`:

```python
import asyncio

from fastapi import FastAPI

app = FastAPI()


@app.get("/teas/{tea_id}")
def tea(tea_id: int, q: str = ""):
    return {"id": tea_id, "q": q}


async def call(path, query=b""):
    scope = {"type": "http", "method": "GET", "path": path, "query_string": query, "headers": []}

    async def receive():
        return {"type": "http.request", "body": b"", "more_body": False}

    async def send(message):
        print(message.get("status", ""), message.get("body", b"").decode())

    await app(scope, receive, send)


asyncio.run(call("/teas/7", b"q=green"))
asyncio.run(call("/teas/seven"))
```

```bash
python fast.py
```

```text
200 
 {"id":7,"q":"green"}
422 
 {"detail":[{"type":"int_parsing","loc":["path","tea_id"],"msg":"Input should be a valid integer, unable to parse string as an integer","input":"seven"}]}
```

`app` is called with the same three arguments. The difference is that the path `7` turned into a number, `seven` into a `422` response, and the dictionary into JSON. Who does this:

| Layer | Adds |
|---|---|
| Uvicorn | sockets, parsing HTTP, calling the application |
| Starlette | routes, `Request`, `Response`, middleware |
| Pydantic | validation and conversion |
| FastAPI | reading signatures, dependencies, OpenAPI |

## When to use

| Criterion | FastAPI | Starlette | Pure ASGI |
|---|---|---|---|
| validation | yes | by hand | by hand |
| documentation | yes | no | no |
| code per address | little | medium | a lot |

## Try it yourself

<details>
<summary>Remove the first `send` in `raw.py`. What does a real server do?</summary>


Uvicorn considers the response wrong: a body before the start. The client gets a `500`, the log has a protocol error.


</details>

<details>
<summary>Why is `scope["type"]` checked in `raw.py`?</summary>


`lifespan` and `websocket` come with the same call. They have other messages.


</details>

## Beginner mistakes

- ❌ Thinking that `request.body()` is already in memory → ✅ the body is read in parts.
- ❌ Looking for magic in the decorator → ✅ it only registers a function.

## Summary

- ASGI is an agreement on three arguments and dictionaries.
- The server does not know about the framework, and vice versa.
- FastAPI is made of understandable layers.

**Next:** how to run all this under load: [module 13](../13-production/overview.en.md).

## Related materials

- [Errors and middleware](../05-errors-and-middleware/overview.en.md)
- [Asynchrony and concurrency](../06-async-and-concurrency/overview.en.md)
- [Asynchrony in Django](../../../django/modules/12-async-and-tasks/overview.en.md)
- [axum, hyper and tower](../../../rust-web/modules/01-axum-hyper-tower/overview.en.md)

## Sources

- [ASGI specification: HTTP](https://asgi.readthedocs.io/en/latest/specs/www.html)
- [Starlette: applications](https://www.starlette.io/applications/)
