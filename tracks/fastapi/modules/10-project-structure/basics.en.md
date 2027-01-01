---
title: "10 · Application structure: basics"
lang: en
track: fastapi
kind: module
doc: basics
slug: 10-project-structure
part: 2
tags: [fastapi, project-structure, configuration, api-router, layered-architecture]
versions: "FastAPI 0.170, pydantic-settings 2; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 10 · Application structure: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [dependencies](../04-dependencies/basics.en.md), [errors](../05-errors-and-middleware/basics.en.md) · **Time:** ~1 h

## What this module is about

The `main.py` of the "Tea Stall" has grown: addresses, stock rules, the payment system key, all together. By the end of the module the reader can:

- divide an application into parts;
- read settings from the environment with a check;
- open and close shared resources.

## Model: a restaurant

A waiter takes an order in the guest's language and brings the answer but does not cook. A cook knows the recipes and does not know at which table the guest sits. A manager opens the hall in the morning and closes it in the evening. **Routes** are waiters, **domain rules** are the kitchen, **`lifespan`** is the manager.

```mermaid
flowchart TB
  H[HTTP] --> R["routes.py: schemas, statuses"]
  R --> S["service.py: rules"]
  C["config.py: settings"] --> R
  A["app.py: create_app, lifespan, errors"] --> R
  A --> S
```

The arrows go one way: `service.py` imports nothing from `routes.py`.

## Setup

```bash
python -m pip install fastapi httpx pydantic-settings
```

All files are in the folder `shop` with an empty `__init__.py`.

## Settings

`shop/config.py`:

```python
from functools import lru_cache

from pydantic import Field, SecretStr
from pydantic_settings import BaseSettings, SettingsConfigDict


class Settings(BaseSettings):
    model_config = SettingsConfigDict(env_prefix="SHOP_", env_file=".env")

    payment_key: SecretStr  # no default: the application must not start without it
    max_items: int = Field(default=10, gt=0)
    debug: bool = False


@lru_cache
def get_settings() -> Settings:
    return Settings()
```

The class reads `SHOP_PAYMENT_KEY`, `SHOP_MAX_ITEMS` and turns strings into the needed types. `SecretStr` does not show the value in a log. `lru_cache` creates the settings once.

## Rules

`shop/service.py`:

```python
from dataclasses import dataclass, field


class OutOfStock(Exception):
    pass


class UnknownTea(Exception):
    pass


@dataclass
class Shop:
    """The rules of the shop. Knows nothing about HTTP."""

    stock: dict[str, int] = field(default_factory=lambda: {"Sencha": 5, "Assam": 0})

    def order(self, tea: str, count: int) -> int:
        if tea not in self.stock:
            raise UnknownTea(tea)
        if self.stock[tea] < count:
            raise OutOfStock(tea)
        self.stock[tea] -= count
        return self.stock[tea]
```

## Routes

`shop/routes.py`:

```python
from typing import Annotated

from fastapi import APIRouter, Depends, HTTPException, Request
from pydantic import BaseModel, Field

from shop.config import Settings, get_settings
from shop.service import Shop

router = APIRouter(prefix="/orders", tags=["orders"])


def get_shop(request: Request) -> Shop:
    return request.state.shop


class OrderIn(BaseModel):
    tea: str
    count: int = Field(gt=0)


@router.post("", status_code=201)
def place(
    order: OrderIn,
    shop: Annotated[Shop, Depends(get_shop)],
    settings: Annotated[Settings, Depends(get_settings)],
) -> dict[str, int]:
    if order.count > settings.max_items:
        raise HTTPException(422, f"at most {settings.max_items} packs")
    return {"left": shop.order(order.tea, order.count)}
```

## Assembly

`shop/app.py`:

