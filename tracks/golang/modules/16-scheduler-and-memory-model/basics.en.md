---
title: "16 · Scheduler and memory model: basics"
lang: en
track: golang
kind: module
doc: basics
slug: 16-scheduler-and-memory-model
part: 3
tags: [golang, scheduler, memory-model, concurrency, data-race]
versions: "Go 1.27"
status: draft
updated: 2026-12-24
---

# 16 · Scheduler and memory model: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

[Module 15](../15-memory-and-gc/basics.en.md) was about where values live. This one is about who runs goroutines and in what order and when one goroutine sees the write of another. In [module 09](../09-goroutines-and-channels/basics.en.md) goroutines were started without thinking about threads; the module explains what stands behind it. By the end of the module the reader can:

- explain how the scheduler maps goroutines onto threads (`GOMAXPROCS`);
- not rely on the order of execution of goroutines;
- understand preemption and why one should not wait in a loop;
- apply channels, `atomic` and `Once` for safe data passing (the memory model).

## The model: cashiers and a queue of customers

The Go runtime **scheduler** spreads many goroutines over a small number of **operating-system threads**. An analogy: cashiers (processors) and a queue of customers (goroutines): a customer who must wait (a channel, a network) steps away from the till and the cashier takes the next one. The number of goroutines running at once is limited by `GOMAXPROCS` (by default the number of available processors). The order in which goroutines get a cashier is undefined. The **memory model** answers another question: when a write of one goroutine is guaranteed to be seen by another. The answer: if there is a **happens-before** chain between them: a send to a channel → the receive, `Unlock` → `Lock`, `Once.Do` → return from it, an `atomic` write → a read.

```mermaid
flowchart LR
  subgraph G["goroutines (thousands)"]
    G1["G1"] --- G2["G2"] --- G3["G3"] --- G4["G..."]
  end
  G --> P["scheduler: GOMAXPROCS processors"]
  P --> T1["thread 1"]
  P --> T2["thread 2"]
  G1 -->|"write data; close(ch)"| G2
  G2 -->|"<-ch; read data (visible)"| G2
```

## Goroutines and processors

```go
package main

import (
	"fmt"
	"runtime"
	"sync"
)

func main() {
	fmt.Println("CPUs:", runtime.NumCPU() > 0)
	fmt.Println("GOMAXPROCS equals CPUs here:", runtime.GOMAXPROCS(0) == runtime.NumCPU())
	fmt.Println("goroutines:", runtime.NumGoroutine())

	var wg sync.WaitGroup
	release := make(chan struct{})
	for range 10_000 {
		wg.Go(func() { <-release })
	}
	fmt.Println("goroutines:", runtime.NumGoroutine())
	close(release)
	wg.Wait()
}
```

```text
CPUs: true
GOMAXPROCS equals CPUs here: true
goroutines: 1
goroutines: 10001
```

Ten thousand waiting goroutines do not occupy ten thousand threads: a blocked goroutine is simply taken off its processor. `GOMAXPROCS` defaults to the number of available CPUs; since Go 1.25 on Linux the runtime also respects the cgroup CPU limit and updates the value periodically.

## Order is not guaranteed

```go
package main

import (
	"fmt"
	"runtime"
	"sync"
)

func main() {
	runtime.GOMAXPROCS(1)
	var wg sync.WaitGroup
	for i := range 5 {
		wg.Go(func() { fmt.Print(i, " ") })
	}
	wg.Wait()
	fmt.Println()
}
```

```text
4 0 1 2 3 
```

This is the output of one particular run on a single processor. Nothing promises any order: if order matters, impose it with channels or collect results by index.

## Preemption

```go
package main

import (
	"fmt"
	"runtime"
	"sync/atomic"
	"time"
)

func main() {
	runtime.GOMAXPROCS(1) // one goroutine runs at a time

	var stop atomic.Bool
	go func() {
		time.Sleep(20 * time.Millisecond)
		stop.Store(true)
	}()

	for !stop.Load() { // no blocking calls: the runtime has to preempt the loop
	}
	fmt.Println("the other goroutine got to run")
}
```

```text
the other goroutine got to run
```

Since Go 1.14 the runtime preempts a goroutine asynchronously even when its loop calls no functions. That is no reason to busy-wait: use channels.

## A scenario: how to correctly "publish" data between goroutines

The Go memory model defines when a write in one goroutine is guaranteed to be visible in another: only if there is a "happens-before" relation between them, created by channels, mutexes, `Once` and atomic operations. The program shows three safe ways to pass data.

