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
updated: 2026-12-08
---

# 15 · Memory and the garbage collector: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Where values live and where allocations come from.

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
