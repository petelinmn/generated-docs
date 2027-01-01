---
title: "10 · Debugging: basics"
lang: en
track: go-concurrency
kind: module
doc: basics
slug: 10-debugging
part: 3
tags: [go, debugging, pprof, deadlock, execution-trace]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 10 · Debugging: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [the memory model](../09-memory-model-and-atomics/overview.en.md), [the goroutine lifecycle](../01-goroutine-lifecycle/overview.en.md) · **Time:** ~1 h

## What this module is about

At night the order service stopped answering. The process is alive, the processor is idle, the log is empty. A restart helps for a day. After the module the reader can:

- get the stacks of all goroutines of a working service;
- read them and find a circle of waiting;
- find a leak by a profile.

## The model: a walk around the office

Work has stopped. Instead of guessing, one walks around the rooms and asks everyone: "what are you waiting for?" Ann waits for a stamp from Bob, Bob waits for a signature from Ann. The reason is found in a minute. The stacks of goroutines are the answers of all employees at once.

```mermaid
flowchart LR
  S["sell holds orders"] -->|waits for| ST["stock"]
  R["report holds stock"] -->|waits for| O["orders"]
  ST -. "busy" .-> R
  O -. "busy" .-> S
```

## A partial deadlock

```go
package main

import (
	"os"
	"runtime/pprof"
	"sync"
	"time"
)

var orders, stock sync.Mutex

func sell() {
	orders.Lock()
	defer orders.Unlock()
	time.Sleep(10 * time.Millisecond) // makes the coincidence certain
	stock.Lock()
	defer stock.Unlock()
}

func report() {
	stock.Lock()
	defer stock.Unlock()
	time.Sleep(10 * time.Millisecond)
	orders.Lock()
	defer orders.Unlock()
}

func main() {
	done := make(chan struct{})
	var wg sync.WaitGroup
	wg.Go(sell)
	wg.Go(report)
	go func() { wg.Wait(); close(done) }()
	select {
	case <-done:
	case <-time.After(200 * time.Millisecond): // the service looks alive
		pprof.Lookup("goroutine").WriteTo(os.Stdout, 2)
	}
}
```

```bash
go run . | grep "^goroutine\|main\."
```

```text
goroutine 1 [running]:
main.main()
	/app/main.go:37 +0x...
goroutine 20 [sync.Mutex.Lock]:
main.sell()
	/app/main.go:16 +0x...
goroutine 21 [sync.Mutex.Lock]:
main.report()
	/app/main.go:24 +0x...
goroutine 22 [sync.WaitGroup.Wait]:
main.main.func1()
	/app/main.go:33 +0x...
created by main.main in goroutine 1
	/app/main.go:33 +0x...
```

How to read it:

- `grep` left the headers and the lines of our own code; the full stack also contains calls of `sync` and the runtime.
- In brackets is the **state**: two goroutines wait for a mutex.
- Below is the stack, the last call is at the top. The first line of your own code says where it stands.
- `sell` holds `orders` and waits for `stock`, `report` the other way round. A circle.

There was no message `all goroutines are asleep`: other goroutines were working. In a service this is almost always so.

## How to get the stacks of a service

```go
package main

import (
	"fmt"
	"io"
	"net/http"
	"net/http/httptest"
	_ "net/http/pprof" // registers /debug/pprof/ in http.DefaultServeMux
	"strings"
	"time"
)

func main() {
	lost := make(chan int)
	go func() { lost <- 1 }()
	lost = nil
	time.Sleep(10 * time.Millisecond)

	// in a service: go http.ListenAndServe("127.0.0.1:6060", nil)
	debug := httptest.NewServer(http.DefaultServeMux)
	defer debug.Close()
	for _, page := range []string{"goroutine?debug=1", "goroutineleak?debug=1"} {
		response, err := http.Get(debug.URL + "/debug/pprof/" + page)
		if err != nil {
			fmt.Println(err)
			return
		}
		text, _ := io.ReadAll(response.Body)
		response.Body.Close()
		first, _, _ := strings.Cut(string(text), "\n")
		fmt.Println(response.StatusCode, first)
	}
}
```

```text
200 goroutine profile: total 7
200 goroutineleak profile: total 1
```

The package `net/http/pprof` adds debugging pages. They are listened to **only at a local address or in an inner network**: stacks and profiles reveal the structure of the service.

```bash
curl 'http://127.0.0.1:6060/debug/pprof/goroutine?debug=2'      # the full stacks
curl 'http://127.0.0.1:6060/debug/pprof/goroutineleak?debug=1'  # leaked ones only
```

If there are no pages, on Linux the signal `SIGQUIT` (`kill -QUIT <pid>`) prints all stacks to the error stream and ends the process.

## A leak

The example from the overview: three shops answer into an unbuffered channel, one answer is read. The profile showed two goroutines in `askShop` at the line of sending. The fix is a buffer for all answers ([module 02](../02-channel-patterns/overview.en.md)).

`goroutineleak` runs a garbage collection and looks for goroutines waiting for a channel or a mutex that nobody can reach any more. Nobody will wake such a goroutine.

## When to use it

**Suitable:** hangs, slow answers with a free processor, growth of memory without a visible reason.

**Not suitable, take something else:**

- wrong data → the race detector and tests ([module 08](../08-testing-concurrency/overview.en.md));
- the error repeats at the developer's desk → the Delve debugger.

| | Stacks | `goroutineleak` | A trace |
|---|---|---|---|
| Answers | where they stand now | who will never wake up | what happened over a period |
| The price | a short stop | a garbage collection | 1–2% while working |
| The volume | text | text | megabytes per second |

## Try it yourself

<details>
<summary>In `basic` give the channel a buffer of 3. What does the profile show?</summary>


`goroutineleak profile: total 0`: all have sent and left.


</details>

<details>
<summary>In `stuck` lock `orders` first in `report`. What does the program print?</summary>


Nothing: both functions finish.


</details>

<details>
<summary>Remove the line `prices = nil` and read `prices` at the end of `main`. Does the answer change?</summary>


It may: while the channel is reachable from `main`, the goroutines are not considered leaked.


</details>

## Beginner mistakes

- ❌ Restarting at once → ✅ take the stacks first: after a restart the reason cannot be learned.
- ❌ Opening `/debug/pprof` to the outside → ✅ a local address.
- ❌ Reading only the top line of a stack → ✅ look for the first line of your own code.
- ❌ One snapshot → ✅ two with an interval: who stands in the same place.

## Summary

- Stacks are the first thing to take from a hung service.
- A circle of waiting is visible from the states and lines.
- Leaks are found by a separate profile.

**Next:** nothing has hung, but eight cores work no faster than one, in [module 11](../11-performance/overview.en.md).

## Related materials

- [01 · The goroutine lifecycle](../01-goroutine-lifecycle/overview.en.md)
- [08 · Testing concurrent code](../08-testing-concurrency/overview.en.md)
- [Go: performance and profiling](../../../golang/modules/17-performance-and-profiling/overview.en.md)
- [Go web: observability](../../../go-web/modules/12-observability/overview.en.md)

## Sources

- [runtime/pprof](https://pkg.go.dev/runtime/pprof)
- [net/http/pprof](https://pkg.go.dev/net/http/pprof)
- [Diagnostics](https://go.dev/doc/diagnostics)
