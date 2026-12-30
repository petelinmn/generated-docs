---
title: "01 · Inside net/http: basics"
lang: en
track: go-web
kind: module
doc: basics
slug: 01-net-http
part: 1
tags: [golang, net-http, servemux, handler, http-server]
versions: "Go 1.27"
status: draft
updated: 2026-12-30
---

# 01 · Inside net/http: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** Go: [interfaces](../../../golang/modules/04-interfaces/basics.en.md), [goroutines](../../../golang/modules/09-goroutines-and-channels/basics.en.md); HTTP: method, path, status code · **Time:** ~2 h

## What this module is about

The online shop "Tea Stall" needs a service that serves products over HTTP. Go needs no framework for that: the `net/http` package contains a server, a router and a client. The first acquaintance was in [module 12 of the Go track](../../../golang/modules/12-http-services/basics.en.md), here the internals are covered in more detail. By the end of the module the reader can:

- write handlers as functions and as types;
- define routes with a method and parameters;
- start a server and call it;
- check handlers without a network.

## Model: a reception and specialists

The **server** (`http.Server`) listens on a port and parses requests. The **router** (`ServeMux`) looks at the method and path and passes the request to the right **handler**. A handler receives the request description `r` and writes the answer into `w`.

```mermaid
flowchart LR
  C["client"] --> S["http.Server"] --> M["ServeMux"]
  M -->|"GET /products/{id}"| H1["handler: product"]
  M -->|"/health"| H2["handler: health"]
  M -->|"no match"| E["404 / 405"]
```

The interface everything is built on:

```go
type Handler interface {
	ServeHTTP(w http.ResponseWriter, r *http.Request)
}
```

The router is itself a `Handler`, and so is middleware: that is why the parts nest freely.

## The first server

Go 1.27 is required. The example is self-contained: it starts a server on a free port, makes a request and exits.

```go
package main

import (
	"fmt"
	"io"
	"net"
	"net/http"
)

func main() {
	mux := http.NewServeMux()
	mux.HandleFunc("GET /products/{id}", func(w http.ResponseWriter, r *http.Request) {
		fmt.Fprintf(w, "product %s", r.PathValue("id"))
	})

	listener, err := net.Listen("tcp", "127.0.0.1:0") // a free port
	if err != nil {
		panic(err)
	}
	server := &http.Server{Handler: mux}
	go server.Serve(listener)
	defer server.Close()

	response, err := http.Get("http://" + listener.Addr().String() + "/products/7")
	if err != nil {
		panic(err)
	}
	defer response.Body.Close()
	body, _ := io.ReadAll(response.Body)
	fmt.Println(response.StatusCode, response.Header.Get("Content-Type"), string(body))
}
```

```text
200 text/plain; charset=utf-8 product 7
```

Walkthrough:

- `"GET /products/{id}"` is a method, a path and a **wildcard** `{id}`; `r.PathValue` reads its value.
- `127.0.0.1:0` asks the operating system to choose a free port.
- `server.Serve` blocks, so it runs in a goroutine.
- `Content-Type` was detected from the contents: we did not set it.
- The client must close the response body.

In an ordinary service you write `server := &http.Server{Addr: ":8080", Handler: mux}` and `server.ListenAndServe()` instead.

## A handler as a type

A function is enough for a simple case. A type with a `ServeHTTP` method is convenient when a handler needs data.

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
)

// Catalog is a handler with its own data: any type with ServeHTTP is a handler.
type Catalog struct{ names map[string]string }

func (c *Catalog) ServeHTTP(w http.ResponseWriter, r *http.Request) {
	name, ok := c.names[r.PathValue("id")]
	if !ok {
		http.Error(w, "no such product", http.StatusNotFound)
		return
	}
	fmt.Fprint(w, name)
}

