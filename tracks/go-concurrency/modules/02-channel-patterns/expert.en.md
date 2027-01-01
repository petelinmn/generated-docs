---
title: "02 · Channel patterns: expert"
lang: en
track: go-concurrency
kind: module
doc: expert
slug: 02-channel-patterns
part: 1
tags: [go, channels, select, concurrency]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 02 · Channel patterns: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## A table of behavior

| Operation | `nil` | open, empty | open, full | closed |
|---|---|---|---|---|
| reading | forever | waits | a value | the rest, then zero and `false` |
| writing | forever | writes or waits for a reader | waits | a panic |
| `close` | a panic | closes | closes, the rest is available | a panic |
| `len`, `cap` | 0 | 0, the capacity | the capacity | the rest, the capacity |

```go
package main

import "fmt"

func try(name string, action func()) {
	defer func() { fmt.Printf("%-18s %v\n", name, recover()) }()
	action()
}

func main() {
	closed := make(chan int)
	close(closed)
	var empty chan int
	try("send to closed", func() { closed <- 1 })
	try("close twice", func() { close(closed) })
	try("close nil", func() { close(empty) })
	try("read closed", func() { fmt.Print(<-closed, " ") })
	try("nil in select", func() {
		select {
		case <-empty:
		default:
			fmt.Print("skipped ")
		}
	})
}
```

```text
send to closed     send on closed channel
close twice        close of closed channel
close nil          close of nil channel
0 read closed        <nil>
skipped nil in select      <nil>
```

## How a channel is built

A channel is a pointer to the structure `hchan` in the heap: a ring buffer, an internal lock, two queues of those waiting, senders and receivers. If a receiver is already waiting, the sender copies the value **right into its stack**, bypassing the buffer, and wakes it up. The queues are fair: the first to come is served first.

The consequences: values are copied, and large structures are cheaper to pass by a pointer; every operation takes a lock, so millions of small messages are better passed in batches. A `chan struct{}` for signals takes no memory for values.

A `select` with several branches locks all the channels in the order of addresses, checks readiness in a random order and, if none is ready, joins the queue of each. One branch with `default` is compiled to a simple non-blocking attempt.

## Only the fresh value

```go
package main

import "fmt"

// publish keeps only the last value: a slow reader sees the fresh price.
func publish(prices chan int, value int) {
	for {
		select {
		case prices <- value:
			return
		default:
		}
		select {
		case <-prices: // throw the old one away
		default:
		}
	}
}

func main() {
	prices := make(chan int, 1)
	for _, price := range []int{100, 120, 90} {
		publish(prices, price)
	}
	fmt.Println(<-prices, len(prices))
}
```

```text
90 0
```

For a price or a state the last value matters and not all the intermediate ones. A buffer of one place with a replacement does not delay the publisher. It is correct for one publisher; the reader may miss values.

## Channels and iterators

A generator on a channel requires a goroutine and cancellation. If the producer and the consumer do not work at the same time, an iterator `iter.Seq` (Go 1.23+) is simpler: without a goroutine, and `break` in `range` ends it correctly.

## Gotchas

```go
package main

import (
	"fmt"
	"time"
)

func main() {
	// break leaves select, not for
	ticks := make(chan int, 3)
	ticks <- 1
	ticks <- 2
	close(ticks)
	rounds := 0
loop:
	for {
		select {
		case _, ok := <-ticks:
			if !ok {
				break loop
			}
			rounds++
		}
	}
	fmt.Println("rounds:", rounds)

	// the value is computed even if the case is not chosen
	price := func() int { fmt.Println("price is computed"); return 1 }
	full := make(chan int)
	select {
	case full <- price():
	default:
		fmt.Println("not sent")
	}

	// a slice in a channel is shared, not copied
	batches := make(chan []string, 1)
	batch := []string{"tea"}
	batches <- batch
	batch[0] = "spoiled"
	fmt.Println(<-batches)

	timer := time.NewTimer(time.Millisecond)
	time.Sleep(5 * time.Millisecond)
	fmt.Println("stopped before reading:", timer.Stop(), len(timer.C))
}
```

```text
rounds: 2
price is computed
not sent
[spoiled]
stopped before reading: true 0
```

- `break` inside `select` leaves the `select`; a loop needs a label or `return`.
- The expressions in branches are computed before the choice even if the branch does not work.
- A slice is passed as a reference: the array is shared.
- Since Go 1.23 `Stop` and `Reset` of a timer guarantee that an old value will not come; the channel no longer has to be drained by hand.

## Interview questions

<details>
<summary>How does a buffered channel differ from an unbuffered one?</summary>


Without a buffer a send finishes together with the receive: it is a meeting point. With a buffer the sender waits only when the buffer is full.


</details>

<details>
<summary>Who closes a channel?</summary>


The sender. With several, a coordinator that has waited for all.


</details>

<details>
<summary>What does reading from a closed channel give?</summary>


The rest of the buffer, then zero values with `ok == false` without waiting.


</details>

<details>
<summary>Why a `nil` channel?</summary>


To switch branches of `select` off during the work.


</details>

<details>
<summary>Which branch of `select` is executed if two are ready?</summary>


A random one.


</details>

<details>
<summary>How to notify all receivers at once?</summary>


Close the channel: a sent value would reach only one.


</details>

<details>
<summary>Must channels always be closed?</summary>


No, an unused channel is collected by the garbage collector. Closing is a message, not a release.


</details>

<details>
<summary>How to check whether a channel is closed without reading?</summary>


There is no way, and the check is useless: the state may change right after it. A clear owner is needed.


</details>

<details>
<summary>A channel or a mutex?</summary>


Passing ownership and events: a channel; protecting a state: a mutex.


</details>

<details>
<summary>Why is `for { select { … default: } }` bad?</summary>


Busy waiting: the loop takes a core. Without `default` the goroutine sleeps until an event.


</details>

## Code review checklist

- It is clear who closes the channel, and it happens once.
- Directions are given in signatures.
- The size of the buffer is explained.
- Every send has a way out: a reader, a buffer or cancellation.
- There is no `select` with `default` in an empty loop.
- Sent slices and pointers are no longer changed.
- A channel is not used where a mutex would be enough.

## Related materials

- [01 · The goroutine lifecycle](../01-goroutine-lifecycle/overview.en.md)
- [Go: goroutines and channels](../../../golang/modules/09-goroutines-and-channels/overview.en.md)
- [Go: generics and iterators](../../../golang/modules/08-generics-and-iterators/overview.en.md)

## Sources

- [Spec: Channel types](https://go.dev/ref/spec#Channel_types)
- [runtime/chan.go](https://go.dev/src/runtime/chan.go)
- [time.Timer: the changes of Go 1.23](https://pkg.go.dev/time#NewTimer)
