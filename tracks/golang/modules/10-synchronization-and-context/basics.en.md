---
title: "10 · Synchronization and context: basics"
lang: en
track: golang
kind: module
doc: basics
slug: 10-synchronization-and-context
part: 2
tags: [golang, mutex, atomic, context, synchronization]
versions: "Go 1.27; golang.org/x/sync 0.25.0"
status: draft
updated: 2026-12-24
---

# 10 · Synchronization and context: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

In [module 09](../09-goroutines-and-channels/basics.en.md) data was passed through channels. But sometimes a shared variable is needed — a counter, a cache, settings — and then several goroutines reading and writing it at once can corrupt the data. Besides, started work must be stoppable: by a timeout or a cancelled request. By the end of the module the reader can:

- recognize a data race and protect data with `sync.Mutex`;
- apply `WaitGroup`, `Once` and atomic types;
- pass cancellation and a deadline through `context.Context`;
- not leave goroutines without a way to stop.

## The model: a shared notebook and a stop signal

A **data race** is simultaneous access to one place in memory where at least one writes and the order is not defined: `count++` consists of a read, an addition and a write and two goroutines lose each other's update. An analogy: two accountants edit one cell of a notebook at once. A **mutex** is "the key to the notebook": one holds the key and writes while the others wait. A **context** is an object that carries a cancel signal and a deadline through a chain of calls: when a client closed the connection or a timeout expired all child operations get the stop through `ctx.Done()`.

```mermaid
flowchart LR
  subgraph race["without a lock"]
    G1["goroutine 1: read 5, write 6"] --> V1["counter = 6"]
    G2["goroutine 2: read 5, write 6"] --> V1
  end
  subgraph ok["with a mutex"]
    G3["Lock: read 5, write 6, Unlock"] --> V2["counter = 6"] --> G4["Lock: read 6, write 7, Unlock"]
  end
  CTX["ctx.Done()"] -.->|"cancel / deadline"| W["worker goroutines"]
```

## A data race

```go
package main

import (
	"fmt"
	"sync"
)

func main() {
	unsafeCount, safeCount := 0, 0
	var mu sync.Mutex
	var wg sync.WaitGroup

	for range 100 {
		wg.Go(func() {
			for range 10_000 {
				unsafeCount++ // data race: read, add and write are separate steps
				mu.Lock()
				safeCount++
				mu.Unlock()
			}
		})
	}
	wg.Wait()
	fmt.Println("safe:", safeCount)
	fmt.Println("unsafe lost updates:", unsafeCount < 1_000_000)
}
```

```text
safe: 1000000
unsafe lost updates: true
```

A data race is concurrent access to memory where at least one writes and nothing orders them. The detector finds it: `go run -race .` or `go test -race ./...`.

> ⚠️ Check: The race detector was not run: the machine used for checking has no C compiler, which it requires on Windows.

## A mutex next to its data

```go
package main

import (
	"fmt"
	"maps"
	"sync"
)

type Counter struct {
	mu     sync.Mutex // guards counts
	counts map[string]int
}

func (c *Counter) Inc(key string) {
	c.mu.Lock()
	defer c.mu.Unlock()
	if c.counts == nil {
		c.counts = map[string]int{}
	}
	c.counts[key]++
}

// Snapshot returns a copy: callers never touch the guarded map.
func (c *Counter) Snapshot() map[string]int {
	c.mu.Lock()
	defer c.mu.Unlock()
	return maps.Clone(c.counts)
}

func main() {
	var c Counter // the zero value is ready to use
	var wg sync.WaitGroup
	for i := range 100 {
		wg.Go(func() { c.Inc([]string{"a", "b"}[i%2]) })
	}
	wg.Wait()
	fmt.Println(c.Snapshot())
}
```

```text
map[a:50 b:50]
```

Hold a lock briefly: no I/O or foreign callbacks under it. `sync.Mutex` is not reentrant: a second `Lock` by the same goroutine hangs.

## context: cancellation and deadlines

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"time"
)

func work(ctx context.Context, name string, d time.Duration) error {
	select {
	case <-time.After(d):
		fmt.Println(name, "finished")
		return nil
	case <-ctx.Done():
		fmt.Println(name, "cancelled")
		return ctx.Err()
	}
}

func main() {
	ctx, cancel := context.WithTimeout(context.Background(), 100*time.Millisecond)
	defer cancel() // always: releases the timer

	fmt.Println(work(ctx, "short", 10*time.Millisecond))
	err := work(ctx, "long", time.Second)
	fmt.Println(err, errors.Is(err, context.DeadlineExceeded))
}
```

```text
short finished
<nil>
long cancelled
context deadline exceeded true
```

## A scenario: an atomic counter, `Once` and stopping a goroutine

A simple counter does not need a mutex and a background goroutine must be stoppable or it leaks. The program shows three tools: `atomic`, `sync.Once` and `context.WithCancel`.

```go
package main

