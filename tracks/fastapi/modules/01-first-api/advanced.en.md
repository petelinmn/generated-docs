---
title: "01 · The first API: advanced"
lang: en
track: fastapi
kind: module
doc: advanced
slug: 01-first-api
part: 1
tags: [fastapi, routing, openapi, uvicorn, http]
versions: "FastAPI 0.170; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 01 · The first API: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## Route order

Routes are tried in declaration order, the first match wins. A fixed path is declared before a path with a parameter.

```python
from fastapi import FastAPI
from fastapi.testclient import TestClient

app = FastAPI()


@app.get("/users/{user_id}")
def by_id(user_id: str):
    return f"user {user_id}"


@app.get("/users/me")
def me():
    return "current user"  # never reached


client = TestClient(app)
print(client.get("/users/me").json())
```

```text
user me
```

## Operation metadata

Everything that helps to read the documentation is set in the decorator and the docstring. Service routes are removed from the schema.

```python
from enum import Enum

from fastapi import FastAPI

app = FastAPI()


class Tag(str, Enum):
    catalog = "catalog"


@app.get("/products", tags=[Tag.catalog], summary="List products", response_description="All products")
def list_products():
    """Return every product in the catalog."""
    return []


@app.get("/old", deprecated=True)
def old():
    return []


@app.get("/health", include_in_schema=False)
def health():
    return {"ok": True}


paths = app.openapi()["paths"]
print(sorted(paths))
operation = paths["/products"]["get"]
for key in ["tags", "summary", "description", "operationId"]:
    print(f"{key}: {operation[key]}")
print("deprecated:", paths["/old"]["get"]["deprecated"])
```

```text
['/old', '/products']
tags: ['catalog']
summary: List products
description: Return every product in the catalog.
operationId: list_products_products_get
deprecated: True
```

- The docstring becomes `description`.
- `operationId` is built from the function name, path and method; client generators make a method name of it.
- `include_in_schema=False` hides a route from the documentation, but it keeps working — this is not protection.

## HEAD, OPTIONS and the trailing slash

A `HEAD` request is answered by the `GET` handler when there is no separate one. When the headers are cheaper to get than the body is to build, declare your own handler with `app.head`.

```python
from fastapi import FastAPI, Response
from fastapi.testclient import TestClient

app = FastAPI()


@app.get("/ping")
def ping():
    return "pong"


@app.head("/report")
def report_size():
    return Response(headers={"x-handler": "head"})


@app.get("/report")
def report():
    return Response("big report", headers={"x-handler": "get"})


@app.delete("/report", status_code=204)
def delete_report():
    return Response(status_code=204)


client = TestClient(app)
for method, url in [("HEAD", "/ping"), ("HEAD", "/report"), ("GET", "/report"), ("OPTIONS", "/ping"), ("DELETE", "/report")]:
    response = client.request(method, url)
    print(method, url, response.status_code, response.headers.get("x-handler") or response.headers.get("allow") or "")
response = client.get("/ping/", follow_redirects=False)
print("/ping/", response.status_code, response.headers.get("location"))
```

```text
HEAD /ping 200 
HEAD /report 200 head
GET /report 200 get
OPTIONS /ping 405 GET, HEAD
DELETE /report 204 
/ping/ 307 http://testserver/ping
```

- `HEAD /ping` was served by the `GET` handler; `/report` used its explicit `HEAD`.
- `OPTIONS` without CORS configured is 405, and `Allow` lists `GET` and `HEAD`.
- A path with a trailing slash is redirected with 307, which preserves method and body. A client that does not follow redirects gets a different answer from the expected one. Turned off with `redirect_slashes=False`.
- A 204 response has no body, so a `Response` without content is returned.

## Turning the documentation off

A public API does not always need an open schema.

```python
from fastapi import FastAPI
from fastapi.testclient import TestClient

app = FastAPI(docs_url=None, redoc_url=None, openapi_url=None)


@app.get("/ping")
def ping():
    return "pong"


client = TestClient(app)
for url in ["/ping", "/docs", "/openapi.json"]:
    print(url, client.get(url).status_code)
```

```text
/ping 200
/docs 404
/openapi.json 404
```

It reduces the visible surface but does not replace authentication.

## Running outside development

| Uvicorn option | Meaning |
|---|---|
| `--host 0.0.0.0` | accept connections from outside the machine or container; only `127.0.0.1` by default |
| `--port` | port, 8000 by default |
| `--workers N` | several processes, each with its own memory |
| `--proxy-headers` | trust `X-Forwarded-*` from the listed proxies |
| `--log-level` | log verbosity |

With several processes, data in module variables (like `PRODUCTS`) differs between them: state is kept in a database or cache.

## Typical mistakes

- Mutable state in a global variable with several processes.
- A verb in the path (`/getProducts`) instead of a resource and a method.
- "It does not open on the server": the application listens on `127.0.0.1` only inside a container.

## Related materials

- [Web APIs in Python (FastAPI)](../../../python/modules/19-web-fastapi/overview.en.md)
- [Pydantic](../../../python/libraries/pydantic/overview.en.md)
- [Django track](../../../django/overview.en.md)
- [API design](../../../system-design/modules/05-api-design/overview.en.md)

## Sources

- [Path Operation Configuration](https://fastapi.tiangolo.com/tutorial/path-operation-configuration/)
- [Metadata and Docs URLs](https://fastapi.tiangolo.com/tutorial/metadata/)
- [Uvicorn settings](https://www.uvicorn.org/settings/)
