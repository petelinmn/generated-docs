---
title: "Exercises: 04 · Worker pools and bounded parallelism"
lang: en
track: go-concurrency
kind: module
doc: exercises
slug: 04-worker-pools
part: 1
tags: [go, worker-pool, semaphore, errgroup]
versions: "Go 1.27, golang.org/x/sync"
status: draft
updated: 2027-01-01
---

# Exercises: 04 · Worker pools and bounded parallelism

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. A parallel Map

**Task:** `Map(items, limit, fn)` applies a function to every element in at most `limit` goroutines and keeps the order.

<details>
<summary>Hint</summary>


A semaphore and a write by index.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"fmt"
	"strings"
	"sync"
)

func Map[T, R any](items []T, limit int, fn func(T) R) []R {
	out := make([]R, len(items))
	slots := make(chan struct{}, limit)
	var wg sync.WaitGroup
	for i, item := range items {
		slots <- struct{}{}
		wg.Go(func() {
			defer func() { <-slots }()
			out[i] = fn(item)
		})
	}
	wg.Wait()
	return out
}

func main() {
	fmt.Println(Map([]string{"tea", "cup", "jam"}, 2, strings.ToUpper))
}
```

```text
[TEA CUP JAM]
```


</details>

## 2. A sum without locks

**Task:** four workers sum numbers from a channel. Do without a mutex and atomic operations.

<details>
<summary>Hint</summary>


Every worker has its own sum, the addition is after `Wait`.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"fmt"
	"sync"
)

func main() {
	tasks := make(chan int)
	parts := make([]int, 4)
	var wg sync.WaitGroup
	for w := range parts {
		wg.Go(func() {
			sum := 0 // no locks: every worker has its own sum
			for n := range tasks {
				sum += n
			}
			parts[w] = sum
		})
	}
	for n := range 1001 {
		tasks <- n
	}
	close(tasks)
	wg.Wait()
	total := 0
	for _, part := range parts {
		total += part
	}
	fmt.Println(total)
}
```

```text
500500
```


</details>

## 3. A panic as an error

**Task:** a wrapper for tasks of `errgroup` that turns a panic into an ordinary error.

<details>
<summary>Hint</summary>


A named result and `recover` in `defer`.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"context"
	"fmt"
	"runtime/debug"

	"golang.org/x/sync/errgroup"
)

func safe(fn func() error) func() error {
	return func() (err error) {
		defer func() {
			if r := recover(); r != nil {
				err = fmt.Errorf("panic: %v (stack of %t)", r, len(debug.Stack()) > 0)
			}
		}()
		return fn()
	}
}

func main() {
	g, _ := errgroup.WithContext(context.Background())
	g.Go(safe(func() error {
		var order map[string]int
		order["tea"] = 1
		return nil
	}))
	fmt.Println(g.Wait())
}
```

```text
panic: assignment to entry in nil map (stack of true)
```


</details>

## 4. A limit for every shop

**Task:** at most N simultaneous requests to every shop; the shops do not hinder each other.

<details>
<summary>Hint</summary>


A separate channel semaphore per key. Waiting for a place under the mutex is not allowed.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"fmt"
	"sync"
	"sync/atomic"
	"time"
)

// Limiter keeps a separate limit for every shop.
type Limiter struct {
	mu    sync.Mutex
	slots map[string]chan struct{}
	limit int
}

func (l *Limiter) Do(shop string, fn func()) {
	l.mu.Lock()
	slots, ok := l.slots[shop]
	if !ok {
		slots = make(chan struct{}, l.limit)
		l.slots[shop] = slots
	}
	l.mu.Unlock()
	slots <- struct{}{} // wait outside the mutex
	defer func() { <-slots }()
	fn()
}

func main() {
	limiter := &Limiter{slots: map[string]chan struct{}{}, limit: 1}
	var wg sync.WaitGroup
	var riga, oslo atomic.Int64
	start := time.Now()
	for range 3 {
		wg.Go(func() { limiter.Do("Riga", func() { time.Sleep(20 * time.Millisecond); riga.Add(1) }) })
		wg.Go(func() { limiter.Do("Oslo", func() { time.Sleep(20 * time.Millisecond); oslo.Add(1) }) })
	}
	wg.Wait()
	fmt.Println(riga.Load(), oslo.Load(), "the shops do not wait for each other:", time.Since(start) < 110*time.Millisecond)
}
```

```text
3 3 the shops do not wait for each other: true
```


</details>
