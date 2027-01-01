---
title: "17 · Performance and profiling"
lang: en
track: golang
kind: module
doc: overview
slug: 17-performance-and-profiling
part: 3
levels: [1, 2, 3, 4]
tags: [golang, performance, benchmarking, profiling, pprof, pgo]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# 17 · Performance and profiling

🌐 [Русский](overview.ru.md) · **English**

> Measure first, change second. Go ships everything needed: benchmarks in `go test`, `pprof` profiles, execution tracing and profile-guided optimization.

## In short

The benchmarks, CPU profile and heap profile were obtained by running Go 1.27 (windows/amd64, 12 threads). Numbers will differ on another machine.

## Key ideas

- A benchmark says how fast, a profile says where.
- Watch both time and allocations.
- Algorithm first, micro-optimizations later.
- Profile under realistic load.
- Measure again after the change.

## Minimal example

`join_test.go`:

```go
package join

import (
	"strconv"
	"strings"
	"testing"
)

func Concat(n int) string {
	s := ""
	for i := range n {
		s += strconv.Itoa(i)
	}
	return s
}

func Build(n int) string {
	var b strings.Builder
	for i := range n {
		b.WriteString(strconv.Itoa(i))
	}
	return b.String()
}

func BenchmarkJoin(b *testing.B) {
	for _, bench := range []struct {
		name string
		f    func(int) string
	}{{"concat", Concat}, {"builder", Build}} {
		for _, n := range []int{10, 1000} {
			b.Run(bench.name+"/"+strconv.Itoa(n), func(b *testing.B) {
				for b.Loop() {
					bench.f(n)
				}
			})
		}
	}
}
```

```console
$ go test -bench=. -benchmem
goos: windows
goarch: amd64
BenchmarkJoin/concat/10-12              6276012           181.4 ns/op          64 B/op           9 allocs/op
BenchmarkJoin/concat/1000-12               4300        326162 ns/op     1496911 B/op        1899 allocs/op
BenchmarkJoin/builder/10-12            17463231            74.23 ns/op          24 B/op           2 allocs/op
BenchmarkJoin/builder/1000-12             56019         20700 ns/op       11328 B/op         911 allocs/op
```

## When to use and when not

| Question | Tool |
|---|---|
| Which variant is faster? | a benchmark, `benchstat` |
| Where does CPU time go? | a CPU profile |
| What holds or allocates memory? | a heap profile |
| Why latency with an idle CPU? | the tracer, blocking profiles |
| Speed up without changing code? | PGO |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | measuring and benchmarks, pprof |
| [2. Advanced theory](advanced.en.md) | profiling a service, trace, PGO |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn golang 17-performance-and-profiling level 5` |
| 6. Tests | not created yet — `/learn golang 17-performance-and-profiling level 6` |

## Related materials

- [07 · Testing](../../modules/07-testing/overview.en.md)
- [15 · Memory and the garbage collector](../../modules/15-memory-and-gc/overview.en.md)
- [16 · Scheduler and memory model](../../modules/16-scheduler-and-memory-model/overview.en.md)
- [Performance in .NET](../../../csharp/modules/19-performance/overview.en.md)
- [Python performance](../../../python/modules/18-performance/overview.en.md)
- [Rust performance and memory](../../../rust/modules/19-performance-and-memory/overview.en.md)
- [11 · Performance and high availability (Kubernetes operators)](../../../kubernetes-operators/modules/11-performance-and-ha/overview.en.md)
- [11 · Performance (Go concurrency)](../../../go-concurrency/modules/11-performance/overview.en.md)
