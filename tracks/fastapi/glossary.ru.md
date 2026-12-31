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
