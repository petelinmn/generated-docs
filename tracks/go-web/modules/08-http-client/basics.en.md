---
title: "08 · HTTP client: basics"
lang: en
track: go-web
kind: module
doc: basics
slug: 08-http-client
part: 2
tags: [go, http-client, timeouts, retries, connection-pool, ssrf]
versions: "Go 1.27"
status: draft
updated: 2026-12-31
---

# 08 · HTTP client: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 02](../02-requests-and-responses/basics.en.md), [context](../../../golang/modules/10-synchronization-and-context/basics.en.md) · **Time:** ~1 h

## What this module is about

The stall asks the supplier for a price. One day the supplier did not crash but simply went silent, and all the handlers of the stall hung waiting. Someone else's failure became our own. By the end of the module the reader can:

- write a client with a timeout and clear errors;
- not lose connections;
- explain what counts as an error.

## Model: a call to the supplier

A client is an employee with a telephone. Dialling and greeting take long, so the receiver is not put down, the line is kept for the next question. Free lines are the **connection pool**. Before asking the next question the answer must be heard to the end: this is reading the body. A **timeout** is the rule "silent for five seconds: hang up". And the phrase "out of stock" is not a broken line but a normal answer: the code 404.

```mermaid
flowchart LR
  A[request] --> B{connection free?}
  B -->|yes| D[send]
  B -->|no| C[DNS, TCP, TLS] --> D
  D --> E{answer in time?}
  E -->|no| T[err: timeout]
  E -->|yes| S{status}
  S -->|2xx| O[read the body]
  S -->|other| F[your error]
```

## A client of the supplier

The program starts a small stub server and calls it itself:

```go
package main

import (
	"context"
	"encoding/json"
	"errors"
	"fmt"
	"io"
	"net/http"
	"net/http/httptest"
	"net/url"
	"time"
)

type Tea struct {
	Name  string `json:"name"`
	Price int    `json:"price"`
}

var ErrNotFound = errors.New("tea not found")

type StatusError struct {
	Code int
	Body string
}

func (e *StatusError) Error() string { return fmt.Sprintf("supplier answered %d: %s", e.Code, e.Body) }

type Supplier struct {
	base string
	http *http.Client
}

func NewSupplier(base string) *Supplier {
	return &Supplier{base: base, http: &http.Client{Timeout: 200 * time.Millisecond}}
}

func (s *Supplier) Tea(ctx context.Context, name string) (Tea, error) {
	request, err := http.NewRequestWithContext(ctx, "GET", s.base+"/teas/"+url.PathEscape(name), nil)
	if err != nil {
		return Tea{}, err
	}
	request.Header.Set("Accept", "application/json")

	response, err := s.http.Do(request)
	if err != nil {
		return Tea{}, fmt.Errorf("ask the supplier: %w", err)
	}
	defer response.Body.Close()
	body := io.LimitReader(response.Body, 1<<20) // a megabyte is enough for one tea

	switch response.StatusCode {
	case http.StatusOK:
		var tea Tea
		if err := json.NewDecoder(body).Decode(&tea); err != nil {
			return Tea{}, fmt.Errorf("read the answer: %w", err)
		}
		return tea, nil
	case http.StatusNotFound:
		return Tea{}, ErrNotFound
	default:
		text, _ := io.ReadAll(io.LimitReader(body, 200))
		return Tea{}, &StatusError{Code: response.StatusCode, Body: string(text)}
	}
}

func main() {
	mux := http.NewServeMux()
	mux.HandleFunc("GET /teas/{name}", func(w http.ResponseWriter, r *http.Request) {
		switch name := r.PathValue("name"); name {
		case "lost":
			http.NotFound(w, r)
		case "broken":
			http.Error(w, "database is down", http.StatusInternalServerError)
		case "slow":
			time.Sleep(400 * time.Millisecond)
		default:
			fmt.Fprintf(w, `{"name":%q,"price":450}`, name)
		}
	})
	server := httptest.NewServer(mux)
	defer server.Close()

	supplier := NewSupplier(server.URL)
	for _, name := range []string{"Sencha", "lost", "broken", "slow"} {
		tea, err := supplier.Tea(context.Background(), name)
		var failed *StatusError
		var network *url.Error
		switch {
		case errors.Is(err, ErrNotFound):
			fmt.Println(name, "-> no such tea")
		case errors.As(err, &failed):
			fmt.Println(name, "-> status", failed.Code)
		case errors.As(err, &network) && network.Timeout():
			fmt.Println(name, "-> timeout")
		case err != nil:
			fmt.Println(name, "->", err)
		default:
			fmt.Println(name, "->", tea)
		}
	}
}
```

