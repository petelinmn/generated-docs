---
title: "04 · Worker pools and bounded parallelism: basics"
lang: en
track: go-concurrency
kind: module
doc: basics
slug: 04-worker-pools
part: 1
tags: [go, worker-pool, semaphore, errgroup]
versions: "Go 1.27, golang.org/x/sync"
status: draft
updated: 2027-01-01
---

# 04 · Worker pools and bounded parallelism: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [cancellation and deadlines](../03-cancellation/overview.en.md) · **Time:** ~1 h

## What this module is about

At night the prices of 10,000 orders must be updated. Starting 10,000 goroutines is easy, but the database gets 10,000 connections and refuses. One by one is too slow. After the module the reader can:

- write a pool of workers and close it correctly;
- limit the number of simultaneous goroutines with a semaphore;
- collect errors with `errgroup`.

## The model: cash desks in a shop

There are many customers and five cash desks. One can have five cashiers who call the next one from the queue: this is a **pool**. One can give out five tokens: whoever takes a token is served and returns it: this is a **semaphore**. Five are served at once in both cases.

```mermaid
flowchart LR
  P["the supplier"] --> T["the channel of tasks"]
  T --> W1["worker 1"]
  T --> W2["worker 2"]
  T --> W3["worker 3"]
  W1 --> R["the channel of results"]
  W2 --> R
  W3 --> R
```

## A pool of workers

```go
package main

import (
	"fmt"
	"sync"
	"time"
)

type Order struct{ ID, Price int }

func process(o Order) int {
	time.Sleep(10 * time.Millisecond) // a call to the warehouse
	return o.Price * 2
}

func main() {
	orders := make(chan Order)
	results := make(chan int)

	var workers sync.WaitGroup
	for range 3 {
		workers.Go(func() {
			for order := range orders { // ends when orders is closed
				results <- process(order)
			}
		})
	}
	go func() {
		defer close(orders)
		for i := range 9 {
			orders <- Order{ID: i, Price: i * 10}
		}
	}()
	go func() {
		workers.Wait()
		close(results) // all senders have finished
	}()

	start, total := time.Now(), 0
	for result := range results {
		total += result
	}
	fmt.Println("total:", total)
	fmt.Println("faster than one by one:", time.Since(start) < 80*time.Millisecond)
}
```

```text
total: 720
faster than one by one: true
```

The order of closing is the most important thing here:

1. The supplier gave out the tasks and closed `orders`.
2. The workers read the channel to the end, their `range` finished.
3. A separate goroutine waited for all (`workers.Wait()`) and closed `results`.
4. The reader left its `range`.

`results` must not be closed by a worker: the others are still writing, and it is a panic. Waiting for `workers.Wait()` in `main` before reading the results is not allowed either: the workers stop at sending, and everyone is blocked.

The results come in an arbitrary order.

## A semaphore from a channel

```go
package main

import (
	"fmt"
	"sync"
	"sync/atomic"
	"time"
)

func main() {
	slots := make(chan struct{}, 3) // three places
	var now, most atomic.Int64
	var wg sync.WaitGroup
	for range 20 {
		slots <- struct{}{} // take a place, wait if there is none
		wg.Go(func() {
			defer func() { <-slots }() // free the place
			current := now.Add(1)
			for old := most.Load(); current > old && !most.CompareAndSwap(old, current); old = most.Load() {
			}
			time.Sleep(time.Millisecond)
			now.Add(-1)
		})
	}
	wg.Wait()
	fmt.Println("at most at once:", most.Load())
}
```

```text
at most at once: 3
```

- The buffer of the channel is the number of places. A write takes a place, a read frees it.
- A place is taken **before** the goroutine starts: otherwise 20 goroutines are already created and just wait.
- The greatest number of simultaneous tasks is 3, as set.

## errgroup

A pool and a semaphore say nothing about errors. The package `golang.org/x/sync/errgroup` (`go get golang.org/x/sync`) puts everything together:

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"sync/atomic"
	"time"

	"golang.org/x/sync/errgroup"
)

func reserve(ctx context.Context, id int) error {
	if id == 3 {
		return errors.New("no such product")
	}
	select {
	case <-time.After(5 * time.Millisecond):
		return nil
	case <-ctx.Done():
		return ctx.Err()
	}
}

func main() {
	g, ctx := errgroup.WithContext(context.Background())
	g.SetLimit(2)
	var done atomic.Int64
	for id := range 1000 {
		if ctx.Err() != nil {
			break // do not start what is no longer needed
		}
		g.Go(func() error {
			if err := reserve(ctx, id); err != nil {
				return fmt.Errorf("order %d: %w", id, err)
			}
			done.Add(1)
			return nil
		})
	}
	fmt.Println(g.Wait())
	fmt.Println("most were not started:", done.Load() < 10)
}
```

```text
order 3: no such product
most were not started: true
```

- `SetLimit(2)`: `g.Go` waits for a free place.
- The first error cancels `ctx`, and the rest stop working.
- `Wait` waits for all and returns the first error.
- The check of `ctx.Err()` in the loop prevents starting the remaining tasks.

## When to use it

**Suitable:** mass requests to a database and services, processing files, background queues.

**Not suitable, take something else:**

- there are two or three calls → `errgroup` without a limit;
- tasks must not be lost at a restart → a [message broker](../../../kafka/overview.en.md);
- the limit is set in requests per second → a rate limiter from [module 06](../06-backpressure/overview.en.md).

| | A pool with a channel | A semaphore | `errgroup` |
|---|---|---|---|
| Goroutines | N permanent | one per task, at most N | the same |
| Errors | by yourself | by yourself | the first, with cancellation |
| State of a worker | yes (a connection, a buffer) | no | no |
| Code | the most | little | the least |

## Try it yourself

<details>
<summary>In `pool` increase the number of workers to 9. How does the time change?</summary>


All tasks run at once, about 10 ms: they only wait.


</details>

<details>
<summary>Remove the goroutine with `workers.Wait()` and `close(results)`. What happens?</summary>


`range results` does not end: `fatal error: all goroutines are asleep - deadlock!`.


</details>

<details>
<summary>In `sem` move `slots <- struct{}{}` inside the goroutine. Does the maximum change?</summary>


No, it stays 3, but all 20 goroutines are created at once. With a million tasks this is gigabytes of stacks.


</details>

## Beginner mistakes

- ❌ A goroutine per task without a limit → ✅ a limit by the narrow resource.
- ❌ The channel of results is closed by a worker → ✅ by the one who waited for all.
- ❌ An error only in the log → ✅ return it to the caller.
- ❌ `g.Go` with a context from outside the group → ✅ the `ctx` from `errgroup.WithContext`.

## Summary

- A pool is permanent workers, a semaphore is places.
- Channels are closed in the order the data moves.
- For a one-time batch of tasks take `errgroup` with `SetLimit`.

**Next:** an order passes several stages of different speed, in [module 05](../05-pipelines/overview.en.md).

## Related materials

- [03 · Cancellation and deadlines](../03-cancellation/overview.en.md)
- [Go: goroutines and channels](../../../golang/modules/09-goroutines-and-channels/overview.en.md)
- [Go: the pool and the context in a database](../../../go-databases/modules/03-pool-and-context/overview.en.md)

## Sources

- [errgroup](https://pkg.go.dev/golang.org/x/sync/errgroup)
- [Go Concurrency Patterns: Pipelines and cancellation](https://go.dev/blog/pipelines)
- [Effective Go: Channels](https://go.dev/doc/effective_go#channels)
