---
title: "01 · The first API: basics"
lang: en
track: fastapi
kind: module
doc: basics
slug: 01-first-api
part: 1
tags: [fastapi, routing, openapi, uvicorn, http]
versions: "FastAPI 0.170; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 01 · The first API: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** Python: [decorators](../../../python/modules/10-decorators-and-closures/basics.en.md), [type hints](../../../python/modules/09-type-hints/basics.en.md); HTTP: method, path, status code · **Time:** ~1.5 h

## What this module is about

The online shop "Tea Stall" needs an API: a mobile app and a site must fetch the catalogue and add products. Writing HTTP parsing by hand is slow and error-prone. **FastAPI** takes over request parsing, data validation and documentation. By the end of the module the reader can:

- declare routes for different methods and paths;
- run the application and call it;
- set a status code;
- find and use the API documentation.

## Model: a dispatcher and staff

An **API** here is a set of addresses at which programs exchange data as JSON. A **route** is a pair "HTTP method + path" with a function assigned to it. A FastAPI application is like an order desk: by the kind of request (`GET /products`, `POST /products`) it passes the work to the right function and returns its answer.

FastAPI does not accept connections itself. An **ASGI server** does, usually **Uvicorn**: it reads bytes from the network and calls the application. **ASGI** is the agreement between them about which messages to exchange.

```mermaid
flowchart LR
  C["client"] -->|"HTTP"| U["Uvicorn"]
  U -->|"ASGI"| F["FastAPI app"]
  F -->|"match method + path"| H["your function"]
  H -->|"dict / list"| F
  F -->|"JSON"| U
```

## Preparation

```bash
python -m venv venv
source venv/bin/activate          # Windows PowerShell: venv\Scripts\Activate.ps1
python -m pip install "fastapi==0.170.*" uvicorn httpx2
```

`httpx2` is needed by the test client.

## The application

The file `main.py`:

```python
from fastapi import FastAPI

app = FastAPI(title="Tea Shop", version="1.0.0")

PRODUCTS = {1: "Sencha", 2: "Assam"}


@app.get("/products")
def list_products():
    return [{"id": key, "name": name} for key, name in PRODUCTS.items()]


@app.get("/products/{product_id}")
def get_product(product_id: int):
    return {"id": product_id, "name": PRODUCTS.get(product_id, "unknown")}


@app.post("/products", status_code=201)
def create_product(name: str):
    new_id = max(PRODUCTS) + 1
    PRODUCTS[new_id] = name
    return {"id": new_id, "name": name}
```

What happens here:

- `app = FastAPI(...)` creates the application; the title and version go into the documentation.
- `@app.get("/products")` is a decorator: it registers the function for `GET /products`.
- `{product_id}` in the path is a **path parameter**; its name matches the function argument.
- `product_id: int` is a requirement: the value must be an integer.
- `name: str` in `create_product` is not part of the path, so it comes from the query string (`?name=…`). Request bodies are in [module 02](../02-parameters-and-bodies/basics.en.md).
- `status_code=201` means "created" instead of the usual 200.

## Checking without a network

`TestClient` calls the application directly, no server needed. The file `probe.py`:

```python
from fastapi.testclient import TestClient

from main import app

client = TestClient(app)


def show(method, url):
    response = client.request(method, url)
    print(method, url, "->", response.status_code, response.text)


show("GET", "/products")
show("GET", "/products/2")
show("GET", "/products/abc")
show("POST", "/products?name=Oolong")
show("DELETE", "/products/2")
show("GET", "/missing")
```

```text
GET /products -> 200 [{"id":1,"name":"Sencha"},{"id":2,"name":"Assam"}]
GET /products/2 -> 200 {"id":2,"name":"Assam"}
GET /products/abc -> 422 {"detail":[{"type":"int_parsing","loc":["path","product_id"],"msg":"Input should be a valid integer, unable to parse string as an integer","input":"abc"}]}
POST /products?name=Oolong -> 201 {"id":3,"name":"Oolong"}
DELETE /products/2 -> 405 {"detail":"Method Not Allowed"}
GET /missing -> 404 {"detail":"Not Found"}
```

