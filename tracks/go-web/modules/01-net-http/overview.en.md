---
title: "01 · Inside net/http"
lang: en
track: go-web
kind: module
doc: overview
slug: 01-net-http
part: 1
levels: [1, 2, 3, 4]
tags: [golang, net-http, servemux, handler, http-server]
versions: "Go 1.27"
status: draft
updated: 2026-12-30
---

# 01 · Inside net/http

🌐 [Русский](overview.ru.md) · **English**

> All of HTTP in Go rests on one interface, `http.Handler`. `ServeMux` chooses a handler by pattern, `Server` accepts connections and runs a goroutine for each.

## In short

The module covers the standard library: handlers, route patterns with methods and parameters, server configuration, timeouts and shutdown.

## Key ideas

- `Handler` is an interface with one method, `ServeHTTP`.
- A `ServeMux` pattern includes method, host and wildcards.
- The more specific pattern wins, not the one registered first.
- Requests are handled concurrently: protect shared state.
- A server without timeouts is vulnerable to slow clients.

## Minimal example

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

## When to use it and when not

| Task | Tool |
|---|---|
| Most services | the standard library |
| Route groups and ready middleware | chi, Gin, Echo ([module 04](../04-routers-and-frameworks/overview.en.md)) |
| Service-to-service calls by contract | [gRPC](../../../grpc-and-protobuf/overview.en.md) |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `Handler`, `ServeMux`, route patterns, `Server` |
| [2. Advanced](advanced.en.md) | handler dependencies, route conflicts, timeouts, shutdown |
| [3. Expert](expert.en.md) | server model, `ResponseWriter`, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-web 01-net-http level 5` |
| 6. Tests | not created yet — `/learn go-web 01-net-http level 6` |

## Related materials

- [HTTP services in Go](../../../golang/modules/12-http-services/overview.en.md)
- [Go interfaces](../../../golang/modules/04-interfaces/overview.en.md)
- [Synchronisation and context](../../../golang/modules/10-synchronization-and-context/overview.en.md)
- [ASP.NET Core](../../../aspnet-core/overview.en.md)
- [FastAPI](../../../fastapi/overview.en.md)
- [01 · axum, hyper and Tower (Rust web)](../../../rust-web/modules/01-axum-hyper-tower/overview.en.md)
