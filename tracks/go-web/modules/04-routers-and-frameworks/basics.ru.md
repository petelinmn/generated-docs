---
title: "04 · chi, Gin и Echo: базовая теория"
lang: ru
track: go-web
kind: module
doc: basics
slug: 04-routers-and-frameworks
part: 1
tags: [golang, chi, gin, echo, routing]
versions: "Go 1.27; chi 5.5; Gin 1.13; Echo 5.5"
status: draft
updated: 2026-12-31
---

# 04 · chi, Gin и Echo: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-net-http/basics.ru.md), [модуль 03](../03-middleware/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

В API «Лавки чая» появились административные маршруты с общей проверкой токена, параметры пути, разбор тела с проверкой. Всё это можно написать на стандартной библиотеке, но часть кода придётся делать самим. К концу модуля читатель умеет:

- собрать один и тот же API четырьмя способами;
- объяснить, что добавляет каждый вариант;
- выбрать под задачу.

## Модель: каркас вокруг `Handler`

Сервер Go знает один интерфейс — `http.Handler` из [модуля 01](../01-net-http/basics.ru.md). **Маршрутизатор** (router) — это `Handler`, который по методу и пути выбирает другой `Handler`. **Фреймворк** добавляет к нему собственный объект контекста и помощников.

```mermaid
flowchart LR
  S[http.Server] --> H{http.Handler}
  H --> M[ServeMux]
  H --> C[chi.Router]
  H --> G[gin.Engine]
  H --> E[echo.Echo]
```

## Стандартная библиотека

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
)

