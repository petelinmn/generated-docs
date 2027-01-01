---
title: "05 · Pipelines: expert"
lang: en
track: go-concurrency
kind: module
doc: expert
slug: 05-pipelines
part: 2
tags: [go, pipeline, fan-out, fan-in]
versions: "Go 1.27, golang.org/x/sync"
status: draft
updated: 2027-01-01
---

# 05 · Pipelines: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## Reference of forms

| Form | What it does | Order |
|---|---|---|
| a 1→1 stage | a transformation, a filter | kept |
| fan-out | several goroutines on one input | lost |
| fan-in | merging outputs | lost |
| tickets | in parallel, output in turn | kept |
| by key | one key, one goroutine | inside the key |
| batches | grouping by size and time | kept |
| tee | a copy to every receiver | kept, the speed of the slow one |

## Throughput

```go
package main

import (
	"fmt"
	"sync"
	"time"
)

func stage(workers int, d time.Duration, in <-chan int) <-chan int {
	out := make(chan int)
	var wg sync.WaitGroup
	for range workers {
		wg.Go(func() {
			for v := range in {
				time.Sleep(d)
				out <- v
			}
		})
	}
	go func() { wg.Wait(); close(out) }()
	return out
}

func measure(slowWorkers int) time.Duration {
	in := make(chan int)
	go func() {
		defer close(in)
		for i := range 40 {
			in <- i
		}
	}()
	start := time.Now()
	for range stage(1, 2*time.Millisecond, stage(slowWorkers, 20*time.Millisecond, in)) {
	}
	return time.Since(start)
}

func main() {
	one, four := measure(1), measure(4)
	fmt.Println("4 workers at the slow stage: at least 3 times faster:", one > 3*four)
}
```

```text
4 workers at the slow stage: at least 3 times faster: true
```

A stage with `w` goroutines and the time `t` gives `w / t` elements per second; the speed of the line is the minimum over the stages. The calculation for 20 ms and 2 ms: one goroutine at the slow stage gives 50 elements per second, four give 200, and ten make it equal to the fast one. More than ten are useless.

A buffer between stages does not increase the speed, it smooths unevenness. The delay of one element is the sum of the times of the stages plus waiting in queues.

## A generic stage

```go
package main

import (
	"context"
	"fmt"
	"sync"
)

// Stage runs fn in the given number of goroutines and closes the output after all of them.
func Stage[In, Out any](ctx context.Context, workers int, in <-chan In, fn func(In) (Out, bool)) <-chan Out {
	out := make(chan Out)
	var wg sync.WaitGroup
	for range workers {
		wg.Go(func() {
			for value := range in {
				result, keep := fn(value)
				if !keep {
					continue
				}
				select {
				case out <- result:
				case <-ctx.Done():
					return
				}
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
	ctx, cancel := context.WithCancel(context.Background())
	defer cancel()
	in := make(chan int, 10)
	for i := range 10 {
		in <- i
	}
	close(in)
	even := Stage(ctx, 2, in, func(n int) (int, bool) { return n, n%2 == 0 })
	price := Stage(ctx, 3, even, func(n int) (int, bool) { return n * 100, true })
	total := 0
	for p := range price {
		total += p
	}
	fmt.Println(total)
}
```

```text
2000
```

One checked function instead of ten similar ones. The limit: a stage with errors or state is easier to write separately than to complicate the generic one.

## Gotchas

The reader left, the source stayed:

```go
package main

import (
	"fmt"
	"runtime"
	"time"
)

func numbers() <-chan int {
	out := make(chan int)
	go func() {
		for i := 0; ; i++ {
			out <- i // nobody reads any more: waits forever
		}
	}()
	return out
}

func main() {
	before := runtime.NumGoroutine()
	for range 10 {
		for n := range numbers() {
			if n == 3 {
				break // the reader left, the stage stayed
			}
		}
	}
	time.Sleep(10 * time.Millisecond)
	fmt.Println("leaked:", runtime.NumGoroutine()-before)
}
```

```text
leaked: 10
```

A reused buffer:

```go
package main

import "fmt"

func main() {
	out := make(chan []int, 2)
	buffer := make([]int, 0, 2)
	for i := range 4 {
		if buffer = append(buffer, i); len(buffer) == 2 {
			out <- buffer
			buffer = buffer[:0] // the same array is used again
		}
	}
	fmt.Println(<-out, <-out)
}
```

```text
[2 3] [2 3]
```

Both receivers see the same last data: a slice passes a reference to the array and not a copy.

- Cancellation does not save the elements in buffers: they are lost. Important data needs acknowledged delivery.
- On cancellation `select` may choose sending a few more times: "nothing is processed after cancellation" is not guaranteed.
- A goroutine with a channel instead of a function at every step is a frequent reason for slow code. Join fast stages.

## Interview questions

<details>
<summary>Who closes the channel between stages?</summary>


The stage that writes to it; with several writers, a goroutine after `Wait`.


</details>

<details>
<summary>What happens if the last reader stops?</summary>


All the previous stages stop at sending. Cancellation is needed.


</details>

<details>
<summary>How to find the slowest stage?</summary>


The queue before it is full and after it is empty: measure `len(ch)` or the time of waiting.


</details>

<details>
<summary>Do buffers help?</summary>


Against bursts yes, against a constant lack of speed no.


</details>

<details>
<summary>How to keep the order with parallel processing?</summary>


A queue of tickets, numbers with reassembly or splitting by key.


</details>

<details>
<summary>Can the input be closed to stop a pipeline?</summary>


Yes, this is a soft stop: everything accepted is processed. A context is an immediate one.


</details>

<details>
<summary>How does fan-out differ from a broadcast?</summary>


Every value is received by one reader and not by all.


</details>

<details>
<summary>When is a pipeline slower than a loop?</summary>


When the work of a stage is shorter than passing through a channel.


</details>

<details>
<summary>What to do with a bad element?</summary>


Pass the error together with the value, send it to a separate channel or stop: the task decides.


</details>

<details>
<summary>How to check that there are no leaks?</summary>


With a `synctest` test or a goroutine profile.


</details>

## Code review checklist

- Every stage closes its output exactly once.
- All sends are interrupted by the context.
- The loss of order is acceptable or prevented.
- The number of goroutines is justified by measuring the stage.
- Passed slices are not changed by the sender.
- Errors are not lost, a partial result is not passed off as a full one.

## Related materials

- [04 · Worker pools and bounded parallelism](../04-worker-pools/overview.en.md)
- [02 · Channel patterns](../02-channel-patterns/overview.en.md)
- [Go: generics and iterators](../../../golang/modules/08-generics-and-iterators/overview.en.md)

## Sources

- [Go Concurrency Patterns: Pipelines and cancellation](https://go.dev/blog/pipelines)
- [Advanced Go Concurrency Patterns](https://go.dev/blog/io2013-talk-concurrency)
- [errgroup](https://pkg.go.dev/golang.org/x/sync/errgroup)
