---
title: "12 · HTTP services: basics"
lang: en
track: golang
kind: module
doc: basics
slug: 12-http-services
part: 2
tags: [golang, http, rest-api, middleware, graceful-shutdown]
versions: "Go 1.27; net/http"
status: draft
updated: 2026-12-24
---

# 12 · HTTP services: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

The data in [module 11](../11-io-and-encoding/basics.en.md) was read from files and strings and more often it arrives over a network. The module shows how to write an HTTP service on the standard library: routes, a JSON API, a client with a timeout, middleware and a stop. The contexts from [module 10](../10-synchronization-and-context/basics.en.md) are needed to cancel requests. By the end of the module the reader can:

- register routes with a method and path parameters (`GET /users/{id}`);
- write a JSON API handler with the right response codes;
- create a client with a timeout and close the response body;
- wrap handlers in middleware and stop the server gracefully.

## The model: a reception desk with handlers

An **HTTP server** accepts requests and for each one calls a **handler** — an object with the method `ServeHTTP(w, r)`: `r` describes the request and the response is written to `w`. A **router (`ServeMux`)** picks a handler by method and path. An analogy: a reception desk in a building: from the request "where to" the administrator sends the visitor to the right office. **Middleware** is a wrapper around a handler that does something common to all (a log, a permission check): `func(http.Handler) http.Handler`. For each request the server starts a separate goroutine from [module 09](../09-goroutines-and-channels/basics.en.md).

```mermaid
flowchart LR
  C["client"] -->|"GET /users/42"| S["http.Server"]
  S --> M1["logging middleware"] --> M2["ServeMux"]
  M2 -->|"GET /users/{id}"| H1["handler: user"]
  M2 -->|"no match"| E["404 / 405"]
  H1 -->|"JSON + status"| C
```

## Routing

A `ServeMux` pattern includes the method and path parameters. In the examples `call` is a helper that invokes the handler without a network using `httptest`.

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

A wrong method gives 405, an unknown path 404.

## A JSON API

```go
package main

import (
	"encoding/json"
	"errors"
	"fmt"
	"net/http"
	"net/http/httptest"
	"strings"
)

type CreateUser struct {
	Name string `json:"name"`
}

func writeJSON(w http.ResponseWriter, status int, v any) {
	w.Header().Set("Content-Type", "application/json") // before WriteHeader
	w.WriteHeader(status)
	json.NewEncoder(w).Encode(v)
}

func create(w http.ResponseWriter, r *http.Request) {
	dec := json.NewDecoder(http.MaxBytesReader(w, r.Body, 64))
	dec.DisallowUnknownFields()
	var in CreateUser
	if err := dec.Decode(&in); err != nil {
		var tooBig *http.MaxBytesError
		if errors.As(err, &tooBig) {
			writeJSON(w, http.StatusRequestEntityTooLarge, map[string]string{"error": "body too large"})
			return
		}
		writeJSON(w, http.StatusBadRequest, map[string]string{"error": "invalid JSON"})
		return // forgetting this return is a classic bug
	}
	if in.Name == "" {
		writeJSON(w, http.StatusUnprocessableEntity, map[string]string{"error": "name is required"})
		return
	}
	writeJSON(w, http.StatusCreated, in)
}

func main() {
	h := http.HandlerFunc(create)
	call(h, "POST", "/users", `{"name":"Ann"}`)
	call(h, "POST", "/users", `{"name":""}`)
	call(h, "POST", "/users", `{"nme":"x"}`)
	call(h, "POST", "/users", `{"name":"`+strings.Repeat("a", 100)+`"}`)
}

// call sends a request to the handler without a network.
func call(h http.Handler, method, path, body string) {
	rec := httptest.NewRecorder()
	h.ServeHTTP(rec, httptest.NewRequest(method, path, strings.NewReader(body)))
	fmt.Printf("%s %s -> %d %s\n", method, path, rec.Code, strings.TrimSpace(rec.Body.String()))
}
```

```text
POST /users -> 201 {"name":"Ann"}
POST /users -> 422 {"error":"name is required"}
POST /users -> 400 {"error":"invalid JSON"}
POST /users -> 413 {"error":"body too large"}
```

## The client

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"io"
	"net"
	"net/http"
	"net/http/httptest"
	"time"
)

