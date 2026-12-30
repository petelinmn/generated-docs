---
title: "FastAPI"
lang: en
track: fastapi
kind: track
doc: overview
slug: fastapi
tags: [fastapi, python, web, pydantic, openapi]
versions: "FastAPI 0.170, Pydantic 2"
default_level: 4
status: draft
updated: 2026-12-30
---

# FastAPI

🌐 [Русский](overview.ru.md) · **English**

## In short

FastAPI is a framework for HTTP APIs in [Python](../python/overview.en.md). The types in a function signature drive request parsing, validation with [Pydantic](../python/libraries/pydantic/overview.en.md) and the OpenAPI schema. It is built on ASGI and Starlette and works with `async`. [Module 19 of the Python track](../python/modules/19-web-fastapi/overview.en.md) is the first look, this track covers the topic in full.

**Prerequisites:** Python: modules 09, 10 and 14 (types, decorators, asyncio); HTTP.

## How to read the track

Read the modules in order: `basics` first in each, then `advanced`, `expert`, the quiz and exercises if wanted. The running example is the API of the "Tea Shop" online store: products and orders.

Unfamiliar concepts are explained in the [glossary](glossary.en.md): on the site they are tinted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| Python | 3.12+, uv |
| Framework | FastAPI 0.170, Uvicorn |
| Database | SQLite; PostgreSQL in Docker |
| Tests | pytest, `TestClient`, httpx |
| Module code | levels 1–4 have no `code/`; examples are inside the documents |

## Roadmap

The default level of detail for modules is **4** (theory and self-check, no `code/`), see [levels of detail](../../README.en.md#levels-of-detail).

### Part 1. Fundamentals

- [01 · First API](modules/01-first-api/overview.en.md) — routes, methods, Uvicorn, OpenAPI docs
- [02 · Parameters and request bodies](modules/02-parameters-and-bodies/overview.en.md) — path, query string, headers, forms, files
- [03 · Models and responses](modules/03-pydantic-models/overview.en.md) — input and output models, `response_model`, status codes
- [04 · Dependency injection](modules/04-dependencies/overview.en.md) — `Depends`, dependencies with `yield`, overrides in tests
- [05 · Errors and middleware](modules/05-errors-and-middleware/overview.en.md) — exception handlers, middleware, CORS

### Part 2. Advanced topics

- [06 · Async and concurrency](modules/06-async-and-concurrency/overview.en.md) — `def` and `async def`, the thread pool, blocking code
- [07 · Database](modules/07-database/overview.en.md) — SQLAlchemy sessions, transactions, migrations
- [08 · Authentication and authorization](modules/08-security/overview.en.md) — OAuth2, JWT, scopes
- [09 · Testing](modules/09-testing/overview.en.md) — `TestClient`, async tests, a test database
- [10 · Application structure](modules/10-project-structure/overview.en.md) — `APIRouter`, layers, settings, lifespan

### Part 3. Expert topics

- [11 · WebSockets and streaming](modules/11-websockets-and-streaming/overview.en.md) — WebSockets, streaming responses, SSE, background tasks
- [12 · ASGI and internals](modules/12-asgi-internals/overview.en.md) — the ASGI protocol, Starlette, signature analysis
- [13 · Production](modules/13-production/overview.en.md) — processes, timeouts, logs, tracing, Docker

## Related tracks

- [Python](../python/overview.en.md)
- [Django](../django/overview.en.md)
- [SQLAlchemy](../sqlalchemy/overview.en.md)
- [ASP.NET Core](../aspnet-core/overview.en.md)
- [Observability](../observability/overview.en.md)

## Sources

- [FastAPI documentation](https://fastapi.tiangolo.com/)
- [ASGI specification](https://asgi.readthedocs.io/en/latest/)
- [Starlette](https://www.starlette.io/)
