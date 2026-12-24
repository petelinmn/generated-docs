---
title: "17 · Performance and profiling: basics"
lang: en
track: golang
kind: module
doc: basics
slug: 17-performance-and-profiling
part: 3
tags: [golang, performance, benchmarking, profiling, pprof, pgo]
versions: "Go 1.27"
status: draft
updated: 2026-12-24
---

# 17 · Performance and profiling: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

In [module 15](../15-memory-and-gc/basics.en.md) allocations were counted by hand and in [module 07](../07-testing/basics.en.md) a benchmark was only mentioned. The goal now is to find what exactly slows a program down without guessing. The module shows the working cycle of optimization: measure, look at the profile, fix, measure again. By the end of the module the reader can:

- write benchmarks with `b.Loop()` and read `ns/op`, `B/op`, `allocs/op`;
- compare results for different input sizes;
- take a CPU profile through `pprof` and read `flat` and `cum`;
- check a fix with a repeated benchmark.

## The model: a doctor and not a fortune teller

**Profiling** is measuring where a program spends time or memory. An analogy: before treating, a doctor runs tests and does not guess. A **benchmark** answers "how much does this operation cost" and a **profile** answers "where inside it does the time go". The **CPU profiler (`pprof`)** records the call stack several times a second; the places where it is caught most often are the hot ones. In a report `flat` is time in the function itself and `cum` is together with its callees. The rule: optimize what the profile showed and check at once with a benchmark.

```mermaid
flowchart LR
  B["benchmark: ns/op, allocs/op"] --> P["CPU profile: where is the time?"]
  P --> F["fix the hot spot"]
  F --> B2["benchmark again: faster?"]
  B2 -->|"no"| P
```

## Benchmarks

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

`b.Loop()` picks the iteration count itself and keeps the compiler from discarding the measured call. Compare not only `ns/op` but `B/op` and `allocs/op`, and always at several sizes: the advantage of `strings.Builder` grows with `n`.

A single run is noisy. For a before/after comparison run many times and process with `benchstat`:

```console
go test -run=^$ -bench=. -count=10 > old.txt
go test -run=^$ -bench=. -count=10 > new.txt
benchstat old.txt new.txt
```

> ⚠️ Check: `benchstat` was not run here.

## CPU profile

```go
package main

import (
	"fmt"
	"os"
	"regexp"
	"runtime/pprof"
	"strconv"
)

// compileEveryTime is the deliberate mistake the profile should reveal.
func compileEveryTime(s string) bool {
	return regexp.MustCompile(`^\d+-\d+$`).MatchString(s)
}

func main() {
	f, err := os.Create("cpu.out")
	if err != nil {
		panic(err)
	}
	defer f.Close()
	if err := pprof.StartCPUProfile(f); err != nil {
		panic(err)
	}
	defer pprof.StopCPUProfile()

	count := 0
	for i := range 200_000 {
		if compileEveryTime(strconv.Itoa(i) + "-1") {
			count++
		}
	}
	fmt.Println(count)
}
```

```console
$ go tool pprof -top -cum -nodecount=10 app cpu.out
Type: cpu
Duration: 540.40ms, Total samples = 710ms (131.38%)
Showing nodes accounting for 40ms, 5.63% of 710ms total
Showing top 10 nodes out of 151
      flat  flat%   sum%        cum   cum%
         0     0%     0%      430ms 60.56%  main.compileEveryTime
         0     0%     0%      430ms 60.56%  main.main
         0     0%     0%      430ms 60.56%  runtime.main
         0     0%     0%      410ms 57.75%  regexp.Compile (inline)
         0     0%     0%      410ms 57.75%  regexp.MustCompile
         0     0%     0%      410ms 57.75%  regexp.compile
         0     0%     0%      270ms 38.03%  runtime.systemstack
      30ms  4.23%  4.23%      220ms 30.99%  runtime.mallocgc
         0     0%  4.23%      170ms 23.94%  regexp/syntax.Parse (inline)
      10ms  1.41%  5.63%      170ms 23.94%  regexp/syntax.parse
```

