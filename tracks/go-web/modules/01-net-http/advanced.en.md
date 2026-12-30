---
title: "01 · Inside net/http: advanced"
lang: en
track: go-web
kind: module
doc: advanced
slug: 01-net-http
part: 1
tags: [golang, net-http, servemux, handler, http-server]
versions: "Go 1.27"
status: draft
updated: 2026-12-30
---

# 01 · Inside net/http: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1.5 h

## Route patterns

| Pattern | Matches |
|---|---|
| `/static/` | everything starting with `/static/` |
| `/{$}` | the root only |
| `/users/{id}` | one non-empty segment |
| `/files/{path...}` | the rest of the path |
| `shop.example/` | this host only |

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
)

func main() {
	mux := http.NewServeMux()
	name := func(s string) http.HandlerFunc {
		return func(w http.ResponseWriter, r *http.Request) {
			fmt.Fprintf(w, "%s [%s]", s, r.Pattern)
		}
	}
	mux.Handle("/", name("root"))
	mux.Handle("GET /{$}", name("home"))
	mux.Handle("GET /static/", name("static"))
	mux.Handle("GET /files/{path...}", name("files"))
	mux.Handle("GET shop.example/", name("by host"))

	for _, url := range []string{"/", "/anything", "/static/css/a.css", "/static", "/files/x/y", "http://shop.example/z"} {
		rec := httptest.NewRecorder()
		mux.ServeHTTP(rec, httptest.NewRequest("GET", url, nil))
		fmt.Printf("%-24s %d %s %s\n", url, rec.Code, rec.Header().Get("Location"), rec.Body.String())
	}
}
```

```text
/                        200  home [GET /{$}]
/anything                200  root [/]
/static/css/a.css        200  static [GET /static/]
/static                  307 /static/ <a href="/static/">Temporary Redirect</a>.


/files/x/y               200  files [GET /files/{path...}]
http://shop.example/z    200  by host [GET shop.example/]
```

- `/` is the fallback for everything that did not match.
- A request to `/static` is redirected to `/static/`.
- `r.Pattern` names the matched pattern: handy for metrics, so that identifiers do not multiply labels.

## Conflicts

If two patterns overlap and neither is more specific, registration panics at startup instead of choosing silently.

```go
package main

import (
	"fmt"
	"net/http"
	"strings"
)

func register(mux *http.ServeMux, pattern string) {
	defer func() {
		if r := recover(); r != nil {
			message := fmt.Sprint(r)
			_, tail, _ := strings.Cut(message, "conflicts")
			other, _, _ := strings.Cut(tail, " (")
			fmt.Println(pattern, "-> panic: conflicts"+other)
			return
		}
		fmt.Println(pattern, "-> ok")
	}()
	mux.HandleFunc(pattern, func(http.ResponseWriter, *http.Request) {})
}

func main() {
	mux := http.NewServeMux()
	register(mux, "GET /items/{id}")
	register(mux, "GET /items/latest")   // more specific: allowed
	register(mux, "GET /{kind}/latest")  // overlaps with /items/{id}, neither is more specific
}
```

```text
GET /items/{id} -> ok
GET /items/latest -> ok
GET /{kind}/latest -> panic: conflicts with pattern "GET /items/{id}"
```

## Handler dependencies

Global variables get in the way of tests. Handlers are made methods of a struct that holds the dependencies behind interfaces.

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"net/http"
	"net/http/httptest"
)

type Store interface {
	Name(ctx context.Context, id string) (string, error)
}

var ErrNotFound = errors.New("not found")

type memory map[string]string

func (m memory) Name(_ context.Context, id string) (string, error) {
	if name, ok := m[id]; ok {
		return name, nil
	}
	return "", ErrNotFound
}

type API struct{ store Store }

func (a *API) Routes() http.Handler {
	mux := http.NewServeMux()
	mux.HandleFunc("GET /products/{id}", a.product)
	return mux
}

func (a *API) product(w http.ResponseWriter, r *http.Request) {
	name, err := a.store.Name(r.Context(), r.PathValue("id"))
	switch {
	case errors.Is(err, ErrNotFound):
		http.Error(w, "not found", http.StatusNotFound)
	case err != nil:
		http.Error(w, "internal error", http.StatusInternalServerError)
	default:
		fmt.Fprint(w, name)
	}
}

func main() {
	handler := (&API{store: memory{"1": "Sencha"}}).Routes()
	for _, path := range []string{"/products/1", "/products/9"} {
		rec := httptest.NewRecorder()
		handler.ServeHTTP(rec, httptest.NewRequest("GET", path, nil))
		fmt.Println(rec.Code, rec.Body.String())
	}
}
```

```text
200 Sencha
404 not found
```

`r.Context()` is passed on to the store: if the client leaves, the database query is cancelled.

## Timeouts and shutdown

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"io"
	"net"
	"net/http"
	"time"
)

func main() {
	mux := http.NewServeMux()
	mux.HandleFunc("GET /slow", func(w http.ResponseWriter, r *http.Request) {
		time.Sleep(300 * time.Millisecond)
		fmt.Fprint(w, "done")
	})

	server := &http.Server{
		Handler:           http.TimeoutHandler(mux, time.Second, "too slow"),
		ReadHeaderTimeout: 2 * time.Second,
		IdleTimeout:       time.Minute,
	}
	listener, _ := net.Listen("tcp", "127.0.0.1:0")
	served := make(chan error)
	go func() { served <- server.Serve(listener) }()

	result := make(chan string)
	go func() {
		response, err := http.Get("http://" + listener.Addr().String() + "/slow")
		if err != nil {
			result <- err.Error()
			return
		}
		body, _ := io.ReadAll(response.Body)
		result <- string(body)
	}()
	time.Sleep(100 * time.Millisecond) // the request is in flight

	ctx, cancel := context.WithTimeout(context.Background(), 5*time.Second)
	defer cancel()
	fmt.Println("shutdown:", server.Shutdown(ctx))
	fmt.Println("in-flight request:", <-result)
	fmt.Println("Serve returned ErrServerClosed:", errors.Is(<-served, http.ErrServerClosed))
}
```

```text
shutdown: <nil>
in-flight request: done
Serve returned ErrServerClosed: true
```

| `Server` field | Limits |
|---|---|
| `ReadHeaderTimeout` | reading the headers |
| `ReadTimeout` | reading the whole request |
| `WriteTimeout` | writing the response |
| `IdleTimeout` | an idle keep-alive connection |
| `MaxHeaderBytes` | header size |

- There are no timeouts by default.
- `Shutdown` stops accepting new connections and waits for current ones until the context is cancelled; the request ran to the end.
- `ListenAndServe` then returns `http.ErrServerClosed` — not an error.
- `main` must wait for `Shutdown` rather than exit when `Serve` returns.

## Related materials

- [HTTP services in Go](../../../golang/modules/12-http-services/overview.en.md)
- [Go interfaces](../../../golang/modules/04-interfaces/overview.en.md)
- [Synchronisation and context](../../../golang/modules/10-synchronization-and-context/overview.en.md)
- [ASP.NET Core](../../../aspnet-core/overview.en.md)
- [FastAPI](../../../fastapi/overview.en.md)

## Sources

- [http.Server](https://pkg.go.dev/net/http#Server)
- [Server.Shutdown](https://pkg.go.dev/net/http#Server.Shutdown)
- [TimeoutHandler](https://pkg.go.dev/net/http#TimeoutHandler)
