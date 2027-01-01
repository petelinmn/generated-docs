---
title: "10 · Debugging"
lang: en
track: go-concurrency
kind: module
doc: overview
slug: 10-debugging
part: 3
levels: [1, 2, 3, 4]
tags: [go, debugging, pprof, deadlock, execution-trace]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 10 · Debugging

🌐 [Русский](overview.ru.md) · **English**

> A hung service leaves no errors in the log. Where the goroutines stand is told by their stacks, profiles and the execution trace.

## In brief

The module is about finding leaks, deadlocks and places of waiting.

## Key ideas

- The stack of a goroutine shows what it waits for and who started it.
- The runtime itself notices only a complete deadlock; a partial one is searched for by stacks.
- The `goroutineleak` profile finds goroutines that nobody will ever wake.
- The `mutex` and `block` profiles show where the waiting time is lost.
- A trace answers the question "what was happening at this moment".

## Minimal example

```go
package main

import (
	"os"
	"runtime/pprof"
	"time"
)

func askShop(prices chan<- int) { prices <- 100 }

func main() {
	prices := make(chan int)
	for range 3 {
		go askShop(prices)
	}
	<-prices // only one answer is read
	time.Sleep(10 * time.Millisecond)
	prices = nil
	pprof.Lookup("goroutineleak").WriteTo(os.Stdout, 1)
}
```

```bash
go run .
```

```text
goroutineleak profile: total 2
2 @ ...
#	...main.askShop+0x1d	/app/main.go:9
```

## When to use it and when not

| Sign | Tool |
|---|---|
| the number of goroutines and memory grow | `goroutineleak`, `goroutine` |
| requests do not end | the stacks of all goroutines |
| the processor is free and the answer is slow | `block`, `mutex`, a trace |
| the processor is busy | the CPU profile: [Go performance](../../../golang/modules/17-performance-and-profiling/overview.en.md) |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | goroutine stacks, deadlocks, the leak profile |
| [2. Advanced](advanced.en.md) | lock profiles, labels, execution tracing, the flight recorder |
| [3. Expert](expert.en.md) | reference of states and profiles, the order of a search, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-concurrency 10-debugging level 5` |
| 6. Tests | not created yet — `/learn go-concurrency 10-debugging level 6` |

## Related materials

- [01 · The goroutine lifecycle](../01-goroutine-lifecycle/overview.en.md)
- [08 · Testing concurrent code](../08-testing-concurrency/overview.en.md)
- [Go: performance and profiling](../../../golang/modules/17-performance-and-profiling/overview.en.md)
- [Go web: observability](../../../go-web/modules/12-observability/overview.en.md)