`flat` is time in the function itself, `cum` includes its callees. Here half of all samples are under `regexp.MustCompile`, and much of the rest is the runtime dealing with the memory it allocates. A benchmark profile comes from `go test -cpuprofile=cpu.out`, and `go tool pprof -http=localhost:0` opens an interactive view with a flame graph.

## Checking the fix

`match_test.go`:

```go
package match

import (
	"regexp"
	"testing"
)

var pattern = regexp.MustCompile(`^\d+-\d+$`) // compiled once

func BenchmarkEveryTime(b *testing.B) {
	for b.Loop() {
		regexp.MustCompile(`^\d+-\d+$`).MatchString("123-1")
	}
}

func BenchmarkOnce(b *testing.B) {
	for b.Loop() {
		pattern.MatchString("123-1")
	}
}
```

```console
$ go test -bench=. -benchmem
goos: windows
goarch: amd64
BenchmarkEveryTime-12          485697          2991 ns/op        4018 B/op          45 allocs/op
BenchmarkOnce-12             13483752            83.13 ns/op           0 B/op           0 allocs/op
```

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| compare two variants of a function | a `b.Loop()` benchmark and `-benchmem` | manual time measurement |
| understand where a running program is slow | a `pprof` CPU profile | optimizing by guess |
| too much memory is allocated | a memory profile `-memprofile` | `allocs/op` alone |
| make sure the difference is not noise | `-count=10` and `benchstat` | a single run |
| a doubtful speed-up complicates code | keep the simple code | optimization without measuring |

Comparison with analogues: The built-in `testing` and `pprof` replace third-party profilers from [C#](../../../csharp/modules/19-performance/overview.en.md) and [Python](../../../python/modules/18-performance/overview.en.md): nothing has to be installed and a profile is taken from a test or from code. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. Why must `strings.Builder` and `+=` be compared for several sizes and not one?
2. How does `flat` differ from `cum` in a `pprof -top` report?
3. How to get a CPU profile of a benchmark?

<details>
<summary>Answers</summary>

1. The gain of `Builder` grows with size: at `n=10` the difference is 2.4 times in time and at `n=1000` 16 times (181 against 74 ns and 326 against 21 µs); one size cannot show this and on small inputs the gain may not be worth the complication.
2. `flat` is time in the function itself and `cum` is time with all functions it called; that is why `main.main` has a large `cum` and zero `flat` and the cause is looked for in rows with a large `flat` or along the `cum` branch.
3. `go test -run '^$' -bench . -cpuprofile cpu.out`: the test creates the file `cpu.out` and leaves the test executable which is passed to `go tool pprof -top <test-file> cpu.out`.

</details>

## Summary

- A `b.Loop()` benchmark chooses the number of repetitions itself; `ns/op`, `B/op`, `allocs/op` are read at several input sizes.
- A single run is noisy: for a before/after comparison run many times (`-count=10`) and process with `benchstat`.
- `pprof` shows hot spots: `flat` is the function itself and `cum` is with callees.
- A typical find is extra work in a loop (here `regexp.MustCompile` on every iteration): moving it out of the loop sped the operation up 36 times (2991 against 83 ns).
- The optimization cycle: measure, profile, fix, measure again.

**Next:** how to look under the hood: reflection, the `unsafe` package and code generation — in [module 18](../18-reflection-unsafe-and-codegen/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [07 · Testing](../../modules/07-testing/overview.en.md)
- [15 · Memory and the garbage collector](../../modules/15-memory-and-gc/overview.en.md)
- [16 · Scheduler and memory model](../../modules/16-scheduler-and-memory-model/overview.en.md)
- [Performance in .NET](../../../csharp/modules/19-performance/overview.en.md)
- [Python performance](../../../python/modules/18-performance/overview.en.md)

## Sources

- [Profiling Go programs](https://go.dev/blog/pprof)
- [Diagnostics](https://go.dev/doc/diagnostics)
- [testing: benchmarks](https://pkg.go.dev/testing#hdr-Benchmarks)
- [net/http/pprof](https://pkg.go.dev/net/http/pprof)
- [Profile-guided optimization](https://go.dev/doc/pgo)
- [Execution tracer](https://go.dev/blog/execution-traces-2024)
