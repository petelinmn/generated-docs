---
title: "01 · Первое API"
lang: ru
track: fastapi
kind: module
doc: overview
slug: 01-first-api
part: 1
levels: [1, 2, 3, 4]
tags: [fastapi, routing, openapi, uvicorn, http]
versions: "FastAPI 0.170; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 01 · Первое API

🌐 **Русский** · [English](overview.en.md)

> FastAPI превращает функцию Python в обработчик HTTP: декоратор задаёт метод и путь, типы параметров — разбор и проверку, а из них же строится документация.

## Коротко

Модуль показывает первое API: маршруты и методы, коды ответов, запуск под Uvicorn и автоматическую документацию OpenAPI.

## Ключевые идеи

- **FastAPI** описывает приложение, **Uvicorn** принимает соединения: это разные программы, связанные протоколом ASGI.
- `@app.get("/path")` регистрирует функцию для метода и пути.
- Аннотация типа параметра проверяет и преобразует значение; ошибка даёт 422.
- Возвращённые словари и списки превращаются в JSON.
- `/docs` и `/openapi.json` появляются без дополнительного кода.

## Минимальный пример

```python
from fastapi import FastAPI
from fastapi.testclient import TestClient

app = FastAPI()


@app.get("/hello/{name}")
def hello(name: str, excited: bool = False):
    return {"message": f"Hello, {name}" + ("!" if excited else "")}


client = TestClient(app)
print(client.get("/hello/Ann").json())
print(client.get("/hello/Ann?excited=true").json())
```

```text
{'message': 'Hello, Ann'}
{'message': 'Hello, Ann!'}
```

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| JSON API, микросервис | FastAPI |
| Сайт с админкой и формами | [Django](../../../django/overview.ru.md) |
| Связь сервисов по бинарному контракту | [gRPC](../../../grpc-and-protobuf/overview.ru.md) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | маршруты, методы, коды ответов, Uvicorn, документация |
| [2. Продвинутая теория](advanced.ru.md) | порядок маршрутов, метаданные OpenAPI, `HEAD` и `OPTIONS`, запуск |
| [3. Экспертная теория](expert.ru.md) | справочник декоратора, как строится схема, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn fastapi 01-first-api level 5` |
| 6. Тесты | пока не создан — `/learn fastapi 01-first-api level 6` |

## Связанные материалы

- [Веб-API на Python (FastAPI)](../../../python/modules/19-web-fastapi/overview.ru.md)
- [Pydantic](../../../python/libraries/pydantic/overview.ru.md)
- [Трек Django](../../../django/overview.ru.md)
- [Проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)
