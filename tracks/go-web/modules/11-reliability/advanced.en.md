---
title: "11 · Reliability: advanced"
lang: en
track: go-web
kind: module
doc: advanced
slug: 11-reliability
part: 3
tags: [go, reliability, rate-limiting, graceful-shutdown, circuit-breaker, timeouts]
versions: "Go 1.27, golang.org/x/time"
status: draft
updated: 2026-12-31
---

# 11 · Reliability: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## A circuit breaker

The supplier crashed, and every request of the stall waits for it for five seconds. A **circuit breaker** stops calling after several errors in a row:

```go
package main

import (
	"errors"
	"fmt"
	"sync"
	"time"
)

var ErrOpen = errors.New("circuit is open")

type Breaker struct {
	mu       sync.Mutex
	failures int
	limit    int
	pause    time.Duration
	until    time.Time
	probing  bool
}

func (b *Breaker) Do(call func() error) error {
	b.mu.Lock()
	if b.failures >= b.limit {
		if time.Now().Before(b.until) || b.probing {
			b.mu.Unlock()
			return ErrOpen
		}
		b.probing = true // one request checks whether the service has recovered
	}
	b.mu.Unlock()

	err := call()

	b.mu.Lock()
	defer b.mu.Unlock()
	b.probing = false
	if err == nil {
		b.failures = 0
		return nil
	}
	if b.failures++; b.failures >= b.limit {
		b.until = time.Now().Add(b.pause)
	}
	return err
}

func main() {
	breaker := &Breaker{limit: 3, pause: 50 * time.Millisecond}
	calls, broken := 0, true
	supplier := func() error {
		calls++
		if broken {
			return errors.New("supplier is down")
		}
		return nil
	}
	for range 6 {
		fmt.Println(breaker.Do(supplier))
	}
	fmt.Println("calls:", calls)

	broken = false
	time.Sleep(60 * time.Millisecond)
	fmt.Println(breaker.Do(supplier), breaker.Do(supplier), "calls:", calls)
}
```

```text
supplier is down
supplier is down
supplier is down
circuit is open
circuit is open
circuit is open
calls: 3
<nil> <nil> calls: 5
```

Out of six calls three reached the supplier, the others were refused instantly. After a pause one trial call passes: a success returns normal work. The stall decides what to answer the customer: a price from a cache, "being clarified", 503. Errors the request is to blame for (404, 422) do not count as a failure. Ready libraries, for example `sony/gobreaker`, count the share of errors over a time window.

## A limit for several copies

A limiter in memory counts for one copy: with five copies a client gets a fivefold limit. A common count is kept in [Redis](../../../redis/overview.en.md) or at the gateway. Decide in advance what happens if Redis is unavailable: let everybody or nobody through. An ordinary API lets them through, a password sign-in does not.

## Server timeouts

| An `http.Server` field | What it protects from |
|---|---|
| `ReadHeaderTimeout` | a client sends headers byte by byte |
| `ReadTimeout` | slow sending of a body |
| `WriteTimeout` | a client does not take the answer, a handler hung |
| `IdleTimeout` | free connections |
| `MaxHeaderBytes` | huge headers, 1 MB by default |

The deadlines are not set by default. `WriteTimeout` does not cancel `r.Context()`: a handler learns about it only when writing, so a deadline in the context is needed separately.

## Deadlines along a chain

The outer deadline is larger than the inner ones: a request 2 s, inside a database 500 ms and a supplier 1 s. Every next call gets no more than what is left: `context` does it itself.

## Related materials

- [An HTTP client](../08-http-client/overview.en.md)
- [Reliability in Rust](../../../rust-web/modules/10-reliability/overview.en.md)
- [System design](../../../system-design/overview.en.md)

## Sources

- [Google SRE: Handling overload](https://sre.google/sre-book/handling-overload/)
- [Circuit Breaker](https://martinfowler.com/bliki/CircuitBreaker.html)