func main() {
	mux := http.NewServeMux()
	mux.HandleFunc("GET /products/{id}", func(w http.ResponseWriter, r *http.Request) {
		fmt.Fprintf(w, "product %s", r.PathValue("id"))
	})

	admin := http.NewServeMux()
	admin.HandleFunc("GET /stats", func(w http.ResponseWriter, r *http.Request) {
		fmt.Fprint(w, "stats")
	})
	mux.Handle("/admin/", http.StripPrefix("/admin", requireToken(admin)))

	try(mux)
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
		{"GET", "/products/7/", ""},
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
DELETE /products/7   405 "Method Not Allowed\n"
GET    /products/7/  404 "404 page not found\n"
GET    /admin/stats  401 "unauthorized\n"
GET    /admin/stats  200 "stats"
```

- `ServeMux` сам отвечает 405, если путь есть, а метод другой.
- `/products/7/` — другой путь: 404.
- Группы как таковой нет: вложенный `ServeMux`, `StripPrefix` и обёртка middleware.

## chi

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

Разбор:

- Обработчики и middleware — обычные типы `net/http`: `requireToken` перенесён без изменений.
- `{id:[0-9]+}` — ограничение параметра выражением: `abc` не подошёл, 404.
- `r.Route` задаёт префикс и middleware группы; `Use` внутри действует только на неё.
- `chi.Walk` перечисляет маршруты: удобно для проверки, что админские пути защищены.

## Gin

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
	"strings"

	"github.com/gin-gonic/gin"
)

type Product struct {
	Name  string `json:"name" binding:"required"`
	Price int    `json:"price" binding:"required,gt=0"`
}

func main() {
	gin.SetMode(gin.ReleaseMode)
	r := gin.New()
	r.Use(gin.Recovery())

	r.GET("/products/:id", func(c *gin.Context) {
		c.JSON(http.StatusOK, gin.H{"id": c.Param("id")})
	})
	r.POST("/products", func(c *gin.Context) {
		var p Product
		if err := c.ShouldBindJSON(&p); err != nil {
			c.JSON(http.StatusBadRequest, gin.H{"error": err.Error()})
			return
		}
		c.JSON(http.StatusCreated, p)
	})

	admin := r.Group("/admin", func(c *gin.Context) {
		if c.GetHeader("Authorization") != "Bearer secret" {
			c.AbortWithStatus(http.StatusUnauthorized)
			return
		}
		c.Next()
	})
	admin.GET("/stats", func(c *gin.Context) { c.String(http.StatusOK, "stats") })

	for _, c := range [][3]string{
		{"GET", "/products/7", ""},
		{"DELETE", "/products/7", ""},
		{"GET", "/products/7/", ""},
		{"POST", "/products", `{"name":"Sencha","price":450}`},
		{"POST", "/products", `{"price":-1}`},
		{"GET", "/admin/stats", ""},
	} {
		rec := httptest.NewRecorder()
		r.ServeHTTP(rec, httptest.NewRequest(c[0], c[1], strings.NewReader(c[2])))
		fmt.Printf("%-6s %-13s %d %s\n", c[0], c[1], rec.Code, strings.ReplaceAll(rec.Body.String(), "\n", "; "))
	}
}
```

```text
GET    /products/7   200 {"id":"7"}
DELETE /products/7   404 404 page not found
GET    /products/7/  301 <a href="/products/7">Moved Permanently</a>.; ; 
POST   /products     201 {"name":"Sencha","price":450}
POST   /products     400 {"error":"Key: 'Product.Name' Error:Field validation for 'Name' failed on the 'required' tag\nKey: 'Product.Price' Error:Field validation for 'Price' failed on the 'gt' tag"}
GET    /admin/stats  401
```

- Обработчик получает `*gin.Context`: параметры, заголовки и ответ — через него.
- `ShouldBindJSON` разбирает тело и проверяет теги `binding`. Сообщения об ошибках называют поля структуры, а не JSON — перед отдачей клиенту их переводят ([модуль 05](../05-validation-and-errors/overview.ru.md)).
- `Abort...` останавливает цепочку; без `return` код функции всё равно продолжится.
- Неизвестный метод по умолчанию даёт 404, а `/products/7/` — перенаправление 301.

## Echo

```go
package main

import (
	"errors"
	"fmt"
	"net/http"
	"net/http/httptest"
	"strings"

	"github.com/labstack/echo/v5"
)

var errNotFound = errors.New("no such product")

func main() {
	e := echo.New()
	e.HTTPErrorHandler = func(c *echo.Context, err error) {
		status := http.StatusInternalServerError
		var coder echo.HTTPStatusCoder
		if errors.Is(err, errNotFound) {
			status = http.StatusNotFound
		} else if errors.As(err, &coder) {
			status = coder.StatusCode()
		}
		c.JSON(status, map[string]any{"status": status, "error": err.Error()})
	}

	e.GET("/products/:id", func(c *echo.Context) error {
		if c.Param("id") != "7" {
			return errNotFound
		}
		return c.JSON(http.StatusOK, map[string]string{"id": "7"})
	})
	e.GET("/fail", func(c *echo.Context) error {
		return echo.NewHTTPError(http.StatusTeapot, "no coffee")
	})

	for _, c := range [][2]string{
		{"GET", "/products/7"},
		{"GET", "/products/8"},
		{"DELETE", "/products/7"},
		{"GET", "/fail"},
		{"GET", "/nowhere"},
	} {
		rec := httptest.NewRecorder()
		e.ServeHTTP(rec, httptest.NewRequest(c[0], c[1], nil))
		fmt.Printf("%-6s %-12s %d %s", c[0], c[1], rec.Code, strings.ReplaceAll(rec.Body.String(), "\n", "")+"\n")
	}
}
```

```text
GET    /products/7  200 {"id":"7"}
GET    /products/8  404 {"error":"no such product","status":404}
DELETE /products/7  405 {"error":"Method Not Allowed","status":405}
GET    /fail        418 {"error":"code=418, message=no coffee","status":418}
GET    /nowhere     404 {"error":"Not Found","status":404}
```

- Обработчик **возвращает ошибку**, а `HTTPErrorHandler` в одном месте превращает её в ответ.
- Ошибки предметной области сопоставляют со статусами там же.
- 404 и 405 маршрутизатора проходят через тот же обработчик: формат един.

## Когда использовать

| Критерий | `net/http` | chi | Gin | Echo |
|---|---|---|---|---|
| сигнатура обработчика | стандартная | стандартная | своя | своя, с `error` |
| зависимости | нет | почти нет | заметные | умеренные |
| группы маршрутов | вручную | есть | есть | есть |
| привязка и проверка тела | вручную | вручную | есть | привязка есть |
| перенос кода | — | прямой | через обёртки | через обёртки |

Выбирают один вариант на сервис. Переход с chi на стандартную библиотеку дёшев, с Gin и Echo — переписывание обработчиков.

## Попробуйте сами

<details>
<summary>В примере с Gin уберите `return` после `c.AbortWithStatus`. Что изменится?</summary>


В этом случае ничего: после блока остаётся только `c.Next()`, а цепочка уже прервана. Но любой код после `Abort` без `return` выполнится.


</details>

<details>
<summary>Что вернёт стандартный `ServeMux` на `/admin` без слэша?</summary>


Перенаправление на `/admin/`: зарегистрирован шаблон поддерева.


</details>

## Ошибки новичка

- ❌ Выбирать по чужим бенчмаркам маршрутизатора → ✅ узкое место обычно в базе.
- ❌ Сохранять `*gin.Context` для горутины → ✅ `c.Copy()` или нужные значения.
- ❌ `gin.Default()` в тестах ради тишины → ✅ `gin.New()` и режим.
- ❌ Отдавать `err.Error()` привязки клиенту → ✅ свои сообщения.

## Итоги

- Все варианты — это `http.Handler`.
- chi сохраняет стандартные сигнатуры.
- Gin и Echo дают удобства ценой своего контекста.
- Поведение на 404, 405 и слэш проверяют тестом.

**Дальше:** сообщения об ошибках у всех вариантов разные; клиенту нужен один формат и понятная проверка входа: [модуль 05](../05-validation-and-errors/overview.ru.md).

## Связанные материалы

- [net/http изнутри](../01-net-http/overview.ru.md)
- [Middleware](../03-middleware/overview.ru.md)
- [HTTP-сервисы на Go](../../../golang/modules/12-http-services/overview.ru.md)

## Источники

- [go-chi/chi](https://pkg.go.dev/github.com/go-chi/chi/v5)
- [Gin](https://gin-gonic.com/en/docs/)
- [Echo](https://echo.labstack.com/docs)
- [net/http ServeMux patterns](https://pkg.go.dev/net/http#hdr-Patterns-ServeMux)
