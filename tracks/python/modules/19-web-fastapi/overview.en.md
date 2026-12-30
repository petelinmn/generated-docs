---
title: "Web with FastAPI"
lang: en
track: python
kind: module
doc: overview
slug: 19-web-fastapi
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [fastapi,web-api,pydantic,dependency-injection,openapi,asgi]
versions: "FastAPI 0.165, Pydantic 2.14, Python 3.15"
status: draft
updated: 2026-12-09
---

# Web with FastAPI

🌐 [Русский](overview.ru.md) · **English**

> HTTP APIs with FastAPI: routes, validation with Pydantic, dependencies, async, automatic OpenAPI documentation and tests.

## In short

**FastAPI** is a framework for HTTP APIs on top of ASGI (Starlette). The signature of a handler function describes everything: path and query parameters, the body (a Pydantic model), the response, dependencies. From it FastAPI builds input validation, output serialization and an OpenAPI schema with interactive `/docs` documentation. Tests are written with `TestClient` without starting a server.

## Key ideas

- Annotation types = validation + documentation.
- Validation errors → 422 with a detailed `detail`.
- The response model filters out extra fields.
- Dependencies (`Depends`) inject sessions, the user, settings; they are replaced in tests.
- `def` runs in a thread pool, `async def` on the event loop: do not block it.
- Application resources go in `lifespan`.

## Minimal example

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

## When to use and when not

| Task | Choice |
|---|---|
| A JSON API, a microservice, a backend for an SPA or a mobile app | FastAPI |
| A site with templates, an admin panel, an ORM out of the box | Django |
| A minimal synchronous service | Flask or FastAPI |
| Thousands of long connections (WebSocket, SSE) | FastAPI/Starlette with async drivers |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | routes, path and query parameters, a Pydantic request body, responses and status codes, errors, OpenAPI, running |
| [2. Advanced theory](advanced.en.md) | dependencies, `async def` and `def`, APIRouter, lifespan, middleware, background tasks, tests and dependency overrides |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | examples and [exercise solutions](code/solutions/) |
| [6. Tests](code/tests/) | `uv run pytest` checks |

## Related materials

- Before: [14 · Asyncio](../14-asyncio/overview.en.md), [09 · Type hints](../09-type-hints/overview.en.md)
- Next: [20 · Databases](../20-databases/overview.en.md), recipe: authentication in FastAPI
- Libraries: pydantic, httpx
- Analogues: [C#: ASP.NET Core Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.en.md)
- [Recipe: background tasks](../../recipes/background-tasks/overview.en.md)
- [Recipe: authentication in FastAPI](../../recipes/fastapi-auth/overview.en.md)
Analogue in JavaScript: [Fastify](../../../javascript/libraries/fastify/overview.en.md)
- [Go HTTP services](../../../golang/modules/12-http-services/overview.en.md)
- [Rust web services](../../../rust/modules/15-web-services/overview.en.md)
- [01 · Project and apps (Django)](../../../django/modules/01-project-and-apps/overview.en.md)
- [01 · The first API (FastAPI)](../../../fastapi/modules/01-first-api/overview.en.md)
