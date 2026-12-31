---
title: "04 · Dependency injection: basics"
lang: en
track: fastapi
kind: module
doc: basics
slug: 04-dependencies
part: 1
tags: [fastapi, dependency-injection, depends, yield-dependencies, testing]
versions: "FastAPI 0.170; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 04 · Dependency injection: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 03](../03-pydantic-models/basics.en.md), [request parameters](../02-parameters-and-bodies/basics.en.md) · **Time:** ~1.5 h

## What this module is about

In the "Tea Stall" API many routes repeat the same things: pagination, finding the user by a token, opening and closing a database session. Copies of such code drift apart: one route forgot the check, another did not close the connection. By the end of the module the reader can:

- move common code into a dependency;
- hand out a resource and release it reliably;
- replace a dependency in a test.

## Model: an order to a supplier

**Dependency injection** is a technique where a function does not create the object it needs but declares it in its parameters, and it is passed from outside. A cook does not go for groceries: they are on the table when the cook arrives.

In FastAPI the supplier is the framework. A **dependency** is a plain function; `Depends(function)` asks to call it before the handler and pass the result.

```mermaid
flowchart LR
  R["GET /orders?limit=10<br/>X-Token: t-anna"] --> P["paging(offset, limit)"]
  R --> U["current_user(x_token)"]
  P --> H["orders(user, page)"]
  U --> H
  U -. "401" .-> E["response, handler not called"]
```

## Shared parameters and the user

The `main.py` file:

```python
from typing import Annotated

from fastapi import Depends, FastAPI, Header, HTTPException, Query

app = FastAPI()

PRODUCTS = [f"tea-{n}" for n in range(1, 8)]


def paging(offset: Annotated[int, Query(ge=0)] = 0, limit: Annotated[int, Query(ge=1, le=100)] = 3):
    return {"offset": offset, "limit": limit}


Paging = Annotated[dict, Depends(paging)]


def current_user(x_token: Annotated[str | None, Header()] = None) -> str:
    users = {"t-anna": "anna", "t-root": "root"}
    if x_token not in users:
        raise HTTPException(401, "unknown token")
    return users[x_token]


User = Annotated[str, Depends(current_user)]


@app.get("/products")
def products(page: Paging):
    return PRODUCTS[page["offset"]:page["offset"] + page["limit"]]


@app.get("/orders")
def orders(user: User, page: Paging):
    return {"user": user, **page}
```

Requests, the `calls.py` file:

```python
from fastapi.testclient import TestClient

from main import app

client = TestClient(app)
print(client.get("/products").json())
print(client.get("/products?offset=5").json())
print(client.get("/products?limit=500").json()["detail"][0]["loc"])
response = client.get("/orders")
print(response.status_code, response.json())
print(client.get("/orders?limit=10", headers={"X-Token": "t-anna"}).json())
params = client.get("/openapi.json").json()["paths"]["/orders"]["get"]["parameters"]
print([p["name"] for p in params])
```

```bash
python calls.py
```

```text
['tea-1', 'tea-2', 'tea-3']
['tea-6', 'tea-7']
['query', 'limit']
401 {'detail': 'unknown token'}
{'user': 'anna', 'offset': 0, 'limit': 10}
['offset', 'limit', 'x-token']
```

Walkthrough:

- The parameters of `paging` are read from the query string the same way as handler parameters: with the same checks. `limit=500` gave an error in `query`.
- `Paging` and `User` are type aliases with a dependency inside. They are written once and used in any route.
- Without a token `current_user` raised `HTTPException`: the `orders` handler did not run.
- The parameters of all dependencies are visible in OpenAPI: `x-token`, `offset`, `limit`. The documentation and clients learn about them with no extra work.

## Resources: `yield`

A database connection must be not only handed out but also returned. A `yield` dependency has two parts: before `yield` is setup, after it is cleanup.

