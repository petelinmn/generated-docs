---
title: "09 · Goroutines and channels: basics"
lang: en
track: golang
kind: module
doc: basics
slug: 09-goroutines-and-channels
part: 2
tags: [golang, goroutines, channels, select, concurrency]
versions: "Go 1.27"
status: draft
updated: 2026-12-24
---

# 09 · Goroutines and channels: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

So far the program executed steps one after another. If many clients must be served at once or several external answers awaited the steps must go in parallel. In [module 08](../08-generics-and-iterators/basics.en.md) iterators were lazy and single-threaded; here code runs in several threads of execution. By the end of the module the reader can:

- start goroutines (`go f()`) and wait for them with `sync.WaitGroup`;
- pass data through channels, close them and read with `for range`;
- tell an unbuffered channel from a buffered one and apply `select`;
- recognize a deadlock and the rule "the sender closes".

## The model: a workshop with a conveyor belt

A **goroutine** is a function executing independently; starting one is cheap (thousands of goroutines are normal) and the Go runtime schedules them on a small number of operating-system threads. A **channel** is a typed pipe through which goroutines pass values. An analogy: a workshop where workers do not take tools from each other but pass blanks along a conveyor belt. An **unbuffered** channel is a belt without a reserve: the sender waits until the receiver takes the value. A **buffered** channel holds `cap` values without waiting. The motto: "do not share memory through shared variables, share it by passing through channels".

```mermaid
flowchart LR
  P["producer"] -->|"jobs"| W1["worker 1"]
  P -->|"jobs"| W2["worker 2"]
  P -->|"jobs"| W3["worker 3"]
  W1 -->|"results"| C["collector"]
  W2 -->|"results"| C
  W3 -->|"results"| C
```

## Goroutines and waiting

`go f()` runs a function concurrently. When `main` returns, the program ends along with every goroutine.

```go
package main

import (
	"fmt"
	"sync"
)

func main() {
	var wg sync.WaitGroup
	results := make([]int, 5) // each goroutine writes its own element

	for i := range 5 {
		wg.Go(func() { // Go 1.25+: Add, go and Done in one call
			results[i] = i * i
		})
	}
	wg.Wait()
	fmt.Println(results)
}
```

```text
[0 1 4 9 16]
```

## Channels

```go
package main

import (
	"fmt"
	"time"
)

func main() {
	messages := make(chan string) // unbuffered: send waits for a receiver
	go func() {
		defer close(messages)
		for _, m := range []string{"a", "b"} {
			messages <- m
			fmt.Println("delivered", m)
		}
	}()
	for m := range messages { // ends when the channel is closed
		time.Sleep(10 * time.Millisecond)
		fmt.Println("processed", m)
	}

	v, ok := <-messages // a closed channel yields the zero value at once
	fmt.Printf("%q %t\n", v, ok)
}
```

```text
delivered a
processed a
delivered b
processed b
"" false
```

## Buffering

A buffered channel accepts `cap` values without a receiver.

```go
package main

import "fmt"

func main() {
	ch := make(chan int, 2)
	ch <- 1
	ch <- 2
	fmt.Println(len(ch), cap(ch))

	select {
	case ch <- 3:
		fmt.Println("sent")
	default:
		fmt.Println("buffer full: would block")
	}
	close(ch)
	for v := range ch { // buffered values survive closing
		fmt.Println(v)
	}
}
```

```text
2 2
buffer full: would block
1
2
```

## Deadlock

```go
package main

import "fmt"

func main() {
	ch := make(chan int)
	ch <- 1 // nobody will ever receive
	fmt.Println(<-ch)
}
```

```text
fatal error: all goroutines are asleep - deadlock!
goroutine 1 [chan send]:
exit status 2
```

The runtime notices only when **all** goroutines are blocked. If even one is alive (an HTTP server, say), stuck ones go unnoticed.

## A scenario: a worker pool and a timeout

A typical scheme: one producer hands out jobs, several workers process them in parallel and results are collected in one place. At the end `select` waits for an answer for no longer than 50 ms.

