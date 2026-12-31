---
title: "04 · chi, Gin и Echo"
lang: ru
track: go-web
kind: module
doc: overview
slug: 04-routers-and-frameworks
part: 1
levels: [1, 2, 3, 4]
tags: [golang, chi, gin, echo, routing]
versions: "Go 1.27; chi 5.5; Gin 1.13; Echo 5.5"
status: draft
updated: 2026-12-31
---

# 04 · chi, Gin и Echo

🌐 **Русский** · [English](overview.en.md)

> Стандартного `ServeMux` часто достаточно. chi, Gin и Echo добавляют группы, middleware и удобные обработчики поверх той же модели.

## Коротко

Модуль сравнивает один и тот же API на стандартной библиотеке, chi, Gin и Echo.

## Ключевые идеи

- chi использует обычные `http.Handler` и `func(http.Handler) http.Handler`.
- Gin и Echo вводят свой контекст и свою сигнатуру обработчика.
- Ответы на неизвестный метод и завершающий слэш различаются.
- Все три — это `http.Handler`, поэтому сервер остаётся стандартным.

## Минимальный пример

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"

	"github.com/go-chi/chi/v5"
	"github.com/go-chi/chi/v5/middleware"
)

func main() {
	r := chi.NewRouter()
	r.Use(middleware.Recoverer)

	r.Get("/products/{id:[0-9]+}", func(w http.ResponseWriter, r *http.Request) {
		fmt.Fprintf(w, "product %s", chi.URLParam(r, "id"))
	})

	r.Route("/admin", func(r chi.Router) {
		r.Use(requireToken)
		r.Get("/stats", func(w http.ResponseWriter, r *http.Request) {
			fmt.Fprint(w, "stats")
		})
	})

	try(r)

	chi.Walk(r, func(method, route string, _ http.Handler, mw ...func(http.Handler) http.Handler) error {
		fmt.Println(method, route, "middleware:", len(mw))
		return nil
	})
}

func requireToken(next http.Handler) http.Handler {
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		if r.Header.Get("Authorization") != "Bearer secret" {
			http.Error(w, "unauthorized", http.StatusUnauthorized)
			return
		}
		next.ServeHTTP(w, r)
	})
}

func try(h http.Handler) {
	for _, c := range [][3]string{
		{"GET", "/products/7", ""},
		{"DELETE", "/products/7", ""},
		{"GET", "/products/abc", ""},
		{"GET", "/admin/stats", ""},
		{"GET", "/admin/stats", "Bearer secret"},
	} {
		req := httptest.NewRequest(c[0], c[1], nil)
		req.Header.Set("Authorization", c[2])
		rec := httptest.NewRecorder()
		h.ServeHTTP(rec, req)
		fmt.Printf("%-6s %-13s %d %.20q\n", c[0], c[1], rec.Code, rec.Body.String())
	}
}
```

```text
GET    /products/7   200 "product 7"
DELETE /products/7   405 ""
GET    /products/abc 404 "404 page not found\n"
GET    /admin/stats  401 "unauthorized\n"
GET    /admin/stats  200 "stats"
GET /admin/stats middleware: 2
GET /products/{id:[0-9]+} middleware: 1
```

## Когда использовать и когда нет

| Ситуация | Выбор |
|---|---|
| немного маршрутов | `net/http` |
| нужны группы, при этом обычные обработчики | chi |
| привязка и проверка тела из коробки | Gin |
| обработчики, возвращающие `error` | Echo |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | один API на `ServeMux`, chi, Gin и Echo |
| [2. Продвинутая теория](advanced.ru.md) | группы, ошибки, привязка тела, переход между ними |
| [3. Экспертная теория](expert.ru.md) | совместимость с `net/http`, подвохи, критерии выбора |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-web 04-routers-and-frameworks level 5` |
| 6. Тесты | пока не создан — `/learn go-web 04-routers-and-frameworks level 6` |

## Связанные материалы

- [net/http изнутри](../01-net-http/overview.ru.md)
- [Middleware](../03-middleware/overview.ru.md)
- [HTTP-сервисы на Go](../../../golang/modules/12-http-services/overview.ru.md)
