---
title: "Integration tests"
lang: en
track: testing
kind: module
doc: overview
slug: 06-integration-tests
part: 2
levels: [1, 2, 3, 4]
tags: [integration-testing, testcontainers, webapplicationfactory, test-database]
versions: "Python 3.15, pytest 9, FastAPI 0.168, testcontainers 4.15, PostgreSQL 17, xUnit v3, .NET 11"
status: draft
updated: 2026-12-16
---

# Integration tests

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

An integration test checks code together with what it works with: a database, an HTTP pipeline, files. APIs are tested **in process** (`TestClient`, `TestServer`, `WebApplicationFactory`), databases on a real DBMS in a throwaway container (**Testcontainers**).

## Key ideas

- Check the seams
- API in process
- The database is real and throwaway
- Every test cleans up
- Wait for readiness, not `sleep`

## Minimal example

```python
from fastapi.testclient import TestClient

from app import app

client = TestClient(app)  # calls the app in process, no socket


def test_create_then_read():
    created = client.post("/users", json={"email": "a@example.com"})
    assert created.status_code == 201
    user = client.get(f"/users/{created.json()['id']}")
    assert user.json()["email"] == "a@example.com"


def test_errors():
    assert client.post("/users", json={}).status_code == 422
    assert client.get("/users/999").status_code == 404
```

```text
..                                                                       [100%]
2 passed in 1.29s
```

## When you need this

- **Needed:** SQL, migrations, routes, serialization.
- **Does not replace:** fast unit tests of logic.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | a repository with SQLite and an API in process |
| [2. Advanced](advanced.en.md) | PostgreSQL in a container, TestServer, isolation |
| [3. Expert](expert.en.md) | test clients and DBMS differences |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: contract and API tests](../07-contract-and-api-tests/overview.en.md)
- [Docker](../../../docker/overview.en.md)
- [ASP.NET Core](../../../aspnet-core/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)
- [Entity Framework Core](../../../entity-framework-core/overview.en.md)
- [Track glossary](../../glossary.en.md)
