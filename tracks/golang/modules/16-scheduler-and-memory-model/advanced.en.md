---
title: "16 · Scheduler and memory model: advanced"
lang: en
track: golang
kind: module
doc: advanced
slug: 16-scheduler-and-memory-model
part: 3
tags: [golang, scheduler, memory-model, concurrency, data-race]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 16 · Scheduler and memory model: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). The memory model and races.

## Happens-before

A write is guaranteed visible to a read if it happens-before it. Within one goroutine the order is program order; between goroutines only synchronization operations create it:

| Earlier | Later |
|---|---|
| the `go` statement | the start of the new goroutine |
| a channel send | the completion of the matching receive |
| closing a channel | a receive that returns because of the close |
| a receive from an unbuffered channel | the completion of the matching send |
| `Unlock` | the next `Lock` |
| the function in `once.Do` | the return of any `Do` |
| an atomic write | an atomic read that observes it |

A goroutine exiting is by itself synchronized with nothing.

```go
package main

import (
	"fmt"
	"sync"
)

func main() {
	var (
		mu    sync.Mutex
		count int
		wg    sync.WaitGroup
	)
	for range 100 {
		wg.Go(func() {
			mu.Lock()
			defer mu.Unlock()
			count++
		})
	}
	wg.Wait() // everything the goroutines did happens before this returns
	fmt.Println(count)
}
```

```text
100
```

## Publishing data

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

With a plain `bool` instead of `atomic.Bool` this would be a race: the compiler may hoist the flag read out of the loop, and the reader may see the flag without the data.

```go
package main

import (
	"fmt"
	"sync"
	"sync/atomic"
)

type Once struct {
	done  atomic.Bool
	value string
	mu    sync.Mutex
}

// Get uses double-checked locking, which is correct only with an atomic flag.
func (o *Once) Get(load func() string) string {
	if !o.done.Load() {
		o.mu.Lock()
		defer o.mu.Unlock()
		if !o.done.Load() {
			o.value = load()
			o.done.Store(true) // after the value is written
		}
	}
	return o.value
}

func main() {
	var o Once
	var wg sync.WaitGroup
	var loads atomic.Int32
	for range 100 {
		wg.Go(func() {
			o.Get(func() string { loads.Add(1); return "value" })
		})
	}
	wg.Wait()
	fmt.Println(o.Get(nil), loads.Load())
}
```

```text
value 1
```

The ready-made `sync.Once`, `OnceFunc` and `OnceValue` beat a hand-written double check.

## Data races

A data race is concurrent access to the same memory where at least one access is a write and there is no happens-before. The consequences are more than a stale value: a race on an interface, slice, string or map can corrupt memory. The detector is run like this:

```console
go test -race ./...
go run -race .
```

It finds only races that actually occur during the run, and it slows the program considerably.

On the machine used to check this material the detector does not work:

```console
$ go run -race .
go: -race requires cgo; enable cgo by setting CGO_ENABLED=1
```

> ⚠️ Check: No race detector output was obtained here.

## Related materials

- [Expert theory](expert.en.md)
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
