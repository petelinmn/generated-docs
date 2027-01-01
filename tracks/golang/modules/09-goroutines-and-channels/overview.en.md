---
title: "09 · Goroutines and channels"
lang: en
track: golang
kind: module
doc: overview
slug: 09-goroutines-and-channels
part: 2
levels: [1, 2, 3, 4]
tags: [golang, goroutines, channels, select, concurrency]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# 09 · Goroutines and channels

🌐 [Русский](overview.ru.md) · **English**

> A goroutine is a lightweight thread managed by the Go runtime. Channels pass data between goroutines and synchronize them at the same time. Starting a goroutine is easy; what matters is knowing when and how it ends.

## In short

Channels, `select`, deadlock, a goroutine leak (found by the `goroutineleak` profile) and a fatal map race are shown by running on Go 1.27.

## Key ideas

- `main` does not wait for goroutines by itself.
- An unbuffered channel is a rendezvous of sender and receiver.
- The sender closes a channel.
- Every goroutine needs a way to finish.
- Concurrent map writes kill the process.

## Minimal example

```go
package main

import (
	"fmt"
	"sync"
)

func main() {
	var wg sync.WaitGroup
	results := make([]int, 5) // each goroutine writes its own element

	for i := range 5 {
		wg.Go(func() { // Go 1.25+: Add, go and Done in one call
			results[i] = i * i
		})
	}
	wg.Wait()
	fmt.Println(results)
}
```

```text
[0 1 4 9 16]
```

## When to use and when not

| Task | Means |
|---|---|
| Wait for a group of tasks | `sync.WaitGroup` |
| Pass results | a channel |
| Limit parallelism | a buffered channel or a worker pool |
| Stop on request | `context` and `select` |
| Protect shared state | `sync.Mutex` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | goroutines, channels, closing |
| [2. Advanced theory](advanced.en.md) | select, worker pools, pipelines, leaks |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn golang 09-goroutines-and-channels level 5` |
| 6. Tests | not created yet — `/learn golang 09-goroutines-and-channels level 6` |

## Related materials

- [07 · Testing](../../modules/07-testing/overview.en.md)
- [02 · Slices, maps and strings](../../modules/02-slices-maps-strings/overview.en.md)
- [C# async/await](../../../csharp/modules/10-async-await/overview.en.md)
- [C# concurrency](../../../csharp/modules/18-concurrency/overview.en.md)
- [Python asyncio](../../../python/modules/14-asyncio/overview.en.md)
- [Go synchronization and context](../10-synchronization-and-context/overview.en.md)
- [Go memory and garbage collector](../15-memory-and-gc/overview.en.md)
- [Go scheduler and memory model](../16-scheduler-and-memory-model/overview.en.md)
- [Rust concurrency](../../../rust/modules/12-concurrency/overview.en.md)
- C# counterpart: [.NET async catalog](../../../csharp/modules/10a-async-catalog/overview.en.md)
- [03 · Channels and synchronization (Rust async)](../../../rust-async/modules/03-channels-and-sync/overview.en.md)
- [01 · The goroutine lifecycle (Go concurrency)](../../../go-concurrency/modules/01-goroutine-lifecycle/overview.en.md)
