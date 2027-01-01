---
title: "09 · The memory model and atomics: basics"
lang: en
track: go-concurrency
kind: module
doc: basics
slug: 09-memory-model-and-atomics
part: 3
tags: [go, memory-model, atomic, happens-before, lock-free]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 09 · The memory model and atomics: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [testing](../08-testing-concurrency/overview.en.md), [shared state](../07-shared-state/overview.en.md) · **Time:** ~1 h

## What this module is about

One goroutine counts processed orders, another shows the number on a screen once a second. It seems that it will see a fresh value, even if late. The language does not promise it. After the module the reader can:

- determine whether a write is visible to another goroutine;
- use atomic counters and flags;
- tell the atomicity of an operation from the correctness of an algorithm.

## The model: a board and notebooks

Every employee has a notebook, and there is a common board in the corridor. An employee writes into the notebook first and moves it to the board when convenient. Another one does not copy from the board at once either. For information to surely arrive, an event is needed: "I have moved everything, look", and a colleague who heard it.

The notebooks are the registers and caches of a processor, and also the rearrangements made by the compiler. The event is a synchronization operation.

```mermaid
sequenceDiagram
  participant A as goroutine A
  participant M as synchronization
  participant B as goroutine B
  A->>A: settings = …
  A->>M: ready.Store(true)
  M->>B: ready.Load() returned true
  B->>B: reads settings
  Note over A,B: the write happens before the read
```

## A write that is not visible

```go
package main

import (
	"fmt"
	"sync/atomic"
	"time"
)

func main() {
	plain := 0
	var exact atomic.Int64
	go func() {
		for {
			plain++ // the compiler sees no reader in this goroutine
		}
	}()
	go func() {
		for {
			exact.Add(1)
		}
	}()
	time.Sleep(200 * time.Millisecond)
	fmt.Println("plain:", plain)
	fmt.Println("atomic has moved:", exact.Load() > 0)
}
```

```text
plain: 0
atomic has moved: true
```

In 200 ms the goroutine went through the loop millions of times, and there is still 0 in memory. The compiler sees that nobody reads `plain` inside this goroutine and has the right not to write intermediate values. For one goroutine it is unnoticeable, for two it is an error. In the same way a loop `for !ready {}` with an ordinary variable has the right never to notice the change.

## Lost updates

```go
package main

import (
	"fmt"
	"sync"
	"sync/atomic"
)

func main() {
	plain := 0
	var exact atomic.Int64
	var wg sync.WaitGroup
	for range 8 {
		wg.Go(func() {
			for range 1_000_000 {
				plain++ // read, add, write: three steps
				exact.Add(1)
			}
		})
	}
	wg.Wait()
	fmt.Println("plain counter lost updates:", plain < 8_000_000)
	fmt.Println("atomic counter:", exact.Load())
}
```

```text
plain counter lost updates: true
atomic counter: 8000000
```

`plain++` is a read, an addition and a write. Two goroutines read 7, both wrote 8: one sale disappeared. `Add` does everything in one indivisible action of the processor.

## Publishing data

```go
package main

import (
	"fmt"
	"runtime"
	"sync/atomic"
)

type Settings struct{ Currency string }

var (
	settings *Settings // an ordinary variable
	ready    atomic.Bool
)

func main() {
	go func() {
		settings = &Settings{Currency: "EUR"} // 1
		ready.Store(true)                     // 2
	}()
	for !ready.Load() { // 3: sees the value written in 2
		runtime.Gosched()
	}
	fmt.Println(settings.Currency) // 4: 1 happens before it
}
```

```text
EUR
```

`settings` is an ordinary variable, but the program is right:

1. In one goroutine the order is seen as written: 1 before 2.
2. `Load` returned the value written by `Store`: 2 before 3.
3. 3 before 4. So 1 is before 4, and `settings` is visible completely.

Such a relation is called **"happens before"**. It is also created by sending to a channel and receiving, `Unlock` and the next `Lock`, starting a goroutine, a `WaitGroup`. The loop is here for clarity: in real code one waits for a channel.

## When to use it

**Suitable:** counters and metrics, a stop flag, numbers, a maximum, a snapshot of settings.

**Not suitable, take something else:**

- two connected values change → a [mutex](../07-shared-state/overview.en.md);
- an event must be awaited → a channel: a loop with `Load` burns the processor.

| | Atomic | A mutex | A channel |
|---|---|---|---|
| Protects | one value | any section | a transfer |
| Waiting | impossible | yes | yes |
| The price | a few nanoseconds | tens | hundreds |
| Easy to make a mistake | yes, in the logic | less | less |

## Try it yourself

<details>
<summary>In `spin` add a call `time.Sleep(time.Millisecond)` to the first loop. What changes?</summary>


Most likely `plain` begins to grow: the call prevents the compiler from removing the write. The error remained but hid, which is why such races survive until production.


</details>

<details>
<summary>In `publish` swap lines 1 and 2. What may happen?</summary>


The reader sees `ready`, but `settings` is still `nil`: a panic.


</details>

<details>
<summary>In `lost` start one goroutine instead of eight. Are updates lost?</summary>


No: inside one goroutine the order is strict.


</details>

## Beginner mistakes

- ❌ "An `int` is written as a whole, so it is safe" → ✅ the race remains: the write may be invisible.
- ❌ `n.Store(n.Load() + 1)` → ✅ `n.Add(1)`.
- ❌ A part of accesses is atomic, a part is ordinary → ✅ the type `atomic.Int64` does not let you make this mistake.
- ❌ `time.Sleep` instead of synchronization → ✅ sleeping creates no order.

## Summary

- Visibility is created by synchronization and not by time.
- An atomic type is for one independent value.
- Everything written before a `Store` is visible after the `Load` that returned this value.

**Next:** the service hung and is silent; how to learn where the goroutines stand is in [module 10](../10-debugging/overview.en.md).

## Related materials

- [07 · Shared state](../07-shared-state/overview.en.md)
- [Go: the scheduler and the memory model](../../../golang/modules/16-scheduler-and-memory-model/overview.en.md)
- [Computer architecture](../../../computer-architecture/overview.en.md)

## Sources

- [The Go Memory Model](https://go.dev/ref/mem)
- [sync/atomic](https://pkg.go.dev/sync/atomic)