```go
package main

import (
	"fmt"
	"sync"
	"sync/atomic"
)

type Config struct{ Limit int }

func main() {
	// 1. A channel orders memory: the write to data happens before close(ready),
	//    and close(ready) happens before the receive that observes it.
	var data []int
	ready := make(chan struct{})
	go func() {
		data = []int{1, 2, 3} // plain write, safe because of the ordering below
		close(ready)
	}()
	<-ready
	fmt.Println("after the channel:", data)

	// 2. atomic.Pointer publishes an immutable value to many readers.
	var current atomic.Pointer[Config]
	current.Store(&Config{Limit: 10})
	var wg sync.WaitGroup
	for range 3 {
		wg.Go(func() { _ = current.Load().Limit }) // always a whole Config
	}
	current.Store(&Config{Limit: 20}) // replace, never edit in place
	wg.Wait()
	fmt.Println("limit now:", current.Load().Limit)

	// 3. sync.Once: everything done inside Do is visible after Do returns.
	var once sync.Once
	var table map[string]int
	for range 3 {
		wg.Go(func() {
			once.Do(func() { table = map[string]int{"a": 1} })
			_ = table["a"]
		})
	}
	wg.Wait()
	fmt.Println("table:", table)
}
```

```text
after the channel: [1 2 3]
limit now: 20
table: map[a:1]
```

### Walkthrough

- The write `data = ...` precedes `close(ready)` and closing the channel precedes the receive from it: so after `<-ready` the slice is visible entirely without a mutex. Without such ordering the read would be a data race and the result undefined.
- `atomic.Pointer[Config]` publishes an immutable value: a reader sees either the old `Config` or the new one entirely. The value is not edited in place but replaced through the pointer.
- `sync.Once` guarantees that the work inside `Do` is finished and visible to everyone who returned from `Do`.
- Such places can be checked with the race detector `go test -race` (it needs a C compiler which is absent in the checking environment: ⚠️ a run with `-race` was not performed here).

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| thousands of waiting goroutines (network, timers) | goroutines | a thread per connection |
| computation on all cores | default `GOMAXPROCS`, a worker pool | one thread |
| the result is needed in a certain order | channels or result indexes | the start order of goroutines |
| pass data to another goroutine | a channel, a mutex, `atomic`, `Once` | reading "just like that" |
| wait for a condition | a channel, `sync.Cond`, a context | a `for !flag {}` loop |

Comparison with analogues: The Go scheduler resembles the thread pool of [.NET](../../../csharp/modules/18-concurrency/overview.en.md) but goroutines are lighter than `Task` and a blocking call does not occupy a thread: the runtime hands the processor to another goroutine itself. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. Does starting goroutines in a `for i := range 5` loop guarantee the output order `0 1 2 3 4`?
2. What happens to the program without `wg.Wait()` at the end of `main`?
3. Is it safe to read a slice `data` right after starting a goroutine that fills it, without a channel or a lock?

<details>
<summary>Answers</summary>

1. No: the order is undefined, in the run in the text the result was `4 0 1 2 3`; the needed order is set with channels or by writing by index.
2. The program ends without waiting for the goroutines: when `main` returns all goroutines are killed and the output may be empty.
3. No: this is a data race and the result is undefined. A pass through a channel, a mutex, `atomic` or `Once` that creates a happens-before relation is needed.

</details>

## Summary

- Goroutines are multiplexed onto a small number of threads; `GOMAXPROCS` defaults to the number of available processors.
- The execution order of goroutines is undefined: it is imposed with channels, `WaitGroup` or results by index.
- The runtime preempts goroutines even if a loop calls no functions but one must not wait in a loop: channels are used.
- A write of one goroutine is visible to another only with a happens-before relation: a channel, a mutex, `atomic`, `Once`.
- Data is published immutable (through a channel or `atomic.Pointer`) and checked with the race detector `-race`.

**Next:** how to measure and speed up a program — profiling, benchmarks and tracing — in [module 17](../17-performance-and-profiling/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [09 · Goroutines and channels](../../modules/09-goroutines-and-channels/overview.en.md)
- [10 · Synchronization and context](../../modules/10-synchronization-and-context/overview.en.md)
- [15 · Memory and the garbage collector](../../modules/15-memory-and-gc/overview.en.md)
- [Concurrency in C#](../../../csharp/modules/18-concurrency/overview.en.md)

## Sources

- [The Go Memory Model](https://go.dev/ref/mem)
- [Data Race Detector](https://go.dev/doc/articles/race_detector)
- [runtime scheduler source](https://go.dev/src/runtime/proc.go)
- [runtime: environment variables](https://pkg.go.dev/runtime#hdr-Environment_Variables)
- [Container-aware GOMAXPROCS](https://go.dev/blog/container-aware-gomaxprocs)
- [sync/atomic](https://pkg.go.dev/sync/atomic)