```go
package main

import (
	"fmt"
	"slices"
	"sync"
	"time"
)

type result struct{ job, square int }

func main() {
	jobs := make(chan int)
	results := make(chan result)

	var wg sync.WaitGroup
	for range 3 { // three workers read from one channel
		wg.Go(func() {
			for j := range jobs {
				results <- result{j, j * j}
			}
		})
	}

	go func() { // the producer owns and closes jobs
		for j := 1; j <= 6; j++ {
			jobs <- j
		}
		close(jobs)
	}()

	go func() { // close results once every worker is done
		wg.Wait()
		close(results)
	}()

	var all []result
	for r := range results {
		all = append(all, r)
	}
	slices.SortFunc(all, func(a, b result) int { return a.job - b.job })
	fmt.Println(all)

	slow := make(chan int)
	select {
	case v := <-slow:
		fmt.Println("got", v)
	case <-time.After(50 * time.Millisecond):
		fmt.Println("timeout")
	}
}
```

```text
[{1 1} {2 4} {3 9} {4 16} {5 25} {6 36}]
timeout
```

### Walkthrough

- Three workers read from one channel `jobs`: each job goes to exactly one of them. Which worker takes which is not known in advance so results are sorted before printing: the order of arrival is undefined.
- A channel is closed by whoever writes into it: the producer closes `jobs` and the `for j := range jobs` loops of the workers end. The channel `results` is closed by a separate goroutine after `wg.Wait()` when all workers have finished; otherwise the main loop would wait forever (a deadlock).
- `select` picks a ready branch: nobody writes into `slow` so after 50 ms `time.After` fires and `timeout` is printed.
- Channels both pass data and synchronize goroutines: there are no shared variables without locks.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| many independent tasks (requests, files) | goroutines and `WaitGroup` | a sequential loop |
| passing results between stages | a channel | a shared variable without protection |
| limit the number of parallel jobs | a pool of N workers | a goroutine per job without a limit |
| wait for the first of several events | `select` with `time.After` or a context | a blocking read of one channel |
| protect shared state without passing data | `sync.Mutex` ([module 10](../10-synchronization-and-context/basics.en.md)) | a channel (excessive) |

Comparison with analogues: Goroutines are lighter than threads in [C#](../../../csharp/modules/18-concurrency/overview.en.md) and code without `async/await` looks like ordinary sequential code ([C# async/await](../../../csharp/modules/10-async-await/overview.en.md)). Unlike [asyncio](../../../python/modules/14-asyncio/overview.en.md) goroutines use all cores. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What happens if `ch := make(chan int); ch <- 1` is run in `main` without a receiver?
2. What does reading from a closed channel `v, ok := <-ch` give for a `chan string`?
3. What does `len(ch), cap(ch)` print for `make(chan int, 2)` after one send?

<details>
<summary>Answers</summary>

1. The program ends with `fatal error: all goroutines are asleep - deadlock!`: a send to an unbuffered channel waits for a receiver and there are no other goroutines (the output is in the section on deadlock).
2. `"" false`: a closed channel immediately yields the zero value and `ok` is `false`.
3. `1 2`: there is one value in the buffer with a capacity of 2; the send does not block.

</details>

## Summary

- `go f()` starts a goroutine; when `main` returns the program ends together with all goroutines.
- `sync.WaitGroup` (`wg.Go` in Go 1.25+) waits for a set of goroutines to finish.
- A channel passes values and synchronizes: a send to an unbuffered channel waits for a receiver and a buffered one holds `cap` values.
- The sender closes a channel; `for range` over a channel ends after closing and a read from a closed one gives the zero value and `false`.
- `select` picks a ready operation, does not block with `default` and sets a timeout with `time.After`; if all goroutines are blocked the runtime reports a deadlock.

**Next:** how to protect shared data and cancel work — `Mutex`, `Once`, atomic operations and `context` — in [module 10](../10-synchronization-and-context/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [07 · Testing](../../modules/07-testing/overview.en.md)
- [02 · Slices, maps and strings](../../modules/02-slices-maps-strings/overview.en.md)
- [C# async/await](../../../csharp/modules/10-async-await/overview.en.md)
- [C# concurrency](../../../csharp/modules/18-concurrency/overview.en.md)
- [Python asyncio](../../../python/modules/14-asyncio/overview.en.md)

## Sources

- [Go statements](https://go.dev/ref/spec#Go_statements)
- [Channel types](https://go.dev/ref/spec#Channel_types)
- [Select statements](https://go.dev/ref/spec#Select_statements)
- [Pipelines and cancellation](https://go.dev/blog/pipelines)
- [Share memory by communicating](https://go.dev/blog/codelab-share)
- [Go 1.27 release notes](https://go.dev/doc/go1.27)
