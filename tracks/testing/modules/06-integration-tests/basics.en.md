---
title: "Integration tests: basics"
lang: en
track: testing
kind: module
doc: basics
slug: 06-integration-tests
part: 2
tags: [integration-testing, testcontainers, webapplicationfactory, test-database]
versions: "Python 3.15, pytest 9, FastAPI 0.168, testcontainers 4.15, PostgreSQL 17, xUnit v3, .NET 11"
status: draft
updated: 2026-12-16
---

# Integration tests: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Unit tests](../02-unit-tests/overview.en.md), [Test doubles](../03-test-doubles/overview.en.md) · **Time:** ~3 h

The module is about checking the seams: queries, database constraints, routing, serialization. The output is copied from a run: Python 3.15, Docker with the `postgres:17-alpine` image, the .NET 11 SDK.

## A repository with a real database

`repo.py`:

```python
import sqlite3


class Users:
    def __init__(self, connection: sqlite3.Connection) -> None:
        self.db = connection

    def create_schema(self) -> None:
        self.db.execute("create table users (id integer primary key, email text unique not null)")

    def add(self, email: str) -> int:
        with self.db:  # commits, or rolls back on error
            return self.db.execute("insert into users (email) values (?)", (email,)).lastrowid

    def find(self, email: str) -> int | None:
        row = self.db.execute("select id from users where email = ?", (email,)).fetchone()
        return row[0] if row else None
```

```python
import sqlite3

import pytest

from repo import Users


@pytest.fixture
def users():
    connection = sqlite3.connect(":memory:")
    repository = Users(connection)
    repository.create_schema()
    yield repository
    connection.close()


def test_saved_user_is_found(users):
    user_id = users.add("a@example.com")
    assert users.find("a@example.com") == user_id


def test_duplicate_email_is_rejected_by_the_database(users):
    users.add("a@example.com")
    with pytest.raises(sqlite3.IntegrityError, match="UNIQUE"):
        users.add("a@example.com")
```

```text
..                                                                       [100%]
2 passed in 0.61s
```

The database itself checks uniqueness: a repository mock would not show it.

## An API in process

`app.py`:

```python
from fastapi import FastAPI, HTTPException

app = FastAPI()
USERS: dict[int, str] = {}


@app.post("/users", status_code=201)
def create_user(body: dict):
    if "email" not in body:
        raise HTTPException(422, "email is required")
    user_id = len(USERS) + 1
    USERS[user_id] = body["email"]
    return {"id": user_id}


@app.get("/users/{user_id}")
def get_user(user_id: int):
    if user_id not in USERS:
        raise HTTPException(404, "not found")
    return {"id": user_id, "email": USERS[user_id]}
```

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

The request goes through routing, parsing and serialization without opening a port.

## What to remember

- Check the seams
- API in process
- The database is real and throwaway
- Every test cleans up
- Wait for readiness, not `sleep`

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [FastAPI: Testing](https://fastapi.tiangolo.com/tutorial/testing/)
- [Testcontainers for Python](https://testcontainers-python.readthedocs.io/en/latest/)
- [ASP.NET Core: Integration tests](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests)
- [EF Core: Choosing a testing strategy](https://learn.microsoft.com/en-us/ef/core/testing/choosing-a-testing-strategy)
