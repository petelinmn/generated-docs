---
title: "15 · Memory and the garbage collector: basics"
lang: en
track: golang
kind: module
doc: basics
slug: 15-memory-and-gc
part: 3
tags: [golang, memory, garbage-collector, escape-analysis, allocation]
versions: "Go 1.27"
status: draft
updated: 2026-12-24
---

# 15 · Memory and the garbage collector: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

The service from [module 14](../14-logging-and-configuration/basics.en.md) runs for a long time and the question "where does the memory go" becomes practical. In Go memory is freed by the garbage collector but how many allocations the program makes depends on the code. The module explains where values live, how to count allocations and how the collector works. By the end of the module the reader can:

- tell the stack from the heap and read the output of `-gcflags=-m` (escape analysis);
- count allocations with `testing.AllocsPerRun`;
- reduce allocations: capacity up front, `strings.Builder`, fewer values in `any`;
- tune `GOGC` and `GOMEMLIMIT` and understand why held references leak.

## The model: a desk and a warehouse

The **stack** is a function's desk: values are put on entry and vanish on exit, it is cheap and does not load the collector. The **heap** is a warehouse: values live as long as someone references them; they are freed by the **garbage collector (GC)** that periodically finds unreachable objects. What goes where is decided by the compiler: **escape analysis** checks whether a value can outlive the function; if it can the value "escapes" to the heap. `new` and `&` by themselves do not mean the heap. The fewer heap allocations the less often the collector runs.

```mermaid
flowchart LR
  F["function call"] -->|"value does not outlive it"| S["stack: freed on return"]
  F -->|"value escapes (returned pointer, any, closure)"| H["heap"]
  H -->|"unreachable"| GC["GC cycle frees it"]
  H -->|"still referenced"| L["stays: leak if forgotten"]
```

## Stack and heap

Every goroutine has its own stack: memory on it is released when the function returns and costs the collector nothing. A value goes to the heap when the compiler cannot prove it does not outlive the function. `new` and `&` by themselves do not mean the heap.

`main.go`:

```go
package main

import "fmt"

type Point struct{ X, Y int }

func byValue() Point { return Point{1, 2} }

func byPointer() *Point { return &Point{3, 4} }

func local() int {
	p := &Point{5, 6} // a pointer that never leaves the function
	return p.X
}

func main() {
	v := byValue()
	p := byPointer()
	fmt.Println(v.X, p.X, local())
}
```

```console
$ go build "-gcflags=-m -l" .
./main.go:9:34: &Point{...} escapes to heap
./main.go:12:7: &Point{...} does not escape
./main.go:19:13: ... argument does not escape
./main.go:19:15: v.X escapes to heap
./main.go:19:20: p.X escapes to heap
./main.go:19:29: local() escapes to heap
```

The `-l` flag disables inlining to keep the output short. `byPointer` escapes to the heap, `local` does not. The `fmt.Println` arguments escape too: the function takes `any`.

## Counting allocations

```go
package main

import (
	"fmt"
	"slices"
	"strings"
	"testing"
)

var (
	sinkSlice []int
	sinkText  string
	sinkAny   any
)

func grow(n int, prealloc bool) {
	var s []int
	if prealloc {
		s = make([]int, 0, n)
	}
	for i := range n {
		s = append(s, i)
	}
	sinkSlice = s
}

func main() {
	allocs := func(name string, f func()) { fmt.Printf("%-16s %v\n", name, testing.AllocsPerRun(100, f)) }
	words := slices.Repeat([]string{"go"}, 100)
	n := 1000

	allocs("append", func() { grow(1000, false) })
	allocs("preallocated", func() { grow(1000, true) })
	allocs("s += w", func() {
		s := ""
		for _, w := range words {
			s += w
		}
		sinkText = s
	})
	allocs("strings.Builder", func() {
		var b strings.Builder
		b.Grow(200)
		for _, w := range words {
			b.WriteString(w)
		}
		sinkText = b.String()
	})
	allocs("int to any", func() { n++; sinkAny = n })
}
```

```text
append           12
preallocated     1
s += w           99
strings.Builder  1
int to any       1
```

The main techniques: give a capacity up front, build strings with `strings.Builder`, avoid creating interface values in hot loops. Optimize what the profile shows, not everything.

## A scenario: the garbage collector and references

The garbage collector frees only unreachable memory. The program allocates 50 MiB, shows the heap growing, drops the only reference and checks that the memory came back. Then it reads the settings of `GOGC` and the memory limit.

