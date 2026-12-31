---
title: "04 · Dependency injection"
lang: en
track: fastapi
kind: module
doc: overview
slug: 04-dependencies
part: 1
levels: [1, 2, 3, 4]
tags: [fastapi, dependency-injection, depends, yield-dependencies, testing]
versions: "FastAPI 0.170; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 04 · Dependency injection

🌐 [Русский](overview.ru.md) · **English**

> A dependency is a function whose result FastAPI passes into a handler. So the common code of routes is written once and replaced in tests.

## In short

The module covers `Depends`, shared parameters, user checks, `yield` dependencies for resources and dependency overrides in tests.

## Key ideas

- A handler declares what it needs; FastAPI creates it.
- A dependency's parameters come from the request and appear in OpenAPI.
- `yield` splits a dependency into setup and cleanup.
- Within one request a dependency is computed once.
- `dependency_overrides` replaces the implementation in tests.

## Minimal example

```python
from typing import Annotated

from fastapi import Depends, FastAPI, Header, HTTPException, Query

app = FastAPI()

PRODUCTS = [f"tea-{n}" for n in range(1, 8)]


def paging(offset: Annotated[int, Query(ge=0)] = 0, limit: Annotated[int, Query(ge=1, le=100)] = 3):
    return {"offset": offset, "limit": limit}


Paging = Annotated[dict, Depends(paging)]


def current_user(x_token: Annotated[str | None, Header()] = None) -> str:
    users = {"t-anna": "anna", "t-root": "root"}
    if x_token not in users:
        raise HTTPException(401, "unknown token")
    return users[x_token]


User = Annotated[str, Depends(current_user)]


@app.get("/products")
def products(page: Paging):
    return PRODUCTS[page["offset"]:page["offset"] + page["limit"]]


@app.get("/orders")
def orders(user: User, page: Paging):
    return {"user": user, **page}
```

```python
from fastapi.testclient import TestClient

from main import app

client = TestClient(app)
print(client.get("/products").json())
print(client.get("/products?offset=5").json())
print(client.get("/products?limit=500").json()["detail"][0]["loc"])
response = client.get("/orders")
print(response.status_code, response.json())
print(client.get("/orders?limit=10", headers={"X-Token": "t-anna"}).json())
params = client.get("/openapi.json").json()["paths"]["/orders"]["get"]["parameters"]
print([p["name"] for p in params])
```

```bash
python calls.py
```

```text
['tea-1', 'tea-2', 'tea-3']
['tea-6', 'tea-7']
['query', 'limit']
401 {'detail': 'unknown token'}
{'user': 'anna', 'offset': 0, 'limit': 10}
['offset', 'limit', 'x-token']
```

## When to use it and when not

| Task | Tool |
|---|---|
| Shared parameters, the user, a database session | a dependency |
| An action for all requests with no result (logs, headers) | middleware |
| A pure computation with no request or resources | a plain function |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `Depends`, shared parameters, `yield`, overrides in tests |
| [2. Advanced](advanced.en.md) | chains, the per-request cache, classes, router dependencies |
| [3. Expert](expert.en.md) | execution order, `scope`, threads, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn fastapi 04-dependencies level 5` |
| 6. Tests | not created yet — `/learn fastapi 04-dependencies level 6` |

## Related materials

- [Models and responses](../03-pydantic-models/overview.en.md)
- [Errors and middleware](../05-errors-and-middleware/overview.en.md)
- [Software design](../../../software-design/overview.en.md)
- [04 · State and configuration (Rust web)](../../../rust-web/modules/04-state-and-configuration/overview.en.md)
- [07 · The database (FastAPI)](../07-database/overview.en.md)
- [08 · Authentication and authorization (FastAPI)](../08-security/overview.en.md)
- [09 · Testing (FastAPI)](../09-testing/overview.en.md)
- [10 · Application structure (FastAPI)](../10-project-structure/overview.en.md)
