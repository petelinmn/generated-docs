---
title: "12 · HTTP services"
lang: en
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

# 12 · HTTP services

🌐 [Русский](overview.ru.md) · **English**

> Go's standard library is enough for a real HTTP service: routes with methods and parameters, middleware as plain functions, timeouts and graceful shutdown.

## In short

Routing, body parsing, the client, middleware, server shutdown and CSRF protection were checked by running Go 1.27 on loopback and `httptest`.

## Key ideas

- A handler is an `http.Handler` with `ServeHTTP`.
- Every request runs in its own goroutine.
- Headers and status are set before the body.
- Timeouts are not set by default — set them.
- `r.Context()` is cancelled when the client leaves.

## Minimal example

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

## When to use and when not

| Task | Means |
|---|---|
| An ordinary API | `net/http` and `ServeMux` |
| Route groups, lots of ready middleware | a third-party router |
| A typed service-to-service API | gRPC |
| A proxy | `httputil.ReverseProxy` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | handlers, routing, JSON, the client |
| [2. Advanced theory](advanced.en.md) | middleware, timeouts, shutdown, CSRF |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn golang 12-http-services level 5` |
| 6. Tests | not created yet — `/learn golang 12-http-services level 6` |

## Related materials

- [10 · Synchronization and context](../../modules/10-synchronization-and-context/overview.en.md)
- [11 · I/O and encoding](../../modules/11-io-and-encoding/overview.en.md)
- [API design](../../../system-design/modules/05-api-design/overview.en.md)
- [ASP.NET Core minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.en.md)
- [FastAPI](../../../python/modules/19-web-fastapi/overview.en.md)
- [Go databases](../13-databases/overview.en.md)
- [Go logging and configuration](../14-logging-and-configuration/overview.en.md)
- [Rust web services](../../../rust/modules/15-web-services/overview.en.md)
- [01 · Inside net/http (Go web)](../../../go-web/modules/01-net-http/overview.en.md)
- [04 · chi, Gin and Echo (Go web)](../../../go-web/modules/04-routers-and-frameworks/overview.en.md)
- [09 · Testing (Go web)](../../../go-web/modules/09-testing/overview.en.md)
- [01 · Service skeleton (Go microservices)](../../../go-microservices/modules/01-service-skeleton/overview.en.md)
