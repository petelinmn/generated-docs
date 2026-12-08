---
title: "15 · Memory and the garbage collector: expert"
lang: en
track: golang
kind: module
doc: expert
slug: 15-memory-and-gc
part: 3
tags: [golang, memory, garbage-collector, escape-analysis, allocation]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 15 · Memory and the garbage collector: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Inside the collector and the allocator.

## How the collector works

- A tracing, concurrent mark-sweep collector; not generational, and it does not move heap objects.
- It runs alongside the program; stop-the-world pauses are short, at the start and end of marking.
- A write barrier keeps it correct while the program changes pointers during marking.
- A fast-allocating goroutine helps mark (mark assist), which shows up as latency.
- Objects without pointers are not scanned.
- Since Go 1.26 the Green Tea collector is the default: it scans memory page by page rather than object by object; its authors report 10–40% less GC CPU cost across their benchmarks. Opt out with `GOEXPERIMENT=nogreenteagc` at build time.

A `GODEBUG=gctrace=1` line:

`main.go`:

```go
package main

import (
	"runtime"
	"time"
)

func main() {
	runtime.GC()
	time.Sleep(100 * time.Millisecond) // let the trace line be printed
}
```

```console
$ go run .
gc 1 @0.000s 12%: 0+0.50+0 ms clock, 0+0/1.5/0.50+0 ms cpu, 0->0->0 MB, 4 MB goal, 0 MB stacks, 0 MB globals, 12 P (forced)
```

It holds the cycle number, time since start, share of CPU spent in GC, phase durations, heap size before, after and live, the goal and the number of processors.

## Allocator and stacks

- Small objects are rounded up to size classes; each processor (P) has its own cache, so most allocations take no shared lock. Large ones (over 32 KiB) come straight from the heap in pages.
- Go 1.27 added specialized allocation paths for objects under 80 bytes.
- A goroutine stack starts small (2 KiB minimum) and grows by copying into a larger block, updating pointers into it.
- Field order affects struct size because of alignment; pointers first shorten the scanned region.

> ⚠️ Check: The allocator description follows the sources and release notes; it was not measured here.

## Weak pointers and cleanups

```go
package main

import (
	"fmt"
	"runtime"
	"weak"
)

type Image struct{ data [1 << 20]byte }

func main() {
	img := new(Image)
	ref := weak.Make(img) // does not keep the object alive

	cleaned := make(chan string)
	runtime.AddCleanup(img, func(name string) { cleaned <- name }, "image released")

	img.data[0] = 1
	fmt.Println("alive:", ref.Value() != nil)

	img = nil
	runtime.GC()
	fmt.Println("alive:", ref.Value() != nil)
	fmt.Println(<-cleaned)
}
```

```text
alive: true
alive: false
image released
```

`weak.Pointer` suits caches and canonicalization (`unique.Make` does the latter ready-made). `runtime.AddCleanup` replaces `SetFinalizer`: it does not extend the object's life. Neither guarantees when a resource is released: close files and connections explicitly.

## Interview questions

<details><summary>1. What decides where a value lives?</summary>

The compiler's escape analysis.

→ [basics](basics.en.md#stack-and-heap)

</details>

<details><summary>2. Does `new` always mean the heap?</summary>

No.

→ [basics](basics.en.md#stack-and-heap)

</details>

<details><summary>3. How to cut allocations with `append`?</summary>

Give a capacity with `make`.

→ [basics](basics.en.md#counting-allocations)

</details>

<details><summary>4. What does a higher `GOGC` give?</summary>

Rarer collections, more memory.

→ [advanced](advanced.en.md#gogc)

</details>

<details><summary>5. Is `GOMEMLIMIT` hard?</summary>

No, soft.

→ [advanced](advanced.en.md#gomemlimit)

</details>

<details><summary>6. Why does a small subslice hold a lot?</summary>

It references the whole array.

→ [advanced](advanced.en.md#retained-memory)

</details>

<details><summary>7. Is `sync.Pool` a cache?</summary>

No, the GC empties it.

→ [advanced](advanced.en.md#syncpool)

</details>

<details><summary>8. Does the GC move heap objects?</summary>

No.

→ [expert](expert.en.md#how-the-collector-works)

</details>

<details><summary>9. How does a goroutine stack grow?</summary>

By copying into a larger block.

→ [expert](expert.en.md#allocator-and-stacks)

</details>

<details><summary>10. When does an `AddCleanup` function run?</summary>

At an unspecified time after the object is unreachable, if at all.

→ [expert](expert.en.md#weak-pointers-and-cleanups)

</details>


## Related materials

- [Quiz](quiz.en.md)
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
