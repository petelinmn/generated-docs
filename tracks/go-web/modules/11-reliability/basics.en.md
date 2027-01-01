---
title: "11 · Reliability: basics"
lang: en
track: go-web
kind: module
doc: basics
slug: 11-reliability
part: 3
tags: [go, reliability, rate-limiting, graceful-shutdown, circuit-breaker, timeouts]
versions: "Go 1.27, golang.org/x/time"
status: draft
updated: 2026-12-31
---

# 11 · Reliability: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-net-http/basics.en.md), [module 03](../03-middleware/basics.en.md), [module 08](../08-http-client/basics.en.md) · **Time:** ~1 h

## What this module is about

On a sale day five times more people came to the stall. The server tried to serve everybody, the memory ran out, and nobody was served. And with every rollout a couple of orders were lost halfway. By the end of the module the reader can:

- limit the rate and the number of simultaneous requests;
- set a deadline for a request;
- stop a server without dropping what was started.

## Model: a café at rush hour

A café has ten tables. If fifty guests are let in, the waiters get confused and nobody gets the food. So there is a person at the entrance who says "no places, come later": this is **load shedding**. A guest who orders tea every second is told "not so often": this is **rate limiting**. And before closing those sitting are not driven out: a "closed" sign is hung, people finish eating, and the light goes off: this is a **graceful shutdown**.

```mermaid
flowchart LR
  R[request] --> L{too often?}
  L -->|yes| E1[429]
  L -->|no| S{a free place?}
  S -->|no| E2[503]
  S -->|yes| T[handler with a deadline]
```

## Setup

```bash
go get golang.org/x/time/rate
```

## Not more often

```go
package main

import (
	"fmt"
	"math"
	"net"
	"net/http"
	"net/http/httptest"
	"strconv"
	"sync"
	"time"

	"golang.org/x/time/rate"
)

type visitor struct {
	limiter *rate.Limiter
	seen    time.Time
}

type Limits struct {
	mu       sync.Mutex
	visitors map[string]*visitor
	every    rate.Limit
	burst    int
}

func (l *Limits) get(key string) *rate.Limiter {
	l.mu.Lock()
	defer l.mu.Unlock()
	now := time.Now()
	for k, v := range l.visitors { // forget those who left
		if now.Sub(v.seen) > 10*time.Minute {
			delete(l.visitors, k)
		}
	}
	v, found := l.visitors[key]
	if !found {
		v = &visitor{limiter: rate.NewLimiter(l.every, l.burst)}
		l.visitors[key] = v
	}
	v.seen = now
	return v.limiter
}

func (l *Limits) Middleware(next http.Handler) http.Handler {
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		host, _, _ := net.SplitHostPort(r.RemoteAddr)
		reservation := l.get(host).Reserve()
		if delay := reservation.Delay(); delay > 0 {
			reservation.Cancel() // the token goes back
			w.Header().Set("Retry-After", strconv.Itoa(int(math.Ceil(delay.Seconds()))))
			http.Error(w, "too many requests", http.StatusTooManyRequests)
			return
		}
		next.ServeHTTP(w, r)
	})
}

func main() {
	limits := &Limits{visitors: map[string]*visitor{}, every: rate.Every(2 * time.Second), burst: 3}
	handler := limits.Middleware(http.HandlerFunc(func(w http.ResponseWriter, _ *http.Request) { fmt.Fprint(w, "ok") }))

	for _, address := range []string{"203.0.113.5:1000", "203.0.113.5:1001", "203.0.113.5:1002", "203.0.113.5:1003", "198.51.100.7:5000"} {
		r := httptest.NewRequest("GET", "/teas", nil)
		r.RemoteAddr = address
		w := httptest.NewRecorder()
		handler.ServeHTTP(w, r)
		fmt.Println(address, w.Code, w.Header().Get("Retry-After"))
	}
}
```

```text
203.0.113.5:1000 200 
203.0.113.5:1001 200 
203.0.113.5:1002 200 
203.0.113.5:1003 429 2
198.51.100.7:5000 200
```

Walkthrough:

- `rate.Limiter` is a bucket of tokens: it holds 3, a new one appears every 2 seconds. A request takes one.
- The fourth request came to an empty bucket: 429 and `Retry-After: 2`.
- Every address has its own bucket, the other customer did not suffer.
- Old records are deleted, otherwise the map grows forever.

