---
title: "01 · The first API"
lang: en
track: fastapi
kind: module
doc: overview
slug: 01-first-api
part: 1
levels: [1, 2, 3, 4]
tags: [fastapi, routing, openapi, uvicorn, http]
versions: "FastAPI 0.170; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 01 · The first API

🌐 [Русский](overview.ru.md) · **English**

> FastAPI turns a Python function into an HTTP handler: the decorator sets the method and path, parameter types set parsing and validation, and the documentation is built from the same.

## In short

The module shows a first API: routes and methods, status codes, running under Uvicorn and the automatic OpenAPI documentation.

## Key ideas

- **FastAPI** describes the application, **Uvicorn** accepts connections: two programs joined by the ASGI protocol.
- `@app.get("/path")` registers a function for a method and path.
- A parameter type annotation validates and converts the value; a failure gives 422.
- Returned dictionaries and lists become JSON.
- `/docs` and `/openapi.json` appear without extra code.

## Minimal example

```python
from fastapi import FastAPI
from fastapi.testclient import TestClient

app = FastAPI()


@app.get("/hello/{name}")
def hello(name: str, excited: bool = False):
    return {"message": f"Hello, {name}" + ("!" if excited else "")}


client = TestClient(app)
print(client.get("/hello/Ann").json())
print(client.get("/hello/Ann?excited=true").json())
```

```text
{'message': 'Hello, Ann'}
{'message': 'Hello, Ann!'}
```

## When to use it and when not

| Task | Choice |
|---|---|
| A JSON API, a microservice | FastAPI |
| A site with an admin and forms | [Django](../../../django/overview.en.md) |
| Service-to-service calls over a binary contract | [gRPC](../../../grpc-and-protobuf/overview.en.md) |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | routes, methods, status codes, Uvicorn, documentation |
| [2. Advanced](advanced.en.md) | route order, OpenAPI metadata, `HEAD` and `OPTIONS`, running |
| [3. Expert](expert.en.md) | decorator reference, how the schema is built, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn fastapi 01-first-api level 5` |
| 6. Tests | not created yet — `/learn fastapi 01-first-api level 6` |

## Related materials

- [Web APIs in Python (FastAPI)](../../../python/modules/19-web-fastapi/overview.en.md)
- [Pydantic](../../../python/libraries/pydantic/overview.en.md)
- [Django track](../../../django/overview.en.md)
- [API design](../../../system-design/modules/05-api-design/overview.en.md)
