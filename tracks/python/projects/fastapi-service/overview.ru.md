---
title: "Проект: REST-сервис на FastAPI"
lang: ru
track: python
kind: project
doc: overview
slug: fastapi-service
part: 2
tags: [fastapi, sqlalchemy, rest-api, testing, docker]
status: draft
updated: 2026-12-04
---

# Проект: REST-сервис на FastAPI

🌐 **Русский** · [English](overview.en.md)

> Строим сервис «задачи» (todo) с REST API: модели Pydantic, база через SQLAlchemy, аутентификация, тесты и контейнер. Закрепляет веб, базы данных, аннотации типов и тестирование.

**Закрепляет модули:** [09 · Аннотации типов](../../modules/09-type-hints/overview.ru.md), [12 · Тестирование pytest](../../modules/12-testing-pytest/overview.ru.md), [19 · Веб на FastAPI](../../modules/19-web-fastapi/overview.ru.md), [20 · Базы данных](../../modules/20-databases/overview.ru.md)  
**Помогут материалы:** [Pydantic](../../libraries/pydantic/overview.ru.md), [structlog](../../libraries/structlog/overview.ru.md), [Рецепт: аутентификация в FastAPI](../../recipes/fastapi-auth/overview.ru.md), [Рецепт: управление конфигурацией](../../recipes/config-management/overview.ru.md), [Рецепт: настройка логирования](../../recipes/logging-setup/overview.ru.md)  
**Время:** ~8–10 ч

## Требования

### Обязательные

- Ресурс `todos`: `POST /todos`, `GET /todos` (пагинация и фильтр `done`), `GET /todos/{id}`, `PATCH /todos/{id}`, `DELETE /todos/{id}`.
- Модели запросов и ответов на Pydantic с проверкой (длина заголовка, допустимые поля).
- Хранение в базе через SQLAlchemy (SQLite для разработки), миграции Alembic.
- Вход `POST /token` и защита эндпоинтов JWT; пользователь видит только свои задачи.
- Тесты `pytest` на `TestClient` с отдельной базой на тест; настройки из окружения.

### Дополнительные

- Фоновая задача: напоминание о просроченных.
- Структурные логи с идентификатором запроса.
- Dockerfile и `compose.yaml` с PostgreSQL.
- Эндпоинт `/health` для проверки готовности.

## Архитектура

```mermaid
flowchart LR
    C[Client] --> A[FastAPI app]
    A --> D[Dependencies: current user, DB session]
    D --> R[Repositories]
    R --> DB[(SQLAlchemy: SQLite / PostgreSQL)]
    S[Settings] --> A
```

Сессия базы и текущий пользователь — зависимости FastAPI; в тестах их подменяют (`dependency_overrides`).

## Этапы

1. Каркас приложения, настройки и `/health`.
2. Модели Pydantic и ORM-модели SQLAlchemy.
3. CRUD для задач; пагинация и фильтр.
4. Миграции Alembic.
5. Регистрация, вход и JWT; изоляция данных по пользователю.
6. Тесты: база на тест, `TestClient`, проверка 401/403/404/422.
7. Дополнительно: логи, фоновая задача.
8. Dockerfile, `compose.yaml`, README.

## Критерии готовности

- `uv run pytest` проходит на пустой базе; тесты не зависят друг от друга.
- Схема OpenAPI (`/docs`) описывает все эндпоинты и ошибки.
- Один пользователь не может прочитать или изменить задачи другого.
- Секреты и ключи — только из окружения; `.env` в `.gitignore`.

## Подсказки

<details><summary>Застрял на этапе 6</summary>

Для каждого теста — своя база в памяти SQLite и подмена зависимости сессии через `app.dependency_overrides` ([20 · Базы данных](../../modules/20-databases/overview.ru.md)). Токены для тестов создавайте той же функцией, что и сервис ([аутентификация](../../recipes/fastapi-auth/overview.ru.md)).

</details>

## Решение

Ваш код — в [src/](src/).
