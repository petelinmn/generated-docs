---
title: "Exercises: 05 · Errors and middleware"
lang: en
track: fastapi
kind: module
doc: exercises
slug: 05-errors-and-middleware
part: 1
tags: [fastapi, error-handling, middleware, cors, problem-details]
versions: "FastAPI 0.170; Starlette 1.11; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Exercises: 05 · Errors and middleware

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. An error hierarchy

**Task:** one handler for a family of business errors with different statuses.

<details>
<summary>Hint</summary>


A common base class with a `status` attribute.


</details>

<details>
<summary>Solution</summary>


```python
from fastapi import FastAPI, Request
from fastapi.responses import JSONResponse
from fastapi.testclient import TestClient

app = FastAPI()


class DomainError(Exception):
    status = 400


class NotFound(DomainError):
    status = 404


class Conflict(DomainError):
    status = 409


@app.exception_handler(DomainError)
def domain_error(request: Request, error: DomainError):
    return JSONResponse({"error": type(error).__name__, "message": str(error)}, error.status)


@app.get("/orders/{pk}")
def order(pk: int):
    if pk == 1:
        raise Conflict("already paid")
    raise NotFound(f"order {pk}")


client = TestClient(app)
for pk in (1, 2):
    response = client.get(f"/orders/{pk}")
    print(response.status_code, response.json())
```

```text
409 {'error': 'Conflict', 'message': 'already paid'}
404 {'error': 'NotFound', 'message': 'order 2'}
```


</details>

## 2. A body limit

**Task:** reject large bodies with code 413.

<details>
<summary>Hint</summary>


Check `content-length` and return a response without calling `call_next`.


</details>

<details>
<summary>Solution</summary>


```python
from fastapi import FastAPI, Request
from fastapi.responses import PlainTextResponse
from fastapi.testclient import TestClient

app = FastAPI()


@app.middleware("http")
async def limit_body(request: Request, call_next):
    if int(request.headers.get("content-length", 0)) > 100:
        return PlainTextResponse("too large", status_code=413)
    return await call_next(request)


@app.post("/notes")
def notes(note: dict):
    return note


client = TestClient(app)
print(client.post("/notes", json={"t": "ok"}).status_code)
print(client.post("/notes", json={"t": "x" * 200}).status_code)
```

```text
200
413
```

This protects from accidental large requests; against deliberate ones set a limit at the proxy.


</details>

## 3. The identifier in logs

**Task:** add the request identifier to all log records.

<details>
<summary>Hint</summary>


`contextvars.ContextVar` and a logging filter.


</details>

<details>
<summary>Solution</summary>


```python
current = ContextVar("request_id", default="-")


class RequestIdFilter(logging.Filter):
    def filter(self, record):
        record.request_id = current.get()
        return True
```

A middleware does `current.set(...)` before `call_next`: a value set higher up the chain is visible to the handler.


</details>
