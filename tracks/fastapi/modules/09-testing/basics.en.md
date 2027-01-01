---
title: "09 · Testing: basics"
lang: en
track: fastapi
kind: module
doc: basics
slug: 09-testing
part: 2
tags: [fastapi, testing, pytest, test-client, async-testing]
versions: "FastAPI 0.170, pytest 9; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 09 · Testing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [dependencies](../04-dependencies/basics.en.md), [pytest](../../../python/modules/12-testing-pytest/basics.en.md) · **Time:** ~1 h

## What this module is about

Placing an order in the "Tea Stall" checks the login and the stock and sends a letter. Checking this by hand after every edit is long, and the letters would go to real people. By the end of the module the reader can:

- call an API from a test without a server;
- replace the user and the mail;
- check refusals.

## Model: a flight simulator

A simulator has a real instrument panel, but a screen instead of the sky and an imitation instead of engines. The pilot acts for real, nobody is at risk. `TestClient` is the cockpit: routes, schemas and handlers are real. Dependencies are sockets to which an imitation is connected.

```mermaid
flowchart LR
  T[test] --> C[TestClient]
  C --> A["routing → validation → handler"]
  A --> U["current_user (replaced)"]
  A --> M["mailer (replaced)"]
```

## Setup

```bash
python -m pip install fastapi httpx pytest
```

The application `main.py`:

```python
from typing import Annotated

from fastapi import Depends, FastAPI, HTTPException
from pydantic import BaseModel, Field

app = FastAPI()
STOCK = {"Sencha": 5, "Assam": 0}
LETTERS = []


def current_user() -> str:
    raise HTTPException(401, "log in first")  # the real one checks a token


def mailer():
    def send(to, text):
        raise RuntimeError("a real letter would leave here")

    return send


class OrderIn(BaseModel):
    tea: str
    count: int = Field(gt=0, le=10)


@app.post("/orders", status_code=201)
def place(order: OrderIn, user: Annotated[str, Depends(current_user)], send: Annotated[object, Depends(mailer)]):
    if STOCK.get(order.tea, 0) < order.count:
        raise HTTPException(409, "not enough in stock")
    STOCK[order.tea] -= order.count
    send(user, f"{order.tea} x {order.count}")
    return {"tea": order.tea, "count": order.count, "left": STOCK[order.tea]}
```

The real `current_user` and `mailer` fail here on purpose: if a test forgets to replace them, it is visible.

## Tests

The file `test_orders.py`:

```python
import pytest
from fastapi.testclient import TestClient

import main


@pytest.fixture
def letters():
    return []


@pytest.fixture
def client(letters, monkeypatch):
    monkeypatch.setattr(main, "STOCK", {"Sencha": 5, "Assam": 0})  # fresh data for every test
    main.app.dependency_overrides[main.current_user] = lambda: "anna@example.com"
    main.app.dependency_overrides[main.mailer] = lambda: lambda to, text: letters.append((to, text))
    with TestClient(main.app) as client:
        yield client
    main.app.dependency_overrides.clear()


def test_order_reduces_the_stock_and_sends_a_letter(client, letters):
    response = client.post("/orders", json={"tea": "Sencha", "count": 2})
    assert response.status_code == 201
    assert response.json() == {"tea": "Sencha", "count": 2, "left": 3}
    assert letters == [("anna@example.com", "Sencha x 2")]


@pytest.mark.parametrize(("tea", "count", "status"), [
    ("Assam", 1, 409),    # sold out
    ("Sencha", 6, 409),   # more than there is
    ("Sencha", 0, 422),   # breaks the schema
    ("Sencha", 11, 422),
])
def test_refusals_change_nothing(client, letters, tea, count, status):
    assert client.post("/orders", json={"tea": tea, "count": count}).status_code == status
    assert main.STOCK == {"Sencha": 5, "Assam": 0}
    assert letters == []


def test_login_is_required(client):
    del main.app.dependency_overrides[main.current_user]
    assert client.post("/orders", json={"tea": "Sencha", "count": 1}).status_code == 401
```

```bash
python -m pytest -q
```

```text
......                                                                   [100%]
6 passed in 0.73s
```

Walkthrough:

- **`dependency_overrides`** is a dictionary "real dependency → replacement". The application does not change and does not know about the test.
- The fixture prepares a clean stock and removes the replacements after the test: otherwise the next test would inherit them.
- `with TestClient(...)` runs `lifespan`. Without `with` the connections created at the start do not appear.
- **Refusals** are checked: sold out, too many, wrong data. And every time that the stock and letters are untouched. The schema returned the `422`, the handler was not called.
- The last test removes the replacement and makes sure that a login is obligatory.

## When to use

| Criterion | `TestClient` | `httpx.AsyncClient` | A running server |
|---|---|---|---|
| speed | high | high | low |
| asynchronous fixtures | no | yes | — |
| checks the server settings | no | no | yes |

## Try it yourself

<details>
<summary>Remove the replacement of `mailer`. What happens?</summary>


`TestClient` passes the `RuntimeError` right into the test: this makes finding the cause easier. To get a `500` response a client is created with `raise_server_exceptions=False`.


</details>

<details>
<summary>Remove `dependency_overrides.clear()`. When does this break tests?</summary>


When another file counts on the real dependency. The error appears only with a certain order.


</details>

## Beginner mistakes

- ❌ Checking only `200` → ✅ the body, the state and side effects.
- ❌ Replacing functions inside a handler → ✅ move them into a dependency.
- ❌ Real mail and network in tests → ✅ a replacement.

## Summary

- The whole path of a request is checked in memory.
- The external is connected through dependencies and is therefore replaceable.
- A refusal is checked together with the absence of consequences.

**Next:** how to lay a growing application out in files: [module 10](../10-project-structure/overview.en.md).

## Related materials

- [Dependency injection](../04-dependencies/overview.en.md)
- [The database](../07-database/overview.en.md)
- [Advanced testing in Python](../../../python/modules/13-testing-advanced/overview.en.md)
- [Testing in Django](../../../django/modules/08-testing/overview.en.md)

## Sources

- [FastAPI: testing](https://fastapi.tiangolo.com/tutorial/testing/)
- [FastAPI: testing dependencies](https://fastapi.tiangolo.com/advanced/testing-dependencies/)
