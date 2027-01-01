---
title: "02 · Channel patterns: advanced"
lang: en
track: go-concurrency
kind: module
doc: advanced
slug: 02-channel-patterns
part: 1
tags: [go, channels, select, concurrency]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 02 · Channel patterns: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## Several senders

```go
package main

import (
	"fmt"
	"slices"
	"sync"
)

func main() {
	shops := map[string][]int{"Riga": {1, 2}, "Tartu": {3}, "Vilnius": {4, 5}}
	orders := make(chan int)

	var wg sync.WaitGroup
	for _, numbers := range shops {
		wg.Go(func() {
			for _, number := range numbers {
				orders <- number
			}
		})
	}
	go func() { // only this goroutine knows that all senders are done
		wg.Wait()
		close(orders)
	}()

	all := []int{}
	for number := range orders {
		all = append(all, number)
	}
	slices.Sort(all)
	fmt.Println(all)
}
```

```text
[1 2 3 4 5]
```

None of the shops knows whether it is the last, so none of them may close the channel: the others would get a panic. A separate goroutine closes it after waiting for everyone. If the reader may leave earlier, the senders also need a cancellation signal, [module 03](../03-cancellation/overview.en.md).

## A `nil` channel switches a branch off

```go
package main

import "fmt"

func merge(a, b <-chan int) <-chan int {
	out := make(chan int)
	go func() {
		defer close(out)
		for a != nil || b != nil {
			select {
			case value, ok := <-a:
				if !ok {
					a = nil // this case is switched off
					continue
				}
				out <- value
			case value, ok := <-b:
				if !ok {
					b = nil
					continue
				}
				out <- value
			}
		}
	}()
	return out
}

func from(values ...int) <-chan int {
	out := make(chan int, len(values))
	for _, value := range values {
		out <- value
	}
	close(out)
	return out
}

func main() {
	sum := 0
	for value := range merge(from(1, 2, 3), from(10, 20)) {
		sum += value
	}
	fmt.Println(sum)
}
```

```text
36
```

An operation on a `nil` channel waits forever, so such a branch is never chosen in `select`. Without `a = nil` a closed channel would always be ready, and the loop would spin idly giving zeros.

## Batches by size and time

```go
package main

import (
	"fmt"
	"time"
)

// batches collects orders: size pieces or what has come within the limit.
func batches(orders <-chan int, size int, limit time.Duration) <-chan []int {
	out := make(chan []int)
	go func() {
		defer close(out)
		var batch []int
		var timer <-chan time.Time // nil: no batch, no timer
		flush := func() {
			if len(batch) > 0 {
				out <- batch
			}
			batch, timer = nil, nil
		}
		for {
			select {
			case order, ok := <-orders:
				if !ok {
					flush()
					return
				}
				if batch = append(batch, order); len(batch) == 1 {
					timer = time.After(limit)
				}
				if len(batch) == size {
					flush()
				}
			case <-timer:
				flush()
			}
		}
	}()
	return out
}

func main() {
	orders := make(chan int)
	go func() {
		defer close(orders)
		for i := 1; i <= 4; i++ {
			orders <- i
		}
		time.Sleep(60 * time.Millisecond)
		orders <- 5
	}()
	for batch := range batches(orders, 3, 20*time.Millisecond) {
		fmt.Println(batch)
	}
}
```

```text
[1 2 3]
[4]
[5]
```

Writing to a database in batches is cheaper than one by one, but a full batch cannot be waited for endlessly. The timer starts with the first element; while there is no batch, `timer` is `nil` and the branch is off. `[1 2 3]` was sent by size, `[4]` by time, `[5]` on closing.

## Priority

```go
package main

import "fmt"

func main() {
	urgent := make(chan int, 1000)
	usual := make(chan int, 1000)
	for i := range 1000 {
		urgent <- i
		usual <- i
	}
	fromUrgent := 0
	for range 1000 {
		select { // both are ready: the choice is random
		case <-urgent:
			fromUrgent++
		case <-usual:
		}
	}
	fmt.Println("random, about a half:", fromUrgent > 400 && fromUrgent < 600)

	for len(urgent) < cap(urgent) {
		urgent <- 0
	}
	fromUrgent = 0
	for range 1000 {
		select {
		case <-urgent: // first look only here
			fromUrgent++
			continue
		default:
		}
		select {
		case <-urgent:
			fromUrgent++
		case <-usual:
		}
	}
	fmt.Println("with priority:", fromUrgent)
}
```

```text
random, about a half: true
with priority: 1000
```

If several branches are ready, the choice is random and even: no channel is forgotten. For priority the urgent channel is checked separately first. This is not completely strict, an urgent message may come at the moment of the second `select`, but usually it is enough.

## A request and a reply

```go
package main

import "fmt"

type request struct {
	product string
	count   int
	answer  chan bool // the place for the reply
}

// warehouse owns the stock: no mutex is needed.
func warehouse(stock map[string]int, requests <-chan request) {
	for r := range requests {
		enough := stock[r.product] >= r.count
		if enough {
			stock[r.product] -= r.count
		}
		r.answer <- enough
	}
}

func main() {
	requests := make(chan request)
	go warehouse(map[string]int{"tea": 5}, requests)
	reserve := func(product string, count int) bool {
		answer := make(chan bool, 1)
		requests <- request{product, count, answer}
		return <-answer
	}
	fmt.Println(reserve("tea", 3), reserve("tea", 3), reserve("tea", 2))
}
```

```text
true false true
```

One goroutine owns the stock, the others send requests with a channel for the reply. No lock is needed, the check and the deduction are indivisible. For simple data a mutex is shorter and faster; the technique is appropriate if the owner has logic of its own: timers, a queue, a state.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| `close` with several senders | the panic `send on closed channel` | a `WaitGroup` and a separate goroutine |
| `time.After` in a loop for a common deadline | the time starts again at every step | create the channel before the loop, or a context |
| the reader left because of an error | the sender is stuck | cancellation or reading the channel to the end |
| a channel of pointers that the sender changes | a data race | do not touch after sending |

## Related materials

- [01 · The goroutine lifecycle](../01-goroutine-lifecycle/overview.en.md)
- [Go: goroutines and channels](../../../golang/modules/09-goroutines-and-channels/overview.en.md)
- [Go: generics and iterators](../../../golang/modules/08-generics-and-iterators/overview.en.md)

## Sources

- [Go Concurrency Patterns: Timing out, moving on](https://go.dev/blog/concurrency-timeouts)
- [Share Memory By Communicating](https://go.dev/blog/codelab-share)
- [time.After](https://pkg.go.dev/time#After)