```go
package main

import (
	"fmt"
	"runtime"
	"runtime/debug"
)

func heapMB() uint64 {
	var m runtime.MemStats
	runtime.ReadMemStats(&m)
	return m.HeapAlloc >> 20
}

func main() {
	runtime.GC()
	before := heapMB()

	data := make([][]byte, 0, 50)
	for range 50 {
		data = append(data, make([]byte, 1<<20)) // 50 MiB in total
	}
	held := heapMB()
	fmt.Println("holding data: at least 50 MiB more:", held >= before+50)

	var stats debug.GCStats
	debug.ReadGCStats(&stats)
	gcBefore := stats.NumGC

	data = nil // drop the only reference
	runtime.GC()
	freed := heapMB()
	debug.ReadGCStats(&stats)
	fmt.Println("after dropping the reference: heap is small again:", freed < before+5)
	fmt.Println("a collection ran:", stats.NumGC > gcBefore)

	old := debug.SetGCPercent(50) // collect more often: a smaller heap, more CPU
	fmt.Println("default GOGC:", old)
	fmt.Println("memory limit unset:", debug.SetMemoryLimit(-1) > 1<<60)
	runtime.KeepAlive(data)
}
```

```text
holding data: at least 50 MiB more: true
after dropping the reference: heap is small again: true
a collection ran: true
default GOGC: 100
memory limit unset: true
```

### Walkthrough

- `HeapAlloc` is live heap memory. While the slice `data` references fifty blocks of 1 MiB the heap grew by at least 50 MiB.
- After `data = nil` the blocks are unreachable and `runtime.GC()` frees them: the heap returned to its initial size and the cycle counter `NumGC` grew. If a reference is kept (for example in a global variable or a forgotten cache) the memory does not come back: leaks in Go are almost always held references.
- `GOGC=100` by default: the next cycle starts when the live heap doubles. `SetGCPercent(50)` collects more often and keeps the heap smaller at the price of CPU time.
- The soft limit `GOMEMLIMIT` (`SetMemoryLimit`) makes collections more frequent near the boundary; it is unset by default. In containers it is set a bit below the memory limit of the container.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a known slice size | `make([]T, 0, n)` | growth through `append` (several allocations) |
| building a string in a loop | `strings.Builder` with `Grow` | `s += x` (an allocation per iteration) |
| a hot loop with `fmt` and `any` | concrete types, `strconv` | values in `any` (an allocation) |
| a service in a container with a memory limit | `GOMEMLIMIT` a bit below the limit | no setting (an OOM kill) |
| finding what leaks | a heap profile ([module 17](../17-performance-and-profiling/basics.en.md)) | guessing |

Comparison with analogues: In [C#](../../../csharp/modules/12-memory-and-gc/overview.en.md) the split into value and reference types is set by the language and in Go the compiler decides by escape analysis. The Go collector does not compact the heap and is designed for low pauses and not maximal throughput. Container limits and their link with `GOMEMLIMIT` are in [Kubernetes](../../../kubernetes/modules/11-probes-and-resources/overview.en.md). More in the [advanced theory](advanced.en.md).

## Try it yourself

1. Does `p := &Point{5, 6}` go to the heap if the pointer does not leave the function?
2. Why did memory come back after `data = nil` only after `runtime.GC()`?
3. What happens to memory if slices are kept in a global map and never deleted?

<details>
<summary>Answers</summary>

1. No: the compiler shows `does not escape` and places the value on the stack; `&` alone does not mean the heap (in the section on the stack and the heap).
2. Freeing happens at the next collector cycle and not at the moment a reference is lost; `runtime.GC()` starts a cycle by force. In normal work a cycle starts by itself when the heap grows by the `GOGC` rule.
3. Memory grows without bound: the collector frees only what is unreachable and the map holds references; a leak in Go is held references and it is found with a heap profile.

</details>

## Summary

- Values live on the stack (cheap, freed on exit) or in the heap (freed by the collector); the compiler decides by escape analysis.
- `go build -gcflags=-m` shows what escapes to the heap; `new` and `&` by themselves do not mean the heap.
- Allocations are counted with `testing.AllocsPerRun`: capacity up front and `strings.Builder` cut them from dozens to one.
- The collector frees only what is unreachable: held references are the main cause of leaks.
- `GOGC` sets the frequency of cycles and `GOMEMLIMIT` a soft memory limit; optimize what the profile showed.

**Next:** how the Go scheduler spreads goroutines over threads and what the memory model guarantees — in [module 16](../16-scheduler-and-memory-model/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [02 · Slices, maps and strings](../../modules/02-slices-maps-strings/overview.en.md)
- [09 · Goroutines and channels](../../modules/09-goroutines-and-channels/overview.en.md)
- [Memory and GC in .NET](../../../csharp/modules/12-memory-and-gc/overview.en.md)
- [Kubernetes probes and resources](../../../kubernetes/modules/11-probes-and-resources/overview.en.md)

## Sources

- [A Guide to the Go Garbage Collector](https://go.dev/doc/gc-guide)
- [Green Tea GC](https://go.dev/blog/greenteagc)
- [runtime: environment variables](https://pkg.go.dev/runtime#hdr-Environment_Variables)
- [runtime/debug](https://pkg.go.dev/runtime/debug#SetMemoryLimit)
- [weak](https://pkg.go.dev/weak)
- [Go 1.26 release notes](https://go.dev/doc/go1.26)
