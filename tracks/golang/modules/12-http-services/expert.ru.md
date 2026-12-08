---
title: "12 · HTTP-сервисы: экспертная теория"
lang: ru
track: golang
kind: module
doc: expert
slug: 12-http-services
part: 2
tags: [golang, http, rest-api, middleware, graceful-shutdown]
versions: "Go 1.27; net/http"
status: draft
updated: 2026-12-08
---

# 12 · HTTP-сервисы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Таймауты сервера и клиента

| Поле | Ограничивает |
|---|---|
| `Server.ReadHeaderTimeout` | чтение заголовков (защита от slowloris) |
| `Server.ReadTimeout` | чтение всего запроса |
| `Server.WriteTimeout` | запись ответа |
| `Server.IdleTimeout` | простой keep-alive соединения |
| `Server.MaxHeaderBytes` | размер заголовков |
| `Client.Timeout` | весь запрос, включая чтение тела |
| `Transport.MaxIdleConnsPerHost` | переиспользуемые соединения на хост (по умолчанию 2) |

Малое значение `MaxIdleConnsPerHost` при высокой нагрузке на один сервис приводит к постоянному открытию соединений.

> ⚠️ Проверить: 

## Частые ошибки

- Нет `return` после `http.Error`: обработчик продолжает писать.
- `w.Header().Set` после `Write` или `WriteHeader` — без эффекта.
- Общее состояние обработчиков без синхронизации.
- `http.ListenAndServe(":8080", nil)` в production: нет таймаутов, а `DefaultServeMux` могут пополнить любые импортированные пакеты (например, `net/http/pprof`).
- Горутина, использующая `r` или `w` после возврата обработчика.
- Внутренние ошибки в ответе клиенту.

## Правила шаблонов

- `{id}` — один сегмент, `{path...}` — остаток, `{$}` — только точный путь с `/` в конце.
- `/items/` совпадает со всем поддеревом; `/items` — только с самим путём.
- Выигрывает самый специфичный шаблон; два равноправных пересекающихся вызывают панику при регистрации.
- `GET` обслуживает и `HEAD`.
- Можно указать хост: `"GET api.example.com/x"`.
- Паника в обработчике не роняет сервер: соединение закрывается, стек логируется — но клиент не получит осмысленного ответа без своего middleware.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Что такое `http.Handler`?</summary>

Интерфейс с `ServeHTTP`.

→ [основы](basics.ru.md#маршруты)

</details>

<details><summary>2. Когда задавать статус?</summary>

До записи тела.

→ [основы](basics.ru.md#json-api)

</details>

<details><summary>3. Ошибка ли статус 404 для клиента?</summary>

Нет, `err == nil`.

→ [основы](basics.ru.md#клиент)

</details>

<details><summary>4. Зачем закрывать `Body`?</summary>

Освободить и переиспользовать соединение.

→ [основы](basics.ru.md#клиент)

</details>

<details><summary>5. Как устроено middleware?</summary>

Функция из `Handler` в `Handler`.

→ [продвинутая](advanced.ru.md#middleware)

</details>

<details><summary>6. Что делает `Shutdown`?</summary>

Ждёт активные запросы, не принимая новые.

→ [продвинутая](advanced.ru.md#таймауты-и-плавная-остановка)

</details>

<details><summary>7. Когда отменяется `r.Context()`?</summary>

При уходе клиента или завершении обработчика.

→ [продвинутая](advanced.ru.md#отмена-запроса)

</details>

<details><summary>8. Что защищает `CrossOriginProtection`?</summary>

Изменяющие запросы с чужих сайтов.

→ [продвинутая](advanced.ru.md#защита-от-csrf)

</details>

<details><summary>9. Зачем `ReadHeaderTimeout`?</summary>

Против медленных клиентов.

→ [эксперт](expert.ru.md#таймауты-сервера-и-клиента)

</details>

<details><summary>10. Чем плох `DefaultServeMux`?</summary>

Глобальный, его меняют чужие пакеты.

→ [эксперт](expert.ru.md#частые-ошибки)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [10 · Синхронизация и context](../../modules/10-synchronization-and-context/overview.ru.md)
- [11 · Ввод-вывод и кодирование](../../modules/11-io-and-encoding/overview.ru.md)
- [Проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)
- [Minimal API в ASP.NET Core](../../../csharp/modules/14-aspnet-core-minimal-api/overview.ru.md)
- [FastAPI](../../../python/modules/19-web-fastapi/overview.ru.md)

## Источники

- [net/http](https://pkg.go.dev/net/http)
- [Routing enhancements](https://go.dev/blog/routing-enhancements)
- [httptest](https://pkg.go.dev/net/http/httptest)
- [Server.Shutdown](https://pkg.go.dev/net/http#Server.Shutdown)
- [CrossOriginProtection](https://pkg.go.dev/net/http#CrossOriginProtection)
- [Go 1.25 release notes](https://go.dev/doc/go1.25)