import (
	"context"
	"fmt"
	"sync"
	"sync/atomic"
	"time"
)

func main() {
	var hits atomic.Int64 // a lock-free counter
	var once sync.Once
	var wg sync.WaitGroup
	for range 100 {
		wg.Go(func() {
			once.Do(func() { fmt.Println("init runs once") })
			hits.Add(1)
		})
	}
	wg.Wait()
	fmt.Println("hits:", hits.Load())

	// A background loop that stops when its context is cancelled.
	ctx, cancel := context.WithCancel(context.Background())
	done := make(chan struct{})
	go func() {
		defer close(done)
		for {
			select {
			case <-ctx.Done():
				fmt.Println("stopped:", ctx.Err())
				return
			case <-time.After(5 * time.Millisecond):
				// do a unit of work
			}
		}
	}()
	time.Sleep(20 * time.Millisecond)
	cancel()
	<-done // wait for the goroutine: no leak
}
```

```text
init runs once
hits: 100
stopped: context canceled
```

### Walkthrough

- `atomic.Int64` performs the increment as one indivisible operation: a hundred goroutines gave exactly `100` without locking. Atomic types suit a single value and several related fields need a mutex.
- `once.Do` runs the function once no matter how many goroutines call it and the other calls wait for it to finish: this is how lazy initialization is done.
- `cancel()` closes the channel `ctx.Done()`; the goroutine sees this in `select`, prints the cause (`context canceled`) and returns. `<-done` waits for it to finish: otherwise `main` could exit earlier.
- Every long-running goroutine must support stopping: without `ctx.Done()` in `select` it would run until the end of the program (a goroutine leak).

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a shared structure (a map, several fields) | `sync.Mutex` next to the data | access without protection |
| a single counter or flag | `atomic.Int64`, `atomic.Bool` | a mutex (excessive) |
| run initialization once | `sync.Once` | a flag and a manual check |
| passing data between stages | a channel ([module 09](../09-goroutines-and-channels/basics.en.md)) | a shared variable |
| limit time and cancel a chain of work | `context.WithTimeout`, `WithCancel` | custom cancel flags |

Comparison with analogues: `sync.Mutex` and `WaitGroup` correspond to `lock` and `Task.WhenAll` in [C#](../../../csharp/modules/18a-synchronization-primitives/overview.en.md) and `context.Context` to `CancellationToken`. In [Python](../../../python/modules/15-concurrency/overview.en.md) the global interpreter lock hides some races and in Go there is nothing to hide them. Reliability patterns are in [system design](../../../system-design/modules/09-reliability-patterns/overview.en.md). More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What happens at a repeated `mu.Lock()` in the same goroutine while the lock is not released?
2. Why is `defer cancel()` mandatory after `context.WithTimeout` even if the deadline expired by itself?
3. What does `ctx.Err()` return after `cancel()` and after the deadline expires?

<details>
<summary>Answers</summary>

1. The goroutine hangs forever: `sync.Mutex` is not reentrant. If there are no other running goroutines the runtime reports a deadlock.
2. `cancel` releases the timer and the resources of the context: without the call they live until the deadline and in a chain of contexts longer; the call is safe to repeat.
3. After `cancel()` — `context canceled` (`context.Canceled`), after the deadline — `context deadline exceeded` (`context.DeadlineExceeded`).

</details>

## Summary

- A data race is simultaneous access to memory without order where at least one writes; it is found by running with `-race`.
- A mutex is kept next to the data it protects, held briefly and released with `defer`; it is not reentrant.
- `WaitGroup` waits for a set of goroutines, `Once` runs initialization once and `atomic` protects a single value.
- `context.Context` carries cancellation and a deadline: `ctx.Done()` closes on `cancel()` or at the deadline and `ctx.Err()` explains the cause.
- Every long-running goroutine listens to `ctx.Done()` and `cancel` is always called (`defer cancel()`).

**Next:** how to work with byte streams, files, JSON and time — in [module 11](../11-io-and-encoding/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [09 · Goroutines and channels](../../modules/09-goroutines-and-channels/overview.en.md)
- [07 · Testing](../../modules/07-testing/overview.en.md)
- [C# synchronization primitives](../../../csharp/modules/18a-synchronization-primitives/overview.en.md)
- [Python concurrency](../../../python/modules/15-concurrency/overview.en.md)
- [Reliability patterns](../../../system-design/modules/09-reliability-patterns/overview.en.md)

## Sources

- [sync package](https://pkg.go.dev/sync)
- [sync/atomic](https://pkg.go.dev/sync/atomic)
- [context package](https://pkg.go.dev/context)
- [Context blog](https://go.dev/blog/context)
- [errgroup](https://pkg.go.dev/golang.org/x/sync/errgroup)
- [Race detector](https://go.dev/doc/articles/race_detector)
