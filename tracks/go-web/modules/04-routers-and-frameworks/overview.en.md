---
title: "04 · chi, Gin and Echo"
lang: en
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

# 04 · chi, Gin and Echo

🌐 [Русский](overview.ru.md) · **English**

> The standard `ServeMux` is often enough. chi, Gin and Echo add groups, middleware and convenient handlers on top of the same model.

## In short

The module compares one and the same API on the standard library, chi, Gin and Echo.

## Key ideas

- chi uses ordinary `http.Handler` and `func(http.Handler) http.Handler`.
- Gin and Echo introduce their own context and handler signature.
- Answers to an unknown method and a trailing slash differ.
- All three are an `http.Handler`, so the server stays standard.

## Minimal example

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

## When to use it and when not

| Situation | Choice |
|---|---|
| few routes | `net/http` |
| groups needed, ordinary handlers kept | chi |
| body binding and validation out of the box | Gin |
| handlers returning `error` | Echo |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | one API on `ServeMux`, chi, Gin and Echo |
| [2. Advanced](advanced.en.md) | groups, errors, body binding, moving between them |
| [3. Expert](expert.en.md) | compatibility with `net/http`, gotchas, choice criteria |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-web 04-routers-and-frameworks level 5` |
| 6. Tests | not created yet — `/learn go-web 04-routers-and-frameworks level 6` |

## Related materials

- [net/http inside](../01-net-http/overview.en.md)
- [Middleware](../03-middleware/overview.en.md)
- [HTTP services in Go](../../../golang/modules/12-http-services/overview.en.md)
