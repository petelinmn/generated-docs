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
updated: 2026-12-08
---

# 10 · Synchronization and context: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Races, mutexes and cancellation.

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
