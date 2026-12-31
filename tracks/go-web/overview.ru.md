---
title: "Go: веб-сервисы"
lang: ru
track: go-web
kind: track
doc: overview
slug: go-web
tags: [golang, web, net-http, chi, gin, echo]
versions: "Go 1.27, chi 5.5, Gin 1.13, Echo 5.5"
default_level: 4
status: draft
updated: 2026-12-30
---

# Go: веб-сервисы

🌐 **Русский** · [English](overview.en.md)

## Коротко

HTTP-сервисы на [Go](../golang/overview.ru.md) пишут на стандартном `net/http`, а маршрутизаторы и фреймворки (chi, Gin, Echo) добавляют группы маршрутов, middleware и привязку данных. Трек разбирает сервис целиком: от обработчика до наблюдаемости и остановки. Первое знакомство — в [модуле 12 трека Go](../golang/modules/12-http-services/overview.ru.md).

**Пререквизиты:** Go: модули 01–07 и 10 (context); HTTP.

## Как читать трек

Модули читаются по порядку: в каждом сначала `basics`, затем по желанию `advanced`, `expert`, квиз и упражнения. Сквозной пример — API интернет-магазина «Лавка чая».

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| SDK | Go 1.27 |
| Библиотеки | `net/http`, chi 5.5, Gin 1.13, Echo 5.5 |
| Тесты | `testing`, `net/http/httptest` |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без `code/`), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · net/http изнутри](modules/01-net-http/overview.ru.md) — `Handler`, `ServeMux`, шаблоны маршрутов, `Server`
- [02 · Запросы и ответы](modules/02-requests-and-responses/overview.ru.md) — JSON, формы, файлы, лимиты тела
- [03 · Middleware](modules/03-middleware/overview.ru.md) — цепочки, логирование, восстановление после `panic`
- [04 · chi, Gin и Echo](modules/04-routers-and-frameworks/overview.ru.md) — что добавляют, чем отличаются, когда хватает стандартной библиотеки

### Часть 2. Продвинутые темы

- [05 · Валидация и ошибки](modules/05-validation-and-errors/overview.ru.md) — проверка входа, единый формат ошибок
- [06 · Аутентификация и безопасность](modules/06-authentication/overview.ru.md) — сессии, JWT, CORS, CSRF, TLS
- [07 · Контракт и OpenAPI](modules/07-openapi/overview.ru.md) — спецификация первой, генерация сервера и клиента
- [08 · HTTP-клиент](modules/08-http-client/overview.ru.md) — таймауты, пул соединений, повторы
- [09 · Тестирование](modules/09-testing/overview.ru.md) — `httptest`, интеграционные тесты, фаззинг

### Часть 3. Темы для опытных

- [10 · WebSocket и потоковые ответы](modules/10-realtime/overview.ru.md) — SSE, WebSocket, `ResponseController`
- [11 · Надёжность](modules/11-reliability/overview.ru.md) — ограничение частоты, перегрузка, корректная остановка
- [12 · Наблюдаемость](modules/12-observability/overview.ru.md) — `slog`, метрики, OpenTelemetry, `pprof`

## Связанные треки

- [Go](../golang/overview.ru.md)
- [Go: базы данных](../go-databases/overview.ru.md)
- [gRPC и Protocol Buffers](../grpc-and-protobuf/overview.ru.md)
- [Наблюдаемость](../observability/overview.ru.md)
- [Go: микросервисы](../go-microservices/overview.ru.md)

## Источники

- [net/http](https://pkg.go.dev/net/http)
- [chi](https://go-chi.io/)
- [Gin documentation](https://gin-gonic.com/en/docs/)
- [Echo documentation](https://echo.labstack.com/docs)
