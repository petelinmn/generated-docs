---
title: "06 · Backpressure: advanced"
lang: en
track: go-concurrency
kind: module
doc: advanced
slug: 06-backpressure
part: 2
tags: [go, backpressure, rate-limiting, load-shedding]
versions: "Go 1.27, golang.org/x/time"
status: draft
updated: 2027-01-01
---

# 06 · Backpressure: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## Wait a little, then refuse

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"time"
)

var ErrOverloaded = errors.New("overloaded")

// enqueue smooths a short burst but does not hold the client for long.
func enqueue(ctx context.Context, queue chan<- int, order int, patience time.Duration) error {
	select {
	case queue <- order: // the usual case without a timer
		return nil
	default:
	}
	timer := time.NewTimer(patience)
	defer timer.Stop()
	select {
	case queue <- order:
		return nil
	case <-timer.C:
		return ErrOverloaded
	case <-ctx.Done():
		return ctx.Err()
	}
}

func main() {
	queue := make(chan int, 1)
	ctx := context.Background()
	fmt.Println(enqueue(ctx, queue, 1, 10*time.Millisecond))
	time.AfterFunc(5*time.Millisecond, func() { <-queue })
	fmt.Println(enqueue(ctx, queue, 2, 100*time.Millisecond))
	fmt.Println(enqueue(ctx, queue, 3, 10*time.Millisecond))
}
```

```text
<nil>
<nil>
overloaded
```

A short burst is smoothed, a long overload turns into a refusal. Patience is fractions of a second: the client does not wait longer anyway. The first `select` without a timer saves work in the usual case.

## Rate limiting

Someone else's service allows 100 requests per second. A number of simultaneous requests does not suit here: fast answers give more.

```go
package main

import (
	"context"
	"fmt"
	"time"

	"golang.org/x/time/rate"
)

func main() {
	limiter := rate.NewLimiter(100, 5) // 100 per second, up to 5 at once
	allowed := 0
	for range 20 {
		if limiter.Allow() {
			allowed++
		}
	}
	fmt.Println("at once:", allowed)

	start := time.Now()
	for range 10 {
		limiter.Wait(context.Background())
	}
	fmt.Println("10 more took about 100 ms:", time.Since(start) > 80*time.Millisecond)

	ctx, cancel := context.WithTimeout(context.Background(), time.Millisecond)
	defer cancel()
	fmt.Println(limiter.Wait(ctx))
}
```

```text
at once: 5
10 more took about 100 ms: true
rate: Wait(n=1) would exceed context deadline
```

`golang.org/x/time/rate` is a **token bucket**. Tokens drip at the given speed, and there are at most `burst` of them in the bucket. A request takes a token.

| Method | When there is no token |
|---|---|
| `Allow` | `false`: refuse or drop |
| `Wait(ctx)` | waits; if it cannot be in time before the deadline, an error at once |
| `Reserve` | tells how long to wait |

## A limit for every client

```go
package main

import (
	"fmt"
	"sync"
	"time"

	"golang.org/x/time/rate"
)

type client struct {
	limiter *rate.Limiter
	seen    time.Time
}

type Limits struct {
	mu      sync.Mutex
	clients map[string]*client
}

func (l *Limits) Allow(key string, now time.Time) bool {
	l.mu.Lock()
	defer l.mu.Unlock()
	c, ok := l.clients[key]
	if !ok {
		c = &client{limiter: rate.NewLimiter(1, 2)}
		l.clients[key] = c
	}
	c.seen = now
	return c.limiter.AllowN(now, 1)
}

// Clean forgets those who have not come for a long time: the map must not grow forever.
func (l *Limits) Clean(now time.Time, idle time.Duration) {
	l.mu.Lock()
	defer l.mu.Unlock()
	for key, c := range l.clients {
		if now.Sub(c.seen) > idle {
			delete(l.clients, key)
		}
	}
}

func main() {
	limits := &Limits{clients: map[string]*client{}}
	now := time.Date(2027, 1, 1, 12, 0, 0, 0, time.UTC)
	fmt.Println(limits.Allow("Ann", now), limits.Allow("Ann", now), limits.Allow("Ann", now), limits.Allow("Bob", now))
	now = now.Add(time.Second)
	fmt.Println(limits.Allow("Ann", now))
	limits.Clean(now.Add(time.Minute), 30*time.Second)
	fmt.Println(len(limits.clients))
}
```

```text
true true false true
true
0
```

One greedy client does not take the place of others. Records of those who have not come for long are removed, otherwise the `map` grows forever, which is a convenient target for an attack. The limiter lives in the memory of one instance; a common one for several is kept in [Redis](../../../redis/overview.en.md) or at the gateway.

## Simultaneity or rate

| | A limit of simultaneous | A rate limit |
|---|---|---|
| Protects | memory, connections, the processor | a contract, money, another's service |
| When a dependency slows down | reduces the flow by itself | the flow is the same, requests accumulate |
| The unit | requests in progress | requests per second |

Both are often needed.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| a refusal after long work | effort spent in vain | check at the entrance |
| liveness checks under the common limit | an overloaded service gets restarted | exclude them |
| retries at all levels | 3 × 3 × 3 = 27 requests | retry in one place |
| a limiter is created per request | there is no limit | one per resource or client |

## Related materials

- [05 · Pipelines](../05-pipelines/overview.en.md)
- [04 · Worker pools and bounded parallelism](../04-worker-pools/overview.en.md)
- [Microservices](../../../microservices/overview.en.md)

## Sources

- [rate](https://pkg.go.dev/golang.org/x/time/rate)
- [RFC 6585: 429 Too Many Requests](https://www.rfc-editor.org/rfc/rfc6585.html#section-4)
- [AWS: Using load shedding to avoid overload](https://aws.amazon.com/builders-library/using-load-shedding-to-avoid-overload/)
