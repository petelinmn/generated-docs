---
title: "11 · Performance: expert"
lang: en
track: go-concurrency
kind: module
doc: expert
slug: 11-performance
part: 3
tags: [go, performance, contention, sharding, false-sharing]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 11 · Performance: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## False sharing

The goroutines have different counters, there is no shared data, and there is no speedup either:

```go
package shop

import (
	"sync/atomic"
	"testing"
)

type packed struct{ n atomic.Int64 }

type padded struct {
	n atomic.Int64
	_ [120]byte
}

var next atomic.Int64

func BenchmarkPacked(b *testing.B) {
	var counters [64]packed // eight counters in one cache line
	b.RunParallel(func(pb *testing.PB) {
		mine := &counters[next.Add(1)%64].n
		for pb.Next() {
			mine.Add(1)
		}
	})
}

func BenchmarkPadded(b *testing.B) {
	var counters [64]padded
	b.RunParallel(func(pb *testing.PB) {
		mine := &counters[next.Add(1)%64].n
		for pb.Next() {
			mine.Add(1)
		}
	})
}
```

```bash
go test -bench . -cpu 1,8 | grep Benchmark
```

```text
BenchmarkPacked     	82291512	        14.20 ns/op
BenchmarkPacked-8   	93646504	        12.43 ns/op
BenchmarkPadded     	82125967	        14.84 ns/op
BenchmarkPadded-8   	650698171	         1.654 ns/op
```

Eight neighboring counters of 8 bytes lie in one cache line. The cores take it away from each other although they write to different numbers. This is **false sharing**. Padding puts them into different lines. Here it is 128 bytes and not 64: processors load lines in pairs.

Padding spends memory, so it is needed only for data that different cores write often. A local variable on the stack of a goroutine does not have the problem.

## The limit of speedup

```go
package main

import "fmt"

func main() {
	for _, serial := range []float64{0.01, 0.05, 0.25} {
		fmt.Printf("serial part %2.0f%%:", serial*100)
		for _, cores := range []float64{2, 8, 64} {
			fmt.Printf("  %2.0f cores x%.1f", cores, 1/(serial+(1-serial)/cores))
		}
		fmt.Printf("  limit x%.0f\n", 1/serial)
	}
}
```

```text
serial part  1%:   2 cores x2.0   8 cores x7.5  64 cores x39.3  limit x100
serial part  5%:   2 cores x1.9   8 cores x5.9  64 cores x15.4  limit x20
serial part 25%:   2 cores x1.6   8 cores x2.9  64 cores x3.8  limit x4
```

Amdahl's law: speedup ≤ 1 / (s + (1 − s)/n), where s is the serial share and n is the number of cores. With a quarter of serial work 64 cores give less than four times. So reducing the serial part is more profitable than adding cores.

In practice it may be worse: the exchange of lines grows with the number of cores, and after some limit an addition slows down.

## The scheduler and threads

- `GOMAXPROCS` is the number of threads executing Go code at the same time. Since Go 1.25 it takes into account the processor limit of a container (cgroup) and updates itself.
- Every P has its own queue of goroutines; an emptied one steals half from a neighbor. The details are in the module [on the scheduler](../../../golang/modules/16-scheduler-and-memory-model/overview.en.md).
- A goroutine under a mutex may be preempted, and then everyone waits. Long computing under a lock is dangerous for this reason too.
- Network waiting does not occupy a thread, a system call and cgo do.

## Reference of techniques

| Technique | Helps against | The price |
|---|---|---|
| shorter under the lock | waiting | almost none |
| local counting | a shared write | the value is not immediate |
| batches | frequent transfers | a delay |
| a snapshot for reading | locks of readers | a copy at a write |
| sharding | one lock | operations over everything |
| padding | false sharing | memory |
| your own lock-free algorithm | rare cases | complexity and errors |

## Gotchas

- A measurement lacks the contention of the real program, or has too much of it. Trust the profile of the service.
- Series (`-count=10`) are compared with `benchstat`, not two numbers.
- The frequency of a processor changes with the number of busy cores: even ideal code may not get an eightfold speedup.
- In processors with different cores (fast and economical) the result depends on where a goroutine got.
- `sync.Pool` is already split by P inside: there is no need to shard it.

## Interview questions

<details>
<summary>Why is a program on eight cores slower than on one?</summary>


A shared write: the cache line is transferred, goroutines wait for the lock.


</details>

<details>
<summary>Why does an atomic counter not scale?</summary>


All cores write to one cache line, and the operations go in turn.


</details>

<details>
<summary>What is false sharing?</summary>


Independent data in one cache line.


</details>

<details>
<summary>When is `RWMutex` slower than `Mutex`?</summary>


Without contention and with frequent writes: counting readers costs more than one lock. With short reads on many cores it gains little: the counter of readers is shared.


</details>

<details>
<summary>How to choose the number of shards?</summary>


Several times more than the number of cores; check with a measurement and the `mutex` profile.


</details>

<details>
<summary>What does Amdahl's law say?</summary>


The serial share limits the speedup whatever the number of cores.


</details>

<details>
<summary>How to measure contention in a working service?</summary>


The sampled `mutex` profile and the metric `/sync/mutex/wait/total:seconds` of the `runtime/metrics` package.


</details>

<details>
<summary>How many goroutines to start for computing?</summary>


By the number of `GOMAXPROCS`, in pieces; more gives only switching.


</details>

<details>
<summary>A hot key: all demand is for one product. What to do?</summary>


Accumulate locally and join, split the counter itself into cells, cache the reading.


</details>

<details>
<summary>A container has a limit of 2 cores, the node has 64. What is `GOMAXPROCS`?</summary>


Since Go 1.25 about 2 automatically; before that 64, which led to throttling by the OS scheduler.


</details>

## Code review checklist

- A complication is confirmed by a measurement on several cores.
- There is no formatting, copying and input-output under a lock.
- Goroutines get pieces and not single elements.
- Frequently changed neighboring fields of different goroutines are put apart.
- Operations over all shards are not taken for an instant snapshot.
- There is a test of correctness and not only of speed.

## Related materials

- [07 · Shared state](../07-shared-state/overview.en.md)
- [10 · Debugging](../10-debugging/overview.en.md)
- [Go: performance and profiling](../../../golang/modules/17-performance-and-profiling/overview.en.md)
- [Computer architecture](../../../computer-architecture/overview.en.md)

## Sources

- [testing](https://pkg.go.dev/testing#hdr-Benchmarks)
- [runtime/metrics](https://pkg.go.dev/runtime/metrics)
- [Container-aware GOMAXPROCS](https://go.dev/blog/container-aware-gomaxprocs)