Behind a proxy `RemoteAddr` is the address of the proxy, one for all. The real address is taken from a header set by **your** proxy; an `X-Forwarded-For` sent by a client must not be trusted. For signed-in users the key is the user number.

## Not more at once

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
	"sync"
	"time"
)

// atMost lets a limited number of requests in; the rest wait briefly and are refused.
func atMost(places int, patience time.Duration, next http.Handler) http.Handler {
	seats := make(chan struct{}, places)
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		timer := time.NewTimer(patience)
		defer timer.Stop()
		select {
		case seats <- struct{}{}:
			defer func() { <-seats }()
			next.ServeHTTP(w, r)
		case <-timer.C:
			w.Header().Set("Retry-After", "1")
			http.Error(w, "overloaded", http.StatusServiceUnavailable)
		case <-r.Context().Done():
		}
	})
}

func main() {
	heavy := http.HandlerFunc(func(w http.ResponseWriter, _ *http.Request) { time.Sleep(100 * time.Millisecond) })
	handler := atMost(10, 20*time.Millisecond, heavy)

	var mu sync.Mutex
	counts := map[int]int{}
	var group sync.WaitGroup
	for range 50 {
		group.Go(func() {
			w := httptest.NewRecorder()
			handler.ServeHTTP(w, httptest.NewRequest("GET", "/report", nil))
			mu.Lock()
			counts[w.Code]++
			mu.Unlock()
		})
	}
	group.Wait()
	fmt.Println(counts)
}
```

```text
map[200:10 503:40]
```

Out of fifty simultaneous requests ten were served, the others waited 20 ms and got 503. The server stayed fast for those it accepted. The number of places is taken from a measurement: how many heavy requests the database withstands without a growth of latency.

## A deadline

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"net/http"
	"net/http/httptest"
	"strings"
	"time"
)

func budget(limit time.Duration, next http.Handler) http.Handler {
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		ctx, cancel := context.WithTimeout(r.Context(), limit)
		defer cancel()
		next.ServeHTTP(w, r.WithContext(ctx))
	})
}

func query(ctx context.Context) error { // a database driver behaves like this
	select {
	case <-time.After(200 * time.Millisecond):
		return nil
	case <-ctx.Done():
		return ctx.Err()
	}
}

func main() {
	polite := http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		if err := query(r.Context()); errors.Is(err, context.DeadlineExceeded) {
			http.Error(w, "the database did not answer in time", http.StatusGatewayTimeout)
		}
	})
	deaf := http.HandlerFunc(func(w http.ResponseWriter, _ *http.Request) {
		time.Sleep(200 * time.Millisecond)
		_, err := fmt.Fprint(w, "late")
		fmt.Println("the handler is still running:", err)
	})
	show("context", budget(50*time.Millisecond, polite))
	show("TimeoutHandler", http.TimeoutHandler(deaf, 50*time.Millisecond, "took too long"))
	time.Sleep(200 * time.Millisecond)
}

func show(name string, handler http.Handler) {
	w := httptest.NewRecorder()
	started := time.Now()
	handler.ServeHTTP(w, httptest.NewRequest("GET", "/", nil))
	fmt.Println(name, w.Code, strings.TrimSpace(w.Body.String()), time.Since(started) < 150*time.Millisecond)
}
```

```text
context 504 the database did not answer in time true
TimeoutHandler 503 took too long true
the handler is still running: http: Handler timeout
```

- The first way passes the deadline through `context`. A database driver sees it, cancels the query and releases the connection.
- `http.TimeoutHandler` answers the client in time, but the handler goes on working: the last line of the output is its late write. Without a context the work does not stop, it is just not visible.

## A stop without losses

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"io"
	"log"
	"net"
	"net/http"
	"sync/atomic"
	"time"
)

