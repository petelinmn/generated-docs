---
title: "05 · Errors and middleware: expert"
lang: en
track: fastapi
kind: module
doc: expert
slug: 05-errors-and-middleware
part: 1
tags: [fastapi, error-handling, middleware, cors, problem-details]
versions: "FastAPI 0.170; Starlette 1.11; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 05 · Errors and middleware: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## Pure ASGI middleware

`@app.middleware("http")` is built on `BaseHTTPMiddleware`: convenient, but `contextvars` changes made in the handler are not visible higher up the chain. Without that layer a middleware is an object called with `(scope, receive, send)`:

```python
from fastapi import FastAPI
from fastapi.testclient import TestClient

app = FastAPI()


class SecurityHeaders:
    def __init__(self, app, frame: str = "DENY"):
        self.app, self.frame = app, frame.encode()

    async def __call__(self, scope, receive, send):
        if scope["type"] != "http":
            await self.app(scope, receive, send)
            return

        async def send_with_headers(message):
            if message["type"] == "http.response.start":
                message["headers"] = [*message["headers"], (b"x-frame-options", self.frame)]
            await send(message)

        await self.app(scope, receive, send_with_headers)


app.add_middleware(SecurityHeaders)


@app.get("/")
def root():
    return "ok"


print(TestClient(app).get("/").headers["x-frame-options"])
```

```text
DENY
```

Such a layer also works with streaming responses with no intermediate objects.

## Ready-made middleware

| Class | What it does |
|---|---|
| `CORSMiddleware` | CORS and preflight |
| `GZipMiddleware` | response compression |
| `TrustedHostMiddleware` | checking the `Host` header |
| `HTTPSRedirectMiddleware` | redirect to HTTPS |

## Gotchas

- `allow_origins=["*"]` with `allow_credentials=True` opens a cookie-based API to any site: list concrete addresses.
- Reading the request body in middleware needs care: the stream is read once.
- `Content-Length` may be absent (chunked): limiting the body size is more reliable at the proxy.
- An `HTTPException` raised **in middleware** is not caught by the handlers: return a response directly.
- `BackgroundTasks` run inside the chain and lengthen the time measured by a layer after the body is sent.

## Interview questions

<details>
<summary>What is middleware?</summary>


A layer around the application for every request.


</details>

<details>
<summary>In what order do they run?</summary>


The one added last is first on the way in and last on the way out.


</details>

<details>
<summary>Why custom exceptions instead of `HTTPException`?</summary>


Business code does not depend on HTTP.


</details>

<details>
<summary>400, 422, 409?</summary>


An unintelligible request; failed validation; a conflict with the state.


</details>

<details>
<summary>What is a preflight?</summary>


An `OPTIONS` request with which a browser asks for permission.


</details>

<details>
<summary>Does CORS protect an API?</summary>


No.


</details>

<details>
<summary>How to change the validation error format?</summary>


A `RequestValidationError` handler.


</details>

<details>
<summary>Why catch the Starlette `HTTPException`?</summary>


The FastAPI class inherits from it; a route 404 is raised by Starlette.


</details>

<details>
<summary>What to return on an unexpected error?</summary>


500 without details, and a log record.


</details>

<details>
<summary>Why is pure ASGI middleware better?</summary>


No `BaseHTTPMiddleware` limitations and less overhead.


</details>

## Code review checklist

- Statuses match the meaning.
- Texts of internal errors do not get out.
- The business layer does not import FastAPI.
- CORS lists addresses.
- Middleware does not read the body without need.

## Related materials

- [Dependency injection](../04-dependencies/overview.en.md)
- [Models and responses](../03-pydantic-models/overview.en.md)
- [Middleware in Go](../../../go-web/modules/03-middleware/overview.en.md)

## Sources

- [Starlette: middleware](https://starlette.dev/middleware/)
- [Advanced middleware](https://fastapi.tiangolo.com/advanced/middleware/)
- [MDN: CORS](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/CORS)
