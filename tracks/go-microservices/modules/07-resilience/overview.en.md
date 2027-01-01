---
title: "07 · Resilience"
lang: en
track: go-microservices
kind: module
doc: overview
slug: 07-resilience
part: 2
levels: [1, 2, 3, 4]
tags: [go, microservices, resilience, timeout, retry, circuit-breaker, rate-limiting]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 07 · Resilience

🌐 [Русский](overview.ru.md) · **English**

> One day a neighbour goes silent. A resilient service does not wait long, repeats sensibly, stops knocking at a closed door and does not take more work than it can do.

## In brief

The module is about how the order service survives a slow bank and a rush of customers.

## Key ideas

- Every network call has a time limit.
- Only temporary failures are repeated, with a growing random pause.
- A circuit breaker stops calls to an ill neighbour.
- It is better to refuse some quickly than everyone slowly.

## Minimal example

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"io"
	"net/http"
	"net/http/httptest"
	"time"
)

func main() {
	bank := httptest.NewServer(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		select {
		case <-time.After(3 * time.Second): // the bank hangs
			fmt.Fprintln(w, "paid")
		case <-r.Context().Done():
		}
	}))
	defer bank.Close()

	pay := func(ctx context.Context) error {
		ctx, cancel := context.WithTimeout(ctx, 200*time.Millisecond) // not more than this for the bank
		defer cancel()
		req, err := http.NewRequestWithContext(ctx, http.MethodPost, bank.URL, nil)
		if err != nil {
			return err
		}
		resp, err := http.DefaultClient.Do(req)
		if err != nil {
			return err
		}
		defer resp.Body.Close()
		_, err = io.Copy(io.Discard, resp.Body)
		return err
	}

	start := time.Now()
	err := pay(context.Background())
	fmt.Println("timeout:", errors.Is(err, context.DeadlineExceeded), "after", time.Since(start).Round(100*time.Millisecond))

	customer, cancel := context.WithTimeout(context.Background(), 50*time.Millisecond) // less is left for everything
	defer cancel()
	start = time.Now()
	pay(customer)
	fmt.Println("the smaller limit wins:", time.Since(start) < 150*time.Millisecond)
}
```

```text
timeout: true after 200ms
the smaller limit wins: true
```

## When to use it and when not

| Means | When |
|---|---|
| a timeout | always |
| a retry | the failure is temporary and the action is safe to repeat |
| a circuit breaker | the neighbour is down for long |
| limiting the load | always at the entrance |
| a fallback answer | old data are better than none |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a timeout, a retry, a circuit breaker |
| [2. Advanced](advanced.en.md) | load limiting, bulkheads |
| [3. Expert](expert.en.md) | a retry budget, hedging, a fallback, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-microservices 07-resilience level 5` |
| 6. Tests | not created yet — `/learn go-microservices 07-resilience level 6` |

## Related materials

- [Sagas](../06-sagas/overview.en.md)
- [Observability](../08-observability/overview.en.md)
- [Backpressure](../../../go-concurrency/modules/06-backpressure/overview.en.md)
- [Resilience of microservices](../../../microservices/modules/06-resilience/overview.en.md)
