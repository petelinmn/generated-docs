---
title: "16 · Scheduler and memory model: expert"
lang: en
track: golang
kind: module
doc: expert
slug: 16-scheduler-and-memory-model
part: 3
tags: [golang, scheduler, memory-model, concurrency, data-race]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 16 · Scheduler and memory model: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Scheduler internals and performance.

## The G-M-P model

- **G** is a goroutine: stack and state. **M** is an OS thread. **P** is a scheduler resource with a local queue of runnable Gs; an M needs a P to run Go code.
- Each P has a local queue and there is a global one; an idle P steals work from others.
- A blocking system call occupies its M; the P is handed to another thread so other goroutines keep running.
- Network I/O does not block a thread: the netpoller parks the goroutine.
- A goroutine running longer than about 10 ms is preempted.

A `GODEBUG=schedtrace=50` trace (here `GOMAXPROCS=2` with 100 busy goroutines):

```go
package main

import (
	"sync"
	"time"
)

func main() {
	var wg sync.WaitGroup
	for range 100 {
		wg.Go(func() {
			for start := time.Now(); time.Since(start) < 20*time.Millisecond; {
			}
		})
	}
	wg.Wait()
}
```

```console
$ go build -o app .
$ GOMAXPROCS=2 GODEBUG=schedtrace=50 ./app
SCHED 0ms: gomaxprocs=2 idleprocs=0 threads=6 spinningthreads=0 needspinning=1 idlethreads=2 runqueue=0 [ 46 0 ] schedticks=[ 1 5 ]
SCHED 50ms: gomaxprocs=2 idleprocs=0 threads=6 spinningthreads=0 needspinning=1 idlethreads=2 runqueue=5 [ 45 46 ] schedticks=[ 5 9 ]
SCHED 102ms: gomaxprocs=2 idleprocs=0 threads=6 spinningthreads=0 needspinning=1 idlethreads=2 runqueue=7 [ 42 43 ] schedticks=[ 8 13 ]
SCHED 153ms: gomaxprocs=2 idleprocs=0 threads=6 spinningthreads=0 needspinning=1 idlethreads=2 runqueue=11 [ 39 40 ] schedticks=[ 11 16 ]
SCHED 205ms: gomaxprocs=2 idleprocs=0 threads=6 spinningthreads=0 needspinning=1 idlethreads=2 runqueue=15 [ 35 36 ] schedticks=[ 15 20 ]
```

`idleprocs` are idle Ps, `threads` the threads, `runqueue` the global queue, and the brackets hold the local queues.

> ⚠️ Check: The internals follow the runtime sources; the preemption interval was not measured here.

## False sharing

Two goroutines write to different variables on the same cache line:

`main_test.go`:

```go
package main

import (
	"sync"
	"sync/atomic"
	"testing"
)

type Near struct{ a, b atomic.Int64 }

type Far struct {
	a atomic.Int64
	_ [120]byte // push b to another cache line
	b atomic.Int64
}

func hammer(a, b *atomic.Int64, n int) {
	var wg sync.WaitGroup
	for _, c := range []*atomic.Int64{a, b} {
		wg.Go(func() {
			for range n {
				c.Add(1)
			}
		})
	}
	wg.Wait()
}

func BenchmarkNear(b *testing.B) {
	var s Near
	hammer(&s.a, &s.b, b.N)
}

func BenchmarkFar(b *testing.B) {
	var s Far
	hammer(&s.a, &s.b, b.N)
}
```

```console
$ go test -bench=. -benchtime=20000000x
goos: windows
goarch: amd64
BenchmarkNear-12        20000000            21.12 ns/op
BenchmarkFar-12         20000000             5.013 ns/op
```

The numbers depend on the machine. Padding is worth it only where a benchmark shows a gain; usually it is better not to share mutable data at all.

## Levers

| Means | Purpose |
|---|---|
| `runtime.Gosched` | yield the processor |
| `runtime.LockOSThread` | pin a goroutine to a thread (needed by some C libraries and GUIs) |
| `debug.SetMaxThreads` | the thread limit (10000 by default) |
| `runtime.SetDefaultGOMAXPROCS` | restore the automatic value (Go 1.25) |
| `go tool trace` | a timeline of goroutines and processors |

The Go memory model gives race-free programs sequentially consistent behaviour. Go atomics are sequentially consistent — like Java `volatile`; the API offers no weaker modes.

> ⚠️ Check: Apart from `Gosched`, the tools in the table were not run here.

## Interview questions

<details><summary>1. What does `GOMAXPROCS` limit?</summary>

The number of Ps: goroutines running Go code at once.

→ [basics](basics.en.md#goroutines-and-processors)

</details>

<details><summary>2. Is goroutine start order guaranteed?</summary>

No.

→ [basics](basics.en.md#order-is-not-guaranteed)

</details>

<details><summary>3. Can an empty loop starve the others forever?</summary>

No, the runtime preempts asynchronously.

→ [basics](basics.en.md#preemption)

</details>

<details><summary>4. What does `wg.Wait` synchronize?</summary>

Everything before `Done` is visible after `Wait`.

→ [advanced](advanced.en.md#happens-before)

</details>

<details><summary>5. Why must the flag be atomic?</summary>

A plain flag is a race with no visibility guarantee.

→ [advanced](advanced.en.md#publishing-data)

</details>

<details><summary>6. What is a data race?</summary>

Unsynchronized access with at least one write.

→ [advanced](advanced.en.md#data-races)

</details>

<details><summary>7. What is a P?</summary>

A scheduler resource with a local queue.

→ [expert](expert.en.md#the-g-m-p-model)

</details>

<details><summary>8. What happens on a blocking system call?</summary>

The P is handed to another thread.

→ [expert](expert.en.md#the-g-m-p-model)

</details>

<details><summary>9. What is false sharing?</summary>

Different variables on one cache line.

→ [expert](expert.en.md#false-sharing)

</details>

<details><summary>10. Does `-race` find every race?</summary>

No, only those that happen during the run.

→ [expert](expert.en.md#levers)

</details>


## Related materials

- [Quiz](quiz.en.md)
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
