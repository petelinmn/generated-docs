---
title: "11 · Reliability"
lang: en
track: go-web
kind: module
doc: overview
slug: 11-reliability
part: 3
levels: [1, 2, 3, 4]
tags: [go, reliability, rate-limiting, graceful-shutdown, circuit-breaker, timeouts]
versions: "Go 1.27, golang.org/x/time"
status: draft
updated: 2026-12-31
---

# 11 · Reliability

🌐 [Русский](overview.ru.md) · **English**

> A reliable server is not one that is never overloaded but one that answers "later" under overload and stays alive.

## In short

The module limits the rate and parallelism of requests, sets deadlines, opens the circuit to a crashed supplier and stops the server without losing orders.

## Key ideas

- It is cheaper to refuse an extra request at once than to keep it in a queue.
- 429 means this client asks too often; 503 means the server is overloaded.
- A deadline is passed through `context` down to the database.
- A stop: remove readiness, wait for the started ones, close the rest.
- Repeating a `POST` is safe only with an idempotency key.

## Minimal example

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

## When to use it and when not

| Threat | Tool |
|---|---|
| one client sends too much | a rate limit |
| a burst from everyone at once | a limit on parallelism |
| a slow database | a deadline and a context |
| a crashed supplier | a circuit breaker |
| rolling out a new version | a graceful stop |
| an attack from thousands of addresses | protection at the network edge and not in the program |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | rate limiting, load shedding, deadlines, a stop |
| [2. Advanced](advanced.en.md) | a circuit breaker, several copies, server timeouts |
| [3. Expert](expert.en.md) | how `Shutdown` works, algorithms, a panic, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-web 11-reliability level 5` |
| 6. Tests | not created yet — `/learn go-web 11-reliability level 6` |

## Related materials

- [An HTTP client](../08-http-client/overview.en.md)
- [Reliability in Rust](../../../rust-web/modules/10-reliability/overview.en.md)
- [System design](../../../system-design/overview.en.md)
- [07 · Resilience (Go microservices)](../../../go-microservices/modules/07-resilience/overview.en.md)
