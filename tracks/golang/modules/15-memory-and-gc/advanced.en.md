---
title: "15 · Memory and the garbage collector: advanced"
lang: en
track: golang
kind: module
doc: advanced
slug: 15-memory-and-gc
part: 3
tags: [golang, memory, garbage-collector, escape-analysis, allocation]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 15 · Memory and the garbage collector: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Controlling the collector, and leaks.

## GOGC

A collection starts when the heap grows to the target:

```text
Target heap memory = Live heap + (Live heap + GC roots) * GOGC / 100
```

The default is `GOGC=100`: roughly double the live data. The minimum target is 4 MiB.

```go
package main

import (
	"fmt"
	"runtime"
	"runtime/debug"
)

var sink []byte

func cycles(percent int) uint32 {
	debug.SetGCPercent(percent)
	runtime.GC()
	var before, after runtime.MemStats
	runtime.ReadMemStats(&before)
	for range 100_000 {
		sink = make([]byte, 4096) // garbage
	}
	runtime.ReadMemStats(&after)
	return after.NumGC - before.NumGC
}

func main() {
	low, def, high := cycles(25), cycles(100), cycles(400)
	fmt.Println("more cycles with a lower GOGC:", low > def && def > high)
	fmt.Println("with GOGC=off:", cycles(-1)-0)
}
```

```text
more cycles with a lower GOGC: true
with GOGC=off: 0
```

A higher `GOGC` means less time collecting but more memory. `GOGC=off` disables collection unless a memory limit applies.

## GOMEMLIMIT

```go
package main

import (
	"fmt"
	"math"
	"runtime"
	"runtime/debug"
)

var sink []byte

func allocate() (cycles uint32, heapMB uint64) {
	var before, after runtime.MemStats
	runtime.ReadMemStats(&before)
	for range 2000 {
		sink = make([]byte, 100<<10) // about 200 MB of garbage in total
	}
	runtime.ReadMemStats(&after)
	return after.NumGC - before.NumGC, after.HeapSys >> 20
}

func main() {
	debug.SetGCPercent(-1) // GOGC=off
	debug.SetMemoryLimit(50 << 20)
	cycles, heap := allocate()
	fmt.Println("limit 50 MB: collected:", cycles > 0, "heap under 100 MB:", heap < 100)

	debug.SetMemoryLimit(math.MaxInt64) // no limit
	runtime.GC()
	cycles, heap = allocate()
	fmt.Println("no limit:    collected:", cycles > 0, "heap over 150 MB:", heap > 150)
}
```

```text
limit 50 MB: collected: true heap under 100 MB: true
no limit:    collected: false heap over 150 MB: true
```

The limit is soft: it counts all runtime memory, and to avoid collecting endlessly the GC caps itself at roughly half of the CPU time — so the limit may be exceeded. In a container leave 5–10% headroom. Do not set it for programs whose environment you do not control (CLIs, desktop apps), and do not expect it to save a program that truly does not have enough memory.

## Retained memory

```go
package main

import (
	"bytes"
	"fmt"
	"runtime"
)

var kept []byte

func heapMB() uint64 {
	runtime.GC()
	var m runtime.MemStats
	runtime.ReadMemStats(&m)
	return m.HeapAlloc >> 20
}

func main() {
	big := make([]byte, 50<<20)
	kept = big[:10] // ten bytes keep all 50 MB alive
	big = nil
	fmt.Println("subslice:", heapMB(), "MB")

	kept = bytes.Clone(kept)
	fmt.Println("clone:   ", heapMB(), "MB")
}
```

```text
subslice: 50 MB
clone:    0 MB
```

A cleared map does not give back its table memory:

```go
package main

import (
	"fmt"
	"runtime"
)

func heapMB() uint64 {
	runtime.GC()
	var m runtime.MemStats
	runtime.ReadMemStats(&m)
	return m.HeapAlloc >> 20
}

func main() {
	m := map[int][64]byte{}
	for i := range 500_000 {
		m[i] = [64]byte{}
	}
	fmt.Println("full:   ", heapMB(), "MB")

	clear(m)
	fmt.Println("cleared:", heapMB(), "MB")
	runtime.KeepAlive(m) // otherwise m is already dead and gets collected

	m = nil
	fmt.Println("nil:    ", heapMB(), "MB", len(m))
}
```

```text
full:    80 MB
cleared: 80 MB
nil:     0 MB 0
```

Other common causes of growth: blocked goroutines, caches that grow forever, unclosed response bodies, a substring of a large text (`strings.Clone` breaks the link).

## sync.Pool

```go
package main

import (
	"bytes"
	"fmt"
	"sync"
)

var pool = sync.Pool{New: func() any { return new(bytes.Buffer) }}

func render(name string) string {
	b := pool.Get().(*bytes.Buffer)
	defer pool.Put(b)
	b.Reset() // a pooled object still holds the old data
	b.WriteString("hello, ")
	b.WriteString(name)
	return b.String() // copies, so reusing the buffer is safe
}

func main() {
	a := render("Ann")
	b := render("Bob")
	fmt.Println(a, "|", b)
}
```

```text
hello, Ann | hello, Bob
```

A pool reuses temporary objects between collections. The collector may empty it at any time, so it is neither a cache nor a connection pool. Store pointers.

## Related materials

- [Expert theory](expert.en.md)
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
