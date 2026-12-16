---
title: "Интеграционные тесты"
lang: ru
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

# Интеграционные тесты

🌐 **Русский** · [English](overview.en.md)

## Коротко

Интеграционный тест проверяет код вместе с тем, с чем он работает: базой, HTTP-конвейером, файлами. API тестируют **в процессе** (`TestClient`, `TestServer`, `WebApplicationFactory`), базу — на настоящей СУБД в одноразовом контейнере (**Testcontainers**).

## Ключевые идеи

- Проверяйте стыки
- API — в процессе
- База — настоящая и одноразовая
- Каждый тест чистит за собой
- Ждите готовности, а не `sleep`

## Минимальный пример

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

## Когда это нужно

- **Нужно:** SQL, миграции, маршруты, сериализация.
- **Не заменяет:** быстрые юнит-тесты логики.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | репозиторий с SQLite и API в процессе |
| [2. Продвинутая](advanced.ru.md) | PostgreSQL в контейнере, TestServer, изоляция |
| [3. Экспертная](expert.ru.md) | тестовые клиенты и отличия СУБД |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: контрактные и API-тесты](../07-contract-and-api-tests/overview.ru.md)
- [Docker](../../../docker/overview.ru.md)
- [ASP.NET Core](../../../aspnet-core/overview.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)
- [Entity Framework Core](../../../entity-framework-core/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
