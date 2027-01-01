---
title: "12 · HTTP-сервисы"
lang: ru
track: golang
kind: module
doc: overview
slug: 12-http-services
part: 2
levels: [1, 2, 3, 4]
tags: [golang, http, rest-api, middleware, graceful-shutdown]
versions: "Go 1.27; net/http"
status: draft
updated: 2026-12-07
---

# 12 · HTTP-сервисы

🌐 **Русский** · [English](overview.en.md)

> Стандартной библиотеки Go достаточно для настоящего HTTP-сервиса: маршруты с методами и параметрами, middleware как обычные функции, таймауты и плавная остановка.

## Коротко

Маршрутизация, разбор тела, клиент, middleware, остановка сервера и защита от CSRF проверены запуском на Go 1.27, на loopback и `httptest`.

## Ключевые идеи

- Обработчик — это `http.Handler` с методом `ServeHTTP`.
- Каждый запрос идёт в своей горутине.
- Заголовки и статус задаются до тела.
- Таймауты по умолчанию не заданы — задайте.
- `r.Context()` отменяется, когда клиент ушёл.

## Минимальный пример

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
	"strings"
)

func main() {
	mux := http.NewServeMux()
	mux.HandleFunc("GET /users/{id}", func(w http.ResponseWriter, r *http.Request) {
		fmt.Fprintf(w, "user %s", r.PathValue("id"))
	})
	mux.HandleFunc("GET /users/me", func(w http.ResponseWriter, r *http.Request) {
		fmt.Fprint(w, "that is you") // the more specific pattern wins
	})
	mux.HandleFunc("GET /files/{path...}", func(w http.ResponseWriter, r *http.Request) {
		fmt.Fprint(w, r.PathValue("path"))
	})

	call(mux, "GET", "/users/42", "")
	call(mux, "GET", "/users/me", "")
	call(mux, "GET", "/files/a/b.txt", "")
	call(mux, "DELETE", "/users/42", "")
	call(mux, "GET", "/nothing", "")
}

// call sends a request to the handler without a network.
func call(h http.Handler, method, path, body string) {
	rec := httptest.NewRecorder()
	h.ServeHTTP(rec, httptest.NewRequest(method, path, strings.NewReader(body)))
	fmt.Printf("%s %s -> %d %s\n", method, path, rec.Code, strings.TrimSpace(rec.Body.String()))
}
```

```text
GET /users/42 -> 200 user 42
GET /users/me -> 200 that is you
GET /files/a/b.txt -> 200 a/b.txt
DELETE /users/42 -> 405 Method Not Allowed
GET /nothing -> 404 404 page not found
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Обычный API | `net/http` и `ServeMux` |
| Группы маршрутов, много готового middleware | сторонний роутер |
| Типизированное межсервисное API | gRPC |
| Прокси | `httputil.ReverseProxy` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | обработчики, маршруты, JSON, клиент |
| [2. Продвинутая теория](advanced.ru.md) | middleware, таймауты, остановка, CSRF |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn golang 12-http-services level 5` |
| 6. Тесты | пока не создан — `/learn golang 12-http-services level 6` |

## Связанные материалы

- [10 · Синхронизация и context](../../modules/10-synchronization-and-context/overview.ru.md)
- [11 · Ввод-вывод и кодирование](../../modules/11-io-and-encoding/overview.ru.md)
- [Проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)
- [Minimal API в ASP.NET Core](../../../csharp/modules/14-aspnet-core-minimal-api/overview.ru.md)
- [FastAPI](../../../python/modules/19-web-fastapi/overview.ru.md)
- [Базы данных в Go](../13-databases/overview.ru.md)
- [Логи и конфигурация в Go](../14-logging-and-configuration/overview.ru.md)
- [Веб-сервисы на Rust](../../../rust/modules/15-web-services/overview.ru.md)
- [01 · net/http изнутри (Go web)](../../../go-web/modules/01-net-http/overview.ru.md)
- [04 · chi, Gin и Echo (Go web)](../../../go-web/modules/04-routers-and-frameworks/overview.ru.md)
- [09 · Тестирование (Go web)](../../../go-web/modules/09-testing/overview.ru.md)
- [01 · Каркас сервиса (Go microservices)](../../../go-microservices/modules/01-service-skeleton/overview.ru.md)
