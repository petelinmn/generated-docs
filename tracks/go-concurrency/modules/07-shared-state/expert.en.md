---
title: "07 · Shared state: expert"
lang: en
track: go-concurrency
kind: module
doc: expert
slug: 07-shared-state
part: 2
tags: [go, mutex, sync, singleflight, shared-state]
versions: "Go 1.27, golang.org/x/sync"
status: draft
updated: 2027-01-01
---

# 07 · Shared state: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## Reference

| Type | Purpose | A feature |
|---|---|---|
| `Mutex` | one participant | the zero value is ready; not reentrant |
| `RWMutex` | many readers | `RLock` cannot be raised to `Lock` |
| `WaitGroup` | wait for a group | `Go` since Go 1.25 |
| `Once`, `OnceFunc/Value/Values` | once | `OnceValue` remembers a panic |
| `Cond` | wait for a condition | `Wait` in a loop; a channel is enough more often |
| `Pool` | temporary objects | may disappear at garbage collection |
| `Map` | keys are written once and read often | `any`, no `len` |
| `singleflight.Group` | merging equal requests | the error is common too |

## How a mutex works

A free mutex is locked by one atomic operation. If it is busy, the goroutine spins for a short time hoping for a quick release, then joins the queue and falls asleep, freeing the thread.

In the **normal** mode an awakened goroutine competes with newly arrived ones and often loses: they are already on a processor. If someone waits longer than a millisecond, the mutex switches to the **starvation** mode: it is passed directly to the first in the queue. This is fairer but slower.

A mutex does not remember its owner: another goroutine may release it. Hence there is no reentrance and no hint about who holds it.

## Lock order

```go
package main

import (
	"fmt"
	"sync"
)

type Account struct {
	ID      int
	mu      sync.Mutex
	Balance int
}

// Transfer locks the accounts in the order of ID, whatever the direction is.
func Transfer(from, to *Account, sum int) bool {
	if from.ID == to.ID {
		return false // the same mutex cannot be locked twice
	}
	first, second := from, to
	if first.ID > second.ID {
		first, second = second, first
	}
	first.mu.Lock()
	defer first.mu.Unlock()
	second.mu.Lock()
	defer second.mu.Unlock()
	if from.Balance < sum {
		return false
	}
	from.Balance -= sum
	to.Balance += sum
	return true
}

func main() {
	shop, bank := &Account{ID: 1, Balance: 1000}, &Account{ID: 2, Balance: 1000}
	var wg sync.WaitGroup
	for range 1000 {
		wg.Go(func() { Transfer(shop, bank, 1) })
		wg.Go(func() { Transfer(bank, shop, 1) })
	}
	wg.Wait()
	fmt.Println("the sum is the same:", shop.Balance+bank.Balance)
}
```

```text
the sum is the same: 2000
```

A transfer from 1 to 2 and at the same time from 2 to 1: each took its first mutex and waits for the other's. A common order by number excludes a circle. The check for the same account is mandatory.

If an order cannot be set, one mutex for both objects is simpler and more reliable.

## Gotchas

A copy of a mutex:

```go
package main

import "sync"

type Stock struct {
	mu   sync.Mutex
	left int
}

func (s Stock) Take() { // a copy of Stock and of its mutex
	s.mu.Lock()
	defer s.mu.Unlock()
	s.left--
}

func main() {
	s := Stock{left: 5}
	s.Take()
	println(s.left)
}
```

```bash
go vet . 2>&1 | tail -1
```

```text
main.go:10:9: Take passes lock by value: demo/gcc07copy.Stock contains sync.Mutex
```

The others:

```go
package main

import (
	"fmt"
	"sync"
)

type Lazy struct {
	once sync.Once
	err  error
}

func main() {
	l := &Lazy{}
	attempts := 0
	connect := func() error {
		l.once.Do(func() {
			attempts++
			l.err = fmt.Errorf("attempt %d: no connection", attempts)
		})
		return l.err
	}
	connect()
	fmt.Println(connect(), "| no second attempt")

	value := sync.OnceValue(func() int { panic("bad settings") })
	for range 2 {
		func() {
			defer func() { fmt.Println("recovered:", recover()) }()
			value()
		}()
	}

	var mu sync.Mutex
	mu.Lock()
	fmt.Println("the mutex is not reentrant:", mu.TryLock())
}
```

```text
attempt 1: no connection | no second attempt
recovered: bad settings
recovered: bad settings
the mutex is not reentrant: false
```

- `Once` counts the attempt as made on an error too. Retrying after a failure needs a mutex and a flag.
- A panic in `OnceValue` repeats at every call.
- `TryLock` is almost always a sign of an unfortunate design.
- Reading a `map` during a write is not just a race: the runtime may stop the process with a `fatal error` that cannot be caught.

## Interview questions

<details>
<summary>How does a mutex differ from a channel?</summary>


A mutex protects data in place, a channel passes the data and its ownership.


</details>

<details>
<summary>Is a lock needed for reading?</summary>


Yes, if someone may write at the same time.


</details>

<details>
<summary>Why is a Go mutex not reentrant?</summary>


Reentrance hides that the rule is temporarily broken. One splits it into an outer method with a lock and an inner one without.


</details>

<details>
<summary>When is `RWMutex` worse than `Mutex`?</summary>


With short reads on many cores and with frequent writes.


</details>

<details>
<summary>What is a deadlock and how to avoid it?</summary>


A circle of waiting. A single order of locking, fewer nested locks.


</details>

<details>
<summary>When is `sync.Map` appropriate?</summary>


A key is written once and read many times, or goroutines work with different keys.


</details>

<details>
<summary>What is dangerous about `singleflight`?</summary>


A common error and a common delay: one failure goes to everyone, and so does the cancellation of the first if the context is not untied.


</details>

<details>
<summary>Why is an object pool not for connections?</summary>


The garbage collector may remove them at any moment without closing.


</details>

<details>
<summary>How to protect a structure from copying?</summary>


A mutex in a field: `go vet` finds the copying.


</details>

<details>
<summary>How not to sell more than there is on three instances of a service?</summary>


A conditional update in the database: `UPDATE … SET left = left - 1 WHERE left > 0`.


</details>

## Code review checklist

- It is visible which fields the mutex protects.
- The check and the change are under one lock.
- There is no network, channels and others' functions under it.
- References to protected data do not go outside.
- Nested locks are taken in one order.
- Methods have a pointer receiver.
- The common work of `singleflight` does not depend on the context of one client.

## Related materials

- [02 · Channel patterns](../02-channel-patterns/overview.en.md)
- [Go: synchronization and context](../../../golang/modules/10-synchronization-and-context/overview.en.md)
- [Operating systems](../../../operating-systems/overview.en.md)

## Sources

- [sync](https://pkg.go.dev/sync)
- [internal/sync/mutex.go](https://go.dev/src/internal/sync/mutex.go)
- [singleflight](https://pkg.go.dev/golang.org/x/sync/singleflight)
