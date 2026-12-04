---
title: "Проект: REST-сервис на Node.js"
lang: ru
track: javascript
kind: project
doc: overview
slug: rest-service
part: 2
tags: [nodejs, rest-api, testing, docker, http]
status: draft
updated: 2026-12-04
---

# Проект: REST-сервис на Node.js

🌐 **Русский** · [English](overview.en.md)

> Строим сервис «закладки» с REST API на Node.js: валидация, хранение, тесты и Docker. Закрепляет промисы и async/await, ошибки, тестирование и работу с процессами.

**Закрепляет модули:** [12 · Промисы и async/await](../../modules/12-promises-and-async-await/overview.ru.md), [13 · Event loop и конкурентность](../../modules/13-event-loop-and-concurrency/overview.ru.md), [14 · Ошибки и отладка](../../modules/14-errors-and-debugging/overview.ru.md), [15 · Тестирование](../../modules/15-testing/overview.ru.md)  
**Помогут материалы:** [Fastify](../../libraries/fastify/overview.ru.md), [Zod](../../libraries/zod/overview.ru.md), [Pino](../../libraries/pino/overview.ru.md)  
**Время:** ~6–8 ч

## Требования

### Обязательные

- Ресурс `bookmarks`: `POST`, `GET` (список с фильтром по тегу), `GET /:id`, `DELETE /:id`.
- Проверка входных данных (обязательный `url` с корректным адресом, ограничение длины); ошибки — JSON с кодом 400/404.
- Хранение в файле или SQLite; доступ к хранилищу скрыт за интерфейсом.
- Единая обработка ошибок и корректное завершение по `SIGTERM`.
- Тесты на `node:test` вызывают сервис по HTTP на свободном порту; Dockerfile для запуска.

### Дополнительные

- Структурные логи запросов.
- Ограничение частоты запросов.
- Эндпоинт `/health`.

## Архитектура

```mermaid
flowchart LR
    C[Client] --> R[Router]
    R --> V[Validation]
    V --> H[Handlers]
    H --> S[(Storage interface)]
    R --> E[Error handler]
    E --> C
```

Приложение создаётся функцией `createApp(storage)`: тест подставляет хранилище в памяти.

## Этапы

1. Каркас и `/health`.
2. Хранилище за интерфейсом.
3. CRUD и валидация.
4. Обработка ошибок и завершение по сигналу.
5. Тесты по HTTP.
6. Dockerfile.
7. Дополнительно: логи, лимиты.

## Критерии готовности

- `npm test` проходит без внешних сервисов.
- Невалидный ввод даёт 400 с понятным телом, а не падение.
- Контейнер корректно останавливается по `docker stop`.
- `node_modules/` и файлы данных не в репозитории.

## Подсказки

<details><summary>Застрял на тестах</summary>

Запускайте сервер на порту `0`: ОС выдаст свободный порт, его читают из `server.address().port` ([15 · Тестирование](../../modules/15-testing/overview.ru.md)).

</details>

## Решение

Ваш код — в [src/](src/).