```python
from contextlib import asynccontextmanager

from fastapi import FastAPI, Request
from fastapi.responses import JSONResponse

from shop import routes
from shop.config import get_settings
from shop.service import OutOfStock, Shop, UnknownTea


@asynccontextmanager
async def lifespan(app: FastAPI):
    get_settings()  # fail at the start, not at the first request
    print("open connections")
    yield {"shop": Shop()}
    print("close connections")


def create_app() -> FastAPI:
    app = FastAPI(title="Tea Stall", lifespan=lifespan)
    app.include_router(routes.router, prefix="/api")
    for error, status in ((OutOfStock, 409), (UnknownTea, 404)):
        app.add_exception_handler(error, answer_with(status))
    return app


def answer_with(status: int):
    def handler(request: Request, error: Exception):
        return JSONResponse({"error": type(error).__name__, "about": str(error)}, status)

    return handler
```

`calls.py`:

```python
from fastapi.testclient import TestClient

from shop.app import create_app
from shop.config import get_settings

with TestClient(create_app()) as client:
    for tea, count in (("Sencha", 2), ("Assam", 1), ("Cola", 1), ("Sencha", 4)):
        response = client.post("/api/orders", json={"tea": tea, "count": count})
        print(tea, count, "→", response.status_code, response.json())
print(get_settings())
```

```bash
SHOP_PAYMENT_KEY=secret-42 SHOP_MAX_ITEMS=3 python calls.py
```

```text
open connections
Sencha 2 → 201 {'left': 3}
Assam 1 → 409 {'error': 'OutOfStock', 'about': 'Assam'}
Cola 1 → 404 {'error': 'UnknownTea', 'about': 'Cola'}
Sencha 4 → 422 {'detail': 'at most 3 packs'}
close connections
payment_key=SecretStr('**********') max_items=3 debug=False
```

Without the key the application does not start:

```bash
python calls.py 2>&1 | grep -A 3 "ValidationError:" | head -n 4
```

```text
pydantic_core._pydantic_core.ValidationError: 1 validation error for Settings
payment_key
  Field required [type=missing, input_value={}, input_type=dict]
    For further information visit https://errors.pydantic.dev/2.14/v/missing
```

Walkthrough:

- `include_router` joined the prefixes: `/api` + `/orders`.
- `lifespan` opened the resources before the first request and closed them after the last. What it gave through `yield` is available as `request.state`.
- `Shop` raises `OutOfStock`, and one place turns it into a `409`. The handler needs no `try`.
- The limit `3` came from the environment, the code did not change.
- In the printed settings there are asterisks instead of the key.

Starting a server for a factory: `uvicorn shop.app:create_app --factory`.

## When to use

| Criterion | One file | By layers (`routes/`, `services/`) | By features (`orders/`, `teas/`) |
|---|---|---|---|
| to start | fast | medium | medium |
| to find everything about orders | easy while small | in three folders | in one |
| to divide between teams | no | hard | easy |

## Try it yourself

<details>
<summary>Move `Shop()` to the module level of `shop/service.py`. Why is this worse?</summary>


The object is created at import, one for all tests and applications: another test sees the stock of the first.


</details>

<details>
<summary>Pass `SHOP_MAX_ITEMS=many`. When does the error appear?</summary>


At the start, with the name of the field, and not at the first order.


</details>

## Beginner mistakes

- ❌ `os.getenv` all over the code → ✅ one settings class.
- ❌ `HTTPException` in the rules → ✅ your own exceptions.
- ❌ Connecting to a database at import → ✅ `lifespan`.

## Summary

- Every file is responsible for one thing.
- Rules are checked without HTTP.
- A settings error is visible at once.

**Next:** responses that come in parts: [module 11](../11-websockets-and-streaming/overview.en.md).

## Related materials

- [Dependency injection](../04-dependencies/overview.en.md)
- [Errors and middleware](../05-errors-and-middleware/overview.en.md)
- [Architecture styles](../../../system-design/modules/11-architecture-styles/overview.en.md)

## Sources

- [FastAPI: bigger applications](https://fastapi.tiangolo.com/tutorial/bigger-applications/)
- [FastAPI: settings](https://fastapi.tiangolo.com/advanced/settings/)
- [FastAPI: lifespan events](https://fastapi.tiangolo.com/advanced/events/)