func main() {
	server := httptest.NewServer(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		if r.URL.Path == "/slow" {
			time.Sleep(300 * time.Millisecond)
		}
		if r.URL.Path == "/missing" {
			http.NotFound(w, r)
			return
		}
		fmt.Fprint(w, "ok")
	}))
	defer server.Close()

	client := &http.Client{Timeout: 100 * time.Millisecond} // the default client has no timeout
	for _, path := range []string{"/fast", "/missing", "/slow"} {
		res, err := client.Get(server.URL + path)
		if err != nil {
			var netErr net.Error
			fmt.Println(path, "error, timeout:", errors.As(err, &netErr) && netErr.Timeout())
			continue
		}
		body, _ := io.ReadAll(res.Body)
		res.Body.Close()
		fmt.Printf("%s %d %q\n", path, res.StatusCode, body) // 404 is not an error
	}

	ctx, cancel := context.WithTimeout(context.Background(), 20*time.Millisecond)
	defer cancel()
	req, _ := http.NewRequestWithContext(ctx, "GET", server.URL+"/slow", nil)
	_, err := http.DefaultClient.Do(req)
	fmt.Println("context:", errors.Is(err, context.DeadlineExceeded))
}
```

```text
/fast 200 "ok"
/missing 404 "404 page not found\n"
/slow error, timeout: true
context: true
```

Always close the response body and read it out so the connection is reused. Create the client and its transport once and share them between goroutines.

## A scenario: a real server, middleware and a graceful stop

The examples above called a handler without a network. This program starts a real server on a free port, wraps the handler in middleware (a function "handler → handler"), makes a request and stops the server gracefully.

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

// logging is a middleware: a function from a handler to a handler.
func logging(next http.Handler) http.Handler {
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		start := time.Now()
		next.ServeHTTP(w, r)
		fmt.Println("log:", r.Method, r.URL.Path, time.Since(start) < time.Second)
	})
}

func main() {
	mux := http.NewServeMux()
	mux.HandleFunc("GET /hello/{name}", func(w http.ResponseWriter, r *http.Request) {
		fmt.Fprintf(w, "hello, %s", r.PathValue("name"))
	})

	ln, err := net.Listen("tcp", "127.0.0.1:0") // a free port
	if err != nil {
		panic(err)
	}
	srv := &http.Server{Handler: logging(mux), ReadHeaderTimeout: 5 * time.Second}
	done := make(chan error, 1)
	go func() { done <- srv.Serve(ln) }()

	res, err := http.Get("http://" + ln.Addr().String() + "/hello/gopher")
	if err != nil {
		panic(err)
	}
	body, _ := io.ReadAll(res.Body)
	res.Body.Close()
	fmt.Println(res.StatusCode, string(body))

	ctx, cancel := context.WithTimeout(context.Background(), 2*time.Second)
	defer cancel()
	fmt.Println("shutdown:", srv.Shutdown(ctx)) // waits for in-flight requests
	fmt.Println("serve returned:", errors.Is(<-done, http.ErrServerClosed))
}
```

```text
log: GET /hello/gopher true
200 hello, gopher
shutdown: <nil>
serve returned: true
```

### Walkthrough

- `net.Listen` with port `0` picks a free port and the address is taken from `ln.Addr()`: this way tests and examples do not conflict on ports. `srv.Serve(ln)` blocks so it is started in a goroutine.
- `logging` wraps any `http.Handler`: first `next` is called and then a log line is printed. Middleware chains are built by nesting (`logging(auth(mux))`).
- The server sets `ReadHeaderTimeout`: without it a slow client can hold a connection forever.
- `srv.Shutdown(ctx)` stops accepting new connections and waits for current requests to finish; after it `Serve` returns `http.ErrServerClosed` which is a normal result and not an error.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a small JSON API, internal services | `net/http` and `ServeMux` | a heavy framework |
| logic common to all routes | middleware | copying code into every handler |
| calling another service | an `http.Client` with `Timeout` or a context | `http.Get` without a deadline |
| checking a handler without a network | `httptest.NewRecorder` | starting a real server in every test |
| complex routing, validation, documentation (OpenAPI) | a framework or code generation | manual checking of every field |

Comparison with analogues: Since Go 1.22 the standard router understands the method and path parameters and many services manage without third-party ones. Compared with [ASP.NET Core minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.en.md) and [FastAPI](../../../python/modules/19-web-fastapi/overview.en.md) Go requires parsing the body and writing responses by hand but gives a single binary without a runtime. API principles are in [system design](../../../system-design/modules/05-api-design/overview.en.md). More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What does the server return for `DELETE /users/42` if only `GET /users/{id}` is registered?
2. Why does `client.Get` not return `err` for a 404 response?
3. What happens without `return` after `writeJSON(... 400 ...)` in a handler?

<details>
<summary>Answers</summary>

1. `405 Method Not Allowed`: the path is known and the method is not; an unknown path gives `404` (checked in the section on routing).
2. A 404 response is a correct HTTP response: an error is returned only on a transport failure or a timeout. The status code is checked by hand.
3. Execution continues and appends a second response: the status is already sent, a second `WriteHeader` is ignored and an extra JSON lands in the body; this is a classic bug.

</details>

## Summary

- A handler is `ServeHTTP(w, r)`; `ServeMux` picks it by method and path and parameters are read through `r.PathValue`.
- A JSON API sets the `Content-Type` header before `WriteHeader`, limits the body with `MaxBytesReader` and validates input (400, 413, 422).
- A client always gets a timeout or a context; the response body is closed and read out; a 404 is not an error.
- Middleware is a function `func(http.Handler) http.Handler`; chains are built by nesting.
- A server sets `ReadHeaderTimeout`, is stopped with `Shutdown(ctx)` and `ErrServerClosed` is the normal result of `Serve`.

**Next:** how to work with a relational database from Go — `database/sql`, transactions and a connection pool — in [module 13](../13-databases/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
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
