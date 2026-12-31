---
title: "10 · Структура приложения"
lang: ru
track: fastapi
kind: module
doc: overview
slug: 10-project-structure
part: 2
levels: [1, 2, 3, 4]
tags: [fastapi, project-structure, configuration, api-router, layered-architecture]
versions: "FastAPI 0.170, pydantic-settings 2; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 10 · Структура приложения

🌐 **Русский** · [English](overview.en.md)

> Растущее приложение делят на маршрутизаторы, правила предметной области, не знающие об HTTP, и настройки из окружения. Собирает всё функция `create_app`.

## Коротко

Модуль раскладывает сервис заказов по файлам, читает настройки с проверкой типов, открывает ресурсы в `lifespan` и переводит ошибки предметной области в ответы в одном месте.

## Ключевые идеи

- `APIRouter` — часть приложения со своим префиксом и зависимостями.
- Настройки проверяются при запуске, секреты не печатаются.
- Общие ресурсы открывает `lifespan`, а не импорт модуля.
- Правила бросают свои исключения, статус выбирает граница.
- Слоёв столько, сколько приносит пользу.

## Минимальный пример

```python
from contextlib import asynccontextmanager

from fastapi import FastAPI, Request
from fastapi.responses import JSONResponse

from shop import routes
from shop.config import get_settings
from shop.service import OutOfStock, Shop, UnknownTea


@asynccontextmanager
async def lifespan(app: FastAPI):
    get_settings()  # fail at the start, not at the first request
    print("open connections")
    yield {"shop": Shop()}
    print("close connections")


def create_app() -> FastAPI:
    app = FastAPI(title="Tea Stall", lifespan=lifespan)
    app.include_router(routes.router, prefix="/api")
    for error, status in ((OutOfStock, 409), (UnknownTea, 404)):
        app.add_exception_handler(error, answer_with(status))
    return app


def answer_with(status: int):
    def handler(request: Request, error: Exception):
        return JSONResponse({"error": type(error).__name__, "about": str(error)}, status)

    return handler
```

## Когда использовать и когда нет

| Размер | Структура |
|---|---|
| до 10 адресов | один файл |
| несколько сущностей | маршрутизаторы и общий `service` |
| несколько команд | папка на возможность, явные границы |
| разные потребители | отдельные приложения или сервисы |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `APIRouter`, настройки из окружения, `lifespan`, фабрика |
| [2. Продвинутая теория](advanced.ru.md) | слои и ошибки предметной области, разбиение по возможностям, версии |
| [3. Экспертная теория](expert.ru.md) | приложения внутри приложения, OpenAPI, границы модулей, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn fastapi 10-project-structure level 5` |
| 6. Тесты | пока не создан — `/learn fastapi 10-project-structure level 6` |

## Связанные материалы

- [Внедрение зависимостей](../04-dependencies/overview.ru.md)
- [Ошибки и middleware](../05-errors-and-middleware/overview.ru.md)
- [Архитектурные стили](../../../system-design/modules/11-architecture-styles/overview.ru.md)