func main() {
	mux := http.NewServeMux()
	mux.Handle("GET /products/{id}", &Catalog{names: map[string]string{"1": "Sencha"}})
	mux.HandleFunc("GET /products/new", func(w http.ResponseWriter, r *http.Request) {
		fmt.Fprint(w, "form")
	})
	mux.HandleFunc("/health", func(w http.ResponseWriter, r *http.Request) { fmt.Fprint(w, "ok") })

	for _, target := range []string{"GET /products/1", "GET /products/2", "GET /products/new",
		"POST /products/1", "HEAD /products/1", "DELETE /health", "GET /products/1/"} {
		var method, path string
		fmt.Sscan(target, &method, &path)
		rec := httptest.NewRecorder()
		mux.ServeHTTP(rec, httptest.NewRequest(method, path, nil))
		fmt.Printf("%-18s %d %q allow=%q\n", target, rec.Code, rec.Body.String(), rec.Header().Get("Allow"))
	}
}
```

```text
GET /products/1    200 "Sencha" allow=""
GET /products/2    404 "no such product\n" allow=""
GET /products/new  200 "form" allow=""
POST /products/1   405 "Method Not Allowed\n" allow="GET, HEAD"
HEAD /products/1   200 "Sencha" allow=""
DELETE /health     200 "ok" allow=""
GET /products/1/   404 "404 page not found\n" allow=""
```

`httptest.NewRecorder` records the response in memory: no network needed.

Walkthrough:

- `/products/new` beat `/products/{id}`: it is more specific, registration order does not matter.
- `POST /products/1`: the path exists, the method does not: 405 with an `Allow` list.
- `HEAD` is served by the `GET` pattern.
- `/health` without a method accepts any method.
- A trailing slash is a different path: 404.
- `http.Error` writes a status and text; the `return` after it is mandatory.

## When to use

**`net/http` fits:** APIs and web services of any size when routes and your own middleware are enough.

**Missing:** ready body binding and validation, route groups with shared middleware — frameworks add these.

| Option | Gives | Cost |
|---|---|---|
| `net/http` | everything essential, no dependencies | shared parts are written by hand |
| chi | groups and middleware over `http.Handler` | a dependency |
| Gin, Echo | binding, validation, their own context | their API instead of the standard one |

## Try it yourself

<details>
<summary>What does the server answer to `GET /products/` in the first example?</summary>


404: the pattern `/products/{id}` requires a non-empty segment.


</details>

<details>
<summary>What changes if the `return` after `http.Error` is removed?</summary>


The handler carries on and appends the empty name to the same response: the status stays 404 and the body holds the error text. With a non-empty default, extra data would have leaked into the response.


</details>

## Beginner mistakes

- ❌ A forgotten `return` after an error → ✅ always return.
- ❌ Not closing `response.Body` → ✅ `defer response.Body.Close()`.
- ❌ `http.ListenAndServe` without timeouts in production → ✅ your own `http.Server`.
- ❌ Registering on `http.DefaultServeMux` → ✅ your own `mux`: other packages can add routes to the global one.

## Summary

- Everything is an `http.Handler`.
- A pattern includes a method and wildcards; the more specific one wins.
- The server handles every connection in its own goroutine.
- `httptest` checks handlers without a network.

**Next:** how to read JSON, forms and files and limit their size. [Module 02](../02-requests-and-responses/overview.en.md).

## Related materials

- [HTTP services in Go](../../../golang/modules/12-http-services/overview.en.md)
- [Go interfaces](../../../golang/modules/04-interfaces/overview.en.md)
- [Synchronisation and context](../../../golang/modules/10-synchronization-and-context/overview.en.md)
- [ASP.NET Core](../../../aspnet-core/overview.en.md)
- [FastAPI](../../../fastapi/overview.en.md)

## Sources

- [net/http](https://pkg.go.dev/net/http)
- [ServeMux patterns](https://pkg.go.dev/net/http#hdr-Patterns-ServeMux)
- [Routing Enhancements for Go 1.22](https://go.dev/blog/routing-enhancements)
