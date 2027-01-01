---
title: "Exercises: 06 · Backpressure"
lang: en
track: go-concurrency
kind: module
doc: exercises
slug: 06-backpressure
part: 2
tags: [go, backpressure, rate-limiting, load-shedding]
versions: "Go 1.27, golang.org/x/time"
status: draft
updated: 2027-01-01
---

# Exercises: 06 · Backpressure

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. A queue with a counter of losses

**Task:** a queue of view events: at an overflow an event is dropped and counted.

<details>
<summary>Hint</summary>


A `select` with `default` and an atomic counter.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"fmt"
	"sync/atomic"
)

type Queue struct {
	items   chan string
	Dropped atomic.Int64
}

func (q *Queue) Push(event string) {
	select {
	case q.items <- event:
	default:
		q.Dropped.Add(1)
	}
}

func main() {
	q := &Queue{items: make(chan string, 3)}
	for i := range 10 {
		q.Push(fmt.Sprint("view-", i))
	}
	fmt.Println("queued:", len(q.items), "of", cap(q.items), "dropped:", q.Dropped.Load())
}
```

```text
queued: 3 of 3 dropped: 7
```


</details>

## 2. Your own token bucket

**Task:** implement `Allow(now)` without timers and goroutines.

<details>
<summary>Hint</summary>


Tokens are added at the access: the time passed × the speed.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"fmt"
	"time"
)

// Bucket is not safe for several goroutines: add a mutex for that.
type Bucket struct {
	rate, burst, tokens float64
	last                time.Time
}

func (b *Bucket) Allow(now time.Time) bool {
	b.tokens = min(b.burst, b.tokens+now.Sub(b.last).Seconds()*b.rate)
	b.last = now
	if b.tokens < 1 {
		return false
	}
	b.tokens--
	return true
}

func main() {
	now := time.Date(2027, 1, 1, 12, 0, 0, 0, time.UTC)
	b := &Bucket{rate: 2, burst: 3, tokens: 3, last: now}
	for _, pause := range []time.Duration{0, 0, 0, 0, 500 * time.Millisecond, 10 * time.Second, 0, 0, 0} {
		now = now.Add(pause)
		fmt.Print(b.Allow(now), " ")
	}
	fmt.Println()
}
```

```text
true true true false true true true true false
```

The time is passed as a parameter, so the check does not depend on the clock.


</details>

## 3. Urgent before usual

**Task:** of two queues, urgent tasks are taken first.

<details>
<summary>Hint</summary>


`select` chooses randomly: a separate check of the urgent queue is needed.


</details>

<details>
<summary>Solution</summary>


```go
package main

import "fmt"

func main() {
	urgent, usual := make(chan string, 5), make(chan string, 5)
	for i := range 3 {
		usual <- fmt.Sprint("report-", i)
		urgent <- fmt.Sprint("payment-", i)
	}
	next := func() (string, bool) {
		select {
		case task := <-urgent: // look at the urgent ones first
			return task, true
		default:
		}
		select {
		case task := <-urgent:
			return task, true
		case task := <-usual:
			return task, true
		default:
			return "", false
		}
	}
	for task, ok := next(); ok; task, ok = next() {
		fmt.Print(task, " ")
	}
	fmt.Println()
}
```

```text
payment-0 payment-1 payment-2 report-0 report-1 report-2
```

A continuous stream of urgent tasks delays the usual ones forever. The protection is every Nth task from the usual queue.


</details>

## 4. Only the latest state

**Task:** a source changes the stock often, a reader needs the last value. The writer never waits.

<details>
<summary>Hint</summary>


A value under a mutex and a notification channel with a buffer of 1.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"fmt"
	"sync"
)

// Latest holds one value: the reader gets the newest state and never the history.
type Latest[T any] struct {
	mu    sync.Mutex
	value T
	ready chan struct{}
}

func NewLatest[T any]() *Latest[T] { return &Latest[T]{ready: make(chan struct{}, 1)} }

func (l *Latest[T]) Set(value T) {
	l.mu.Lock()
	l.value = value
	l.mu.Unlock()
	select {
	case l.ready <- struct{}{}:
	default: // the reader has already been notified
	}
}

func (l *Latest[T]) Get() T {
	<-l.ready
	l.mu.Lock()
	defer l.mu.Unlock()
	return l.value
}

func main() {
	stock := NewLatest[int]()
	for left := 100; left >= 0; left-- {
		stock.Set(left)
	}
	fmt.Println(stock.Get())
}
```

```text
0
```


</details>
