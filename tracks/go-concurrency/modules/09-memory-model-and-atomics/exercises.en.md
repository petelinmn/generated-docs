---
title: "Exercises: 09 · The memory model and atomics"
lang: en
track: go-concurrency
kind: module
doc: exercises
slug: 09-memory-model-and-atomics
part: 3
tags: [go, memory-model, atomic, happens-before, lock-free]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Exercises: 09 · The memory model and atomics

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. The greatest price

**Task:** `raise(most, value)` raises the maximum without a mutex.

<details>
<summary>Hint</summary>


A loop: read, compare, swap.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"fmt"
	"sync"
	"sync/atomic"
)

func raise(most *atomic.Int64, value int64) {
	for {
		current := most.Load()
		if value <= current || most.CompareAndSwap(current, value) {
			return
		}
	}
}

func main() {
	var most atomic.Int64
	var wg sync.WaitGroup
	for price := range int64(1000) {
		wg.Go(func() { raise(&most, price) })
	}
	wg.Wait()
	fmt.Println(most.Load())
}
```

```text
999
```


</details>

## 2. A circuit breaker

**Task:** after three failures in a row calls are forbidden for 10 seconds. The check `Allow` must not block.

<details>
<summary>Hint</summary>


Keep the moment of opening as a number in an `atomic.Int64`.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"fmt"
	"sync/atomic"
	"time"
)

// Breaker lets calls through until there have been too many failures in a row.
type Breaker struct {
	failures  atomic.Int64
	openUntil atomic.Int64 // Unix nanoseconds
	limit     int64
	pause     time.Duration
}

func (b *Breaker) Allow(now time.Time) bool { return now.UnixNano() >= b.openUntil.Load() }

func (b *Breaker) Report(now time.Time, ok bool) {
	if ok {
		b.failures.Store(0)
		return
	}
	if b.failures.Add(1) >= b.limit {
		b.openUntil.Store(now.Add(b.pause).UnixNano())
		b.failures.Store(0)
	}
}

func main() {
	now := time.Date(2027, 1, 1, 12, 0, 0, 0, time.UTC)
	b := &Breaker{limit: 3, pause: 10 * time.Second}
	for range 3 {
		b.Report(now, false)
	}
	fmt.Println(b.Allow(now), b.Allow(now.Add(10*time.Second)))
}
```

```text
false true
```

The counter and the moment are not updated together: with simultaneous reports the threshold may work a little earlier or later. For a breaker this is acceptable; for money it is not.


</details>

## 3. Settings without a restart

**Task:** settings are reread in the background; a reading error does not spoil the current ones.

<details>
<summary>Hint</summary>


An `atomic.Pointer` and a replacement only on success.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"context"
	"fmt"
	"sync/atomic"
	"time"
)

type Config struct{ Limit int }

type Live struct{ value atomic.Pointer[Config] }

func (l *Live) Get() *Config { return l.value.Load() }

func (l *Live) Watch(ctx context.Context, every time.Duration, load func() (*Config, error)) {
	for {
		if next, err := load(); err == nil { // on an error the old settings stay
			l.value.Store(next)
		}
		select {
		case <-time.After(every):
		case <-ctx.Done():
			return
		}
	}
}

func main() {
	live := &Live{}
	live.value.Store(&Config{Limit: 1})
	ctx, cancel := context.WithCancel(context.Background())
	done := make(chan struct{})
	version := 1
	go func() {
		defer close(done)
		live.Watch(ctx, time.Millisecond, func() (*Config, error) {
			if version++; version > 3 {
				return nil, fmt.Errorf("the file is broken")
			}
			return &Config{Limit: version}, nil
		})
	}()
	time.Sleep(50 * time.Millisecond)
	cancel()
	<-done
	fmt.Println(live.Get().Limit)
}
```

```text
3
```


</details>

## 4. Prove visibility

**Task:** pass a string from a goroutine through closing a channel and list the "happens before" relations.

<details>
<summary>Hint</summary>


Closing is before the receive that saw it.


</details>

<details>
<summary>Solution</summary>


```go
package main

import "fmt"

func main() {
	var message string
	sent := make(chan struct{})
	go func() {
		message = "order accepted" // 1
		close(sent)                // 2: closing happens before the receive that sees it
	}()
	<-sent               // 3
	fmt.Println(message) // 4
}
```

```text
order accepted
```

1 is before 2 (the order in a goroutine), 2 is before 3 (the rule of closing), 3 is before 4. So the write is before the read.


</details>
