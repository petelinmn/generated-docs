---
title: "Web with FastAPI: basics"
lang: en
track: python
kind: module
doc: basics
slug: 19-web-fastapi
part: 3
tags: [fastapi,web-api,pydantic,dependency-injection,openapi,asgi]
versions: "FastAPI 0.165, Pydantic 2.14, Python 3.15"
status: draft
updated: 2026-12-24
---

# Web with FastAPI: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [09 · Type hints](../09-type-hints/basics.en.md), [06 · Exceptions](../06-exceptions-and-context-managers/basics.en.md) · **Time:** ~3 h

## What this module is about

The shop from the track's running example — orders — has so far lived inside scripts. For other programs (a website, a mobile app, a warehouse) to use it, a web service is needed: a process that accepts requests over the network and answers with data. The module shows how to build such a service on FastAPI: describe routes, get validated data from the request, return a response of the right shape and report an error with a clear code.

From earlier modules it uses [type hints](../09-type-hints/basics.en.md): FastAPI reads them and converts and validates input itself — and [exceptions](../06-exceptions-and-context-managers/basics.en.md): errors are reported with them.

By the end of the module the reader can:

- declare routes for the `GET` and `POST` methods with path, query and body parameters;
- describe the shapes of input and output data with Pydantic models;
- return the codes 201, 404, 409 and understand where 422 comes from;
- open the automatic API documentation and check the service with a test client.

## How a web service works

An analogy: an order-collection window in an office. A visitor (the client) submits an application in a standard form. The clerk checks the filled-in fields against the form, rejects wrong applications at once saying what is wrong, and processes the right ones and issues the result on another form. FastAPI plays the clerk at the window: the forms are types and models, the check against them is performed automatically, and only the processing itself is left for you to write.

```mermaid
sequenceDiagram
    participant C as Client
    participant S as Server (Uvicorn)
    participant F as FastAPI
    participant H as Your function
    C->>S: POST /orders (JSON)
    S->>F: ASGI request
    F->>F: find the route, validate data by types
    alt data is invalid
        F-->>C: 422 with a list of errors
    else data is valid
        F->>H: create_order(order)
        H-->>F: OrderOut model
        F-->>C: 201 + JSON
    end
```

New terms:

- **HTTP method** — the kind of action: `GET` reads, `POST` creates or starts an action, `PUT`/`PATCH` modify, `DELETE` removes.
- **Route** — a pairing of "method + path" with a handler function.
- **JSON** — a text data-exchange format; in Python it corresponds to dictionaries, lists, strings and numbers ([the files module](../11-files-and-io/basics.en.md) shows working with it).
- **ASGI** — a standard of interaction between a server and an asynchronous application; the server (Uvicorn) accepts connections, the application (FastAPI) handles requests.
- **Pydantic** — a library that validates and converts data into model objects by type hints.
- **Status code** — a number in the response: 2xx — success, 4xx — client error, 5xx — server error.



## The first application

```python
from fastapi import FastAPI
from fastapi.testclient import TestClient

app = FastAPI()


@app.get("/hello/{name}")
def hello(name: str, excited: bool = False) -> dict[str, str]:
    return {"message": f"Hello, {name}{'!' if excited else '.'}"}


client = TestClient(app)                     # calls the app in-process, no server needed
print(client.get("/hello/Ann").json())
print(client.get("/hello/Ann?excited=true").json())
```

```text
{'message': 'Hello, Ann.'}
{'message': 'Hello, Ann!'}
```

The `@app.get(path)` decorator registers a handler for a method and a path. The return value is serialized to JSON. `TestClient` calls the application directly — that is how tests are written. In Starlette 1.10 (used for these examples) it needs the `httpx2` package: with plain `httpx` it works but emits a `StarletteDeprecationWarning` advising to install `httpx2`.

## Path and query parameters

```python
from typing import Annotated

from fastapi import FastAPI, Path, Query
from fastapi.testclient import TestClient

app = FastAPI()


@app.get("/items/{item_id}")
def read_item(
    item_id: Annotated[int, Path(ge=1)],
    q: Annotated[str | None, Query(max_length=20)] = None,
    tags: Annotated[list[str], Query()] = [],
) -> dict:
    return {"item_id": item_id, "q": q, "tags": tags}


client = TestClient(app)
print(client.get("/items/5?q=red&tags=a&tags=b").json())
r = client.get("/items/abc")
print(r.status_code, r.json()["detail"][0]["type"], r.json()["detail"][0]["loc"])
r = client.get("/items/0")
print(r.status_code, r.json()["detail"][0]["msg"])
```