Walkthrough:

- `abc` did not convert to `int`: status **422** and a description of what is wrong and where. The function was not called.
- `DELETE` on an existing path without that method is **405**.
- An unknown path is **404**.

## Running the server

The usual way from a terminal:

```bash
uvicorn main:app --reload
```

`main:app` means "the `app` object from the `main` module"; `--reload` restarts the server after file changes and is for development only. The command runs until `Ctrl+C`, and the application is available at `http://127.0.0.1:8000`.

The same server can be started from code and checked with real HTTP requests right away:

```python
import threading
import time

import httpx2
import uvicorn

from main import app

server = uvicorn.Server(uvicorn.Config(app, host="127.0.0.1", port=8765, log_level="warning"))
thread = threading.Thread(target=server.run)
thread.start()
while not server.started:
    time.sleep(0.05)

response = httpx2.get("http://127.0.0.1:8765/products/1")
print(response.status_code, response.headers["content-type"], response.json())
schema = httpx2.get("http://127.0.0.1:8765/openapi.json").json()
print(schema["info"])
for path, operations in schema["paths"].items():
    print(path, sorted(operations))
print(httpx2.get("http://127.0.0.1:8765/docs").status_code)

server.should_exit = True
thread.join()
```

```text
200 application/json {'id': 1, 'name': 'Sencha'}
{'title': 'Tea Shop', 'version': '1.0.0'}
/products ['get', 'post']
/products/{product_id} ['get']
200
```

## Documentation

FastAPI builds a description of the API in the **OpenAPI** format — a standard JSON from which clients and documentation are generated.

| Address | What |
|---|---|
| `/openapi.json` | the schema itself |
| `/docs` | the interactive Swagger UI page: requests can be sent from it |
| `/redoc` | the ReDoc reference page |

The schema is derived from the code, so it does not drift from it: add a parameter and it appears in the documentation.

## When to use

**Fits:** APIs for web and mobile clients, internal services, a wrapper around a machine learning model.

**Does not fit:** a site with server-rendered pages and an admin — use Django.

| Criterion | FastAPI | [Django](../../../django/overview.en.md) + DRF | Flask |
|---|---|---|---|
| Input validation | from type annotations | serializers | by hand or extensions |
| OpenAPI schema | built in | third-party package | extensions |
| `async` | the main mode | partial | partial |
| ORM and admin | no | yes | no |

## Try it yourself

<details>
<summary>What does `GET /products/99` return?</summary>


200 and `{"id": 99, "name": "unknown"}`. A missing product should rather be 404: how to do that is in [module 03](../03-pydantic-models/basics.en.md) (`HTTPException`).


</details>

<details>
<summary>What happens on `POST /products` without `name`?</summary>


422: a parameter without a default is required.


</details>

## Beginner mistakes

- ❌ Running `python main.py` and expecting a server → ✅ `uvicorn main:app`.
- ❌ `--reload` on a server → ✅ development only.
- ❌ Returning an error with status 200 → ✅ the matching 4xx code.
- ❌ Two handlers for one method and path → ✅ only the first one works.

## Summary

- FastAPI is the application, Uvicorn the server, ASGI joins them.
- A decorator ties a method and path to a function.
- Parameter types give validation and the 422 answer.
- Documentation is built from the code.

**Next:** parameters are so far only in the path and query string. [Module 02](../02-parameters-and-bodies/overview.en.md) adds bodies, headers, forms and files.

## Related materials

- [Web APIs in Python (FastAPI)](../../../python/modules/19-web-fastapi/overview.en.md)
- [Pydantic](../../../python/libraries/pydantic/overview.en.md)
- [Django track](../../../django/overview.en.md)
- [API design](../../../system-design/modules/05-api-design/overview.en.md)

## Sources

- [First Steps](https://fastapi.tiangolo.com/tutorial/first-steps/)
- [Path Parameters](https://fastapi.tiangolo.com/tutorial/path-params/)
- [Uvicorn](https://www.uvicorn.org/)
