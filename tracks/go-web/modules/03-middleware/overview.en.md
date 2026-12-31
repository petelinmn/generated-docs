---
title: "03 · Middleware"
lang: en
track: go-web
kind: module
doc: overview
slug: 03-middleware
part: 1
levels: [1, 2, 3, 4]
tags: [golang, net-http, middleware, logging, recovery]
versions: "Go 1.27"
status: draft
updated: 2026-12-30
---

# 03 · Middleware

🌐 [Русский](overview.ru.md) · **English**

> Middleware is a function `func(http.Handler) http.Handler`. It does something before and after the next handler and may not call it at all.

## In short

The module covers work shared by routes: chains, token checks, request logging, panic recovery, a request id in the context and CSRF protection.

## Key ideas

- Middleware wraps a `Handler` and returns a `Handler`.
- The order of the chain defines behaviour.
- The response status is learned through a `ResponseWriter` wrapper.
- Request data is passed through `context` with a private key.
- Panic recovery sits inside logging.

## Minimal example

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
)

type Middleware func(http.Handler) http.Handler

func trace(name string) Middleware {
	return func(next http.Handler) http.Handler {
		return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
			fmt.Println("->", name)
			next.ServeHTTP(w, r)
			fmt.Println("<-", name)
		})
	}
}

// Chain makes the first middleware the outermost one.
func Chain(handler http.Handler, middleware ...Middleware) http.Handler {
	for i := len(middleware) - 1; i >= 0; i-- {
		handler = middleware[i](handler)
	}
	return handler
}

func main() {
	hello := http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) { fmt.Println("handler") })
	handler := Chain(hello, trace("log"), trace("auth"))
	handler.ServeHTTP(httptest.NewRecorder(), httptest.NewRequest("GET", "/", nil))
}
```

```text
-> log
-> auth
handler
<- auth
<- log
```

## When to use it and when not

| Task | Place |
|---|---|
| Logging, metrics, panics, authorisation | middleware |
| A business rule of one route | a handler or a service |
| Cluster-wide limits | a gateway or proxy |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | chains, logging, panic recovery |
| [2. Advanced](advanced.en.md) | wrapping `ResponseWriter`, context, groups, CORS and CSRF |
| [3. Expert](expert.en.md) | chain order, rate limiting, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-web 03-middleware level 5` |
| 6. Tests | not created yet — `/learn go-web 03-middleware level 6` |

## Related materials

- [Inside net/http](../01-net-http/overview.en.md)
- [Requests and responses](../02-requests-and-responses/overview.en.md)
- [Synchronisation and context](../../../golang/modules/10-synchronization-and-context/overview.en.md)
- [Logging and configuration](../../../golang/modules/14-logging-and-configuration/overview.en.md)
- [Application security](../../../application-security/overview.en.md)
- [05 · Errors and middleware (FastAPI)](../../../fastapi/modules/05-errors-and-middleware/overview.en.md)
- [03 · Middleware (Rust web)](../../../rust-web/modules/03-middleware/overview.en.md)
- [08 · HTTP client (Go web)](../08-http-client/overview.en.md)
- [10 · WebSocket and streaming responses (Go web)](../10-realtime/overview.en.md)
- [12 · Observability (Go web)](../12-observability/overview.en.md)
