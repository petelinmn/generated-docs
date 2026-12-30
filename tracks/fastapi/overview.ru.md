---
title: "FastAPI"
lang: ru
track: fastapi
kind: track
doc: overview
slug: fastapi
tags: [fastapi, python, web, pydantic, openapi]
versions: "FastAPI 0.170, Pydantic 2"
default_level: 4
status: draft
updated: 2026-12-30
---

# FastAPI

🌐 **Русский** · [English](overview.en.md)

## Коротко

FastAPI — фреймворк для HTTP API на [Python](../python/overview.ru.md). Типы в сигнатуре функции задают разбор запроса, валидацию через [Pydantic](../python/libraries/pydantic/overview.ru.md) и схему OpenAPI. Он построен на ASGI и Starlette и работает с `async`. Первое знакомство — в [модуле 19 трека Python](../python/modules/19-web-fastapi/overview.ru.md), здесь тема разбирается целиком.

**Пререквизиты:** Python: модули 09, 10 и 14 (типы, декораторы, asyncio); HTTP.

## Как читать трек

Модули читаются по порядку: в каждом сначала `basics`, затем по желанию `advanced`, `expert`, квиз и упражнения. Сквозной пример — API интернет-магазина «Лавка чая»: товары и заказы.

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| Python | 3.12+, uv |
| Фреймворк | FastAPI 0.170, Uvicorn |
| База | SQLite; PostgreSQL в Docker |
| Тесты | pytest, `TestClient`, httpx |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без `code/`), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Первое API](modules/01-first-api/overview.ru.md) — маршруты, методы, Uvicorn, документация OpenAPI
- [02 · Параметры и тело запроса](modules/02-parameters-and-bodies/overview.ru.md) — путь, строка запроса, заголовки, формы, файлы
- [03 · Модели и ответы](modules/03-pydantic-models/overview.ru.md) — входные и выходные модели, `response_model`, статусы
- [04 · Внедрение зависимостей](modules/04-dependencies/overview.ru.md) — `Depends`, зависимости с `yield`, подмена в тестах
- [05 · Ошибки и middleware](modules/05-errors-and-middleware/overview.ru.md) — обработчики исключений, middleware, CORS

### Часть 2. Продвинутые темы

- [06 · Асинхронность](modules/06-async-and-concurrency/overview.ru.md) — `def` и `async def`, пул потоков, блокирующий код
- [07 · База данных](modules/07-database/overview.ru.md) — сессии SQLAlchemy, транзакции, миграции
- [08 · Аутентификация и авторизация](modules/08-security/overview.ru.md) — OAuth2, JWT, scopes
- [09 · Тестирование](modules/09-testing/overview.ru.md) — `TestClient`, асинхронные тесты, тестовая база
- [10 · Структура приложения](modules/10-project-structure/overview.ru.md) — `APIRouter`, слои, настройки, lifespan

### Часть 3. Темы для опытных

- [11 · WebSocket и потоки](modules/11-websockets-and-streaming/overview.ru.md) — WebSocket, потоковые ответы, SSE, фоновые задачи
- [12 · ASGI и устройство](modules/12-asgi-internals/overview.ru.md) — протокол ASGI, Starlette, разбор сигнатур
- [13 · Эксплуатация](modules/13-production/overview.ru.md) — процессы, таймауты, логи, трассировка, Docker

## Связанные треки

- [Python](../python/overview.ru.md)
- [Django](../django/overview.ru.md)
- [SQLAlchemy](../sqlalchemy/overview.ru.md)
- [ASP.NET Core](../aspnet-core/overview.ru.md)
- [Наблюдаемость](../observability/overview.ru.md)

## Источники

- [FastAPI documentation](https://fastapi.tiangolo.com/)
- [ASGI specification](https://asgi.readthedocs.io/en/latest/)
- [Starlette](https://www.starlette.io/)
