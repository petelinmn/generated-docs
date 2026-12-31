---
title: "Exercises: 12 · ASGI and FastAPI internals"
lang: en
track: fastapi
kind: module
doc: exercises
slug: 12-asgi-internals
part: 3
tags: [fastapi, asgi, starlette, dependency-injection, introspection]
versions: "FastAPI 0.170, Starlette 1.11; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Exercises: 12 · ASGI and FastAPI internals

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A body in parts

**Task:** fix `raw.py` so that it accepts a body of several parts.

<details>
<summary>Solution</summary>


```python
body = b""
while True:
    message = await receive()
    body += message.get("body", b"")
    if not message.get("more_body", False):
        break
```

In real code limit the size, otherwise a client fills the memory.


</details>

## 2. Middleware with the response time

**Task:** add the header `x-duration-ms` without breaking WebSocket and streams.

<details>
<summary>Hint</summary>


Wrap `send` and change only `http.response.start`.


</details>

<details>
<summary>Solution</summary>


```python
class Timing:
    def __init__(self, app):
        self.app = app

    async def __call__(self, scope, receive, send):
        if scope["type"] != "http":
            return await self.app(scope, receive, send)
        started = time.perf_counter()

        async def send_with_time(message):
            if message["type"] == "http.response.start":
                spent = f"{(time.perf_counter() - started) * 1000:.0f}".encode()
                message = {**message, "headers": [*message["headers"], (b"x-duration-ms", spent)]}
            await send(message)

        await self.app(scope, receive, send_with_time)
```

This is the time until the start of the response: nothing more is known when the headers are sent.


</details>

## 3. Dependencies in the mini-framework

**Task:** add support for `Annotated[T, Depends(f)]` without nesting to `Mini`.

<details>
<summary>Solution</summary>


Check the metadata of the annotation in `register`:

```python
meta = getattr(kind, "__metadata__", ())
depends = next((m for m in meta if isinstance(m, Depends)), None)
if depends:
    plan.append((name, "depends", make_plan(depends.function, path), depends.function))
    continue
```

Move building the plan into `make_plan(function, path)`. For a request run the dependency's plan with the same `run` and put the result into `values`. Nesting comes by itself: `make_plan` calls itself. To reuse a result within a request keep a dictionary `function → value`.


</details>
