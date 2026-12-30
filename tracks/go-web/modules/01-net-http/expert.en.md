---
title: "01 · Inside net/http: expert"
lang: en
track: go-web
kind: module
doc: expert
slug: 01-net-http
part: 1
tags: [golang, net-http, servemux, handler, http-server]
versions: "Go 1.27"
status: draft
updated: 2026-12-30
---

# 01 · Inside net/http: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## The server model

```mermaid
flowchart TB
  L["Accept loop"] --> G1["goroutine per connection"]
  G1 --> P["read and parse request"] --> H["handler"] --> F["flush response"]
  F -->|"keep-alive"| P
```

A goroutine is created per connection; in HTTP/1.1 the requests of one connection go in turn, in HTTP/2 in parallel. Handlers always run concurrently.

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
	"sync"
	"sync/atomic"
)

type Counter struct{ hits atomic.Int64 }

func (c *Counter) ServeHTTP(w http.ResponseWriter, r *http.Request) {
	fmt.Fprint(w, c.hits.Add(1))
}

func main() {
	counter := &Counter{}
	server := httptest.NewServer(counter)
	defer server.Close()

	var wg sync.WaitGroup
	for range 50 {
		wg.Go(func() {
			response, err := http.Get(server.URL)
			if err == nil {
				response.Body.Close()
			}
		})
	}
	wg.Wait()
	fmt.Println(counter.hits.Load())
}
```

```text
50
```

## Gotcha: write order

The status and headers go out with the first write of the body.

```go
package main

import (
	"fmt"
	"log"
	"net/http"
	"net/http/httptest"
	"os"
)

func main() {
	log.SetFlags(0)
	log.SetOutput(os.Stdout)
	handler := http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		fmt.Fprint(w, "body")
		w.Header().Set("X-Late", "1")        // ignored: headers are already sent
		w.WriteHeader(http.StatusTeapot)     // ignored and logged
	})
	server := httptest.NewServer(handler)
	defer server.Close()

	response, _ := http.Get(server.URL)
	defer response.Body.Close()
	fmt.Println(response.StatusCode, response.Header.Get("X-Late") == "")
}
```

```text
http: superfluous response.WriteHeader call from main.main.func1 (main.go:17)
200 true
```

The rule: headers, then `WriteHeader`, then the body. The server writes a `superfluous response.WriteHeader call` warning into its log.

## Gotcha: a panic in a handler

```go
package main

import (
	"fmt"
	"io"
	"log"
	"net/http"
	"net/http/httptest"
)

func main() {
	server := httptest.NewUnstartedServer(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		if r.URL.Path == "/boom" {
			panic("bug")
		}
		fmt.Fprint(w, "alive")
	}))
	server.Config.ErrorLog = log.New(io.Discard, "", 0) // hide the stack trace
	server.Start()
	defer server.Close()

	_, err := http.Get(server.URL + "/boom")
	fmt.Println("request failed:", err != nil)
	response, _ := http.Get(server.URL + "/")
	body, _ := io.ReadAll(response.Body)
	fmt.Println(response.StatusCode, string(body))
}
```

```text
request failed: true
200 alive
```

A panic does not bring the process down: the server recovers and drops the connection, the client gets an error instead of a 500. A panic in a goroutine started by a handler brings the whole process down.

## ResponseWriter: extra abilities

`http.NewResponseController(w)` gives `Flush`, `Hijack` and setting read and write deadlines for a particular request. It replaces type assertions to `http.Flusher` and `http.Hijacker`, which break on wrappers.

## The request context

`r.Context()` is cancelled when the client closed the connection, an HTTP/2 stream ended or the handler returned. Work that must outlive the request uses `context.WithoutCancel` and its own timeout.

## Reference

| Function | Purpose |
|---|---|
| `http.Error`, `http.NotFound`, `http.Redirect` | ready responses |
| `http.MaxBytesReader`, `MaxBytesHandler` | body limit |
| `http.TimeoutHandler` | handler time limit |
| `http.StripPrefix` | strip a path prefix |
| `http.FileServerFS`, `ServeFileFS` | static files |
| `http.CrossOriginProtection` | CSRF protection |
| `httptest.NewRequest`, `NewRecorder`, `NewServer` | tests |

## Interview questions

<details>
<summary>What is `http.Handler`?</summary>


An interface with the `ServeHTTP(ResponseWriter, *Request)` method.


</details>

<details>
<summary>What is `HandlerFunc`?</summary>


A function type with a `ServeHTTP` method: an adapter turning a function into a `Handler`.


</details>

<details>
<summary>Which pattern wins on overlap?</summary>


The more specific one; if neither is, registration panics.


</details>

<details>
<summary>How are parallel requests handled?</summary>


A goroutine per connection; shared state is synchronised.


</details>

<details>
<summary>What happens on a panic in a handler?</summary>


The connection is dropped, the process lives.


</details>

<details>
<summary>Why is `http.ListenAndServe` dangerous?</summary>


No timeouts: slow clients hold connections.


</details>

<details>
<summary>What does `Shutdown` do?</summary>


Closes listeners and idle connections, waits for active ones.


</details>

<details>
<summary>Why was a header "not set"?</summary>


It was set after the body started being written.


</details>

<details>
<summary>What is `r.Context()` for?</summary>


To cancel work whose result is no longer needed.


</details>

<details>
<summary>Why not `DefaultServeMux`?</summary>


It is global: importing a package (for example `net/http/pprof`) adds routes.


</details>

## Code review checklist

- Your own `http.Server` with timeouts.
- `return` after an error response.
- Shared state is synchronised.
- Goroutines from a handler recover from panics and have their own context.
- `Shutdown` is awaited.

## Related materials

- [HTTP services in Go](../../../golang/modules/12-http-services/overview.en.md)
- [Go interfaces](../../../golang/modules/04-interfaces/overview.en.md)
- [Synchronisation and context](../../../golang/modules/10-synchronization-and-context/overview.en.md)
- [ASP.NET Core](../../../aspnet-core/overview.en.md)
- [FastAPI](../../../fastapi/overview.en.md)

## Sources

- [ResponseController](https://pkg.go.dev/net/http#ResponseController)
- [ResponseWriter](https://pkg.go.dev/net/http#ResponseWriter)
- [Request.Context](https://pkg.go.dev/net/http#Request.Context)
