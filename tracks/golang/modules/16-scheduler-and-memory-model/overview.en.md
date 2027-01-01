---
title: "16 · Scheduler and memory model"
lang: en
track: golang
kind: module
doc: overview
slug: 16-scheduler-and-memory-model
part: 3
levels: [1, 2, 3, 4]
tags: [golang, scheduler, memory-model, concurrency, data-race]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# 16 · Scheduler and memory model

🌐 [Русский](overview.ru.md) · **English**

> The Go scheduler runs goroutines on a small number of OS threads. The memory model says when one goroutine's write is guaranteed to be visible to another.

## In short

Preemption, run order, the scheduler trace, publication through an atomic and false sharing were checked by running Go 1.27 (windows/amd64). The race detector was not run: it needs cgo and a C compiler.

## Key ideas

- G is a goroutine, M an OS thread, P the right to run Go code.
- At most `GOMAXPROCS` goroutines run Go code at once.
- Long loops get preempted.
- Without synchronization there is no visibility guarantee.
- A program with a data race is incorrect.

## Minimal example

```go
package main

import (
	"fmt"
	"runtime"
	"sync/atomic"
)

var (
	config map[string]string
	ready  atomic.Bool
)

func main() {
	done := make(chan struct{})
	go func() {
		defer close(done)
		for !ready.Load() {
			runtime.Gosched()
		}
		fmt.Println(config["mode"]) // guaranteed to see the write
	}()

	config = map[string]string{"mode": "fast"} // plain write...
	ready.Store(true)                          // ...published by the atomic store
	<-done
}
```

```text
fast
```

## When to use and when not

| Question | Answer |
|---|---|
| How many goroutines can run? | thousands are normal |
| Should `GOMAXPROCS` be changed? | usually not |
| How to pass data between goroutines? | a channel, a mutex or an atomic |
| How to find races? | `go test -race` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | G, M, P, preemption, GOMAXPROCS |
| [2. Advanced theory](advanced.en.md) | happens-before, data races, false sharing |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn golang 16-scheduler-and-memory-model level 5` |
| 6. Tests | not created yet — `/learn golang 16-scheduler-and-memory-model level 6` |

## Related materials

- [09 · Goroutines and channels](../../modules/09-goroutines-and-channels/overview.en.md)
- [10 · Synchronization and context](../../modules/10-synchronization-and-context/overview.en.md)
- [15 · Memory and the garbage collector](../../modules/15-memory-and-gc/overview.en.md)
- [Concurrency in C#](../../../csharp/modules/18-concurrency/overview.en.md)
- [Go performance and profiling](../17-performance-and-profiling/overview.en.md)
- [09 · The memory model and atomics (Go concurrency)](../../../go-concurrency/modules/09-memory-model-and-atomics/overview.en.md)
