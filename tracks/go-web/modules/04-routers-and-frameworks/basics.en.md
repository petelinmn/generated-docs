---
title: "04 · chi, Gin and Echo: basics"
lang: en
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

# 04 · chi, Gin and Echo: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-net-http/basics.en.md), [module 03](../03-middleware/basics.en.md) · **Time:** ~1.5 h

## What this module is about

The "Tea Stall" API got admin routes with a common token check, path parameters and body parsing with validation. All of it can be written with the standard library, but part of the code has to be done by hand. By the end of the module the reader can:

- assemble one and the same API in four ways;
- explain what each option adds;
- choose for a task.

## Model: a frame around `Handler`

A Go server knows one interface — `http.Handler` from [module 01](../01-net-http/basics.en.md). A **router** is a `Handler` that picks another `Handler` by method and path. A **framework** adds its own context object and helpers to it.

```mermaid
flowchart LR
  S[http.Server] --> H{http.Handler}
  H --> M[ServeMux]
  H --> C[chi.Router]
  H --> G[gin.Engine]
  H --> E[echo.Echo]
```

## The standard library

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

- `ServeMux` itself answers 405 if the path exists and the method differs.
- `/products/7/` is another path: 404.
- There is no group as such: a nested `ServeMux`, `StripPrefix` and a middleware wrapper.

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

Walkthrough:

- Handlers and middleware are ordinary `net/http` types: `requireToken` moved unchanged.
- `{id:[0-9]+}` constrains a parameter with an expression: `abc` did not match, 404.
- `r.Route` sets the prefix and middleware of a group; `Use` inside applies to it only.
- `chi.Walk` lists routes: handy to check that admin paths are protected.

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

- A handler receives `*gin.Context`: parameters, headers and the response go through it.
- `ShouldBindJSON` parses the body and checks `binding` tags. Error messages name struct fields, not JSON ones — they are translated before going to a client ([module 05](../05-validation-and-errors/overview.en.md)).
- `Abort...` stops the chain; without `return` the function code still continues.
- An unknown method gives 404 by default, and `/products/7/` a 301 redirect.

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

- A handler **returns an error**, and `HTTPErrorHandler` turns it into a response in one place.
- Domain errors are mapped to statuses there too.
- Router 404 and 405 go through the same handler: one format.

## When to use

| Criterion | `net/http` | chi | Gin | Echo |
|---|---|---|---|---|
| handler signature | standard | standard | own | own, with `error` |
| dependencies | none | almost none | noticeable | moderate |
| route groups | by hand | yes | yes | yes |
| body binding and validation | by hand | by hand | yes | binding only |
| moving code | — | direct | through wrappers | through wrappers |

One option is chosen per service. Moving from chi to the standard library is cheap, from Gin and Echo it is rewriting handlers.

## Try it yourself

<details>
<summary>Remove `return` after `c.AbortWithStatus` in the Gin example. What changes?</summary>


Nothing in this case: only `c.Next()` is left after the block, and the chain is already stopped. But any code after `Abort` without `return` runs.


</details>

<details>
<summary>What does the standard `ServeMux` return for `/admin` without a slash?</summary>


A redirect to `/admin/`: a subtree pattern is registered.


</details>

## Beginner mistakes

- ❌ Choosing by others' router benchmarks → ✅ the bottleneck is usually the database.
- ❌ Keeping `*gin.Context` for a goroutine → ✅ `c.Copy()` or the needed values.
- ❌ `gin.Default()` in tests for silence → ✅ `gin.New()` and the mode.
- ❌ Giving the binding `err.Error()` to a client → ✅ your own messages.

## Summary

- All options are an `http.Handler`.
- chi keeps the standard signatures.
- Gin and Echo give conveniences at the price of their own context.
- Behaviour on 404, 405 and the slash is checked by a test.

**Next:** error messages differ in every option; a client needs one format and clear input validation: [module 05](../05-validation-and-errors/overview.en.md).

## Related materials

- [net/http inside](../01-net-http/overview.en.md)
- [Middleware](../03-middleware/overview.en.md)
- [HTTP services in Go](../../../golang/modules/12-http-services/overview.en.md)

## Sources

- [go-chi/chi](https://pkg.go.dev/github.com/go-chi/chi/v5)
- [Gin](https://gin-gonic.com/en/docs/)
- [Echo](https://echo.labstack.com/docs)
- [net/http ServeMux patterns](https://pkg.go.dev/net/http#hdr-Patterns-ServeMux)