```text
{'item_id': 5, 'q': 'red', 'tags': ['a', 'b']}
422 int_parsing ['path', 'item_id']
422 Input should be greater than or equal to 1
```

- A name from `{item_id}` in the path is a path parameter; other simple parameters are query string parameters.
- `Annotated[int, Path(ge=1)]`, `Query(max_length=…)` add constraints; `list[str]` in the query is a repeated parameter.
- A value without a default is required; `= None` is optional.
- A conversion or constraint error is a **422** response with a list of errors.

## The request body

```python
from fastapi import FastAPI, status
from fastapi.testclient import TestClient
from pydantic import BaseModel, Field


class ItemIn(BaseModel):
    name: str = Field(min_length=1)
    price: float = Field(gt=0)
    tags: list[str] = []


class ItemOut(BaseModel):
    id: int
    name: str
    price: float


app = FastAPI()
DB: dict[int, ItemIn] = {}


@app.post("/items", status_code=status.HTTP_201_CREATED)
def create_item(item: ItemIn) -> ItemOut:          # the return type is the response model
    item_id = len(DB) + 1
    DB[item_id] = item
    return ItemOut(id=item_id, **item.model_dump())


client = TestClient(app)
r = client.post("/items", json={"name": "Pen", "price": 1.5, "tags": ["office"]})
print(r.status_code, r.json())
r = client.post("/items", json={"name": "", "price": -1})
print(r.status_code, [(e["loc"], e["type"]) for e in r.json()["detail"]])
```

```text
201 {'id': 1, 'name': 'Pen', 'price': 1.5}
422 [(['body', 'name'], 'string_too_short'), (['body', 'price'], 'greater_than')]
```

A parameter with a Pydantic model type is read from the JSON body. `status_code=201` sets the success code, the return type is the response model.

## The response model

```python
from fastapi import FastAPI
from fastapi.testclient import TestClient
from pydantic import BaseModel


class UserOut(BaseModel):
    id: int
    email: str


app = FastAPI()
USERS = {1: {"id": 1, "email": "ann@example.com", "password_hash": "x9f..."}}


@app.get("/users/{user_id}", response_model=UserOut)
def get_user(user_id: int) -> dict:
    return USERS[user_id]                      # extra fields are filtered out by UserOut


print(TestClient(app).get("/users/1").json())
```

```text
{'id': 1, 'email': 'ann@example.com'}
```

The response model validates and **filters** the data: `password_hash` did not get into the JSON. The function's return type works the same way; `response_model=` is needed when the function returns something other than the model (a dict, an ORM object).

## Errors

```python
from fastapi import FastAPI, HTTPException, Request
from fastapi.responses import JSONResponse
from fastapi.testclient import TestClient

app = FastAPI()


class OutOfStock(Exception):
    def __init__(self, sku: str) -> None:
        self.sku = sku


@app.exception_handler(OutOfStock)
async def out_of_stock_handler(request: Request, exc: OutOfStock) -> JSONResponse:
    return JSONResponse(status_code=409, content={"error": "out_of_stock", "sku": exc.sku})


@app.get("/orders/{order_id}")
def get_order(order_id: int) -> dict:
    if order_id != 1:
        raise HTTPException(status_code=404, detail="Order not found")
    return {"id": 1}


@app.post("/buy/{sku}")
def buy(sku: str) -> dict:
    raise OutOfStock(sku)


client = TestClient(app)
r = client.get("/orders/7")
print(r.status_code, r.json())
r = client.post("/buy/pen-1")
print(r.status_code, r.json())
```

```text
404 {'detail': 'Order not found'}
409 {'error': 'out_of_stock', 'sku': 'pen-1'}
```

`HTTPException` is a response with the needed code and `detail`. Your own domain exceptions are turned into responses with `@app.exception_handler` handlers.

## OpenAPI and documentation

```python
from fastapi import FastAPI
from fastapi.testclient import TestClient
from pydantic import BaseModel


class Item(BaseModel):
    name: str
    price: float


app = FastAPI(title="Shop API", version="1.0.0")


@app.post("/items", tags=["items"], summary="Create an item")
def create_item(item: Item) -> Item:
    return item


spec = TestClient(app).get("/openapi.json").json()
print(spec["openapi"], spec["info"])
print(list(spec["paths"]), list(spec["paths"]["/items"]))
print(sorted(spec["components"]["schemas"]))
```

```text
3.1.0 {'title': 'Shop API', 'version': '1.0.0'}
['/items'] ['post']
['HTTPValidationError', 'Item', 'ValidationError']
```

The schema is built from the types automatically. `/docs` is Swagger UI, `/redoc` is ReDoc: you can send requests from the browser in them.

