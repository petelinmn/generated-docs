---
title: "15 · Memory and the garbage collector"
lang: en
track: golang
kind: module
doc: overview
slug: 15-memory-and-gc
part: 3
levels: [1, 2, 3, 4]
tags: [golang, memory, garbage-collector, escape-analysis, allocation]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# 15 · Memory and the garbage collector

🌐 [Русский](overview.ru.md) · **English**

> Go frees memory with a garbage collector, but the number of allocations depends on your code: the compiler decides whether a value lives on the stack or on the heap.

## In short

Escape analysis, allocation counts, the effect of `GOGC` and `GOMEMLIMIT`, memory retention and weak pointers were checked by running Go 1.27.

## Key ideas

- The stack is cheap; the heap costs the collector work.
- `-gcflags=-m` shows what escapes to the heap.
- `GOGC` trades CPU time for memory.
- `GOMEMLIMIT` is a soft limit.
- A leak is a reference that should not be alive.

## Minimal example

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

## When to use and when not

| Situation | Action |
|---|---|
| Everything is fast enough | change nothing |
| Much time spent in GC | an allocation profile, then `GOGC` |
| A service in a container with a memory limit | `GOMEMLIMIT` slightly below it |
| Memory grows without end | heap and goroutine profiles |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | stack and heap, escape analysis, allocations |
| [2. Advanced theory](advanced.en.md) | GOGC, GOMEMLIMIT, leaks |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn golang 15-memory-and-gc level 5` |
| 6. Tests | not created yet — `/learn golang 15-memory-and-gc level 6` |

## Related materials

- [02 · Slices, maps and strings](../../modules/02-slices-maps-strings/overview.en.md)
- [09 · Goroutines and channels](../../modules/09-goroutines-and-channels/overview.en.md)
- [Memory and GC in .NET](../../../csharp/modules/12-memory-and-gc/overview.en.md)
- [Kubernetes probes and resources](../../../kubernetes/modules/11-probes-and-resources/overview.en.md)
- [Go scheduler and memory model](../16-scheduler-and-memory-model/overview.en.md)
- [Go performance and profiling](../17-performance-and-profiling/overview.en.md)
- [Rust smart pointers](../../../rust/modules/11-smart-pointers/overview.en.md)
- Theory: [runtime and garbage collection](../../../compilers/modules/09-runtime-and-gc/overview.en.md) — tri-color marking and barriers
