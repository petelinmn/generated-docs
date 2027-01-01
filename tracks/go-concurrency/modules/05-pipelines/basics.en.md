---
title: "05 · Pipelines: basics"
lang: en
track: go-concurrency
kind: module
doc: basics
slug: 05-pipelines
part: 2
tags: [go, pipeline, fan-out, fan-in]
versions: "Go 1.27, golang.org/x/sync"
status: draft
updated: 2027-01-01
---

# 05 · Pipelines: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [pools](../04-worker-pools/overview.en.md) · **Time:** ~1 h

## What this module is about

A file with a million orders must be read, parsed, enriched with data from the warehouse and written to a database. Reading everything into memory is impossible, and the warehouse answers slower than the disk. After the module the reader can:

- split processing into stages;
- speed up a slow stage without touching the others;
- stop the chain without leaking goroutines.

## The model: an assembly line

An order moves on a belt: one person packs, another sticks the address, a third one loads. All three are busy at the same time with different orders. If sticking the address is slower, more people are put there. When the first one has finished, they say "there will be no more", and this news goes along the belt.

```mermaid
flowchart LR
  R["reading"] -->|lines| P["parsing"]
  P -->|orders| E1["warehouse 1"]
  P --> E2["warehouse 2"]
  E1 --> M["merging"]
  E2 --> M
  M --> S["writing"]
```

## Stages and stopping

```go
package main

import (
	"context"
	"fmt"
	"strconv"
	"strings"
)

type Order struct {
	Product string
	Price   int
}

func send[T any](ctx context.Context, out chan<- T, value T) bool {
	select {
	case out <- value:
		return true
	case <-ctx.Done():
		return false
	}
}

func read(ctx context.Context, lines []string) <-chan string {
	out := make(chan string)
	go func() {
		defer close(out)
		for _, line := range lines {
			if !send(ctx, out, line) {
				return
			}
		}
	}()
	return out
}

func parse(ctx context.Context, in <-chan string) <-chan Order {
	out := make(chan Order)
	go func() {
		defer close(out)
		for line := range in {
			name, price, _ := strings.Cut(line, ";")
			value, err := strconv.Atoi(price)
			if err != nil {
				continue // a bad line is skipped here
			}
			if !send(ctx, out, Order{name, value}) {
				return
			}
		}
	}()
	return out
}

func main() {
	ctx, cancel := context.WithCancel(context.Background())
	defer cancel() // stops all stages if main leaves early
	total := 0
	for order := range parse(ctx, read(ctx, []string{"tea;250", "broken", "cup;700"})) {
		fmt.Println(order.Product, order.Price)
		total += order.Price
	}
	fmt.Println("total:", total)
}
```

```text
tea 250
cup 700
total: 950
```

- Every stage creates its output channel, starts a goroutine and closes the output **itself**.
- `read` finished → closed the channel → the `range` in `parse` ended → it closed its own → the loop in `main` ended.
- `send` writes or leaves on cancellation. Without it a stage whose reader has gone would wait forever.
- Only a few orders are in memory at once however many lines there are.

## Fan-out and fan-in

A slow stage is started several times over **one** input channel: every value goes to one of them. This is **fan-out**. The outputs are collected into one: **fan-in**.

```go
package main

import (
	"fmt"
	"slices"
	"sync"
	"time"
)

func enrich(in <-chan int) <-chan string {
	out := make(chan string)
	go func() {
		defer close(out)
		for id := range in {
			time.Sleep(10 * time.Millisecond) // the slow stage
			out <- fmt.Sprintf("order-%d", id)
		}
	}()
	return out
}

func merge[T any](inputs ...<-chan T) <-chan T {
	out := make(chan T)
	var wg sync.WaitGroup
	for _, in := range inputs {
		wg.Go(func() {
			for value := range in {
				out <- value
			}
		})
	}
	go func() {
		wg.Wait()
		close(out)
	}()
	return out
}

func main() {
	ids := make(chan int)
	go func() {
		defer close(ids)
		for id := range 8 {
			ids <- id
		}
	}()
	start := time.Now()
	var got []string
	for name := range merge(enrich(ids), enrich(ids), enrich(ids), enrich(ids)) {
		got = append(got, name)
	}
	fmt.Println(len(got), "orders, faster than 80 ms:", time.Since(start) < 60*time.Millisecond)
	slices.Sort(got) // the order of arrival is random
	fmt.Println(got)
}
```

```text
8 orders, faster than 80 ms: true
[order-0 order-1 order-2 order-3 order-4 order-5 order-6 order-7]
```

- Eight orders of 10 ms in four streams took about 20 ms.
- `merge` closes the common output after all inputs are exhausted.
- The order is lost: whoever was in time is first. How to keep it is in [advanced](advanced.en.md).

## When to use it

**Suitable:** streams and large files, stages with different resources (disk, network, processor), continuous processing of events.

**Not suitable, take something else:**

- every element is processed by one function → a pool;
- the stages take microseconds → an ordinary loop or [iterators](../../../golang/modules/08-generics-and-iterators/overview.en.md): passing through a channel costs more than the work;
- the stages must survive a restart → a [message broker](../../../kafka/overview.en.md) between them.

| | A pipeline on channels | A loop | `iter.Seq` iterators |
|---|---|---|---|
| Stages at the same time | yes | no | no |
| The price of a step | hundreds of nanoseconds | almost zero | almost zero |
| Stopping | a context | `break` | `break` |
| Memory | buffers | as needed | as needed |

## Try it yourself

<details>
<summary>In `stages` break the loop in `main` after the first order and remove `cancel`. What remains?</summary>


The goroutines `read` and `parse` waiting to send: a leak.


</details>

<details>
<summary>In `fan` leave one `enrich(ids)`. How long does the processing take?</summary>


About 80 ms: the whole stream goes through one goroutine.


</details>

<details>
<summary>Increase the number of goroutines of `read`. Will it be faster?</summary>


No: the speed is set by the slowest stage.


</details>

## Beginner mistakes

- ❌ A stage does not close its output → ✅ `defer close(out)`.
- ❌ Sending without a `select` with cancellation → ✅ a function like `send`.
- ❌ All stages have the same number of goroutines → ✅ add only to the slow one.
- ❌ Relying on the order after merging → ✅ a number in the data or a queue of tickets.

## Summary

- A stage reads, does one thing, writes and closes its output.
- Closing goes forward, cancellation goes to everyone through the context.
- The slowest stage is the one to speed up.

**Next:** orders come faster than they are processed, in [module 06](../06-backpressure/overview.en.md).

## Related materials

- [04 · Worker pools and bounded parallelism](../04-worker-pools/overview.en.md)
- [02 · Channel patterns](../02-channel-patterns/overview.en.md)
- [Go: generics and iterators](../../../golang/modules/08-generics-and-iterators/overview.en.md)

## Sources

- [Go Concurrency Patterns: Pipelines and cancellation](https://go.dev/blog/pipelines)
- [errgroup: an example of a pipeline](https://pkg.go.dev/golang.org/x/sync/errgroup#example-Group-Pipeline)
