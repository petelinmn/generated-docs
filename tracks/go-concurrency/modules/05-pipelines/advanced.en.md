---
title: "05 · Pipelines: advanced"
lang: en
track: go-concurrency
kind: module
doc: advanced
slug: 05-pipelines
part: 2
tags: [go, pipeline, fan-out, fan-in]
versions: "Go 1.27, golang.org/x/sync"
status: draft
updated: 2027-01-01
---

# 05 · Pipelines: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## An error of a stage stops everyone

```go
package main

import (
	"context"
	"fmt"

	"golang.org/x/sync/errgroup"
)

func run(ctx context.Context, prices []int) (int, error) {
	g, ctx := errgroup.WithContext(ctx)
	raw := make(chan int)
	checked := make(chan int)

	g.Go(func() error { // stage 1
		defer close(raw)
		for _, price := range prices {
			select {
			case raw <- price:
			case <-ctx.Done():
				return ctx.Err()
			}
		}
		return nil
	})
	g.Go(func() error { // stage 2
		defer close(checked)
		for price := range raw {
			if price < 0 {
				return fmt.Errorf("check: negative price %d", price)
			}
			select {
			case checked <- price:
			case <-ctx.Done():
				return ctx.Err()
			}
		}
		return nil
	})
	total := 0
	g.Go(func() error { // stage 3
		for price := range checked {
			total += price
		}
		return nil
	})
	if err := g.Wait(); err != nil {
		return 0, err // a partial sum is not a result
	}
	return total, nil
}

func main() {
	fmt.Println(run(context.Background(), []int{100, 200}))
	fmt.Println(run(context.Background(), []int{100, -1, 200, 300}))
}
```

```text
300 <nil>
0 check: negative price -1
```

Every stage is a task of `errgroup`. The second returned an error → the context is cancelled → the first stopped writing. `Wait` guarantees that no goroutine works after it returns, so `total` is read without a lock.

If a bad line is no reason to stop, the error is passed together with the value (exercise 4).

## Keeping the order

```go
package main

import (
	"fmt"
	"math/rand/v2"
	"time"
)

func main() {
	const parallel = 4
	// a queue of tickets: its order is the order of the input
	tickets := make(chan chan string, parallel)
	go func() {
		defer close(tickets)
		for id := range 8 {
			answer := make(chan string, 1)
			tickets <- answer // waits if too many are in progress
			go func() {
				time.Sleep(time.Duration(rand.IntN(5)) * time.Millisecond)
				answer <- fmt.Sprint("order-", id)
			}()
		}
	}()
	for answer := range tickets {
		fmt.Print(<-answer, " ")
	}
	fmt.Println()
}
```

```text
order-0 order-1 order-2 order-3 order-4 order-5 order-6 order-7
```

The idea is a queue of tickets. For every order a channel for the answer is created and put into the queue in the order of arrival. The work goes in parallel, and the reader takes tickets in order and waits for each. The buffer of the queue limits the number of orders in progress.

The price: one slow order delays the output of all the next ones.

Often not the common order is needed but the order **inside one order of the shop**. Then events are laid out to goroutines by key (exercise 3): [partitions in Kafka](../../../kafka/overview.en.md) work the same way.

## Batches

Writing to a database row by row spends time on network exchange. An accumulating stage gives a batch when it is full **or** when the oldest element has waited too long:

```go
package main

import (
	"fmt"
	"time"
)

// batch collects up to size elements but holds them no longer than wait.
func batch[T any](in <-chan T, size int, wait time.Duration) <-chan []T {
	out := make(chan []T)
	go func() {
		defer close(out)
		var items []T
		var timeout <-chan time.Time // nil: no waiting while the batch is empty
		flush := func() {
			if len(items) > 0 {
				out <- items
				items, timeout = nil, nil // a new slice: the old one was given away
			}
		}
		for {
			select {
			case item, ok := <-in:
				if !ok {
					flush()
					return
				}
				if items = append(items, item); len(items) == 1 {
					timeout = time.After(wait)
				}
				if len(items) == size {
					flush()
				}
			case <-timeout:
				flush()
			}
		}
	}()
	return out
}

func main() {
	orders := make(chan int)
	go func() {
		defer close(orders)
		for i := range 4 {
			orders <- i
		}
		time.Sleep(50 * time.Millisecond) // a pause in the stream
		orders <- 4
	}()
	for items := range batch(orders, 3, 10*time.Millisecond) {
		fmt.Println(items)
	}
}
```

```text
[0 1 2]
[3]
[4]
```

The first batch left by size, the second by time, the last when the input closed. While the batch is empty, the channel of the timer is `nil` and does not take part in `select`.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| a batch only by size | the last orders wait for hours | add a time limit |
| a sent slice is used again | the data changes at the receiver | a new slice |
| a partial result on an error | a wrong sum passed off as right | return the error |
| a large buffer "for speed" | more is lost at a failure | a buffer for a burst |

## Related materials

- [04 · Worker pools and bounded parallelism](../04-worker-pools/overview.en.md)
- [02 · Channel patterns](../02-channel-patterns/overview.en.md)
- [Go: generics and iterators](../../../golang/modules/08-generics-and-iterators/overview.en.md)

## Sources

- [errgroup](https://pkg.go.dev/golang.org/x/sync/errgroup)
- [Go Concurrency Patterns: Pipelines and cancellation](https://go.dev/blog/pipelines)
