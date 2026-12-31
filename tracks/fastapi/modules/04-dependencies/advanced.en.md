---
title: "04 · Dependency injection: advanced"
lang: en
track: fastapi
kind: module
doc: advanced
slug: 04-dependencies
part: 1
tags: [fastapi, dependency-injection, depends, yield-dependencies, testing]
versions: "FastAPI 0.170; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 04 · Dependency injection: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## Chains, the cache, classes and a router

A dependency may depend on others: a tree appears. The same dependency in the tree is computed **once per request**.

```python
from typing import Annotated

from fastapi import APIRouter, Depends, FastAPI, Header, HTTPException
from fastapi.testclient import TestClient

app = FastAPI()
log: list[str] = []


def settings():
    log.append("settings")
    return {"currency": "RUB"}


def prices(config: Annotated[dict, Depends(settings)]):
    log.append("prices")
    return f"500 {config['currency']}"


def fresh(config: Annotated[dict, Depends(settings, use_cache=False)]):
    return config


class Limits:
    def __init__(self, limit: int = 3):
        self.limit = limit


def require_admin(x_token: Annotated[str, Header()] = ""):
    if x_token != "t-root":
        raise HTTPException(403, "admins only")


@app.get("/cached")
def cached(a: Annotated[str, Depends(prices)], b: Annotated[dict, Depends(settings)]):
    return a


@app.get("/uncached")
def uncached(a: Annotated[str, Depends(prices)], b: Annotated[dict, Depends(fresh)]):
    return a


@app.get("/limits")
def limits(value: Annotated[Limits, Depends()]):
    return value.limit


admin = APIRouter(prefix="/admin", dependencies=[Depends(require_admin)])


@admin.get("/stats")
def stats():
    return {"orders": 42}


app.include_router(admin)
client = TestClient(app)

for url in ("/cached", "/cached", "/uncached"):
    log.clear()
    client.get(url)
    print(url, log)
print(client.get("/limits?limit=9").json())
print(client.get("/admin/stats").status_code, client.get("/admin/stats", headers={"X-Token": "t-root"}).json())
```

```text
/cached ['settings', 'prices']
/cached ['settings', 'prices']
/uncached ['settings', 'prices', 'settings']
9
403 {'orders': 42}
```

- In `/cached` the `settings` function is needed twice but called once; in the next request again: the cache lives for one request.
- `use_cache=False` forces recomputation.
- `Depends()` with no argument on a parameter typed with a class creates an object of the class; the `__init__` parameters come from the request.
- `dependencies=[...]` on an `APIRouter`, a route or the whole `FastAPI` runs dependencies whose result is not needed: permission checks.

## A dependency factory

A configurable dependency is a function returning a function: `Depends(require("admin"))`. An example is in [exercise 2](exercises.en.md).

## Where to keep long-lived objects

A connection pool or an HTTP client is created once per application in `lifespan`, and the dependency only hands out a connection from it for a request.

## Related materials

- [Models and responses](../03-pydantic-models/overview.en.md)
- [Errors and middleware](../05-errors-and-middleware/overview.en.md)
- [Software design](../../../software-design/overview.en.md)

## Sources

- [Classes as dependencies](https://fastapi.tiangolo.com/tutorial/dependencies/classes-as-dependencies/)
- [Sub-dependencies](https://fastapi.tiangolo.com/tutorial/dependencies/sub-dependencies/)
- [Lifespan events](https://fastapi.tiangolo.com/advanced/events/)
