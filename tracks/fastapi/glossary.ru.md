---
title: "Словарь терминов: FastAPI"
lang: ru
track: fastapi
kind: track
doc: glossary
slug: fastapi
tags: [fastapi, glossary]
versions: "FastAPI 0.170; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Словарь терминов: FastAPI

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## ASGI

<!-- match: ASGI -->

Интерфейс между асинхронным веб-сервером и приложением на Python. [Подробнее](modules/01-first-api/basics.ru.md)

## Uvicorn

<!-- match: Uvicorn, `uvicorn` -->

ASGI-сервер: принимает соединения и вызывает приложение. [Подробнее](modules/01-first-api/basics.ru.md)

## OpenAPI

<!-- match: OpenAPI -->

Стандартное описание HTTP API в JSON или YAML, по которому строят документацию и клиентов. [Подробнее](modules/01-first-api/basics.ru.md)

## Параметр пути

<!-- match: параметр пути, параметры пути -->

Часть адреса в фигурных скобках, передаваемая аргументом функции. [Подробнее](modules/01-first-api/basics.ru.md)

## Параметр строки запроса

<!-- match: строка запроса, строке запроса, строки запроса -->

Пара «имя=значение» после `?` в адресе. [Подробнее](modules/02-parameters-and-bodies/basics.ru.md)

## multipart/form-data

<!-- match: `multipart/form-data`, `multipart` -->

Формат тела запроса из нескольких частей, используемый для загрузки файлов. [Подробнее](modules/02-parameters-and-bodies/advanced.ru.md)

## response_model

<!-- match: `response_model` -->

Модель, по которой FastAPI проверяет и фильтрует ответ. [Подробнее](modules/03-pydantic-models/basics.ru.md)

## HTTPException

<!-- match: `HTTPException` -->

Исключение, превращающееся в HTTP-ответ с заданным кодом. [Подробнее](modules/03-pydantic-models/basics.ru.md)

## Зависимость (FastAPI)

<!-- match: `Depends`, зависимость, зависимости, зависимостью -->

Функция, результат которой FastAPI вычисляет и передаёт в обработчик. [Подробнее](modules/04-dependencies/basics.ru.md)

## CORS

<!-- match: CORS -->

Механизм, которым сервер разрешает браузеру отдавать ответ скриптам другого origin. [Подробнее](modules/05-errors-and-middleware/basics.ru.md)

## Middleware (FastAPI)

<!-- match: middleware -->

Слой вокруг приложения, выполняющийся для каждого запроса. [Подробнее](modules/05-errors-and-middleware/basics.ru.md)

## Цикл событий

<!-- match: цикл событий, цикла событий, цикле событий -->

Исполнитель, по очереди продвигающий асинхронные задачи в одном потоке. [Подробнее](modules/06-async-and-concurrency/basics.ru.md)

## Пул потоков

<!-- match: пул потоков, пуле потоков, пула потоков -->

Набор готовых потоков, в которых выполняют блокирующий код. [Подробнее](modules/06-async-and-concurrency/basics.ru.md)

## JWT

<!-- match: =JWT -->

Подписанный токен с данными о пользователе и сроком. Прочесть может любой, изменить незаметно — нет. [Подробнее](modules/08-security/basics.ru.md)

## Хеш пароля

<!-- match: хеш пароля, хеша пароля, хеширование паролей -->

Необратимый медленный отпечаток пароля с солью. [Подробнее](modules/08-security/basics.ru.md)

## Scope токена

<!-- match: scope, scopes -->

Перечень действий, разрешённых токену. [Подробнее](modules/08-security/advanced.ru.md)

## Токен обновления

<!-- match: токен обновления, токена обновления, токены обновления -->

Долгий отзываемый токен, по которому выдают новый короткий токен доступа. [Подробнее](modules/08-security/advanced.ru.md)

## Сессия базы данных

<!-- match: `Session`, `AsyncSession`, `sessionmaker` -->

Рабочая область одного запроса: копит изменения и фиксирует их одной транзакцией. [Подробнее](modules/07-database/basics.ru.md)

## Движок SQLAlchemy

<!-- match: `create_engine`, `create_async_engine` -->

Объект на всё приложение: знает адрес базы и держит пул соединений. [Подробнее](modules/07-database/basics.ru.md)

## Пул соединений

<!-- match: пул соединений, пула соединений, `pool_size` -->

Набор открытых соединений с базой, которые используются повторно. [Подробнее](modules/07-database/expert.ru.md)

## APIRouter

<!-- match: `APIRouter`, `include_router` -->

Группа маршрутов со своим префиксом, тегами и зависимостями, подключаемая к приложению. [Подробнее](modules/10-project-structure/basics.ru.md)

## Lifespan

<!-- match: `lifespan` -->

Функция, открывающая общие ресурсы при запуске приложения и закрывающая при остановке. [Подробнее](modules/10-project-structure/basics.ru.md)

## Настройки приложения

<!-- match: `BaseSettings`, `SecretStr` -->

Класс, читающий переменные окружения и проверяющий их типы при запуске. [Подробнее](modules/10-project-structure/basics.ru.md)

## TestClient

<!-- match: `TestClient` -->

Клиент для тестов: вызывает приложение в памяти, без сервера и сети. [Подробнее](modules/09-testing/basics.ru.md)

## Подмена зависимости

<!-- match: `dependency_overrides` -->

Словарь замен: на время теста вместо настоящей зависимости вызывается другая. [Подробнее](modules/09-testing/basics.ru.md)

## SSE

<!-- match: =SSE, `EventSourceResponse`, `EventSource` -->

Поток событий от сервера к браузеру поверх обычного HTTP с автоматическим переподключением. [Подробнее](modules/11-websockets-and-streaming/basics.ru.md)

## WebSocket

<!-- match: =WebSocket -->

Постоянный двусторонний канал между клиентом и сервером. [Подробнее](modules/11-websockets-and-streaming/basics.ru.md)

## JSON Lines

<!-- match: =JSON Lines -->

Формат потока: один объект JSON на строку. [Подробнее](modules/11-websockets-and-streaming/expert.ru.md)

## Scope ASGI

<!-- match: `scope["type"]`, `receive`, `send` -->

Описание соединения (метод, путь, заголовки) и две функции обмена сообщениями. [Подробнее](modules/12-asgi-internals/basics.ru.md)

## Starlette

<!-- match: =Starlette -->

Лёгкий ASGI-фреймворк, на котором построен FastAPI: маршруты, запросы, ответы, middleware. [Подробнее](modules/12-asgi-internals/basics.ru.md)

## Мягкая остановка

<!-- match: мягкая остановка, мягкой остановки, мягкую остановку -->

Остановка, при которой сервер не берёт новых запросов, но доводит до конца начатые. [Подробнее](modules/13-production/basics.ru.md)

## Готовность

<!-- match: `/health/ready`, ~готовность, ~готовности -->

Проверка «можно ли слать запросы»; при отказе платформа убирает процесс из балансировки. [Подробнее](modules/13-production/basics.ru.md)

## Живость

<!-- match: `/health/live`, ~живость, ~живости -->

Проверка «процесс не завис»; при отказе платформа перезапускает его. [Подробнее](modules/13-production/basics.ru.md)
