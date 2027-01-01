---
title: "10 · Debugging: expert"
lang: en
track: go-concurrency
kind: module
doc: expert
slug: 10-debugging
part: 3
tags: [go, debugging, pprof, deadlock, execution-trace]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 10 · Debugging: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## States in stacks

| State | What it means | Where to look for the reason |
|---|---|---|
| `running`, `runnable` | works or is ready | the CPU profile |
| `chan send`, `chan receive` | waits for the other side | who must read or write |
| `… (nil chan)` | a `nil` channel: forever | the initialization |
| `select` | no branch is ready | is there a `ctx.Done()` |
| `select (no cases)` | `select {}` | deliberate |
| `sync.Mutex.Lock`, `sync.RWMutex.RLock` | waits for a lock | who holds it |
| `sync.WaitGroup.Wait` | waits for a group | who did not call `Done` |
| `IO wait` | the network | the deadline of the connection |
| `syscall` | a system call, cgo | the disk, a C library |
| `sleep` | a timer | retries |
| `… (leaked)` | a leak is found | the `goroutineleak` profile |

With a long wait the minutes are written next to it: `[chan receive, 25 minutes]`. Such lines are the first suspects.

## Profiles

| Name | Contents | Turning on |
|---|---|---|
| `goroutine` | all stacks | always |
| `goroutineleak` | unreachable waiting ones | since Go 1.27, on request |
| `mutex` | who held a lock | `SetMutexProfileFraction` |
| `block` | who waited | `SetBlockProfileRate` |
| `profile` | the processor | on request, 100 times per second |
| `heap`, `allocs` | memory | always |
| `trace` | the sequence of events | on request |

## The order of a search

1. Is the processor busy? If yes, the CPU profile, if no, go on.
2. Does the number of goroutines grow? If yes, `goroutineleak`, then the grouping of `goroutine?debug=1`.
3. Two snapshots of stacks with an interval of 10 s: who has not moved.
4. For a mutex: whose stack goes through the code under this lock.
5. Nobody stands but it is slow: `mutex`, `block`, a trace.

## The limits of the leak profile

```go
package main

import (
	"fmt"
	"runtime"
	"runtime/pprof"
	"time"
)

var global = make(chan int) // reachable: somebody may still read it

func main() {
	local := make(chan int)
	go func() { local <- 1 }()
	go func() { global <- 1 }()
	local = nil
	time.Sleep(10 * time.Millisecond)
	leaks := pprof.Lookup("goroutineleak")
	leaks.WriteTo(nothing{}, 0) // the search runs when the profile is written
	fmt.Println("found", leaks.Count(), "of", runtime.NumGoroutine()-1)
}

type nothing struct{}

func (nothing) Write(p []byte) (int, error) { return len(p), nil }
```

```text
found 1 of 2
```

A channel in a global variable is reachable: formally someone may still read it, and the leak is not found. The same is with goroutines in `time.Sleep`, the network and endless loops. The absence of findings is not a proof, but every finding is right.

## Gotchas

- A stack says where a goroutine **waits** but not who holds the mutex: the owner is not recorded.
- `recover` does not save from a `fatal error`: a deadlock, a simultaneous write to a `map`.
- Taking all stacks stops the program for a short time; with hundreds of thousands of goroutines it is noticeable.
- The printing of addresses and line numbers depends on inlining: a call with `(...)` was inlined.
- `GOTRACEBACK=all` prints the stacks of all goroutines at a panic and not of one.

## Interview questions

<details>
<summary>A service has hung. The first actions?</summary>


Take the stacks of all goroutines and profiles, save them, then restart.


</details>

<details>
<summary>Why did Go not report a deadlock?</summary>


It notices only the case when all goroutines wait.


</details>

<details>
<summary>How does `mutex` differ from `block`?</summary>


The first points to the one who held the lock, the second to the place of waiting, including channels.


</details>

<details>
<summary>How to find a goroutine leak?</summary>


`goroutineleak`, the growth of `NumGoroutine`, a comparison of two `goroutine` profiles.


</details>

<details>
<summary>When is a trace needed and not a profile?</summary>


When the order of events matters: delays, idle cores, who woke whom.


</details>

<details>
<summary>The processor is at 10%, the answer takes 3 seconds. Where to look?</summary>


In waiting: the network, locks, the connection pool.


</details>

<details>
<summary>Why is opening `/debug/pprof` dangerous?</summary>


It reveals the code and parameters, and collecting profiles loads the service.


</details>

<details>
<summary>What is a flight recorder?</summary>


A ring buffer of a trace that is saved after an event.


</details>

<details>
<summary>What does `[select, 40 minutes]` mean?</summary>


For forty minutes the goroutine has been waiting with no ready branch; maybe there is no cancellation.


</details>

<details>
<summary>How to connect a goroutine with a request?</summary>


The labels of `pprof.Do`; descendants inherit them.


</details>

## Code review checklist

- The service has a debugging address closed from the outside.
- The number of goroutines is in the metrics.
- Waits have a deadline or cancellation.
- Long operations are marked with labels or trace regions.
- The collection of `block` and `mutex` is on with a reasonable frequency.

## Related materials

- [01 · The goroutine lifecycle](../01-goroutine-lifecycle/overview.en.md)
- [08 · Testing concurrent code](../08-testing-concurrency/overview.en.md)
- [Go: performance and profiling](../../../golang/modules/17-performance-and-profiling/overview.en.md)
- [Go web: observability](../../../go-web/modules/12-observability/overview.en.md)

## Sources

- [Diagnostics](https://go.dev/doc/diagnostics)
- [runtime/pprof](https://pkg.go.dev/runtime/pprof)
- [runtime: environment variables](https://pkg.go.dev/runtime#hdr-Environment_Variables)
- [Go 1.27 Release Notes](https://go.dev/doc/go1.27)