```python
from typing import Annotated

from fastapi import Depends, FastAPI, HTTPException
from fastapi.testclient import TestClient

app = FastAPI()
log: list[str] = []


class Session:
    def commit(self):
        log.append("commit")

    def rollback(self):
        log.append("rollback")

    def close(self):
        log.append("close")


def get_session():
    log.append("open")
    session = Session()
    try:
        yield session
        session.commit()
    except Exception:
        session.rollback()
        raise
    finally:
        session.close()


Db = Annotated[Session, Depends(get_session)]


@app.post("/orders/{quantity}")
def create(quantity: int, db: Db):
    log.append("handler")
    if quantity > 10:
        raise HTTPException(409, "not enough tea")
    return {"quantity": quantity}


client = TestClient(app)
for quantity in (2, 50):
    log.clear()
    print(client.post(f"/orders/{quantity}").status_code, log)
```

```text
200 ['open', 'handler', 'commit', 'close']
409 ['open', 'handler', 'rollback', 'close']
```

- On success the sequence was: `open`, the handler, `commit`, `close`.
- On an error the handler's exception "surfaced" at the `yield` point: `rollback` and `close` ran.
- `raise` inside `except` is required: a swallowed exception leads to a server error instead of the expected answer.

The `Session` class here is a teaching one; with a real library the shape of the dependency is the same.

## Overrides in tests

A test needs neither a real token nor a real database:

```python
from fastapi.testclient import TestClient

from main import app, current_user

client = TestClient(app)
app.dependency_overrides[current_user] = lambda: "tester"
print(client.get("/orders").json())
app.dependency_overrides.clear()
print(client.get("/orders").status_code)
```

```text
{'user': 'tester', 'offset': 0, 'limit': 3}
401
```

The `dependency_overrides` dictionary maps the original function to a replacement. The routes do not change. After a test the dictionary is cleared, otherwise the override stays for the following tests.

## When to use

**A dependency fits** when several routes need the same request data, check or resource, especially if tests will have to replace it.

**It does not fit:** for ordinary computations (a function is enough) and for actions on every request with no result for the handler (that is middleware from [module 05](../05-errors-and-middleware/overview.en.md)).

| Way to reuse | Sees request parameters | Visible in OpenAPI | Replaceable in tests |
|---|---|---|---|
| a dependency | yes | yes | `dependency_overrides` |
| a function call in the handler | only the passed ones | no | by patching the name |
| middleware | the whole request | no | by rebuilding the application |
| a decorator | hard | no | hard |

## Try it yourself

<details>
<summary>Request `/orders` with a wrong token and `limit=500`. What comes back?</summary>


401 `unknown token`, with no mention of `limit`. FastAPI resolves dependencies in parameter order: `current_user` is declared first and raises, so it never gets to a 422 answer.


</details>

<details>
<summary>What does `yielddep` print if `try` is removed, leaving `yield session`, `session.close()`?</summary>


On an error `close` will not run: the exception interrupts the function at the `yield` point. Cleanup is written in `finally`.


</details>

## Beginner mistakes

- ❌ `Depends(paging())` → ✅ `Depends(paging)`: the function itself is passed.
- ❌ Cleanup without `finally` → ✅ `try` and `finally`.
- ❌ A global database session for the whole application → ✅ a session per request.
- ❌ An override left after a test → ✅ `dependency_overrides.clear()`.

## Summary

- `Depends` puts a function's result into the handler.
- A dependency's parameters are part of the route contract.
- `yield` gives setup and cleanup around the handler.
- Dependencies are replaced in tests without changing the code.

**Next:** dependencies raise `HTTPException`, but an application also has its own exceptions, and the client needs one error format. That is [module 05](../05-errors-and-middleware/overview.en.md).

## Related materials

- [Models and responses](../03-pydantic-models/overview.en.md)
- [Errors and middleware](../05-errors-and-middleware/overview.en.md)
- [Software design](../../../software-design/overview.en.md)

## Sources

- [Dependencies](https://fastapi.tiangolo.com/tutorial/dependencies/)
- [Dependencies with yield](https://fastapi.tiangolo.com/tutorial/dependencies/dependencies-with-yield/)
- [Testing dependencies with overrides](https://fastapi.tiangolo.com/advanced/testing-dependencies/)
