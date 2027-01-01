---
title: "10 · Synchronization and context"
lang: en
track: golang
kind: module
doc: overview
slug: 10-synchronization-and-context
part: 2
levels: [1, 2, 3, 4]
tags: [golang, mutex, atomic, context, synchronization]
versions: "Go 1.27; golang.org/x/sync 0.25.0"
status: draft
updated: 2026-12-07
---

# 10 · Synchronization and context

🌐 [Русский](overview.ru.md) · **English**

> When several goroutines touch the same data you need synchronization: a mutex, atomics or transfer of ownership. `context` carries cancellation and deadlines through the whole call chain.

## In short

Lost updates, cancellation, `OnceValue`, atomics, `errgroup` and the `go vet` warning about copying a mutex come from running Go 1.27. The race detector was not run.

## Key ideas

- A data race is a bug even if it "usually works".
- A mutex guards data, not code.
- `defer cancel()` after every context creation.
- `context.Context` is the first parameter, not a struct field.
- A struct containing a mutex must not be copied.

## Minimal example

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

## When to use and when not

| Task | Means |
|---|---|
| Compound state | `sync.Mutex` |
| A counter or flag | `sync/atomic` |
| Lazy initialization | `sync.OnceValue` |
| Tasks with errors and cancellation | `errgroup` |
| A request timeout | `context.WithTimeout` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | races, Mutex, WaitGroup, cancellation |
| [2. Advanced theory](advanced.en.md) | Once, atomics, cancellation causes, errgroup |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn golang 10-synchronization-and-context level 5` |
| 6. Tests | not created yet — `/learn golang 10-synchronization-and-context level 6` |

## Related materials

- [09 · Goroutines and channels](../../modules/09-goroutines-and-channels/overview.en.md)
- [07 · Testing](../../modules/07-testing/overview.en.md)
- [C# synchronization primitives](../../../csharp/modules/18a-synchronization-primitives/overview.en.md)
- [Python concurrency](../../../python/modules/15-concurrency/overview.en.md)
- [Reliability patterns](../../../system-design/modules/09-reliability-patterns/overview.en.md)
- [Go HTTP services](../12-http-services/overview.en.md)
- [Go databases](../13-databases/overview.en.md)
- [Go scheduler and memory model](../16-scheduler-and-memory-model/overview.en.md)
- [Rust async and Tokio](../../../rust/modules/13-async-and-tokio/overview.en.md)
- [C# synchronization catalog](../../../csharp/modules/18b-synchronization-catalog/overview.en.md)
- [03 · Pool and context (Go databases)](../../../go-databases/modules/03-pool-and-context/overview.en.md)
- [02 · client-go (Kubernetes operators)](../../../kubernetes-operators/modules/02-client-go/overview.en.md)
- [05 · Timeouts and shutdown (Rust async)](../../../rust-async/modules/05-timeouts-and-shutdown/overview.en.md)
- [03 · Cancellation and deadlines (Go concurrency)](../../../go-concurrency/modules/03-cancellation/overview.en.md)
