---
title: "12 · HTTP services: advanced"
lang: en
track: golang
kind: module
doc: advanced
slug: 12-http-services
part: 2
tags: [golang, http, rest-api, middleware, graceful-shutdown]
versions: "Go 1.27; net/http"
status: draft
updated: 2026-12-08
---

# 12 · HTTP services: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Middleware, lifecycle and security.

## Middleware

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
	"strings"
)

type Middleware func(http.Handler) http.Handler

func logging(next http.Handler) http.Handler {
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		rec := &statusRecorder{ResponseWriter: w, status: 200}
		next.ServeHTTP(rec, r)
		fmt.Println("log:", r.Method, r.URL.Path, rec.status)
	})
}

type statusRecorder struct {
	http.ResponseWriter
	status int
}

func (s *statusRecorder) WriteHeader(code int) {
	s.status = code
	s.ResponseWriter.WriteHeader(code)
}

func recovering(next http.Handler) http.Handler {
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		defer func() {
			if v := recover(); v != nil {
				http.Error(w, "internal error", http.StatusInternalServerError)
			}
		}()
		next.ServeHTTP(w, r)
	})
}

func auth(next http.Handler) http.Handler {
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		if r.Header.Get("Authorization") == "" && r.URL.Path != "/health" {
			http.Error(w, "unauthorized", http.StatusUnauthorized)
			return
		}
		next.ServeHTTP(w, r)
	})
}

func chain(h http.Handler, m ...Middleware) http.Handler {
	for i := len(m) - 1; i >= 0; i-- {
		h = m[i](h)
	}
	return h
}

func main() {
	mux := http.NewServeMux()
	mux.HandleFunc("GET /health", func(w http.ResponseWriter, r *http.Request) { fmt.Fprint(w, "ok") })
	mux.HandleFunc("GET /boom", func(w http.ResponseWriter, r *http.Request) { panic("bug") })
	app := chain(mux, logging, recovering, auth) // logging is outermost

	call(app, "GET", "/health", "")
	call(app, "GET", "/boom", "")
	req := httptest.NewRequest("GET", "/boom", nil)
	req.Header.Set("Authorization", "token")
	app.ServeHTTP(httptest.NewRecorder(), req)
}

// call sends a request to the handler without a network.
func call(h http.Handler, method, path, body string) {
	rec := httptest.NewRecorder()
	h.ServeHTTP(rec, httptest.NewRequest(method, path, strings.NewReader(body)))
	fmt.Printf("%s %s -> %d %s\n", method, path, rec.Code, strings.TrimSpace(rec.Body.String()))
}
```

```text
log: GET /health 200
GET /health -> 200 ok
log: GET /boom 401
GET /boom -> 401 unauthorized
log: GET /boom 500
```

Order matters: outer middleware sees what the inner ones did. Wrapping a `ResponseWriter` can hide extra capabilities of the original (such as `Flush`); `http.ResponseController` reaches them if the wrapper implements `Unwrap`.

## Timeouts and graceful shutdown

```go
package main

import (
	"context"
	"fmt"
	"io"
	"net"
	"net/http"
	"time"
)

func main() {
	server := &http.Server{
		ReadHeaderTimeout: 5 * time.Second,
		ReadTimeout:       10 * time.Second,
		WriteTimeout:      30 * time.Second,
		IdleTimeout:       2 * time.Minute,
		Handler: http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
			time.Sleep(200 * time.Millisecond) // a request in flight
			fmt.Fprint(w, "finished")
		}),
	}
	listener, err := net.Listen("tcp", "127.0.0.1:0")
	if err != nil {
		panic(err)
	}
	served := make(chan error)
	go func() { served <- server.Serve(listener) }()

	response := make(chan string)
	go func() {
		res, err := http.Get("http://" + listener.Addr().String())
		if err != nil {
			response <- err.Error()
			return
		}
		defer res.Body.Close()
		body, _ := io.ReadAll(res.Body)
		response <- string(body)
	}()
	time.Sleep(50 * time.Millisecond)

	ctx, cancel := context.WithTimeout(context.Background(), 5*time.Second)
	defer cancel()
	fmt.Println("shutting down:", server.Shutdown(ctx)) // waits for active requests
	fmt.Println("client got:", <-response)
	fmt.Println("Serve returned:", <-served)
}
```

```text
shutting down: <nil>
client got: finished
Serve returned: http: Server closed
```

`Shutdown` stops accepting new connections and waits for active requests. A real service calls it on a signal:

```go
ctx, stop := signal.NotifyContext(context.Background(), os.Interrupt, syscall.SIGTERM)
defer stop()
<-ctx.Done()
```

> ⚠️ Check: Signal handling was not run.

## Request cancellation

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
	"time"
)

func main() {
	stopped := make(chan string, 1)
	server := httptest.NewServer(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		select {
		case <-time.After(5 * time.Second):
			stopped <- "finished"
		case <-r.Context().Done():
			stopped <- "client gone: " + r.Context().Err().Error()
		}
	}))
	defer server.Close()

	client := &http.Client{Timeout: 50 * time.Millisecond}
	client.Get(server.URL)
	fmt.Println(<-stopped)
}
```

```text
client gone: context canceled
```

Pass `r.Context()` to database and downstream calls: there is no point doing work nobody is waiting for. Work that must continue after the response is detached with `context.WithoutCancel`.

## CSRF protection

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
)

func main() {
	protect := http.NewCrossOriginProtection()
	h := protect.Handler(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) { fmt.Fprint(w, "changed") }))

	for _, site := range []string{"same-origin", "cross-site"} {
		for _, method := range []string{"GET", "POST"} {
			req := httptest.NewRequest(method, "/", nil)
			req.Header.Set("Sec-Fetch-Site", site)
			rec := httptest.NewRecorder()
			h.ServeHTTP(rec, req)
			fmt.Println(site, method, rec.Code)
		}
	}
}
```

```text
same-origin GET 200
same-origin POST 200
cross-site GET 200
cross-site POST 403
```

`http.CrossOriginProtection` (Go 1.25) rejects state-changing cross-site requests based on browser headers. It protects cookie authentication; it does not replace authorization.

## Related materials

- [Expert theory](expert.en.md)
- [10 · Synchronization and context](../../modules/10-synchronization-and-context/overview.en.md)
- [11 · I/O and encoding](../../modules/11-io-and-encoding/overview.en.md)
- [API design](../../../system-design/modules/05-api-design/overview.en.md)
- [ASP.NET Core minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.en.md)
- [FastAPI](../../../python/modules/19-web-fastapi/overview.en.md)

## Sources

- [net/http](https://pkg.go.dev/net/http)
- [Routing enhancements](https://go.dev/blog/routing-enhancements)
- [httptest](https://pkg.go.dev/net/http/httptest)
- [Server.Shutdown](https://pkg.go.dev/net/http#Server.Shutdown)
- [CrossOriginProtection](https://pkg.go.dev/net/http#CrossOriginProtection)
- [Go 1.25 release notes](https://go.dev/doc/go1.25)
