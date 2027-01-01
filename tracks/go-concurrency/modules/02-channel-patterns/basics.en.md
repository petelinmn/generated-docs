---
title: "02 · Channel patterns: basics"
lang: en
track: go-concurrency
kind: module
doc: basics
slug: 02-channel-patterns
part: 1
tags: [go, channels, select, concurrency]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 02 · Channel patterns: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [the goroutine lifecycle](../01-goroutine-lifecycle/overview.en.md) · **Time:** ~1 h

## What this module is about

One employee accepts orders, another packs, a third waits for a payment or a cancellation, whichever comes first. Passing orders through a shared variable is dangerous: locks and checks "has anything new appeared" are needed. A channel does this in one operation. After the module the reader can:

- build a pair "sender and receiver" with the right closing;
- wait for several events with `select`;
- decide whether a buffer is needed.

## The model: a service window

A **channel** is a window between two rooms. Without a shelf both must come to the window at the same time: one holds a box, the other takes it. This is an **unbuffered** channel. With a shelf for N boxes the sender can leave while there is room on the shelf: this is a **buffer**. The sign "closed" on the window is `close`: it says that there will be no new boxes, but those left on the shelf can be taken.

```mermaid
flowchart LR
  P["the sender"] -->|"ch <- order"| C[["the channel"]]
  C -->|"<-ch"| R["the receiver"]
  P -. "close: no more" .-> C
```

## The sender closes

```go
package main

import "fmt"

// produce returns a channel that can only be read from.
func produce(orders ...string) <-chan string {
	out := make(chan string)
	go func() {
		defer close(out)
		for _, order := range orders {
			out <- order
		}
	}()
	return out
}

// pack reads orders and sends the number of packed ones.
func pack(orders <-chan string, done chan<- int) {
	count := 0
	for order := range orders {
		fmt.Println("packed", order)
		count++
	}
	done <- count
}

func main() {
	done := make(chan int)
	go pack(produce("tea", "cup", "teapot"), done)
	fmt.Println("total:", <-done)
}
```

```text
packed tea
packed cup
packed teapot
total: 3
```

- `produce` creates a channel, starts the sender and returns reading only: `<-chan string`. From outside it cannot be written to or closed, and the compiler checks this.
- `defer close(out)` is at the sender: only it knows that the orders are over.
- `for range` ends by itself when the channel is closed and empty.
- If `close` were forgotten, `pack` would wait forever.

## Reading from a closed channel

```go
package main

import "fmt"

func main() {
	stock := make(chan int, 2)
	stock <- 7
	stock <- 0
	close(stock)
	for range 3 {
		value, ok := <-stock
		fmt.Println(value, ok)
	}
}
```

```text
7 true
0 true
0 false
```

First both remaining values were given, then zero ones. The second value `ok` distinguishes a real zero from "the channel is closed".

This is why closing suits as a signal for many: everyone who reads gets an answer at once.

## Waiting for several events

```go
package main

import (
	"fmt"
	"time"
)

func main() {
	payments := make(chan string)
	cancels := make(chan string)
	go func() {
		time.Sleep(20 * time.Millisecond)
		payments <- "order 1 is paid"
	}()

	for range 2 {
		select {
		case text := <-payments:
			fmt.Println(text)
		case text := <-cancels:
			fmt.Println(text)
		case <-time.After(50 * time.Millisecond):
			fmt.Println("nothing for 50 ms")
		}
	}
}
```

```text
order 1 is paid
nothing for 50 ms
```

`select` resembles `switch`, but the branches are channel operations. The one that is ready first is executed. `time.After` returns a channel to which a value comes after the given time: this gives a timeout.

## A buffer and a refusal

```go
package main

import "fmt"

func main() {
	queue := make(chan string, 2)
	for _, order := range []string{"tea", "cup", "teapot"} {
		select {
		case queue <- order:
			fmt.Println("accepted", order)
		default:
			fmt.Println("the queue is full, rejected", order)
		}
	}
	fmt.Println(len(queue), "of", cap(queue))
}
```

```text
accepted tea
accepted cup
the queue is full, rejected teapot
2 of 2
```

`default` is executed if no branch is ready right now. The queue for two orders accepted two, the third was rejected at once and was not made to wait.

A buffer smooths short bursts. It does not speed up a slow receiver: in a minute the shelf will be full anyway. The size is chosen by meaning, "how many answers there will be", "how many orders may be kept in memory", and not "the more the better".

## A deadlock

```go
package main

func main() {
	orders := make(chan string)
	orders <- "tea" // nobody reads
}
```

```bash
go run . 2>&1 | head -4
```

```text
fatal error: all goroutines are asleep - deadlock!

goroutine 1 [chan send]:
main.main()
```

All goroutines are asleep, and there is nobody to wake them: the runtime stops the program. This helps in small examples, but in a service there are always other live goroutines, and a stuck one remains unnoticed.

## When to use it

**Suitable:** passing the ownership of data, a queue of tasks, signals, waiting for several events.

**Not suitable, take something else:**

- increase a counter, read a setting → a mutex or an atomic;
- wait for a group → a `WaitGroup`;
- return one result → an ordinary return from a function.

| | A channel | A mutex |
|---|---|---|
| The idea | pass data | protect data |
| Who owns | one goroutine at a time | all in turn |
| Waiting with a timeout | `select` | no |
| The cost of an operation | higher | lower |

## Try it yourself

<details>
<summary>In `buffer` replace the capacity with 0. What will be accepted?</summary>


Nothing: there is no reader, no send is ready.


</details>

<details>
<summary>Remove `defer close(out)` in `produce`. What happens?</summary>


`fatal error: all goroutines are asleep - deadlock!`: the packer waits for the next order, `main` waits for the packer.


</details>

<details>
<summary>Try to write to the channel returned by `produce`.</summary>


A compilation error: `invalid operation: cannot send to receive-only channel`.


</details>

## Beginner mistakes

- ❌ Closing the channel on the reader's side → ✅ the sender closes.
- ❌ Closing every channel "for order" → ✅ only if the reader has to learn about the end.
- ❌ `default` in a loop without a pause → ✅ the loop takes a whole core; wait for an event.
- ❌ A buffer of 1000 so that it "does not hang" → ✅ find out why nobody reads.

## Summary

- A channel passes data and coordinates goroutines.
- `close` comes from the sender, `range` goes until the closing.
- `select` chooses what is ready, `default` does not wait.
- A buffer smooths bursts and does not cure slowness.

**Next:** the client closed the page, and the work goes on; how to cancel it is in [module 03](../03-cancellation/overview.en.md).

## Related materials

- [01 · The goroutine lifecycle](../01-goroutine-lifecycle/overview.en.md)
- [Go: goroutines and channels](../../../golang/modules/09-goroutines-and-channels/overview.en.md)
- [Go: generics and iterators](../../../golang/modules/08-generics-and-iterators/overview.en.md)

## Sources

- [Effective Go: Channels](https://go.dev/doc/effective_go#channels)
- [Go Concurrency Patterns](https://go.dev/blog/pipelines)
- [Spec: Select statements](https://go.dev/ref/spec#Select_statements)