## Running

```console
$ uv add "fastapi[standard]"
$ uv run fastapi dev main.py        # development: auto-reload, http://127.0.0.1:8000/docs
$ uv run fastapi run main.py        # production mode: no reload, listens on 0.0.0.0
$ uv run uvicorn main:app --workers 4
```

`fastapi dev` and `fastapi run` come with `fastapi[standard]` and start the Uvicorn ASGI server. The server commands were not run for this material — the applications were checked through `TestClient`.

## A scenario: an orders API

A minimal orders service: create an order, fetch it, filter the list and pay. State is kept in an in-memory dictionary — for demonstration; in a real service this is a database ([module 20](../20-databases/basics.en.md)).

```python
from typing import Annotated

from fastapi import FastAPI, HTTPException, Query, status
from fastapi.testclient import TestClient
from pydantic import BaseModel, Field


class OrderIn(BaseModel):
    customer: str = Field(min_length=1)
    items: list[str] = Field(min_length=1)
    total: float = Field(gt=0)


class OrderOut(OrderIn):
    id: int
    status: str = "new"


app = FastAPI(title="Orders API")
ORDERS: dict[int, OrderOut] = {}


@app.post("/orders", status_code=status.HTTP_201_CREATED)
def create_order(order: OrderIn) -> OrderOut:
    new = OrderOut(id=len(ORDERS) + 1, **order.model_dump())
    ORDERS[new.id] = new
    return new


@app.get("/orders")
def list_orders(
    customer: Annotated[str | None, Query()] = None,
    limit: Annotated[int, Query(ge=1, le=100)] = 10,
) -> list[OrderOut]:
    found = [o for o in ORDERS.values() if customer is None or o.customer == customer]
    return found[:limit]


@app.get("/orders/{order_id}")
def get_order(order_id: int) -> OrderOut:
    if order_id not in ORDERS:
        raise HTTPException(status_code=404, detail="Order not found")
    return ORDERS[order_id]


@app.post("/orders/{order_id}/pay")
def pay(order_id: int) -> OrderOut:
    order = get_order(order_id)
    if order.status != "new":
        raise HTTPException(status_code=409, detail=f"Order is already {order.status}")
    order.status = "paid"
    return order


client = TestClient(app)
r = client.post("/orders", json={"customer": "ann", "items": ["pen", "book"], "total": 12.5})
print(r.status_code, r.json())
client.post("/orders", json={"customer": "bob", "items": ["ink"], "total": 3})
print(client.get("/orders").json()[1]["customer"], len(client.get("/orders?customer=ann").json()))
print(client.get("/orders/1").json()["status"])
print(client.post("/orders/1/pay").json()["status"])
r = client.post("/orders/1/pay")
print(r.status_code, r.json())
r = client.get("/orders/99")
print(r.status_code, r.json())
r = client.post("/orders", json={"customer": "", "items": [], "total": 0})
print(r.status_code, [(e["loc"][1], e["type"]) for e in r.json()["detail"]])
print(client.get("/orders?limit=0").status_code)
```

Calls go through `TestClient`, so no server is needed. Output (the Starlette warning about `httpx` is omitted):

```text
201 {'customer': 'ann', 'items': ['pen', 'book'], 'total': 12.5, 'id': 1, 'status': 'new'}
bob 1
new
paid
409 {'detail': 'Order is already paid'}
404 {'detail': 'Order not found'}
422 [('customer', 'string_too_short'), ('items', 'too_short'), ('total', 'greater_than')]
422
```

### Walkthrough

- `OrderIn` describes what the client **sends**, `OrderOut` — what the service **returns**: `id` and `status` are added to the input fields. Different models for input and output do not let the client set service fields itself.
- The first output line: code `201` and JSON containing the generated `id: 1` and `status: 'new'`.
- `GET /orders?customer=ann` returned one record of two: the `customer` parameter is optional (`= None`), and the filter is applied only when it is present. `limit` defaults to 10, and the allowed range is 1 to 100.
- A repeated payment is `409 Conflict`: the order is already in the `paid` state, and a conflict with the current state of a resource is conveyed by exactly this code. A non-existent order is `404`.
- Empty fields give **one** `422` response with all three violations at once (`string_too_short`, `too_short`, `greater_than`): the client fixes everything in one go rather than one error at a time.
- The last line: `limit=0` violates `ge=1`, and the handler is not even called.
- The `pay` handler calls `get_order` as an ordinary function: handlers are ordinary Python functions, and they can be reused and tested directly.

## What FastAPI does for you

