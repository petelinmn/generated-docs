---
title: "03 · Middleware: advanced"
lang: en
track: go-web
kind: module
doc: advanced
slug: 03-middleware
part: 1
tags: [golang, net-http, middleware, logging, recovery]
versions: "Go 1.27"
status: draft
updated: 2026-12-30
---

# 03 · Middleware: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1.5 h

## Values in the context

```go
package main

import (
	"context"
	"fmt"
	"net/http"
	"net/http/httptest"
	"sync/atomic"
)

type requestIDKey struct{} // a private type cannot collide with other packages

func RequestID(ctx context.Context) string {
	id, _ := ctx.Value(requestIDKey{}).(string)
	return id
}

var counter atomic.Int64

func requestID(next http.Handler) http.Handler {
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		id := r.Header.Get("X-Request-ID")
		if id == "" {
			id = fmt.Sprintf("req-%d", counter.Add(1))
		}
		w.Header().Set("X-Request-ID", id)
		next.ServeHTTP(w, r.WithContext(context.WithValue(r.Context(), requestIDKey{}, id)))
	})
}

func main() {
	handler := requestID(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		fmt.Fprint(w, "handled ", RequestID(r.Context()))
	}))
	for _, incoming := range []string{"", "abc"} {
		req := httptest.NewRequest("GET", "/", nil)
		req.Header.Set("X-Request-ID", incoming)
		rec := httptest.NewRecorder()
		handler.ServeHTTP(rec, req)
		fmt.Println(rec.Header().Get("X-Request-ID"), "|", rec.Body.String())
	}
}
```

```text
req-1 | handled req-1
abc | handled abc
```

- The key is an unexported type, access goes through a function.
- Request data (id, user) goes into the context, not dependencies such as a database or a logger.
- `r.WithContext` returns a copy of the request.
- When accepting a foreign id, limit its length and characters: it will get into logs.

## Route groups

Groups are assembled from standard tools: a nested `ServeMux`, `StripPrefix` and its own chain.

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
)

func tag(name string) func(http.Handler) http.Handler {
	return func(next http.Handler) http.Handler {
		return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
			w.Header().Add("X-Chain", name)
			next.ServeHTTP(w, r)
		})
	}
}

func main() {
	ok := func(w http.ResponseWriter, r *http.Request) { fmt.Fprint(w, r.URL.Path) }

	admin := http.NewServeMux()
	admin.HandleFunc("GET /stats", ok)

	root := http.NewServeMux()
	root.HandleFunc("GET /products", ok)
	root.Handle("/admin/", tag("admin")(http.StripPrefix("/admin", admin)))
	handler := tag("common")(root)

	for _, path := range []string{"/products", "/admin/stats"} {
		rec := httptest.NewRecorder()
		handler.ServeHTTP(rec, httptest.NewRequest("GET", path, nil))
		fmt.Println(path, rec.Header().Values("X-Chain"), rec.Body.String())
	}
}
```

```text
/products [common] /products
/admin/stats [common admin] /stats
```

`StripPrefix` changes `r.URL.Path`: the nested handler sees the path without the prefix.

## CSRF and CORS

**CSRF** is another site making the user's browser send a request with their cookies. The standard library has `http.CrossOriginProtection`.

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
)

func main() {
	transfer := http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) { fmt.Fprint(w, "done") })
	protection := http.NewCrossOriginProtection()
	handler := protection.Handler(transfer)

	for _, site := range []string{"same-origin", "cross-site", ""} {
		req := httptest.NewRequest("POST", "/orders", nil)
		if site != "" {
			req.Header.Set("Sec-Fetch-Site", site)
		}
		rec := httptest.NewRecorder()
		handler.ServeHTTP(rec, req)
		fmt.Printf("%q %d\n", site, rec.Code)
	}
}
```

```text
"same-origin" 200
"cross-site" 403
"" 200
```

- The browser reports the origin in `Sec-Fetch-Site` or `Origin`.
- A request without these headers passes: it is not from a browser.
- `GET`, `HEAD`, `OPTIONS` are always allowed, so they must not change data.

**CORS** solves the reverse task: it allows another site to read responses. It is `Access-Control-Allow-*` headers and an answer to the preflight `OPTIONS`; the standard library has no ready middleware. `*` does not work together with cookies.

## The ResponseWriter wrapper and streams

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
)

type wrapper struct{ http.ResponseWriter }

type unwrapping struct{ http.ResponseWriter }

func (u unwrapping) Unwrap() http.ResponseWriter { return u.ResponseWriter }

func main() {
	var w http.ResponseWriter = httptest.NewRecorder()
	_, direct := w.(http.Flusher)
	_, wrapped := http.ResponseWriter(wrapper{w}).(http.Flusher)
	fmt.Println("type assertion:", direct, wrapped)
	fmt.Println("controller, no Unwrap:", http.NewResponseController(wrapper{w}).Flush())
	fmt.Println("controller, Unwrap:", http.NewResponseController(unwrapping{w}).Flush())
}
```

```text
type assertion: true false
controller, no Unwrap: feature not supported
controller, Unwrap: <nil>
```

A wrapper hides optional interfaces. An `Unwrap` method brings them back through `ResponseController`.

## Load limiting

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
	"time"
)

func inFlight(max int, next http.Handler) http.Handler {
	slots := make(chan struct{}, max)
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		select {
		case slots <- struct{}{}:
			defer func() { <-slots }()
			next.ServeHTTP(w, r)
		default:
			w.Header().Set("Retry-After", "1")
			http.Error(w, "busy", http.StatusServiceUnavailable)
		}
	})
}

func main() {
	release := make(chan struct{})
	entered := make(chan struct{})
	slow := http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		entered <- struct{}{}
		<-release
	})
	handler := inFlight(1, slow)

	done := make(chan int)
	go func() {
		rec := httptest.NewRecorder()
		handler.ServeHTTP(rec, httptest.NewRequest("GET", "/", nil))
		done <- rec.Code
	}()
	<-entered

	rec := httptest.NewRecorder()
	handler.ServeHTTP(rec, httptest.NewRequest("GET", "/", nil))
	fmt.Println("second:", rec.Code, rec.Header().Get("Retry-After"))
	close(release)
	select {
	case code := <-done:
		fmt.Println("first:", code)
	case <-time.After(time.Second):
		fmt.Println("timeout")
	}
}
```

```text
second: 503 1
first: 200
```

Refusing quickly rather than queueing protects the service. Per-client limiting needs counters with expiry (the `golang.org/x/time/rate` package), and for several instances a shared store.

## Related materials

- [Inside net/http](../01-net-http/overview.en.md)
- [Requests and responses](../02-requests-and-responses/overview.en.md)
- [Synchronisation and context](../../../golang/modules/10-synchronization-and-context/overview.en.md)
- [Logging and configuration](../../../golang/modules/14-logging-and-configuration/overview.en.md)
- [Application security](../../../application-security/overview.en.md)

## Sources

- [CrossOriginProtection](https://pkg.go.dev/net/http#CrossOriginProtection)
- [context.WithValue](https://pkg.go.dev/context#WithValue)
- [CORS](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/CORS)
