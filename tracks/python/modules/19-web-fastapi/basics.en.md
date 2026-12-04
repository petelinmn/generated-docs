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
updated: 2026-12-04
---

# Web with FastAPI: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [09 · Type hints](../09-type-hints/basics.en.md). The examples were run on Python 3.15.2, FastAPI 0.165, Pydantic 2.14; requests go through `TestClient`, without a server.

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

## Common mistakes

- A required parameter was not passed → 422, not 500: read `detail`.
- Returning an object with secret fields without a response model.
- Mutable state in global variables instead of a DB — it is lost with several workers.
- `async def` with blocking calls (see the [advanced theory](advanced.en.md#async-def-and-def)).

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
