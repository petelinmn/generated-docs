---
title: "07 · Resilience: advanced"
lang: en
track: go-microservices
kind: module
doc: advanced
slug: 07-resilience
part: 2
tags: [go, microservices, resilience, timeout, retry, circuit-breaker, rate-limiting]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 07 · Resilience: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~40 min

## Not taking too much

A sale: twenty times more customers came. If everyone is accepted, each waits for a minute, leaves and presses again. It is better to tell some of them at once "try in a second".

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
	"sync"
	"time"

	"golang.org/x/time/rate"
)

// Shed answers 503 at once when too many requests are already being served.
func Shed(limit int, next http.Handler) http.Handler {
	slots := make(chan struct{}, limit)
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		select {
		case slots <- struct{}{}:
			defer func() { <-slots }()
			next.ServeHTTP(w, r)
		default:
			w.Header().Set("Retry-After", "1")
			http.Error(w, "busy", http.StatusServiceUnavailable)
		}
	})
}

func main() {
	slow := http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) { time.Sleep(100 * time.Millisecond) })
	server := httptest.NewServer(Shed(5, slow))
	defer server.Close()

	var mu sync.Mutex
	codes := map[int]int{}
	var wg sync.WaitGroup
	for range 20 {
		wg.Go(func() {
			resp, err := http.Get(server.URL)
			if err != nil {
				return
			}
			resp.Body.Close()
			mu.Lock()
			defer mu.Unlock()
			codes[resp.StatusCode]++
		})
	}
	wg.Wait()
	fmt.Println("20 at once, 5 places:", codes)

	perCustomer := rate.NewLimiter(rate.Limit(10), 3) // 10 a second, up to 3 in a row
	allowed := 0
	for range 10 {
		if perCustomer.Allow() {
			allowed++
		}
	}
	fmt.Println("10 in a row, allowed:", allowed)
}
```

```text
20 at once, 5 places: map[200:5 503:15]
10 in a row, allowed: 3
```

- **Load shedding**: five places, the others get 503 with `Retry-After` at once. The number of places is chosen with a load test.
- **Rate limiting** (`rate.Limiter`) is a bucket of tokens: 10 a second, a reserve of 3. It is about fairness: one customer must not take everything. The answer is 429.

The rate counter lives in the memory of one copy. A common one for all is kept in Redis or at the gateway.

## Bulkheads

A ship has bulkheads: a hole floods one compartment. The reviews service hangs: let it take its two places and not all the connections.

```go
package main

import (
	"context"
	"fmt"
	"time"

	"golang.org/x/sync/semaphore"
)

type Bulkhead struct {
	places *semaphore.Weighted
	wait   time.Duration
}

func (b Bulkhead) Do(ctx context.Context, call func(context.Context) error) error {
	waitCtx, cancel := context.WithTimeout(ctx, b.wait)
	defer cancel()
	if err := b.places.Acquire(waitCtx, 1); err != nil {
		return fmt.Errorf("no free place: %w", err)
	}
	defer b.places.Release(1)
	return call(ctx)
}

func main() {
	reviews := Bulkhead{semaphore.NewWeighted(2), 20 * time.Millisecond}
	bank := Bulkhead{semaphore.NewWeighted(10), 20 * time.Millisecond}
	hang := func(ctx context.Context) error { <-ctx.Done(); return ctx.Err() }

	ctx, cancel := context.WithCancel(context.Background())
	defer cancel()
	for range 2 {
		go reviews.Do(ctx, hang) // the reviews service hangs
	}
	time.Sleep(20 * time.Millisecond)
	fmt.Println("reviews:", reviews.Do(ctx, hang))
	fmt.Println("bank:", bank.Do(ctx, func(context.Context) error { return nil }))
}
```

```text
reviews: no free place: context deadline exceeded
bank: <nil>
```

Reviews are busy and refuse in 20 ms, the bank works. Every neighbour has its own limit. Waiting for a place is limited too.

## The order of layers

From outside inwards:

1. the common deadline of the request;
2. a bulkhead;
3. a retry;
4. a circuit breaker;
5. the timeout of one attempt.

A breaker inside a retry sees every attempt, and the retry stops on `ErrOpenState`: it is not a temporary failure. The other way round, a breaker outside, counts three failed attempts as one failure and opens later.

## Retries multiply

Customer → gateway → orders → bank. Each of three links makes 3 attempts:

| Links with retries | Calls of the bank per click |
|---|---|
| 1 | 3 |
| 2 | 9 |
| 3 | 27 |

An ill bank gets 27 times more work. Repeating is done in **one** place, usually the closest to the failure, and the others pass the error on.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| a queue without a limit "not to lose anything" | the answer comes when it is not needed | a limit and a refusal |
| a timeout bigger than the caller's | work in vain | the deadline from above, smaller towards the bottom |
| a breaker on a percentage with three requests | opens by chance | a minimum of requests in a window |
| `time.Sleep` in a retry | cannot be interrupted | `select` with `ctx.Done()` |
| a retry without a log | the trouble is not visible | a counter of retries |

## Related materials

- [Sagas](../06-sagas/overview.en.md)
- [Observability](../08-observability/overview.en.md)
- [Backpressure](../../../go-concurrency/modules/06-backpressure/overview.en.md)
- [Resilience of microservices](../../../microservices/modules/06-resilience/overview.en.md)

## Sources

- [golang.org/x/time/rate](https://pkg.go.dev/golang.org/x/time/rate)
- [golang.org/x/sync/semaphore](https://pkg.go.dev/golang.org/x/sync/semaphore)
- [Google SRE: Handling overload](https://sre.google/sre-book/handling-overload/)
