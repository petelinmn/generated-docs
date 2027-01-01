---
title: "01 · The goroutine lifecycle: basics"
lang: en
track: go-concurrency
kind: module
doc: basics
slug: 01-goroutine-lifecycle
part: 1
tags: [go, goroutines, concurrency, panic, goroutine-leak]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 01 · The goroutine lifecycle: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [goroutines and channels](../../../golang/modules/09-goroutines-and-channels/overview.en.md) · **Time:** ~1 h

## What this module is about

A shop accepts orders: each has to be saved, checked in stock, and an email has to be sent. These jobs mostly wait for the network, and it is convenient to do them at the same time. The keyword `go` starts the work in one step but leaves questions: who will wait for the result, who will stop the work when the service is turned off? After the module the reader can:

- wait for a group of goroutines and collect the results;
- stop a background goroutine;
- name the owner of every goroutine in a program.

## The model: an assignment to an employee

Starting a goroutine is an assignment: "pack the order, and I will do something else". A good manager has three answers for every assignment:

1. **When will it finish**, by itself or by a signal?
2. **How to stop it** if the shop is closing?
3. **Who waits for the result** and learns about an error?

If there is no answer, the employee may stand at a closed door forever while being paid. This is a **goroutine leak**.

```mermaid
stateDiagram-v2
  [*] --> Running: go f()
  Running --> Waiting: a channel, a mutex, the network
  Waiting --> Running: got it
  Running --> [*]: the function returned
  Waiting --> Leaked: nobody is left to wait for
```

## `main` waits for nobody

```go
package main

import (
	"fmt"
	"time"
)

func save(order int) {
	time.Sleep(50 * time.Millisecond) // a slow database
	fmt.Println("saved order", order)
}

func main() {
	go save(1)
	fmt.Println("main is over")
}
```

```text
main is over
```

The order is not saved: when `main` returns, the program ends together with all goroutines. There is no error.

## Waiting for a group

```go
package main

import (
	"fmt"
	"sync"
	"time"
)

func save(order int) string {
	time.Sleep(50 * time.Millisecond)
	return fmt.Sprintf("saved order %d", order)
}

func main() {
	orders := []int{101, 102, 103}
	results := make([]string, len(orders))

	start := time.Now()
	var wg sync.WaitGroup
	for i, order := range orders {
		wg.Go(func() { results[i] = save(order) }) // each goroutine writes to its own cell
	}
	wg.Wait()

	for _, result := range results {
		fmt.Println(result)
	}
	fmt.Println("one by one it would take 150 ms:", time.Since(start) < 120*time.Millisecond)
}
```

```text
saved order 101
saved order 102
saved order 103
one by one it would take 150 ms: true
```

- **`sync.WaitGroup`** is a counter of unfinished jobs. `wg.Go(f)` increases it, runs `f` in a new goroutine and decreases it at the end. `wg.Wait()` waits for zero.
- Every goroutine writes to its own cell of the slice, so they do not disturb each other, and the order of the results matches the order of the orders.
- Three saves of 50 ms went at the same time.

In older code the same is written in three lines: `wg.Add(1)` before `go`, `defer wg.Done()` inside. The method `Go` appeared in Go 1.25.

## Stopping background work

Some goroutines live long: cleaning abandoned carts, sending metrics. A goroutine cannot be interrupted from outside, it can only be asked.

```go
package main

import (
	"fmt"
	"sync"
	"time"
)

// Cleaner removes abandoned carts in the background.
type Cleaner struct {
	stop chan struct{}
	wg   sync.WaitGroup
	runs int
}

func NewCleaner(period time.Duration) *Cleaner {
	c := &Cleaner{stop: make(chan struct{})}
	c.wg.Go(func() { c.loop(period) })
	return c
}

func (c *Cleaner) loop(period time.Duration) {
	ticker := time.NewTicker(period)
	defer ticker.Stop()
	for {
		select {
		case <-ticker.C:
			c.runs++
		case <-c.stop:
			fmt.Println("the goroutine is leaving")
			return
		}
	}
}

// Close asks the goroutine to stop and waits for it.
func (c *Cleaner) Close() {
	close(c.stop)
	c.wg.Wait()
}

func main() {
	cleaner := NewCleaner(10 * time.Millisecond)
	time.Sleep(55 * time.Millisecond)
	cleaner.Close()
	fmt.Println("worked several times:", cleaner.runs >= 2)
}
```

```text
the goroutine is leaving
worked several times: true
```

- `select` waits for what happens first: a tick or the closing of the channel `stop`.
- The closing of a channel is seen by everyone who reads from it. No value has to be passed.
- `Close` not only asks but also **waits**. After it `runs` can be read: the goroutine is gone.
- The type `Cleaner` is the owner: it started the goroutine, and it will stop it.

In real code a `context.Context` is passed more often than a `stop` channel, this is [module 03](../03-cancellation/overview.en.md).

## When to use it

**Suitable:** simultaneous requests to several services, background tasks, serving connections.

**Not suitable, take something else:**

- a calculation of microseconds → a direct call: starting and waiting cost more;
- the result is needed at once → a direct call, the caller decides whether to run it in a goroutine;
- an unknown number of tasks → a pool with a limit, [module 04](../04-worker-pools/overview.en.md).

| | A goroutine | An OS thread | [An asyncio task](../../../python/modules/14-asyncio/overview.en.md) | [A Task in C#](../../../csharp/modules/10-async-await/overview.en.md) |
|---|---|---|---|---|
| Initial size | ~2 KB of stack | megabytes of addresses | an object | an object |
| Cores | all | all | one | all |
| Waiting for the network | an ordinary call | blocks the thread | `await` | `await` |
| Stopping from outside | no, a signal | dangerous | `cancel()` | `CancellationToken` |

## Try it yourself

<details>
<summary>Remove `wg.Wait()` from the second example. What does the program print?</summary>


Three empty lines: the results are not written yet. Reading a slice while it is written is also a data race.


</details>

<details>
<summary>Call `cleaner.Close()` twice. What happens?</summary>


The panic `close of closed channel`. The closing is wrapped in `sync.Once`, see [exercise 2](exercises.en.md).


</details>

<details>
<summary>Remove `c.wg.Wait()` from `Close`. Why is it bad?</summary>


The method returns before the goroutine finishes its work. Reading `runs` becomes a race, and when the service is turned off the last pass is cut in the middle.


</details>

## Beginner mistakes

- ❌ `time.Sleep(time.Second)` to "wait for goroutines" → ✅ a `WaitGroup`.
- ❌ `wg.Add(1)` inside the goroutine → ✅ before its start, or `wg.Go`.
- ❌ A library function silently starts a goroutine → ✅ give a way to stop it or leave the start to the caller.
- ❌ Collecting results into one slice with `append` → ✅ a cell of its own for every goroutine.

## Summary

- A goroutine ends when its function returns or together with the program.
- `wg.Go` and `wg.Wait` wait for a group.
- Stopping is a signal and waiting.
- Every goroutine has an owner.

**Next:** goroutines have to exchange data, in [module 02](../02-channel-patterns/overview.en.md).

## Related materials

- [Go: goroutines and channels](../../../golang/modules/09-goroutines-and-channels/overview.en.md)
- [Go: the scheduler and the memory model](../../../golang/modules/16-scheduler-and-memory-model/overview.en.md)

## Sources

- [sync.WaitGroup](https://pkg.go.dev/sync#WaitGroup)
- [Effective Go: Goroutines](https://go.dev/doc/effective_go#goroutines)
- [Go Code Review Comments: Goroutine Lifetimes](https://go.dev/wiki/CodeReviewComments#goroutine-lifetimes)
