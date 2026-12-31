---
title: "Словарь терминов: Веб-сервисы на Go"
lang: ru
track: go-web
kind: track
doc: glossary
slug: go-web
tags: [go-web, glossary]
versions: "Go 1.27"
status: draft
updated: 2026-12-30
---

# Словарь терминов: Веб-сервисы на Go

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## http.Handler

<!-- match: `http.Handler`, `Handler`, `HandlerFunc` -->

Интерфейс с методом `ServeHTTP`: основа всего HTTP в Go. [Подробнее](modules/01-net-http/basics.ru.md)

## ServeMux

<!-- match: `ServeMux` -->

Стандартный маршрутизатор Go: выбирает обработчик по методу, хосту и пути. [Подробнее](modules/01-net-http/basics.ru.md)

## Graceful shutdown

<!-- match: корректная остановка, плавная остановка, `Shutdown` -->

Остановка сервера, при которой текущие запросы доводятся до конца. [Подробнее](modules/01-net-http/advanced.ru.md)

## multipart

<!-- match: multipart, `multipart/form-data` -->

Формат тела запроса из нескольких частей: поля формы и файлы. [Подробнее](modules/02-requests-and-responses/basics.ru.md)

## Problem Details

<!-- match: Problem Details, `application/problem+json` -->

Стандартный формат ошибки HTTP API (RFC 9457). [Подробнее](modules/02-requests-and-responses/advanced.ru.md)

## Middleware

<!-- match: middleware -->

Функция, оборачивающая обработчик и выполняющая общую работу до и после него. [Подробнее](modules/03-middleware/basics.ru.md)

## CSRF

<!-- match: CSRF -->

Подделка запроса: чужой сайт отправляет запрос от имени пользователя с его cookie. [Подробнее](modules/03-middleware/advanced.ru.md)

## CORS

<!-- match: CORS -->

Правила браузера, разрешающие странице читать ответы с другого источника. [Подробнее](modules/03-middleware/advanced.ru.md)

## Маршрутизатор

<!-- match: маршрутизатор, маршрутизатора, маршрутизаторы, маршрутизатором -->

Обработчик, выбирающий другой обработчик по методу и пути. [Подробнее](modules/04-routers-and-frameworks/basics.ru.md)

## JWT

<!-- match: JWT -->

Подписанный токен с утверждениями о пользователе в формате JSON. [Подробнее](modules/06-authentication/basics.ru.md)

## bcrypt

<!-- match: bcrypt -->

Намеренно медленная функция хэширования паролей с солью. [Подробнее](modules/06-authentication/basics.ru.md)

## OpenAPI

<!-- match: =OpenAPI -->

Формат описания HTTP API: адреса, параметры, тела, ответы. [Подробнее](modules/07-openapi/basics.ru.md)

## Спецификация первой

<!-- match: спецификация первой, spec-first -->

Сначала согласуют файл контракта, потом из него создают код сервера и клиента. [Подробнее](modules/07-openapi/basics.ru.md)

## oapi-codegen

<!-- match: `oapi-codegen` -->

Генератор кода Go из файла OpenAPI: типы, интерфейс сервера, клиент. [Подробнее](modules/07-openapi/basics.ru.md)

## RoundTripper

<!-- match: `RoundTripper`, `RoundTrip` -->

Интерфейс одного обмена запрос–ответ; через него добавляют токены, повторы и подделывают сеть в тестах. [Подробнее](modules/08-http-client/advanced.ru.md)

## Jitter

<!-- match: jitter -->

Случайная часть паузы перед повтором, чтобы клиенты не приходили одновременно. [Подробнее](modules/08-http-client/advanced.ru.md)

## SSRF

<!-- match: =SSRF -->

Атака, при которой сервер заставляют обратиться по внутреннему адресу. [Подробнее](modules/08-http-client/expert.ru.md)

## httptest

<!-- match: `httptest`, `NewRecorder` -->

Пакет для проверки обработчиков: записывающий ответ объект и сервер на случайном порту. [Подробнее](modules/09-testing/basics.ru.md)

## Фаззинг

<!-- match: фаззинг, фаззинга, фаззингом -->

Автоматический подбор входных данных, которые нарушают заданное правило. [Подробнее](modules/09-testing/advanced.ru.md)

## synctest

<!-- match: `synctest` -->

Пакет с ненастоящим временем: таймеры срабатывают сразу, когда все горутины ждут. [Подробнее](modules/09-testing/advanced.ru.md)

## Эталонный файл

<!-- match: эталонный файл, эталон -->

Сохранённый правильный ответ, с которым тест сравнивает новый. [Подробнее](modules/09-testing/advanced.ru.md)

## SSE

<!-- match: =SSE, `EventSource` -->

Серверные события: ответ HTTP, который не заканчивается и состоит из текстовых сообщений. [Подробнее](modules/10-realtime/basics.ru.md)

## WebSocket

<!-- match: =WebSocket -->

Постоянное соединение между браузером и сервером, по которому говорят обе стороны. [Подробнее](modules/10-realtime/basics.ru.md)

## ResponseController

<!-- match: `ResponseController`, `Flush`, `SetWriteDeadline` -->

Управление ответом: отправить буфер, изменить срок записи, забрать соединение. [Подробнее](modules/10-realtime/advanced.ru.md)

## Ограничение частоты

<!-- match: ограничение частоты, ограничитель частоты, ограничителя частоты, `rate.Limiter` -->

Предел числа запросов одного клиента за время; превысившему отвечают 429. [Подробнее](modules/11-reliability/basics.ru.md)

## Сброс нагрузки

<!-- match: сброс нагрузки -->

Быстрый отказ лишним запросам, чтобы сервер успел обслужить остальные. [Подробнее](modules/11-reliability/basics.ru.md)

## Размыкатель

<!-- match: размыкатель, размыкателя -->

Перестаёт вызывать упавший сервис после серии ошибок и позже пробует снова. [Подробнее](modules/11-reliability/advanced.ru.md)

## slog

<!-- match: `slog` -->

Структурный журнал из стандартной библиотеки Go: сообщение и поля. [Подробнее](modules/12-observability/basics.ru.md)

## Кардинальность

<!-- match: кардинальность, `cardinality` -->

Число сочетаний меток метрики; каждое — отдельный ряд в памяти. [Подробнее](modules/12-observability/expert.ru.md)

## Трасса

<!-- match: трасса, трассы, трассу, `traceparent` -->

Дерево отрезков одного запроса через все сервисы. [Подробнее](modules/12-observability/advanced.ru.md)

## pprof

<!-- match: `pprof` -->

Профили работающей программы Go: процессор, память, горутины. [Подробнее](modules/12-observability/advanced.ru.md)
