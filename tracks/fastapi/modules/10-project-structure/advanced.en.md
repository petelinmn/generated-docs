---
title: "10 · Application structure: advanced"
lang: en
track: fastapi
kind: module
doc: advanced
slug: 10-project-structure
part: 2
tags: [fastapi, project-structure, configuration, api-router, layered-architecture]
versions: "FastAPI 0.170, pydantic-settings 2; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 10 · Application structure: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## What layers give

The stock rules are checked without a client, an application and replacements:

```python
import pytest

from shop.service import OutOfStock, Shop


def test_order_needs_enough_stock():
    shop = Shop(stock={"Sencha": 1})
    assert shop.order("Sencha", 1) == 0
    with pytest.raises(OutOfStock):
        shop.order("Sencha", 1)
```

```bash
python -m pytest -q
```

```text
.                                                                        [100%]
1 passed in 0.11s
```

| Layer | Knows | Does not know |
|---|---|---|
| routes | schemas, statuses, rights | SQL |
| rules | the domain | HTTP, FastAPI |
| storage | SQL, tables | the rules |

A layer is justified if there are decisions in it. A function `get_tea(id)` that only calls `session.get` is an extra hop.

## A folder per feature

```text
shop/
├── app.py            create_app, lifespan, error handlers
├── config.py
├── orders/
│   ├── routes.py     router
│   ├── schemas.py    OrderIn, OrderOut
│   ├── service.py    rules
│   └── models.py     tables
└── catalog/
    └── ...
```

A neighbouring feature addresses `orders.service` and not the tables of `orders.models`. Then the storage can be changed without breaking the neighbours.

## A shared resource as a dependency

Instead of `request.state` a shared resource can be declared as a dependency with `scope="lifespan"`:

```python
from collections.abc import Iterator
from typing import Annotated

from fastapi import Depends, FastAPI
from fastapi.testclient import TestClient


def open_pool() -> Iterator[dict]:
    print("open the pool")
    yield {"queries": 0}
    print("close the pool")


Pool = Annotated[dict, Depends(open_pool, scope="lifespan")]
app = FastAPI()


@app.get("/teas")
def teas(pool: Pool):
    pool["queries"] += 1
    return pool["queries"]


with TestClient(app) as client:
    print([client.get("/teas").json() for _ in range(3)])
```

```text
open the pool
[1, 2, 3]
close the pool
```

It runs once at the start, and the code after `yield` at the stop. The advantage: in tests such a resource is replaced through `dependency_overrides` like any other.

## Versions and shared rules

Routers are nested into each other, and one and the same is connected several times:

```python
from fastapi import APIRouter, Depends, FastAPI, Header, HTTPException
from fastapi.testclient import TestClient


def staff_only(x_role: str = Header("guest")):
    if x_role != "staff":
        raise HTTPException(403, "for staff")


teas = APIRouter(prefix="/teas", tags=["teas"])


@teas.get("")
def list_teas():
    return ["Sencha"]


v1, v2 = APIRouter(prefix="/v1", deprecated=True), APIRouter(prefix="/v2")


@v1.get("/price")
def old_price():
    return {"price": 450}


@v2.get("/price")
def new_price():
    return {"price": {"amount": 450, "currency": "RUB"}}


v1.include_router(teas)
v2.include_router(teas)
v2.include_router(teas, prefix="/admin", dependencies=[Depends(staff_only)])

app = FastAPI()
app.include_router(v1)
app.include_router(v2)

for path, operations in app.openapi()["paths"].items():
    print(path, "(deprecated)" if operations["get"].get("deprecated") else "")
client = TestClient(app)
print(client.get("/v2/admin/teas").status_code, client.get("/v2/admin/teas", headers={"x-role": "staff"}).json())
```

```text
/v1/price (deprecated)
/v1/teas (deprecated)
/v2/price 
/v2/teas 
/v2/admin/teas 
403 ['Sencha']
```

- The old version is marked deprecated, which is visible in `/docs`.
- The role check stands on the whole group `/admin`: a new address in it is protected at once.
- A new version is started only for incompatible changes: an optional field can be added to the old one too.

## Related materials

- [Dependency injection](../04-dependencies/overview.en.md)
- [Errors and middleware](../05-errors-and-middleware/overview.en.md)
- [Architecture styles](../../../system-design/modules/11-architecture-styles/overview.en.md)

## Sources

- [FastAPI: APIRouter reference](https://fastapi.tiangolo.com/reference/apirouter/)
- [Pydantic Settings](https://docs.pydantic.dev/latest/concepts/pydantic_settings/)
