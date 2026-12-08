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
updated: 2026-12-08
---

# 16 · Scheduler and memory model: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Who runs goroutines, and how.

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
