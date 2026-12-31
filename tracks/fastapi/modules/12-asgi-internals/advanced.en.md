---
title: "12 · ASGI and FastAPI internals: advanced"
lang: en
track: fastapi
kind: module
doc: advanced
slug: 12-asgi-internals
part: 3
tags: [fastapi, asgi, starlette, dependency-injection, introspection]
versions: "FastAPI 0.170, Starlette 1.11; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 12 · ASGI and FastAPI internals: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md), [decorators](../../../python/modules/10-decorators-and-closures/basics.en.md) · **Time:** ~1.5 h

## A mini-FastAPI

The best way to understand signature parsing is to write it. The framework below supports a path, query parameters, a body and `422` errors:

```python
import asyncio
import inspect
import json
import re
from urllib.parse import parse_qsl

from pydantic import BaseModel, TypeAdapter, ValidationError


class Mini:
    def __init__(self):
        self.routes = []

    def route(self, method, path):
        pattern = re.compile("^" + re.sub(r"{(\w+)}", r"(?P<\1>[^/]+)", path) + "$")

        def register(function):  # runs once, at import: the signature is read here
            plan = []
            for name, parameter in inspect.signature(function).parameters.items():
                kind = parameter.annotation
                if f"{{{name}}}" in path:
                    source = "path"
                elif isinstance(kind, type) and issubclass(kind, BaseModel):
                    source = "body"
                else:
                    source = "query"
                plan.append((name, source, TypeAdapter(kind), parameter.default))
            self.routes.append((method, pattern, function, plan))
            return function

        return register

    async def __call__(self, scope, receive, send):  # runs for every request
        status, answer = 404, {"detail": "Not Found"}
        for method, pattern, function, plan in self.routes:
            if method == scope["method"] and (match := pattern.match(scope["path"])):
                status, answer = await self.run(function, plan, match.groupdict(), scope, receive)
                break
        await send({"type": "http.response.start", "status": status, "headers": []})
        await send({"type": "http.response.body", "body": json.dumps(answer).encode()})

    async def run(self, function, plan, path, scope, receive):
        sources = {"path": path, "query": dict(parse_qsl(scope["query_string"].decode()))}
        values, errors = {}, []
        for name, source, adapter, default in plan:
            try:
                if source == "body":
                    values[name] = adapter.validate_json((await receive())["body"])
                elif name in sources[source]:
                    values[name] = adapter.validate_python(sources[source][name])
                elif default is not inspect.Parameter.empty:
                    values[name] = default
                else:
                    errors.append([source, name, "missing"])
            except ValidationError as error:
                errors += [[source, name, *e["loc"], e["type"]] for e in error.errors()]
        if errors:
            return 422, {"detail": errors}
        if inspect.iscoroutinefunction(function):
            return 200, await function(**values)
        return 200, await asyncio.to_thread(function, **values)  # do not block the loop


app = Mini()


class Order(BaseModel):
    tea: str
    count: int


@app.route("GET", "/teas/{tea_id}")
def tea(tea_id: int, q: str = ""):
    return {"id": tea_id, "q": q}


@app.route("POST", "/orders")
async def place(order: Order, gift: bool = False):
    return {"accepted": order.tea, "gift": gift}


async def call(method, path, query=b"", body=b""):
    scope = {"type": "http", "method": method, "path": path, "query_string": query, "headers": []}
    parts = []

    async def receive():
        return {"type": "http.request", "body": body, "more_body": False}

    async def send(message):
        parts.append(str(message.get("status", "")) or message["body"].decode())

    await app(scope, receive, send)
    print(method, path, "→", *parts)


async def main():
    await call("GET", "/teas/7", b"q=green")
    await call("GET", "/teas/seven")
    await call("POST", "/orders", b"gift=yes", b'{"tea": "Sencha", "count": 2}')
    await call("POST", "/orders", body=b'{"tea": "Sencha"}')
    await call("GET", "/nothing")


asyncio.run(main())
```

```bash
python mini.py
```

```text
GET /teas/7 → 200 {"id": 7, "q": "green"}
GET /teas/seven → 422 {"detail": [["path", "tea_id", "int_parsing"]]}
POST /orders → 200 {"accepted": "Sencha", "gift": true}
POST /orders → 422 {"detail": [["body", "order", "count", "missing"]]}
GET /nothing → 404 {"detail": "Not Found"}
```

Walkthrough:

- **`register` runs at import.** `inspect.signature` reads names, annotations and default values. For every parameter it is decided where to take it from: it is in the path, then the path; a Pydantic model, then the body; otherwise the query string. FastAPI uses the same rules.
- **`TypeAdapter`** is created once: building the validating code is expensive, calling it is cheap.
- **`__call__` runs for every request**: find a route, fill the parameters by the plan, call the function.
- Errors are collected all at once and contain the source: hence the familiar `["body", "count"]`.
- An ordinary function goes to a thread, an asynchronous one is called directly.

What is missing here: dependencies, `response_model`, security, OpenAPI. OpenAPI is built from the same plan, which is why the documentation does not diverge from the validation.

## The same plan in FastAPI

```python
from typing import Annotated

from fastapi import Depends, FastAPI, Header
from fastapi.dependencies.utils import get_dependant
from pydantic import BaseModel


class Order(BaseModel):
    tea: str


def user(token: Annotated[str, Header()]):
    return token


def place(shop: int, order: Order, name: Annotated[str, Depends(user)], gift: bool = False): ...


plan = get_dependant(path="/shops/{shop}/orders", call=place)
print("path:", [p.name for p in plan.path_params])
print("query:", [p.name for p in plan.query_params])
print("body:", [p.name for p in plan.body_params])
inner = plan.dependencies[0]
print("depends on:", inner.call.__name__, "with headers", [p.name for p in inner.header_params])

app = FastAPI()
layer, names = app.build_middleware_stack(), []
while hasattr(layer, "app"):
    names.append(type(layer).__name__)
    layer = layer.app
print(" → ".join([*names, type(layer).__name__]))
```

```text
path: ['shop']
query: ['gift']
body: ['order']
depends on: user with headers ['token']
ServerErrorMiddleware → ExceptionTelemetryMiddleware → AppBodyLimitMiddleware → ExceptionMiddleware → AsyncExitStackMiddleware → APIRouter → method
```

`get_dependant` returned a tree: a dependency has its own parameters, and they get into the documentation too. The bottom line shows the layers of an application from the outside in. `ServerErrorMiddleware` stands outside and catches everything, `ExceptionMiddleware` is inside and turns an `HTTPException` into a response. Your middleware stands between them.

> ⚠️ `fastapi.dependencies.utils` and `build_middleware_stack` are internal: for studying and not for production code.

## Related materials

- [Errors and middleware](../05-errors-and-middleware/overview.en.md)
- [Asynchrony and concurrency](../06-async-and-concurrency/overview.en.md)
- [Asynchrony in Django](../../../django/modules/12-async-and-tasks/overview.en.md)
- [axum, hyper and tower](../../../rust-web/modules/01-axum-hyper-tower/overview.en.md)

## Sources

- [FastAPI: features and Starlette](https://fastapi.tiangolo.com/features/)
- [Pydantic: TypeAdapter](https://docs.pydantic.dev/latest/concepts/type_adapter/)
- [Python: inspect.signature](https://docs.python.org/3/library/inspect.html#introspecting-callables-with-the-signature-object)
