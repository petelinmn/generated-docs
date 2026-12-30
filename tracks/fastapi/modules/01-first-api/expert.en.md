---
title: "01 · The first API: expert"
lang: en
track: fastapi
kind: module
doc: expert
slug: 01-first-api
part: 1
tags: [fastapi, routing, openapi, uvicorn, http]
versions: "FastAPI 0.170; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 01 · The first API: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## What the decorator does

`app.get(...)` does not change the function: it creates a route object (`APIRoute`), adds it to the `app.router.routes` list and returns the same function. When the route is created, FastAPI analyses the signature once: for every argument it decides where to take it from and builds validation models. A request only executes that plan.

```mermaid
flowchart TB
  A["import: decorator"] --> B["read signature, build models"]
  C["request"] --> D["match route"] --> E["collect and validate"] --> F["call function"] --> G["serialize result"]
```

The OpenAPI schema is built on first access and cached in `app.openapi_schema`.

## Reference: decorator parameters

| Parameter | Purpose |
|---|---|
| `status_code` | status of a successful response |
| `response_model` | response model ([module 03](../03-pydantic-models/basics.en.md)) |
| `response_class` | response class: JSON, HTML, stream |
| `tags`, `summary`, `description`, `response_description` | documentation |
| `responses` | descriptions of extra statuses |
| `deprecated` | mark as obsolete |
| `operation_id` | operation name in the schema |
| `include_in_schema` | whether to show it in the schema |
| `dependencies` | dependencies with no value ([module 04 in the roadmap](../../overview.en.md)) |
| `name` | name for `url_path_for` |

## What is converted to JSON

The return value goes through serialization that understands more than JSON types.

```python
from datetime import date
from decimal import Decimal

from fastapi import FastAPI
from fastapi.testclient import TestClient

app = FastAPI()


@app.get("/values")
def values():
    return {"price": Decimal("9.90"), "day": date(2026, 12, 30), "tags": {"tea"}, "pair": (1, 2), "none": None}


print(TestClient(app).get("/values").text)
```

```text
{"price":9.9,"day":"2026-12-30","tags":["tea"],"pair":[1,2],"none":null}
```

`Decimal` became a number, a date an ISO 8601 string, a set and a tuple arrays. Exact money is passed as a string or an integer number of cents: a client reads a JSON number as a `float`.

## Gotcha: a repeated route

```python
from fastapi import FastAPI
from fastapi.testclient import TestClient

app = FastAPI()


@app.get("/price")
def price():
    return 500


@app.get("/price")
def price_again():
    return 999


print(TestClient(app).get("/price").json())
```

```text
500
```

There is no error: the second handler is simply never called. A warning about a duplicate `operationId` appears while the schema is built only if the function names coincide too.

## Gotcha: def and async def

FastAPI runs an ordinary function in a thread pool and an `async def` directly in the event loop. A blocking call (`time.sleep`, a synchronous driver) inside `async def` stops all requests of the process. The rule: `await` inside — `async def`, none — `def`. Details are in module 06 of the [roadmap](../../overview.en.md).

## Interview questions

<details>
<summary>What is ASGI?</summary>


The interface between an asynchronous server and an application: the application is an `async` callable with `scope`, `receive`, `send` arguments.


</details>

<details>
<summary>How does FastAPI differ from Uvicorn?</summary>


FastAPI is the application framework, Uvicorn the server that accepts connections and calls the application.


</details>

<details>
<summary>Where does the documentation come from?</summary>


From routes, annotations and Pydantic models, following OpenAPI.


</details>

<details>
<summary>Why is a validation error 422 and not 400?</summary>


The request was parsed syntactically, but its values fail the rules. The status can be changed with a custom exception handler.


</details>

<details>
<summary>What happens with two `GET /a` routes?</summary>


The one declared first runs.


</details>

<details>
<summary>Who answers `HEAD` when only `GET` is declared?</summary>


The `GET` handler. An explicit `app.head` takes priority.


</details>

<details>
<summary>What does a request with a trailing slash do?</summary>


307 to the path without the slash (or the other way round) if another route matches that way.


</details>

<details>
<summary>Where to keep application state with several workers?</summary>


Outside the process: a database, a cache. Process memory is separate.


</details>

<details>
<summary>When to choose `def` and when `async def`?</summary>


`async def` for non-blocking input and output with `await`; `def` for synchronous libraries.


</details>

<details>
<summary>How to change the success status dynamically?</summary>


Declare a parameter of type `Response` and set `response.status_code`.


</details>

## Code review checklist

- Paths name resources, the method expresses the action.
- Fixed paths are declared before parameterised ones.
- Status codes match the outcome.
- No blocking calls in `async def`.
- Service routes and documentation are closed where needed.

## Related materials

- [Web APIs in Python (FastAPI)](../../../python/modules/19-web-fastapi/overview.en.md)
- [Pydantic](../../../python/libraries/pydantic/overview.en.md)
- [Django track](../../../django/overview.en.md)
- [API design](../../../system-design/modules/05-api-design/overview.en.md)

## Sources

- [FastAPI class reference](https://fastapi.tiangolo.com/reference/fastapi/)
- [Concurrency and async / await](https://fastapi.tiangolo.com/async/)
- [JSON Compatible Encoder](https://fastapi.tiangolo.com/tutorial/encoder/)
