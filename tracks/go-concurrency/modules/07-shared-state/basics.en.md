---
title: "07 · Shared state: basics"
lang: en
track: go-concurrency
kind: module
doc: basics
slug: 07-shared-state
part: 2
tags: [go, mutex, sync, singleflight, shared-state]
versions: "Go 1.27, golang.org/x/sync"
status: draft
updated: 2027-01-01
---

# 07 · Shared state: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [backpressure](../06-backpressure/overview.en.md) · **Time:** ~1 h

## What this module is about

There are five cups in the warehouse, and a hundred people buy at once. Without protection more will be sold than there is. After the module the reader can:

- see a race in code;
- protect data with a mutex;
- hold a lock briefly and not let the data out.

## The model: a fitting room with one key

There is one key. Whoever took it went in and locked the door, the rest wait outside. Went in, did the thing, returned the key. A **mutex** is such a key: `Lock` takes it, `Unlock` returns it.

The key works only if **everyone** uses it. One person who came in through the window breaks the agreement.

```mermaid
sequenceDiagram
  participant A as Ann
  participant S as the warehouse: 1 cup
  participant B as Bob
  A->>S: is there a cup? yes
  B->>S: is there a cup? yes
  A->>S: take, 0 left
  B->>S: take, -1 left
```

## A race

```go
package main

import (
	"fmt"
	"runtime"
	"sync"
	"sync/atomic"
)

func main() {
	left := 5
	var sold atomic.Int64
	var wg sync.WaitGroup
	for range 100 {
		wg.Go(func() {
			if left > 0 { // check
				runtime.Gosched() // another goroutine runs here
				left--            // and then act
				sold.Add(1)
			}
		})
	}
	wg.Wait()
	fmt.Println("sold more than there was:", sold.Load() > 5)
}
```

```text
sold more than there was: true
```

Another goroutine got between the check and the decrease: it saw `left > 0` too. The call of `runtime.Gosched` only makes the error frequent; without it the error appears more seldom, but under load it surely does.

Such a defect is searched for with the race detector: `go test -race`. It is described in module 08.

## Protecting a rule

```go
package main

import (
	"errors"
	"fmt"
	"maps"
	"sync"
)

var ErrNotEnough = errors.New("not enough")

type Stock struct {
	mu    sync.Mutex // protects items
	items map[string]int
}

func (s *Stock) Reserve(order map[string]int) error {
	s.mu.Lock()
	defer s.mu.Unlock()
	for product, count := range order {
		if s.items[product] < count {
			return fmt.Errorf("%s: %w", product, ErrNotEnough)
		}
	}
	for product, count := range order { // nobody has changed the stock since the check
		s.items[product] -= count
	}
	return nil
}

func (s *Stock) All() map[string]int {
	s.mu.Lock()
	defer s.mu.Unlock()
	return maps.Clone(s.items) // a copy: the map itself must not leave the lock
}

func main() {
	stock := &Stock{items: map[string]int{"tea": 3, "cup": 1}}
	fmt.Println(stock.Reserve(map[string]int{"tea": 1, "cup": 2}))
	fmt.Println(stock.Reserve(map[string]int{"tea": 2, "cup": 1}))
	fmt.Println(stock.All())
}
```

```text
cup: not enough
<nil>
map[cup:0 tea:1]
```

- The rule: an order is reserved whole or not at all, the stock is not negative. The check and the change of **both** lines stand under one lock.
- `defer s.mu.Unlock()` works at any exit.
- `mu` is written next to the data it protects and is not visible outside.
- `All` returns a copy. If it gave the `map` itself, the caller would read it without the lock.

## Holding it briefly

```go
package main

import (
	"fmt"
	"sync"
	"time"
)

type Prices struct {
	mu    sync.Mutex
	items map[string]int
}

func load(name string) int {
	time.Sleep(20 * time.Millisecond) // the network
	return len(name) * 100
}

func (p *Prices) Update(name string) {
	price := load(name) // slow work without the lock
	p.mu.Lock()
	p.items[name] = price // the lock is held for nanoseconds
	p.mu.Unlock()
}

func main() {
	prices := &Prices{items: map[string]int{}}
	start := time.Now()
	var wg sync.WaitGroup
	for _, name := range []string{"tea", "cup", "jam", "honey", "sugar"} {
		wg.Go(func() { prices.Update(name) })
	}
	wg.Wait()
	fmt.Println(prices.items)
	fmt.Println("not one by one:", time.Since(start) < 80*time.Millisecond)
}
```

```text
map[cup:300 honey:500 jam:300 sugar:500 tea:300]
not one by one: true
```

The network is before the lock, under it is only the write. If `load` is moved under `Lock`, the five updates go one after another.

## When to use it

**Suitable:** caches, counters, tables in memory, the state of an object.

**Not suitable, take something else:**

- data passes from goroutine to goroutine → a [channel](../02-channel-patterns/overview.en.md);
- one number → an atomic variable;
- the state is common for several instances of a service → a transaction in a database: a mutex works in one process.

| | A mutex | A channel | An atomic operation |
|---|---|---|---|
| Protects | any number of fields | passes ownership | one value |
| The price without contention | tens of nanoseconds | hundreds | units |
| The danger | a deadlock | a goroutine leak | wrong logic of several steps |

## Try it yourself

<details>
<summary>In `race` remove `runtime.Gosched()`. Does the error disappear?</summary>


Often the output becomes `false`, but the race remains: the result depends on luck.


</details>

<details>
<summary>In `atomicity` split the check and the write-off into two methods with their own locks. What breaks?</summary>


Between them another order takes the product, and the stock becomes negative. Each method is right, together they are not.


</details>

<details>
<summary>Call `All` inside `Reserve`. What happens?</summary>


A deadlock: a Go mutex cannot be locked again.


</details>

## Beginner mistakes

- ❌ A lock only for writing → ✅ for reading too.
- ❌ A value receiver `func (s Stock)` → ✅ a pointer: otherwise the mutex is copied too.
- ❌ A network request under a lock → ✅ before or after.
- ❌ Returning a `map` or a slice from under a lock → ✅ return a copy.

## Summary

- A race arises between a check and an action.
- A mutex protects a whole rule and stands next to the data.
- Under a lock there is short work without waiting.

**Next:** how to prove with a test that such code is right, in [module 08](../08-testing-concurrency/overview.en.md).

## Related materials

- [02 · Channel patterns](../02-channel-patterns/overview.en.md)
- [Go: synchronization and context](../../../golang/modules/10-synchronization-and-context/overview.en.md)
- [Operating systems](../../../operating-systems/overview.en.md)

## Sources

- [sync](https://pkg.go.dev/sync)
- [Go Wiki: Mutex or channel](https://go.dev/wiki/MutexOrChannel)
- [Introducing the Go Race Detector](https://go.dev/blog/race-detector)
