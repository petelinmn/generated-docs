---
title: "17 · Performance and profiling: advanced"
lang: en
track: golang
kind: module
doc: advanced
slug: 17-performance-and-profiling
part: 3
tags: [golang, performance, benchmarking, profiling, pprof, pgo]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 17 · Performance and profiling: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Memory profiles, services and tracing.

## Heap profile

```go
package main

import (
	"os"
	"runtime"
	"runtime/pprof"
	"strings"
)

var keep []string

func load() {
	for range 2000 {
		keep = append(keep, strings.Repeat("x", 10_000))
	}
}

func main() {
	runtime.MemProfileRate = 1 // record every allocation (for a small demo only)
	load()
	runtime.GC()

	f, err := os.Create("mem.out")
	if err != nil {
		panic(err)
	}
	defer f.Close()
	if err := pprof.WriteHeapProfile(f); err != nil {
		panic(err)
	}
}
```

```console
$ go tool pprof -top -nodecount=5 -sample_index=inuse_space app mem.out
Type: inuse_space
Showing nodes accounting for 19.57MB, 99.86% of 19.60MB total
Showing top 5 nodes out of 7
      flat  flat%   sum%        cum   cum%
   19.53MB 99.66% 99.66%    19.53MB 99.66%  internal/bytealg.MakeNoZero
    0.04MB   0.2% 99.86%    19.57MB 99.86%  main.load (inline)
         0     0% 99.86%    19.57MB 99.86%  main.main
         0     0% 99.86%    19.57MB 99.86%  runtime.main
         0     0% 99.86%    19.53MB 99.66%  strings.(*Builder).Grow
```

The memory is allocated inside the standard library (`flat`); `cum` points to the culprit in your code, `main.load`.

| Index | Shows | Used for |
|---|---|---|
| `inuse_space` | live bytes | leaks and heap size |
| `inuse_objects` | live objects | marking cost |
| `alloc_space` | all bytes allocated | GC frequency |
| `alloc_objects` | all allocations | allocation count |

The heap profile is sampled: by default about one allocation per 512 KiB is recorded (`runtime.MemProfileRate`).

## Profiling a running service

```go
package main

import (
	"fmt"
	"io"
	"net/http"
	"net/http/httptest"
	"net/http/pprof"
	"strings"
)

func main() {
	// A separate mux for debugging, served on a private address only.
	debug := http.NewServeMux()
	debug.HandleFunc("/debug/pprof/", pprof.Index)
	debug.HandleFunc("/debug/pprof/profile", pprof.Profile)
	debug.HandleFunc("/debug/pprof/trace", pprof.Trace)

	server := httptest.NewServer(debug)
	defer server.Close()

	res, err := http.Get(server.URL + "/debug/pprof/goroutine?debug=1")
	if err != nil {
		panic(err)
	}
	defer res.Body.Close()
	body, _ := io.ReadAll(res.Body)
	first, _, _ := strings.Cut(string(body), "\n")
	fmt.Println(res.StatusCode, strings.HasPrefix(first, "goroutine profile: total"))
}
```

```text
200 true
```

Importing `_ "net/http/pprof"` registers the same endpoints on `DefaultServeMux`. Never expose them publicly: they reveal internals and let anyone load the service.

```console
go tool pprof http://localhost:6060/debug/pprof/profile?seconds=30
go tool pprof http://localhost:6060/debug/pprof/heap
```

> ⚠️ Check: The commands against a long-running service were not run here.

## Execution tracing

A CPU profile does not show waiting. The tracer records goroutine, processor and GC events over time:

```console
go test -trace=trace.out ./...
go tool trace trace.out
```

In code use `runtime/trace.Start` and `Stop`; `trace.FlightRecorder` (Go 1.25) keeps the last seconds in memory and saves them when something interesting happens. The `block` and `mutex` profiles show waiting on synchronization; enable them with `runtime.SetBlockProfileRate` and `SetMutexProfileFraction`.

> ⚠️ Check: Tracing and the blocking profiles were not run here.

## Related materials

- [Expert theory](expert.en.md)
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
