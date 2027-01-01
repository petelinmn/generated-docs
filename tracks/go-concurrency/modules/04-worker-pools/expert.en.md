---
title: "04 · Worker pools and bounded parallelism: expert"
lang: en
track: go-concurrency
kind: module
doc: expert
slug: 04-worker-pools
part: 1
tags: [go, worker-pool, semaphore, errgroup]
versions: "Go 1.27, golang.org/x/sync"
status: draft
updated: 2027-01-01
---

# 04 · Worker pools and bounded parallelism: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## Reference

| Tool | Behavior |
|---|---|
| `errgroup.Group{}` | no cancellation: `Wait` returns the first error after all have finished |
| `errgroup.WithContext` | cancellation on the first error and when `Wait` returns |
| `g.SetLimit(n)` | `Go` waits for a place; a negative one is no limit; must not change while tasks run |
| `g.TryGo(fn)` | `false` if there is no place |
| `semaphore.NewWeighted(n)` | `Acquire(ctx, w)`, `TryAcquire(w)`, `Release(w)` |
| a buffered `chan struct{}` | a simple semaphore |

## A pool or a goroutine per task

In languages with expensive threads a pool saves their creation. In Go a goroutine costs less than a microsecond and a few kilobytes, so a pool for reusing goroutines is almost never needed. Its sense is the **limit** and the state of a worker.

One more difference: the channel of tasks is a common point. With very short tasks all workers compete for the inner lock of the channel. Batches or splitting the range help: every goroutine gets its own piece of the slice.

## Gotchas

```go
package main

import (
	"errors"
	"fmt"
	"sync/atomic"
	"time"

	"golang.org/x/sync/errgroup"
)

func main() {
	var g errgroup.Group
	var finished atomic.Int64
	for i := range 3 {
		g.Go(func() error {
			if i == 0 {
				return errors.New("first")
			}
			time.Sleep(10 * time.Millisecond)
			finished.Add(1)
			return errors.New("later")
		})
	}
	fmt.Println(g.Wait(), "| finished anyway:", finished.Load())

	var limited errgroup.Group
	limited.SetLimit(1)
	fmt.Println(limited.TryGo(func() error { time.Sleep(10 * time.Millisecond); return nil }))
	fmt.Println(limited.TryGo(func() error { return nil }))
	limited.Wait()
}
```

```text
first | finished anyway: 2
true
false
```

- Without `WithContext` the group does not stop the others; only the first error is returned.
- `TryGo` does not wait.
- A panic in a task of `errgroup` ends the whole process: a `recover` at the one who called `Wait` does not catch it. It must be caught inside the task itself (exercise 3).
- The context of the group is cancelled after `Wait` even on success: it is not suitable for further work.
- A nested `g.Go` inside a task of the same group with a limit may block itself.

## A review example: loading prices

A PR proposes this function:

```go
func LoadPrices(ids []int) map[int]int {
	prices := map[int]int{}
	for _, id := range ids {
		go func() {
			price, err := fetch(id)
			if err != nil {
				log.Println(err)
			}
			prices[id] = price
		}()
	}
	time.Sleep(time.Second)
	return prices
}
```

Comments:

1. **Critical.** Writing to a `map` from several goroutines is a race; the runtime may stop the process with `concurrent map writes`.
2. **Critical.** `time.Sleep` instead of waiting: slow answers are lost silently, and fast ones still take a second.
3. **Important.** The error is only in the log, and the price 0 is written to the result: the product will be sold for free.
4. **Important.** The number of requests is not limited, and there is no cancellation.

The fix:

```go
package main

import (
	"context"
	"errors"
	"fmt"

	"golang.org/x/sync/errgroup"
)

func fetch(ctx context.Context, id int) (int, error) {
	if id < 0 {
		return 0, errors.New("bad id")
	}
	return id * 100, ctx.Err()
}

func LoadPrices(ctx context.Context, ids []int) (map[int]int, error) {
	g, ctx := errgroup.WithContext(ctx)
	g.SetLimit(8)
	found := make([]int, len(ids)) // every goroutine writes only its own element
	for i, id := range ids {
		g.Go(func() error {
			price, err := fetch(ctx, id)
			if err != nil {
				return fmt.Errorf("price of %d: %w", id, err)
			}
			found[i] = price
			return nil
		})
	}
	if err := g.Wait(); err != nil {
		return nil, err
	}
	prices := make(map[int]int, len(ids))
	for i, id := range ids {
		prices[id] = found[i]
	}
	return prices, nil
}

func main() {
	fmt.Println(LoadPrices(context.Background(), []int{1, 2, 3}))
	fmt.Println(LoadPrices(context.Background(), []int{1, -5}))
}
```

```text
map[1:100 2:200 3:300] <nil>
map[] price of -5: bad id
```

Writing to one's own element of a slice instead of a lock is a correct decision and not an oversight: the goroutines do not share memory.

## Interview questions

<details>
<summary>Why a pool if goroutines are cheap?</summary>


To limit the load on an expensive resource and not to save goroutines.


</details>

<details>
<summary>Who closes the channel of results?</summary>


A separate goroutine after `Wait` for all workers.


</details>

<details>
<summary>How to choose the size of a pool?</summary>


By the narrow resource and Little's law for waiting, by the number of cores for computing; then measure.


</details>

<details>
<summary>How to collect all errors and not only the first?</summary>


Keep them next to the results and join with `errors.Join`.


</details>

<details>
<summary>How to keep the order of results?</summary>


Write by index to a slice created beforehand.


</details>

<details>
<summary>What happens with `SetLimit(0)`?</summary>


No task starts: `Go` blocks forever.


</details>

<details>
<summary>How does a semaphore differ from a mutex?</summary>


It lets in N participants, and another goroutine may release it.


</details>

<details>
<summary>How to stop a pool without losses?</summary>


Forbid accepting, wait for the senders, close the channel of tasks, wait for the workers.


</details>

<details>
<summary>Why did two services with pools of 10 overload a database for 15 connections?</summary>


The limits are local. All instances must be counted: the sum of the pools is at most what the database can bear.


</details>

<details>
<summary>When is its own state useful to a worker?</summary>


A buffer, a connection, a partial sum: fewer memory allocations and locks.


</details>

## Code review checklist

- The number of simultaneous tasks is limited and justified.
- The error of every task is returned or counted.
- A place in the semaphore is freed with `defer`.
- Channels are closed by the sender or after waiting for all.
- There are no writes to a shared `map` without protection.
- Tasks do not wait for a place in their own pool.
- The context of the group is used and not the outer one.

## Related materials

- [03 · Cancellation and deadlines](../03-cancellation/overview.en.md)
- [Go: goroutines and channels](../../../golang/modules/09-goroutines-and-channels/overview.en.md)
- [Go: the pool and the context in a database](../../../go-databases/modules/03-pool-and-context/overview.en.md)

## Sources

- [errgroup](https://pkg.go.dev/golang.org/x/sync/errgroup)
- [semaphore](https://pkg.go.dev/golang.org/x/sync/semaphore)
- [runtime.GOMAXPROCS](https://pkg.go.dev/runtime#GOMAXPROCS)
