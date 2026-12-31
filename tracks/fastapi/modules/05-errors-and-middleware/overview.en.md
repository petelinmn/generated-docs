---
title: "05 · Errors and middleware"
lang: en
track: fastapi
kind: module
doc: overview
slug: 05-errors-and-middleware
part: 1
levels: [1, 2, 3, 4]
tags: [fastapi, error-handling, middleware, cors, problem-details]
versions: "FastAPI 0.170; Starlette 1.11; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 05 · Errors and middleware

🌐 [Русский](overview.ru.md) · **English**

> Errors are turned into clear responses by exception handlers, and common actions on all requests go into middleware.

## In short

The module covers `HTTPException`, custom exceptions, validation errors, middleware and CORS.

## Key ideas

- An expected error is a 4xx response with a clear body.
- Business code raises its own exceptions, and a handler translates them into HTTP.
- Middleware wraps every request.
- The middleware added last runs first.
- CORS is a browser rule, not API protection.

## Minimal example

```python
from fastapi import FastAPI, HTTPException, Request
from fastapi.responses import JSONResponse

app = FastAPI()
STOCK = {"sencha": 3}


class OutOfStock(Exception):
    def __init__(self, product: str, left: int):
        self.product, self.left = product, left


@app.exception_handler(OutOfStock)
def out_of_stock(request: Request, error: OutOfStock):
    return JSONResponse(
        status_code=409,
        content={"code": "out_of_stock", "product": error.product, "left": error.left},
    )


def reserve(product: str, quantity: int) -> int:
    """Business logic: knows nothing about HTTP."""
    left = STOCK.get(product, 0)
    if quantity > left:
        raise OutOfStock(product, left)
    return left - quantity


@app.get("/reserve/{product}")
def reserve_product(product: str, quantity: int = 1):
    if product not in STOCK:
        raise HTTPException(404, "no such product")
    return {"left": reserve(product, quantity)}
```

```python
from fastapi.testclient import TestClient

from main import app

client = TestClient(app)
for url in ("/reserve/sencha", "/reserve/puer", "/reserve/sencha?quantity=5",
            "/reserve/sencha?quantity=two", "/nowhere"):
    response = client.get(url)
    print(response.status_code, response.json())
```

```bash
python calls.py
```

```text
200 {'left': 2}
404 {'detail': 'no such product'}
409 {'code': 'out_of_stock', 'product': 'sencha', 'left': 3}
422 {'detail': [{'type': 'int_parsing', 'loc': ['query', 'quantity'], 'msg': 'Input should be a valid integer, unable to parse string as an integer', 'input': 'two'}]}
404 {'detail': 'Not Found'}
```

## When to use it and when not

| Task | Tool |
|---|---|
| A refusal in one route | `HTTPException` |
| A domain error | your own exception and a handler |
| Headers, logs, a request identifier | middleware |
| Permission checks for some routes | a dependency |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `HTTPException`, custom exceptions, middleware, CORS |
| [2. Advanced](advanced.en.md) | one error format, middleware order, unexpected errors |
| [3. Expert](expert.en.md) | pure ASGI middleware, limits of `BaseHTTPMiddleware`, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn fastapi 05-errors-and-middleware level 5` |
| 6. Tests | not created yet — `/learn fastapi 05-errors-and-middleware level 6` |

## Related materials

- [Dependency injection](../04-dependencies/overview.en.md)
- [Models and responses](../03-pydantic-models/overview.en.md)
- [Middleware in Go](../../../go-web/modules/03-middleware/overview.en.md)
- [05 · Errors and input validation (Rust web)](../../../rust-web/modules/05-errors-and-validation/overview.en.md)
- [12 · ASGI and FastAPI internals (FastAPI)](../12-asgi-internals/overview.en.md)