func main() {
	// In a real program: signal.NotifyContext(context.Background(), os.Interrupt, syscall.SIGTERM)
	ctx, stop := context.WithCancel(context.Background())
	var ready atomic.Bool
	ready.Store(true)

	mux := http.NewServeMux()
	mux.HandleFunc("GET /ready", func(w http.ResponseWriter, _ *http.Request) {
		if !ready.Load() {
			w.WriteHeader(http.StatusServiceUnavailable)
		}
	})
	mux.HandleFunc("GET /order", func(w http.ResponseWriter, _ *http.Request) {
		time.Sleep(300 * time.Millisecond)
		fmt.Fprint(w, "order saved")
	})
	server := &http.Server{
		Handler:           mux,
		ReadHeaderTimeout: 5 * time.Second,
		ReadTimeout:       10 * time.Second,
		WriteTimeout:      15 * time.Second,
		IdleTimeout:       time.Minute,
	}
	listener, err := net.Listen("tcp", "127.0.0.1:0")
	if err != nil {
		log.Fatal(err)
	}
	address := "http://" + listener.Addr().String()

	served := make(chan error, 1)
	go func() { served <- server.Serve(listener) }()

	answer := make(chan string, 1)
	go func() { // a customer whose request is in progress during the stop
		response, err := http.Get(address + "/order")
		if err != nil {
			answer <- err.Error()
			return
		}
		defer response.Body.Close()
		body, _ := io.ReadAll(response.Body)
		answer <- string(body)
	}()
	time.Sleep(100 * time.Millisecond)
	stop() // the platform asks to stop

	<-ctx.Done()
	ready.Store(false)
	response, err := http.Get(address + "/ready")
	if err != nil {
		log.Fatal(err)
	}
	response.Body.Close()
	fmt.Println("ready:", response.StatusCode)
	time.Sleep(50 * time.Millisecond) // the balancer needs time to notice

	limited, cancel := context.WithTimeout(context.Background(), 5*time.Second)
	defer cancel()
	fmt.Println("shutdown:", server.Shutdown(limited))
	fmt.Println("customer:", <-answer)
	fmt.Println("server closed:", errors.Is(<-served, http.ErrServerClosed))
	_, err = http.Get(address + "/ready")
	fmt.Println("new requests fail:", err != nil)
}
```

```text
ready: 503
shutdown: <nil>
customer: order saved
server closed: true
new requests fail: true
```

Walkthrough:

- The platform sends `SIGTERM`; `signal.NotifyContext` turns it into the cancellation of a context.
- The readiness check starts answering 503 at once: the balancer stops sending new requests.
- The pause is needed so that it has time to notice.
- `Shutdown` closes the entrance, waits for the started requests and returns `nil` if it made it. The order started before the signal is saved.
- `Serve` returns `ErrServerClosed`: this is not a failure.

The total time must be less than the platform gives: 30 seconds by default in Kubernetes, then `SIGKILL`.

## When to use

| Criterion | In the program | A proxy (nginx, Envoy) | An API gateway |
|---|---|---|---|
| knows the user | yes | hard | yes |
| a common count for copies | through Redis | per proxy copy | yes |
| protects the server itself | partly | yes | yes |
| rules next to the code | yes | no | no |

## Try it yourself

<details>
<summary>Remove the pause before `Shutdown` when a balancer works nearby.</summary>


Some requests get "connection refused": the balancer does not know yet that the copy is leaving.


</details>

<details>
<summary>Set the patience in `atMost` to a second.</summary>


All fifty are served, but the last ones wait half a second. A queue does not increase the speed, it exchanges a refusal for waiting.


</details>

## Beginner mistakes

- ❌ One limiter for everyone → ✅ per client.
- ❌ An endless queue → ✅ a limit and a fast refusal.
- ❌ `os.Exit` on a signal → ✅ `Shutdown` with a deadline.
- ❌ A server without `ReadHeaderTimeout` → ✅ all four timeouts.

## Summary

- Refusing some requests saves the others.
- A deadline works only if everybody listens to it.
- A stop is a part of normal work and not an accident.

**Next:** to choose limits you have to see what is going on: [module 12](../12-observability/overview.en.md).

## Related materials

- [An HTTP client](../08-http-client/overview.en.md)
- [Reliability in Rust](../../../rust-web/modules/10-reliability/overview.en.md)
- [System design](../../../system-design/overview.en.md)

## Sources

- [net/http: Server.Shutdown](https://pkg.go.dev/net/http#Server.Shutdown)
- [golang.org/x/time/rate](https://pkg.go.dev/golang.org/x/time/rate)
