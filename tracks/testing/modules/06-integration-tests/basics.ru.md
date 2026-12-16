---
title: "Интеграционные тесты: базовая теория"
lang: ru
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

# Интеграционные тесты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Юнит-тесты](../02-unit-tests/overview.ru.md), [Тестовые дублёры](../03-test-doubles/overview.ru.md) · **Время:** ~3 ч

Модуль о проверке стыков: запросы, ограничения базы, маршрутизация, сериализация. Вывод скопирован из запуска: Python 3.15, Docker с образом `postgres:17-alpine`, .NET 11 SDK.

## Репозиторий с настоящей базой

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

Уникальность проверяет сама база: мок репозитория этого не покажет.

## API в процессе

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

Запрос проходит маршрутизацию, разбор и сериализацию без открытия порта.

## Что запомнить

- Проверяйте стыки
- API — в процессе
- База — настоящая и одноразовая
- Каждый тест чистит за собой
- Ждите готовности, а не `sleep`

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [FastAPI: Testing](https://fastapi.tiangolo.com/tutorial/testing/)
- [Testcontainers for Python](https://testcontainers-python.readthedocs.io/en/latest/)
- [ASP.NET Core: Integration tests](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests)
- [EF Core: Choosing a testing strategy](https://learn.microsoft.com/en-us/ef/core/testing/choosing-a-testing-strategy)
