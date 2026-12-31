---
title: "09 · Тестирование"
lang: ru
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

# 09 · Тестирование

🌐 **Русский** · [English](overview.en.md)

> Тест отправляет запрос прямо в приложение, без сервера, а всё внешнее — пользователя, почту, базу — подменяет через `dependency_overrides`.

## Коротко

Модуль проверяет оформление заказа: успех, отказы, вход; затем показывает базу с откатом после каждого теста и асинхронный тест с поддельным внешним сервисом.

## Ключевые идеи

- `TestClient` вызывает приложение в памяти процесса.
- Подменяют зависимости, а не внутренности обработчика.
- После отказа проверяют, что ничего не изменилось.
- Откат внешней транзакции возвращает базу в исходное состояние.
- Асинхронному коду с общими ресурсами нужен асинхронный тест.

## Минимальный пример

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

## Когда использовать и когда нет

| Что проверяется | Чем |
|---|---|
| расчёт, правило | обычный тест функции |
| адрес, схема, права, статус | `TestClient` |
| код с `AsyncSession` или asyncio | `httpx.AsyncClient` |
| настоящий сервер и сеть | отдельный дымовой тест после выпуска |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `TestClient`, подмена зависимостей, проверка ошибок |
| [2. Продвинутая теория](advanced.ru.md) | база с откатом, асинхронные тесты, внешние сервисы |
| [3. Экспертная теория](expert.ru.md) | проверка контракта, свойства, скорость, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn fastapi 09-testing level 5` |
| 6. Тесты | пока не создан — `/learn fastapi 09-testing level 6` |

## Связанные материалы

- [Внедрение зависимостей](../04-dependencies/overview.ru.md)
- [База данных](../07-database/overview.ru.md)
- [Продвинутое тестирование в Python](../../../python/modules/13-testing-advanced/overview.ru.md)
- [Тестирование в Django](../../../django/modules/08-testing/overview.ru.md)
- [10 · Тестирование (SQLAlchemy)](../../../sqlalchemy/modules/10-testing/overview.ru.md)
