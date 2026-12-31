---
title: "04 · Внедрение зависимостей"
lang: ru
track: fastapi
kind: module
doc: overview
slug: 04-dependencies
part: 1
levels: [1, 2, 3, 4]
tags: [fastapi, dependency-injection, depends, yield-dependencies, testing]
versions: "FastAPI 0.170; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 04 · Внедрение зависимостей

🌐 **Русский** · [English](overview.en.md)

> Зависимость — функция, результат которой FastAPI подставляет в обработчик. Так общий код маршрутов пишется один раз и подменяется в тестах.

## Коротко

Модуль разбирает `Depends`, общие параметры, проверку пользователя, зависимости с `yield` для ресурсов и подмену зависимостей в тестах.

## Ключевые идеи

- Обработчик объявляет, что ему нужно; FastAPI это создаёт.
- Параметры зависимости берутся из запроса и попадают в OpenAPI.
- `yield` делит зависимость на подготовку и уборку.
- В одном запросе зависимость вычисляется один раз.
- `dependency_overrides` подменяет реализацию в тестах.

## Минимальный пример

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

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Общие параметры, пользователь, сессия базы | зависимость |
| Действие для всех запросов без результата (логи, заголовки) | middleware |
| Чистое вычисление без запроса и ресурсов | обычная функция |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `Depends`, общие параметры, `yield`, подмена в тестах |
| [2. Продвинутая теория](advanced.ru.md) | цепочки, кэш в запросе, классы, зависимости маршрутизатора |
| [3. Экспертная теория](expert.ru.md) | порядок выполнения, `scope`, потоки, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn fastapi 04-dependencies level 5` |
| 6. Тесты | пока не создан — `/learn fastapi 04-dependencies level 6` |

## Связанные материалы

- [Модели и ответы](../03-pydantic-models/overview.ru.md)
- [Ошибки и middleware](../05-errors-and-middleware/overview.ru.md)
- [Проектирование ПО](../../../software-design/overview.ru.md)
- [04 · Состояние и конфигурация (Rust web)](../../../rust-web/modules/04-state-and-configuration/overview.ru.md)
- [07 · База данных (FastAPI)](../07-database/overview.ru.md)
- [08 · Аутентификация и авторизация (FastAPI)](../08-security/overview.ru.md)
- [09 · Тестирование (FastAPI)](../09-testing/overview.ru.md)
- [10 · Структура приложения (FastAPI)](../10-project-structure/overview.ru.md)
