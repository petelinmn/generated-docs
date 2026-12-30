---
title: "Веб на FastAPI"
lang: ru
track: python
kind: module
doc: overview
slug: 19-web-fastapi
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [fastapi,web-api,pydantic,dependency-injection,openapi,asgi]
versions: "FastAPI 0.165, Pydantic 2.14, Python 3.15"
status: draft
updated: 2026-12-09
---

# Веб на FastAPI

🌐 **Русский** · [English](overview.en.md)

> HTTP API на FastAPI: маршруты, валидация через Pydantic, зависимости, async, автоматическая документация OpenAPI и тесты.

## Коротко

**FastAPI** — фреймворк для HTTP API поверх ASGI (Starlette). Сигнатура функции-обработчика описывает всё: параметры пути и запроса, тело (модель Pydantic), ответ, зависимости. Из неё FastAPI строит валидацию входа, сериализацию выхода и схему OpenAPI с интерактивной документацией `/docs`. Тесты пишутся с `TestClient` без запуска сервера.

## Ключевые идеи

- Типы аннотаций = валидация + документация.
- Ошибки валидации → 422 с подробным `detail`.
- Модель ответа фильтрует лишние поля.
- Зависимости (`Depends`) — внедрение сессий, пользователя, настроек; подменяются в тестах.
- `def` выполняется в пуле потоков, `async def` — в цикле событий: не блокируйте его.
- Ресурсы приложения — в `lifespan`.

## Минимальный пример

```python
from fastapi import FastAPI
from fastapi.testclient import TestClient

app = FastAPI()


@app.get("/hello/{name}")
def hello(name: str, excited: bool = False) -> dict[str, str]:
    return {"message": f"Hello, {name}{'!' if excited else '.'}"}


client = TestClient(app)                     # calls the app in-process, no server needed
print(client.get("/hello/Ann").json())
print(client.get("/hello/Ann?excited=true").json())
```

```text
{'message': 'Hello, Ann.'}
{'message': 'Hello, Ann!'}
```

## Когда применять и когда нет

| Задача | Выбор |
|---|---|
| JSON API, микросервис, бэкенд для SPA или мобильного приложения | FastAPI |
| Сайт с шаблонами, админкой, ORM «из коробки» | Django |
| Минимальный синхронный сервис | Flask или FastAPI |
| Тысячи долгих соединений (WebSocket, SSE) | FastAPI/Starlette с асинхронными драйверами |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | маршруты, параметры пути и запроса, тело запроса на Pydantic, ответы и статусы, ошибки, OpenAPI, запуск |
| [2. Продвинутая теория](advanced.ru.md) | зависимости, `async def` и `def`, APIRouter, lifespan, middleware, фоновые задачи, тесты и подмена зависимостей |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | примеры и [решения упражнений](code/solutions/) |
| [6. Тесты](code/tests/) | проверки `uv run pytest` |

## Связанные материалы

- Раньше: [14 · Asyncio](../14-asyncio/overview.ru.md), [09 · Аннотации типов](../09-type-hints/overview.ru.md)
- Дальше: [20 · Работа с БД](../20-databases/overview.ru.md), рецепт: аутентификация в FastAPI
- Библиотеки: pydantic, httpx
- Аналоги: [C#: ASP.NET Core Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.ru.md)
- [Рецепт: фоновые задачи](../../recipes/background-tasks/overview.ru.md)
- [Рецепт: аутентификация в FastAPI](../../recipes/fastapi-auth/overview.ru.md)
Аналог в JavaScript: [Fastify](../../../javascript/libraries/fastify/overview.ru.md)
- [HTTP-сервисы на Go](../../../golang/modules/12-http-services/overview.ru.md)
- [Веб-сервисы на Rust](../../../rust/modules/15-web-services/overview.ru.md)
- [01 · Проект и приложения (Django)](../../../django/modules/01-project-and-apps/overview.ru.md)
- [01 · Первое API (FastAPI)](../../../fastapi/modules/01-first-api/overview.ru.md)
