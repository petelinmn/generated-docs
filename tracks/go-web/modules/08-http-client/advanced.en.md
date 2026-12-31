---
title: "08 · HTTP client: advanced"
lang: en
track: go-web
kind: module
doc: advanced
slug: 08-http-client
part: 2
tags: [go, http-client, timeouts, retries, connection-pool, ssrf]
versions: "Go 1.27"
status: draft
updated: 2026-12-31
---

# 08 · HTTP client: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## Retries

It is convenient to insert a retry into a `RoundTripper`, the layer between the client and the network:

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"io"
	"math/rand/v2"
	"net/http"
	"net/http/httptest"
	"strconv"
	"time"
)

// Retry repeats safe requests when the server is overloaded or the network failed.
type Retry struct {
	Next     http.RoundTripper
	Attempts int
	Base     time.Duration
}

func (t *Retry) RoundTrip(request *http.Request) (*http.Response, error) {
	repeatable := request.Method == "GET" || request.Method == "HEAD" ||
		request.Method == "PUT" || request.Method == "DELETE" || request.Header.Get("Idempotency-Key") != ""

	for attempt := 1; ; attempt++ {
		current := request.Clone(request.Context())
		if request.GetBody != nil {
			body, err := request.GetBody() // a body is read once, so every attempt gets a new one
			if err != nil {
				return nil, err
			}
			current.Body = body
		}
		response, err := t.Next.RoundTrip(current)
		if !repeatable || attempt == t.Attempts || !temporary(response, err) {
			return response, err
		}
		pause := rand.N(t.Base << attempt) // full jitter: clients do not come back together
		if response != nil {
			if seconds, err := strconv.Atoi(response.Header.Get("Retry-After")); err == nil {
				pause = time.Duration(seconds) * time.Second
			}
			io.Copy(io.Discard, io.LimitReader(response.Body, 4<<10))
			response.Body.Close()
		}
		select {
		case <-time.After(pause):
		case <-request.Context().Done():
			return nil, request.Context().Err()
		}
	}
}

func temporary(response *http.Response, err error) bool {
	if err != nil {
		return !errors.Is(err, context.Canceled) && !errors.Is(err, context.DeadlineExceeded)
	}
	switch response.StatusCode {
	case 429, 502, 503, 504:
		return true
	}
	return false
}

func main() {
	calls := 0
	server := httptest.NewServer(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		calls++
		if calls < 3 {
			w.WriteHeader(http.StatusServiceUnavailable)
			return
		}
		fmt.Fprint(w, "Sencha")
	}))
	defer server.Close()
	client := &http.Client{
		Timeout:   2 * time.Second,
		Transport: &Retry{Next: http.DefaultTransport, Attempts: 4, Base: 20 * time.Millisecond},
	}

	response, err := client.Get(server.URL)
	if err != nil {
		panic(err)
	}
	fmt.Println("GET:", response.StatusCode, "calls:", calls)
	response.Body.Close()

	calls = 0
	response, err = client.Post(server.URL, "application/json", nil)
	if err != nil {
		panic(err)
	}
	fmt.Println("POST:", response.StatusCode, "calls:", calls)
	response.Body.Close()
}
```

```text
GET: 200 calls: 3
POST: 503 calls: 1
```

- `GET` was repeated twice and got an answer. `POST` without a key is not repeated: the first request might have created an order.
- The pause doubles and is random (**jitter**): otherwise all clients return at once and bring the server down again.
- `Retry-After` is more important than your own pause.
- The `Timeout` of the client limits all attempts together.
- The number of attempts is small. If every one of three levels repeats, one request turns into 4³ = 64.

## The size of the pool

```go
package main

import (
	"fmt"
	"io"
	"net/http"
	"net/http/httptest"
	"net/http/httptrace"
	"sync"
	"sync/atomic"
	"time"
)

func fresh(url string, transport *http.Transport) (total int64) {
	var opened atomic.Int64
	client := &http.Client{Transport: transport}
	defer client.CloseIdleConnections()
	trace := &httptrace.ClientTrace{GotConn: func(i httptrace.GotConnInfo) {
		if !i.Reused {
			opened.Add(1)
		}
	}}
	for range 5 { // five waves of twenty parallel requests
		var group sync.WaitGroup
		for range 20 {
			group.Go(func() {
				request, _ := http.NewRequest("GET", url, nil)
				response, err := client.Do(request.WithContext(httptrace.WithClientTrace(request.Context(), trace)))
				if err != nil {
					panic(err)
				}
				io.Copy(io.Discard, response.Body)
				response.Body.Close()
			})
		}
		group.Wait()
		time.Sleep(20 * time.Millisecond)
	}
	return opened.Load()
}

func main() {
	server := httptest.NewServer(http.HandlerFunc(func(w http.ResponseWriter, _ *http.Request) {
		time.Sleep(20 * time.Millisecond)
		fmt.Fprint(w, "ok")
	}))
	defer server.Close()

	usual := http.DefaultTransport.(*http.Transport).Clone()
	fmt.Println("MaxIdleConnsPerHost 2: ", fresh(server.URL, usual) > 60, "(more than 60 of 100 requests opened a connection)")
	tuned := http.DefaultTransport.(*http.Transport).Clone()
	tuned.MaxIdleConnsPerHost = 20
	fmt.Println("MaxIdleConnsPerHost 20:", fresh(server.URL, tuned), "connections")
}
```

```text
MaxIdleConnsPerHost 2:  true (more than 60 of 100 requests opened a connection)
MaxIdleConnsPerHost 20: 20 connections
```

By default only **two** free lines per address are kept. With twenty simultaneous calls the others are closed and opened again. Raise `MaxIdleConnsPerHost` to the usual parallelism, and `MaxConnsPerHost` limits the total number.

The transport is copied from the default one (`Clone`): it already has connection timeouts, a proxy and HTTP/2.

| A `Transport` field | Default | Meaning |
|---|---|---|
| `DialContext` | 30 s | establishing TCP |
| `TLSHandshakeTimeout` | 10 s | the handshake |
| `ResponseHeaderTimeout` | none | waiting for the first byte of an answer |
| `IdleConnTimeout` | 90 s | the life of a free line |
| `MaxIdleConns` | 100 | free lines in total |
| `MaxIdleConnsPerHost` | 2 | per address |
| `MaxConnsPerHost` | no limit | all lines per address |

## Related materials

- [Middleware](../03-middleware/overview.en.md)
- [Contract and OpenAPI](../07-openapi/overview.en.md)
- [An HTTP client in Rust](../../../rust-web/modules/08-http-client/overview.en.md)

## Sources

- [net/http: Transport](https://pkg.go.dev/net/http#Transport)
- [Exponential backoff and jitter](https://aws.amazon.com/blogs/architecture/exponential-backoff-and-jitter/)
