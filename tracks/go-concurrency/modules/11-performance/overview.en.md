---
title: "11 · Performance"
lang: en
track: go-concurrency
kind: module
doc: overview
slug: 11-performance
part: 3
levels: [1, 2, 3, 4]
tags: [go, performance, contention, sharding, false-sharing]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 11 · Performance

🌐 [Русский](overview.ru.md) · **English**

> More goroutines does not mean faster. Cores slow each other down when they write to the same memory. What speeds up is not a clever lock but the absence of sharing.

## In brief

The module is about measuring contention and reducing it.

## Key ideas

- A shared write turns a parallel program into a queue.
- First measure on several cores: `-cpu 1,8` and `RunParallel`.
- The order of actions: do not share → share less often → split into parts → clever structures.
- Reading scales if nobody writes nearby.
- The serial part limits the speedup with any number of cores.

## Minimal example

```go
package shop

import (
	"sync"
	"testing"
)

func BenchmarkOneLock(b *testing.B) {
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
```

```bash
go test -bench . -cpu 1,8 | grep Benchmark
```

```text
BenchmarkOneLock 	41210347	 31.73 ns/op
BenchmarkOneLock-8 	13388463	 148.3 ns/op
```

Eight cores perform one increment longer than one core.

## When to use it and when not

| Situation | Solution |
|---|---|
| a profile shows waiting for a mutex | the techniques of this module |
| the processor is busy with computing | the algorithm and memory: [Go performance](../../../golang/modules/17-performance-and-profiling/overview.en.md) |
| the time goes to a database or the network | queries and indexes |
| there are no measurements yet | a simple mutex |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | why cores hinder each other, measuring with `RunParallel` |
| [2. Advanced](advanced.en.md) | local counting, sharding, batches, reading without locks |
| [3. Expert](expert.en.md) | false sharing, Amdahl's law, the scheduler, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-concurrency 11-performance level 5` |
| 6. Tests | not created yet — `/learn go-concurrency 11-performance level 6` |

## Related materials

- [07 · Shared state](../07-shared-state/overview.en.md)
- [10 · Debugging](../10-debugging/overview.en.md)
- [Go: performance and profiling](../../../golang/modules/17-performance-and-profiling/overview.en.md)
- [Computer architecture](../../../computer-architecture/overview.en.md)
