---
title: "05 · Errors and middleware: basics"
lang: en
track: fastapi
kind: module
doc: basics
slug: 05-errors-and-middleware
part: 1
tags: [fastapi, error-handling, middleware, cors, problem-details]
versions: "FastAPI 0.170; Starlette 1.11; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 05 · Errors and middleware: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 04](../04-dependencies/basics.en.md), [response statuses](../03-pydantic-models/basics.en.md) · **Time:** ~1.5 h

## What this module is about

A "Tea Stall" customer orders five packs while there are three in stock. This is not a server failure: the client must learn what happened and how many are left. Besides, every response needs a request identifier for searching the logs, and a web storefront at another address needs permission to call the API. By the end of the module the reader can:

- answer expected errors;
- separate business errors from HTTP;
- write middleware and configure CORS.

## Model: an onion

**Middleware** is a layer around the application: it gets the request before the handler and the response after it. The layers are nested like an onion.

```mermaid
flowchart LR
  C[client] --> A[middleware A] --> B[middleware B] --> H[handler]
  H --> B2[B after] --> A2[A after] --> C2[client]
```

An **exception handler** is a function that receives a raised exception and builds a response from it.

## Errors

The `main.py` file:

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

The `calls.py` file:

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

Walkthrough of the output lines:

- 200: all is well.
- 404 from `HTTPException`: the body is `{"detail": ...}`.
- 409 from a custom exception. The `reserve` function knows nothing about HTTP, so it can be called from a console command or a background task.
- 422 was built by FastAPI itself: input is checked before the handler.
- 404 for an unknown address: there is no route.

Choosing a status: 400 the request cannot be understood, 401 it is unknown who this is, 403 not allowed, 404 no such thing, 409 it contradicts the current state, 422 the data failed validation, 500 an error of the server itself.

## Middleware

```python
import time

from fastapi import FastAPI, Request
from fastapi.testclient import TestClient

app = FastAPI()
log: list[str] = []


@app.middleware("http")
async def timing(request: Request, call_next):
    log.append("timing: before")
    start = time.perf_counter()
    response = await call_next(request)
    response.headers["X-Duration-Ms"] = f"{(time.perf_counter() - start) * 1000:.1f}"
    log.append("timing: after")
    return response


@app.middleware("http")
async def request_id(request: Request, call_next):
    log.append("request_id: before")
    request.state.request_id = request.headers.get("X-Request-ID", "generated-1")
    response = await call_next(request)
    response.headers["X-Request-ID"] = request.state.request_id
    log.append("request_id: after")
    return response


@app.get("/ping")
def ping(request: Request):
    log.append(f"handler {request.state.request_id}")
    return "pong"


response = TestClient(app).get("/ping", headers={"X-Request-ID": "abc"})
print(log)
print(response.headers["x-request-id"], "x-duration-ms" in response.headers)
```

```text
['request_id: before', 'timing: before', 'handler abc', 'timing: after', 'request_id: after']
abc True
```

- `call_next` passes the request on and returns the response. Code before it runs "on the way in", after it "on the way out".
- `request_id` is declared **later**, so it became the outer layer: it met the request first and saw the response last.
- `request.state` is a place for data of the current request.
- Without `await call_next` the handler will not run.

## CORS

A browser does not give a page's script a response from another address (an **origin**: scheme, host and port) until the server allows it with headers. This is CORS (Cross-Origin Resource Sharing). Before a "non-simple" request the browser sends a **preflight** — an `OPTIONS` request asking whether the method and headers are allowed.

```python
from fastapi import FastAPI
from fastapi.middleware.cors import CORSMiddleware
from fastapi.testclient import TestClient

app = FastAPI()
app.add_middleware(
    CORSMiddleware,
    allow_origins=["https://shop.example"],
    allow_methods=["GET", "POST"],
    allow_headers=["Authorization"],
)


@app.get("/products")
def products():
    return ["sencha"]


client = TestClient(app)
for origin in ("https://shop.example", "https://evil.example"):
    response = client.get("/products", headers={"Origin": origin})
    print(origin, response.status_code, response.headers.get("access-control-allow-origin"))

preflight = client.options("/products", headers={
    "Origin": "https://shop.example",
    "Access-Control-Request-Method": "POST",
    "Access-Control-Request-Headers": "Authorization",
})
print(preflight.status_code, preflight.headers["access-control-allow-methods"])
```

```text
https://shop.example 200 https://shop.example
https://evil.example 200 None
200 GET, POST
```

The foreign origin got status 200: the server executed the request, but there is no permission header, and the browser will not give the response to the script. Programs such as `curl` do not check CORS, so it does not replace authentication.

## When to use

**Middleware fits** things that concern all requests and do not depend on a particular route: logs, headers, identifiers, compression.

**It does not fit** when a value must be passed to the handler or permissions are checked on some routes only — those are [dependencies](../04-dependencies/basics.en.md).

| Need | Middleware | Dependency | Exception handler |
|---|---|---|---|
| an action on every request | yes | possible | no |
| a value in the handler | through `request.state` | yes | no |
| turn an exception into a response | awkward | no | yes |

## Try it yourself

<details>
<summary>Swap the declarations of `timing` and `request_id`. What starts `log`?</summary>


`timing: before`: now `timing` is declared later and became the outer one.


</details>

<details>
<summary>Add `quantity=0` to `/reserve/sencha`. What comes back and why is it bad?</summary>


200 and `left: 3`: reserving zero packs was accepted. The rule "quantity from 1" is set on the parameter: `Query(ge=1)`.


</details>

## Beginner mistakes

- ❌ `return {"error": ...}` with status 200 → ✅ a 4xx status.
- ❌ The text of an internal exception in the response → ✅ a general text, details in the log.
- ❌ `HTTPException` in business logic → ✅ your own exception.
- ❌ `allow_origins=["*"]` "to make it work" → ✅ a list of addresses.

## Summary

- Expected errors have a status and a clear body.
- Custom exceptions separate rules from the protocol.
- Middleware are nested layers around the application.
- CORS lets a browser read responses but does not protect the API.

**Next:** `timing` is declared with `async def`, and the handlers with `def`. The difference affects how many requests the server withstands: [module 06](../06-async-and-concurrency/overview.en.md).

## Related materials

- [Dependency injection](../04-dependencies/overview.en.md)
- [Models and responses](../03-pydantic-models/overview.en.md)
- [Middleware in Go](../../../go-web/modules/03-middleware/overview.en.md)

## Sources

- [Handling errors](https://fastapi.tiangolo.com/tutorial/handling-errors/)
- [Middleware](https://fastapi.tiangolo.com/tutorial/middleware/)
- [CORS](https://fastapi.tiangolo.com/tutorial/cors/)
