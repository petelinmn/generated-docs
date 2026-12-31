---
title: "09 · Testing"
lang: en
track: fastapi
kind: module
doc: overview
slug: 09-testing
part: 2
levels: [1, 2, 3, 4]
tags: [fastapi, testing, pytest, test-client, async-testing]
versions: "FastAPI 0.170, pytest 9; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 09 · Testing

🌐 [Русский](overview.ru.md) · **English**

> A test sends a request right into the application, without a server, and replaces everything external, the user, mail, the database, through `dependency_overrides`.

## In short

The module checks placing an order: success, refusals, a login; then it shows a database with a rollback after every test and an asynchronous test with a fake external service.

## Key ideas

- `TestClient` calls the application in the memory of the process.
- Dependencies are replaced and not the insides of a handler.
- After a refusal one checks that nothing changed.
- Rolling an outer transaction back returns the database to its original state.
- Asynchronous code with shared resources needs an asynchronous test.

## Minimal example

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

## When to use it and when not

| What is checked | With what |
|---|---|
| a computation, a rule | an ordinary function test |
| an address, a schema, rights, a status | `TestClient` |
| code with `AsyncSession` or asyncio | `httpx.AsyncClient` |
| a real server and a network | a separate smoke test after a release |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `TestClient`, replacing dependencies, checking errors |
| [2. Advanced](advanced.en.md) | a database with a rollback, asynchronous tests, external services |
| [3. Expert](expert.en.md) | checking the contract, properties, speed, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn fastapi 09-testing level 5` |
| 6. Tests | not created yet — `/learn fastapi 09-testing level 6` |

## Related materials

- [Dependency injection](../04-dependencies/overview.en.md)
- [The database](../07-database/overview.en.md)
- [Advanced testing in Python](../../../python/modules/13-testing-advanced/overview.en.md)
- [Testing in Django](../../../django/modules/08-testing/overview.en.md)
- [10 · Testing (SQLAlchemy)](../../../sqlalchemy/modules/10-testing/overview.en.md)
