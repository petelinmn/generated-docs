---
title: "11 · Performance: basics"
lang: en
track: go-concurrency
kind: module
doc: basics
slug: 11-performance
part: 3
tags: [go, performance, contention, sharding, false-sharing]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 11 · Performance: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [debugging](../10-debugging/overview.en.md), [the memory model](../09-memory-model-and-atomics/overview.en.md) · **Time:** ~1 h

## What this module is about

A counter of sales was moved from one core to eight, and a speedup of eight times was expected. It became slower. After the module the reader can:

- write a measurement for several cores;
- explain why a shared write is slow;
- choose the first remedy for contention.

## The model: one book for everyone

Eight sellers write sales into one book. The book is carried from desk to desk, and most of the time the sellers wait for it. If everyone keeps their own sheet and the sheets are added up in the evening, nobody waits for anybody.

The book is a **cache line**: 64 bytes of memory that a processor exchanges as a whole. To write, a core must take the line to itself, taking it away from the others. A transfer between cores takes tens of times longer than an addition.

```mermaid
flowchart LR
  subgraph shared ["A shared counter"]
    A1["core 1"] <--> L["one cache line"]
    A2["core 2"] <--> L
    A3["core 3"] <--> L
  end
  subgraph own ["An own counter"]
    B1["core 1"] --> S1["an own line"]
    B2["core 2"] --> S2["an own line"]
    S1 -.->|once| T["the sum"]
    S2 -.->|once| T
  end
```

## Measure

```go
package shop

import (
	"sync"
	"sync/atomic"
	"testing"
)

func BenchmarkMutex(b *testing.B) {
	var mu sync.Mutex
	sold := 0
	b.RunParallel(func(pb *testing.PB) {
		for pb.Next() {
			mu.Lock()
			sold++
			mu.Unlock()
		}
	})
}

func BenchmarkAtomic(b *testing.B) {
	var sold atomic.Int64
	b.RunParallel(func(pb *testing.PB) {
		for pb.Next() {
			sold.Add(1)
		}
	})
}

func BenchmarkLocal(b *testing.B) {
	var sold atomic.Int64
	b.RunParallel(func(pb *testing.PB) {
		mine := 0 // nobody else touches it
		for pb.Next() {
			mine++
		}
		sold.Add(int64(mine)) // once per goroutine
	})
}
```

```bash
go test -bench . -cpu 1,8 | grep Benchmark
```

```text
BenchmarkMutex      	40772641	        27.87 ns/op
BenchmarkMutex-8    	11846925	       112.3 ns/op
BenchmarkAtomic     	82669678	        13.45 ns/op
BenchmarkAtomic-8   	31224954	        36.60 ns/op
BenchmarkLocal      	1000000000	         0.7944 ns/op
BenchmarkLocal-8    	1000000000	         0.1278 ns/op
```

`b.RunParallel` runs the body in `GOMAXPROCS` goroutines and divides `b.N` repetitions among them. The number after the hyphen in the name is the number of cores. `ns/op` is the total time divided by the number of operations: with an ideal speedup on eight cores it must fall eight times.

- The **mutex** became several times slower on eight cores: waiting was added to the transfer of the line.
- The **atomic** counter did not speed up either. There is no lock, but the cache line is one.
- The **own** counter sped up almost eight times: nothing is shared.

The numbers depend on the processor and neighboring programs, the ratio is stable.

## What to do first

1. Move work out from under the lock ([module 07](../07-shared-state/overview.en.md)).
2. Count locally, join at the end or once per hundred operations.
3. Split the data into parts, in [advanced](advanced.en.md).

## When to use it

**Suitable:** counters and caches accessed thousands of times per millisecond, processing large arrays.

**Not suitable, take something else:**

- a hundred requests per second with a trip to a database → a simple mutex: its 100 ns are unnoticeable against 5 ms;
- a task shorter than a microsecond → do it in place without a goroutine.

| | A mutex | Atomic | Locally and a sum |
|---|---|---|---|
| Scales | no | no | yes |
| The exact value at once | yes | yes | only at the end |
| Complexity | low | low | medium |

## Try it yourself

<details>
<summary>Add `-cpu 1,2,4,8`. At which number of cores does the mutex slow down the most?</summary>


Usually already at two: the exchange of the line itself appears. Further it is worse but smoother.


</details>

<details>
<summary>Add work of a few microseconds between the locks. What changes?</summary>


Contention almost disappears: the probability of meeting at the mutex is small. That is why one measures with a real load.


</details>

<details>
<summary>In `BenchmarkLocal` add to the common counter at every thousandth operation. Does the speed suffer?</summary>


Almost not: the exchange of the line became a thousand times rarer.


</details>

## Beginner mistakes

- ❌ Measuring on one core → ✅ `-cpu 1,8`.
- ❌ Changing a mutex to an atomic and expecting scaling → ✅ remove the shared write.
- ❌ A goroutine per element of an array → ✅ a piece per core.
- ❌ Speeding up before measuring → ✅ the `mutex` profile first.

## Summary

- What is expensive is not the lock but the shared write.
- `RunParallel` with different `-cpu` shows the scaling.
- The best remedy is to share nothing.

**Next:** concurrency inside one process is done; the next step is several services: [microservices in Go](../../../go-microservices/overview.en.md).

## Related materials

- [07 · Shared state](../07-shared-state/overview.en.md)
- [10 · Debugging](../10-debugging/overview.en.md)
- [Go: performance and profiling](../../../golang/modules/17-performance-and-profiling/overview.en.md)
- [Computer architecture](../../../computer-architecture/overview.en.md)

## Sources

- [testing.B.RunParallel](https://pkg.go.dev/testing#B.RunParallel)
- [Diagnostics](https://go.dev/doc/diagnostics)
