---
title: "04 · Dependency injection: expert"
lang: en
track: fastapi
kind: module
doc: expert
slug: 04-dependencies
part: 1
tags: [fastapi, dependency-injection, depends, yield-dependencies, testing]
versions: "FastAPI 0.170; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 04 · Dependency injection: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## Execution order and `scope`

A `yield` dependency has a `scope` parameter: `"request"` (the default) means cleanup after the response is sent; `"function"` right after the handler, before sending.

```python
from typing import Annotated

from fastapi import BackgroundTasks, Depends, FastAPI
from fastapi.responses import StreamingResponse
from fastapi.testclient import TestClient

app = FastAPI()
log: list[str] = []


def resource(name: str):
    def dependency():
        log.append(f"enter {name}")
        yield name
        log.append(f"exit {name}")

    return dependency


outer = resource("request")
inner = resource("function")


@app.get("/stream")
def stream(
    a: Annotated[str, Depends(outer)],
    b: Annotated[str, Depends(inner, scope="function")],
    tasks: BackgroundTasks,
):
    log.append("handler")

    def body():
        log.append("body")
        yield "ok"

    tasks.add_task(log.append, "background")
    return StreamingResponse(body(), background=tasks)


TestClient(app).get("/stream")
print(log)
```

```text
['enter request', 'enter function', 'handler', 'exit function', 'body', 'background', 'exit request']
```

The dependency with `scope="function"` closed before the body was produced; the ordinary one after the body and the background task. So a streaming response from a database needs `request`, and `function` is for a client getting the answer only after `commit`.

## Reference

| Parameter | Value |
|---|---|
| `Depends(dependency)` | a callable: function, class, an instance with `__call__` |
| `use_cache` | `True`: one result per request |
| `scope` | `"request"` or `"function"`, for `yield` dependencies |
| `Security(dependency, scopes=[...])` | like `Depends`, plus OAuth2 scopes |

`def` dependencies run in a thread pool, `async def` ones in the event loop ([module 06](../06-async-and-concurrency/overview.en.md)).

## Gotchas

- An override is keyed by the function object: for the factory `require("admin")` each call gives a new function, so the inner dependency (`role`) is replaced.
- The cache tells dependencies apart by function (and OAuth2 scopes), not by request arguments.
- An exception after `yield` that is not re-raised hides the cause and gives a server error.
- An error in cleanup with `scope="request"` happens after the response is sent: the client will not learn of it.
- A background task must not use a resource from a `scope="function"` dependency.

## Interview questions

<details>
<summary>What is dependency injection?</summary>


An object is received from outside, not created inside.


</details>

<details>
<summary>How many times is a shared dependency called per request?</summary>


Once, unless `use_cache=False` is set.


</details>

<details>
<summary>Why `yield` in a dependency?</summary>


Cleanup of the resource after use.


</details>

<details>
<summary>How to replace the database in tests?</summary>


`app.dependency_overrides[get_session] = fake`.


</details>

<details>
<summary>How does a dependency differ from middleware?</summary>


It gives a value to particular routes and is visible in the contract.


</details>

<details>
<summary>What if a dependency raises `HTTPException`?</summary>


A response with that status, the handler is not called.


</details>

<details>
<summary>How to check permissions for a group of routes?</summary>


`dependencies` on an `APIRouter`.


</details>

<details>
<summary>Where to create a connection pool?</summary>


In `lifespan`.


</details>

<details>
<summary>What does `scope="function"` mean?</summary>


Cleanup before the response is sent.


</details>

<details>
<summary>Can a dependency be a class?</summary>


Yes: the constructor is called.


</details>

## Code review checklist

- Resources are released in `finally`.
- Exceptions after `yield` are re-raised.
- Permission checks sit on the router instead of being repeated.
- Long-lived objects are created once.
- Tests clear overrides.

## Related materials

- [Models and responses](../03-pydantic-models/overview.en.md)
- [Errors and middleware](../05-errors-and-middleware/overview.en.md)
- [Software design](../../../software-design/overview.en.md)

## Sources

- [Dependencies reference](https://fastapi.tiangolo.com/reference/dependencies/)
- [Dependencies with yield: early exit and scope](https://fastapi.tiangolo.com/tutorial/dependencies/dependencies-with-yield/)
- [Advanced dependencies](https://fastapi.tiangolo.com/advanced/advanced-dependencies/)