```text
Sencha -> {Sencha 450}
lost -> no such tea
broken -> status 500
slow -> timeout
```

Walkthrough:

- `Timeout` limits everything: the connection, the waiting and reading the body. `http.Get` and `http.DefaultClient` have no limit.
- `NewRequestWithContext` ties the request to `ctx`: if the visitor leaves, the question to the supplier is cancelled too.
- `url.PathEscape` does not let a name with `/` or `?` change the address.
- `err != nil` means there is no answer: the network, DNS, a timeout. The code 500 comes with `err == nil`, so a `switch` on the status is needed.
- `defer response.Body.Close()` is placed right after the check of `err`.
- `LimitReader` protects from an answer of a gigabyte.
- The calling code sees notions of the stall: `ErrNotFound`, `*StatusError`, and not details of HTTP.

## Why the body is read to the end

```go
package main

import (
	"fmt"
	"io"
	"net/http"
	"net/http/httptest"
	"net/http/httptrace"
	"strings"
)

func ask(url string, finish func(*http.Response)) int {
	fresh := 0
	trace := &httptrace.ClientTrace{GotConn: func(info httptrace.GotConnInfo) {
		if !info.Reused {
			fresh++
		}
	}}
	client := &http.Client{Transport: &http.Transport{}}
	defer client.CloseIdleConnections()
	for range 10 {
		request, _ := http.NewRequest("GET", url, nil)
		request = request.WithContext(httptrace.WithClientTrace(request.Context(), trace))
		response, err := client.Do(request)
		if err != nil {
			panic(err)
		}
		finish(response)
	}
	return fresh
}

func main() {
	server := httptest.NewServer(http.HandlerFunc(func(w http.ResponseWriter, _ *http.Request) {
		io.WriteString(w, strings.Repeat("tea ", 200_000))
	}))
	defer server.Close()

	fmt.Println("read and closed:", ask(server.URL, func(r *http.Response) {
		io.Copy(io.Discard, r.Body)
		r.Body.Close()
	}), "connection")
	fmt.Println("closed unread:  ", ask(server.URL, func(r *http.Response) { r.Body.Close() }), "connections")
}
```

```text
read and closed: 1 connection
closed unread:   10 connections
```

`Close` without reading a large body closes the connection: the next request pays for TCP and TLS again. The library reads a small rest itself, but it is not worth relying on.

## One client per program

`http.Client` is safe for many goroutines, the connections live in its `Transport`. A new `Transport` for every request is a new empty pool and a leak of old connections. Create the client at the start and pass it where it is needed.

## When to use

| Criterion | `http.Client` | resty | A created client | A service SDK |
|---|---|---|---|---|
| dependencies | none | one | one | many |
| code per call | more | little | none | none |
| retries | your own | built in | your own | built in |
| control | full | good | through `http.Client` | with settings |

## Try it yourself

<details>
<summary>Remove `Timeout` and pass a `context.WithTimeout` of 100 ms.</summary>


The result is the same: the deadline of the context works, and `network.Timeout()` returns `true` too. When both are set, the smaller one applies.


</details>

<details>
<summary>Close the server before the request.</summary>


A `*url.Error` with the reason "connection refused" comes, and `Timeout()` is `false`.


</details>

## Beginner mistakes

- ❌ `http.Get` in production code → ✅ your own client with a `Timeout`.
- ❌ Checking only `err` → ✅ the status too.
- ❌ `defer Close()` before checking `err` → ✅ after it: on an error `response` is `nil`.
- ❌ Gluing an address from strings → ✅ `url.PathEscape`, `url.Values`.
- ❌ A new `Transport` per request → ✅ one common.

## Summary

- Every external call has a deadline.
- "No answer" and "a bad answer" are different cases.
- A body that is read and closed returns the connection.

**Next:** retries, tuning the pool and replacing the transport are in [advanced](advanced.en.md). How to check handlers and clients with tests: [module 09](../09-testing/overview.en.md).

## Related materials

- [Middleware](../03-middleware/overview.en.md)
- [Contract and OpenAPI](../07-openapi/overview.en.md)
- [An HTTP client in Rust](../../../rust-web/modules/08-http-client/overview.en.md)

## Sources

- [net/http: Client](https://pkg.go.dev/net/http#Client)
- [net/http: Response](https://pkg.go.dev/net/http#Response)
