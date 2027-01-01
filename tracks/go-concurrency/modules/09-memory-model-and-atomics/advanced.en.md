---
title: "09 · The memory model and atomics: advanced"
lang: en
track: go-concurrency
kind: module
doc: advanced
slug: 09-memory-model-and-atomics
part: 3
tags: [go, memory-model, atomic, happens-before, lock-free]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 09 · The memory model and atomics: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## Compare-and-swap

```go
package main

import (
	"fmt"
	"sync"
	"sync/atomic"
)

// take decreases the stock only if there is something to take.
func take(left *atomic.Int64) bool {
	for {
		current := left.Load()
		if current == 0 {
			return false
		}
		if left.CompareAndSwap(current, current-1) {
			return true
		} // somebody was faster: look at the new value
	}
}

func main() {
	var left, sold atomic.Int64
	left.Store(5)
	var wg sync.WaitGroup
	for range 1000 {
		wg.Go(func() {
			if take(&left) {
				sold.Add(1)
			}
		})
	}
	wg.Wait()
	fmt.Println("sold", sold.Load(), "left", left.Load())
}
```

```text
sold 5 left 0
```

`CompareAndSwap(old, new)` writes `new` only if `old` is still there. A failure means that someone was faster: read again and decide again. The check "greater than zero" and the decrease became one action, without a mutex.

The loop is not endless as a whole: someone's attempt always succeeds. But a separate goroutine may repeat many times under strong contention, and then a mutex is faster.

## Exactly once

```go
package main

import (
	"fmt"
	"sync"
	"sync/atomic"
)

type Order struct {
	refunded atomic.Bool
}

func (o *Order) Refund() bool {
	return o.refunded.CompareAndSwap(false, true) // exactly one caller gets true
}

func main() {
	var order Order
	var refunds atomic.Int64
	var wg sync.WaitGroup
	for range 100 {
		wg.Go(func() {
			if order.Refund() {
				refunds.Add(1)
			}
		})
	}
	wg.Wait()
	fmt.Println("refunds:", refunds.Load())
}
```

```text
refunds: 1
```

A flag with a swap decides who performs the refund. The others learn that they are late but do not wait for the end; if waiting is needed, it is `sync.Once`.

## A snapshot for readers

```go
package main

import (
	"fmt"
	"maps"
	"sync"
	"sync/atomic"
)

// Prices: many readers without locks, rare writers.
type Prices struct {
	current atomic.Pointer[map[string]int]
	mu      sync.Mutex // writers take turns
}

func NewPrices() *Prices {
	p := &Prices{}
	p.current.Store(&map[string]int{})
	return p
}

func (p *Prices) Get(name string) int { return (*p.current.Load())[name] }

func (p *Prices) Set(name string, price int) {
	p.mu.Lock()
	defer p.mu.Unlock()
	next := maps.Clone(*p.current.Load()) // the published map is never changed
	next[name] = price
	p.current.Store(&next)
}

func main() {
	prices := NewPrices()
	prices.Set("tea", 250)
	old := *prices.current.Load()
	prices.Set("tea", 300)
	fmt.Println("an old reader sees", old["tea"], "a new one", prices.Get("tea"))
}
```

```text
an old reader sees 250 a new one 300
```

- Readers take the pointer with one operation and read an ordinary `map`.
- The writer does not touch what is published, it makes a copy and replaces the pointer.
- An old reader calmly finishes reading the old version; the garbage collector frees the memory.

The price is a copy at every write. For settings, a price catalog, a routing table it is profitable, for frequently changed data it is not.

## Two atomic fields are not one

```go
package main

import (
	"fmt"
	"sync"
	"sync/atomic"
)

type stats struct{ count, sum int64 }

func main() {
	var count, sum atomic.Int64 // two variables: each is right, the pair is not
	var both atomic.Pointer[stats]
	both.Store(&stats{})
	stop := make(chan struct{})
	var wg sync.WaitGroup
	wg.Go(func() {
		for {
			select {
			case <-stop:
				return
			default:
			}
			count.Add(1)
			sum.Add(100)
			old := both.Load() // one writer: no CAS is needed
			both.Store(&stats{old.count + 1, old.sum + 100})
		}
	})
	broken, whole := 0, 0
	for range 1_000_000 {
		c, s := count.Load(), sum.Load()
		if s != c*100 {
			broken++
		}
		if b := both.Load(); b.sum != b.count*100 {
			whole++
		}
	}
	close(stop)
	wg.Wait()
	fmt.Println("two atomics disagree:", broken > 0, "| one snapshot disagrees:", whole > 0)
}
```

```text
two atomics disagree: true | one snapshot disagrees: false
```

Every counter is exact, but the writer manages to get between the two `Load` calls. A consistent pair is given by one pointer to an immutable structure or by a mutex.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| changing an object after publishing | a race at the readers | a new copy |
| waiting in a loop with `Load` | a busy core | a channel |
| `CompareAndSwap` without a loop where the result is needed | the update is skipped | repeat or take the failure into account |
| heavy work inside a swap loop | it is done many times | compute before the loop or use a mutex |

## Related materials

- [07 · Shared state](../07-shared-state/overview.en.md)
- [Go: the scheduler and the memory model](../../../golang/modules/16-scheduler-and-memory-model/overview.en.md)
- [Computer architecture](../../../computer-architecture/overview.en.md)

## Sources

- [sync/atomic](https://pkg.go.dev/sync/atomic)
- [The Go Memory Model](https://go.dev/ref/mem)