The scenario code contains almost no service actions because FastAPI takes them on. For each function it reads the signature and by the annotations determines where to take the value from: a name from the path (`{order_id}`) is a path parameter, a parameter with a Pydantic model type is the JSON request body, other simple types are the query string. Then the value is converted to the needed type and checked against the constraints. If the check fails, the handler is not called and the client gets `422` with a description: where (`loc`), what is wrong (`type`, `msg`).

The same happens with the response. The return type (`-> OrderOut`) serves as the response model: the returned object is validated, extra fields are dropped, the result is serialised to JSON. So a response model is a way to guarantee that secret fields do not go out.

The third benefit is documentation. From the same annotations the OpenAPI schema (`/openapi.json`) is built, by which Swagger UI at `/docs` shows all routes and lets you send requests from the browser. The code and the API description do not diverge, because the description is generated from the code.

A handler can be either `def` or `async def`. A plain `def` runs in a thread pool and does not block the application; `async def` runs in the event loop and fits when `await`-compatible libraries are called inside. A blocking call inside `async def` will stop the handling of all requests, so by default it is safer to write `def` until there is an async driver ([more in the advanced theory](advanced.en.md#async-def-and-def)).

## When to use what

| Task | Approach | Why |
|---|---|---|
| a service with a JSON API and auto-documentation | FastAPI | types give validation and OpenAPI |
| a simple prototype without validation | Flask | fewer concepts, but manual validation |
| a site with templates, an admin, an ORM out of the box | Django | everything included |
| an internal callable function, no network needed | an ordinary module | a web layer is excessive |
| streaming notifications to a client | WebSocket or SSE | request-response does not fit |
| a load of thousands of requests, much waiting on the DB | `async def` + an async driver | see [module 14](../14-asyncio/basics.en.md) |

Comparison with other stacks: ASP.NET Core Minimal API ([C#](../../../csharp/modules/14-aspnet-core-minimal-api/overview.en.md)) uses the same principle "route + typed parameters + models"; in both cases the OpenAPI schema is built from code. The difference of FastAPI — data validation is done by Pydantic from Python annotations, without separate attributes.

## Try it yourself

1. Send `"total": "abc"` and `"total": "2.5"` to `POST /orders`. What does the service return?
2. Request `GET /orders?limit=101`. What code and what error type?
3. Send a body that is not JSON to `POST /orders`. What does the service answer?
4. Call `DELETE /orders/1`. Why not `404`?

<details>
<summary>Answers</summary>

1. `"abc"` — `422`, the error type is `float_parsing`. `"2.5"` — `201`: in the normal mode Pydantic converts a numeric string to `float`, and `total` in the response is `2.5`.
2. `422`, type `less_than_equal`: the constraint `le=100` is violated.
3. `422`, the error type is `json_invalid`: the body is not parsed, the handler is not called.
4. `405 Method Not Allowed`: the path `/orders/1` exists, but there is no route for the `DELETE` method. `404` is returned only if there is no suitable path.

</details>

## Common mistakes

- A required parameter was not passed → 422, not 500: read `detail`.
- Returning an object with secret fields without a response model.
- Mutable state in global variables instead of a DB — it is lost with several workers.
- `async def` with blocking calls (see the [advanced theory](advanced.en.md#async-def-and-def)).

## Summary

- A route is a function with the decorator `@app.get/post(path)`; where to take parameters from, FastAPI determines by the annotations.
- Pydantic models describe the request and response body; data errors automatically turn into `422` with a list of violations.
- Status codes convey meaning: `201` created, `404` not found, `409` state conflict, `422` invalid data.
- A response model filters fields and protects against leaking service data.
- OpenAPI documentation is built from code, and `TestClient` lets you check the service without starting a server.

**Next:** for now orders live in a dictionary and are lost on restart. The [next module](../20-databases/basics.en.md) connects a database so that the service stores data permanently.

## Related materials

- [Advanced theory](advanced.en.md): dependencies, lifespan, tests
- [C#: ASP.NET Core Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.en.md)

## Sources

- [FastAPI: First Steps](https://fastapi.tiangolo.com/tutorial/first-steps/)
- [FastAPI: Query Parameters and String Validations](https://fastapi.tiangolo.com/tutorial/query-params-str-validations/)
- [FastAPI: Request Body](https://fastapi.tiangolo.com/tutorial/body/)
- [FastAPI: Response Model](https://fastapi.tiangolo.com/tutorial/response-model/)
- [FastAPI: Handling Errors](https://fastapi.tiangolo.com/tutorial/handling-errors/)
- [FastAPI CLI](https://fastapi.tiangolo.com/fastapi-cli/)
