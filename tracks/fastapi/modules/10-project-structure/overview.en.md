---
title: "10 · Application structure"
lang: en
track: fastapi
kind: module
doc: overview
slug: 10-project-structure
part: 2
levels: [1, 2, 3, 4]
tags: [fastapi, project-structure, configuration, api-router, layered-architecture]
versions: "FastAPI 0.170, pydantic-settings 2; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 10 · Application structure

🌐 [Русский](overview.ru.md) · **English**

> A growing application is divided into routers, domain rules that do not know about HTTP, and settings from the environment. The function `create_app` assembles everything.

## In short

The module lays an order service out in files, reads settings with type checking, opens resources in `lifespan` and turns domain errors into responses in one place.

## Key ideas

- `APIRouter` is a part of an application with its own prefix and dependencies.
- Settings are checked at the start, secrets are not printed.
- Shared resources are opened by `lifespan` and not by importing a module.
- Rules raise their own exceptions, the border chooses the status.
- As many layers as bring benefit.

## Minimal example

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

## When to use it and when not

| Size | Structure |
|---|---|
| up to 10 addresses | one file |
| several entities | routers and a shared `service` |
| several teams | a folder per feature, explicit borders |
| different consumers | separate applications or services |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `APIRouter`, settings from the environment, `lifespan`, a factory |
| [2. Advanced](advanced.en.md) | layers and domain errors, splitting by features, versions |
| [3. Expert](expert.en.md) | applications inside an application, OpenAPI, module borders, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn fastapi 10-project-structure level 5` |
| 6. Tests | not created yet — `/learn fastapi 10-project-structure level 6` |

## Related materials

- [Dependency injection](../04-dependencies/overview.en.md)
- [Errors and middleware](../05-errors-and-middleware/overview.en.md)
- [Architecture styles](../../../system-design/modules/11-architecture-styles/overview.en.md)
