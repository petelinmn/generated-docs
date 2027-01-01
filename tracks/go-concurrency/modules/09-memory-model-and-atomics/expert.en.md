---
title: "09 · The memory model and atomics: expert"
lang: en
track: go-concurrency
kind: module
doc: expert
slug: 09-memory-model-and-atomics
part: 3
tags: [go, memory-model, atomic, happens-before, lock-free]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 09 · The memory model and atomics: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## The rules of the memory model

| Action | Happens before |
|---|---|
| `go f()` | the start of `f` |
| a send to a channel | the completion of the corresponding receive |
| closing a channel | a receive that returned the sign of closing |
| a receive from an **unbuffered** channel | the completion of the send |
| the kth receive from a channel with buffer C | the completion of the (k+C)th send |
| `Unlock` | a subsequent `Lock` |
| the completion of `f` in `once.Do(f)` | the return of any `once.Do` |
| an atomic write | an atomic read that saw it |
| `wg.Done` | the return of the `Wait` it unblocked |
| the exit of a goroutine | **nothing**: a channel or a `WaitGroup` is needed |

The rule about the (k+C)th send is what makes a buffered channel a semaphore.

**The main guarantee:** a program without races behaves as if all goroutines ran in turn on one processor. The atomic operations of Go are sequentially consistent: all goroutines see them in one common order. There are no relaxed variants as in C++ or [Rust](../../../rust/overview.en.md).

## What happens in a race

The behavior is limited: reading a value of at most a machine word returns something really written and not an invention. But values of several words, interfaces, slices, strings, may be assembled from two writes: the pointer from one, the length from another. Then memory is corrupted. There are no harmless races.

## A lock-free structure

```go
package main

import (
	"fmt"
	"sync"
	"sync/atomic"
)

type node[T any] struct {
	value T
	next  *node[T]
}

// Stack is the Treiber stack.
type Stack[T any] struct{ head atomic.Pointer[node[T]] }

func (s *Stack[T]) Push(value T) {
	n := &node[T]{value: value} // always a new node
	for {
		n.next = s.head.Load()
		if s.head.CompareAndSwap(n.next, n) {
			return
		}
	}
}

func (s *Stack[T]) Pop() (T, bool) {
	for {
		top := s.head.Load()
		if top == nil {
			var zero T
			return zero, false
		}
		if s.head.CompareAndSwap(top, top.next) {
			return top.value, true
		}
	}
}

func main() {
	var stack Stack[int]
	var wg sync.WaitGroup
	for i := range 1000 {
		wg.Go(func() { stack.Push(i) })
	}
	wg.Wait()
	var sum, count atomic.Int64
	for range 8 {
		wg.Go(func() {
			for value, ok := stack.Pop(); ok; value, ok = stack.Pop() {
				sum.Add(int64(value))
				count.Add(1)
			}
		})
	}
	wg.Wait()
	fmt.Println(count.Load(), sum.Load())
}
```

```text
1000 499500
```

The Treiber stack: the top is changed by a swap. In languages with manual memory freeing the **ABA problem** lies in wait here: the top is the same by address, but the node is already different. In Go a node is not freed while there is a reference to it, and a new one is created every time, so the code is right.

In practice such a stack seldom outruns a slice with a mutex: every `Push` allocates memory, and all goroutines fight for one top. "Lock-free" is a guarantee of progress and not of speed.

## sync/atomic reference

| Type | Methods |
|---|---|
| `Int32`, `Int64`, `Uint32`, `Uint64`, `Uintptr` | `Load`, `Store`, `Add`, `Swap`, `CompareAndSwap`, `And`, `Or` |
| `Bool` | `Load`, `Store`, `Swap`, `CompareAndSwap` |
| `Pointer[T]` | `Load`, `Store`, `Swap`, `CompareAndSwap` |
| `Value` | any type, but always the same one |

## Gotchas

```go
package main

import (
	"fmt"
	"sync/atomic"
	"unsafe"
)

type Limits struct {
	on    atomic.Bool
	total atomic.Int64
}

func main() {
	var n atomic.Int64
	n.Store(5)
	n.Store(n.Load() + 1) // two atomic steps, not one
	fmt.Println(n.Load(), "swap returns the old value:", n.Swap(0))

	var flags atomic.Uint32
	old := flags.Or(0b100)
	fmt.Printf("%b -> %b\n", old, flags.Load())

	var v atomic.Value
	v.Store("text")
	func() {
		defer func() { fmt.Println(recover()) }()
		v.Store(42)
	}()
	fmt.Println("the field is aligned to", unsafe.Offsetof(Limits{}.total))
}
```

```text
6 swap returns the old value: 6
0 -> 100
sync/atomic: store of inconsistently typed value into Value
the field is aligned to 8
```

- `atomic.Value` panics at a change of the type; `Pointer[T]` is checked at compile time.
- `atomic.Int64` is aligned to 8 bytes by itself on 32-bit systems too; an ordinary `int64` with the functions `atomic.AddInt64` is not.
- Atomic types must not be copied: `go vet` warns.
- There are no fractional atomic numbers: `math.Float64bits` and a `Uint64` with a swap loop.

## Interview questions

<details>
<summary>What is "happens before"?</summary>


A partial order of actions: if a write is before a read and there is no other write between them, the read must see it.


</details>

<details>
<summary>Is it safe to read an `int` while it is being written?</summary>


No. It is a race: the compiler may not reread the value.


</details>

<details>
<summary>Is a write made by a goroutine visible after `wg.Wait()`?</summary>


Yes: `Done` is before the return of `Wait`.


</details>

<details>
<summary>When is an atomic operation worse than a mutex?</summary>


When there are several values or the decision is complex; and under strong contention with a long loop.


</details>

<details>
<summary>What is ABA and why is it rare in Go?</summary>


The value returned to the former one, and the swap succeeded by mistake. The garbage collector does not reuse the address of a living node. With numbers and your own pool of nodes the problem is possible.


</details>

<details>
<summary>Why is double checking with an ordinary flag wrong?</summary>


The flag may become visible before the data. An atomic flag or `sync.Once` is needed.


</details>

<details>
<summary>How is a snapshot through `atomic.Pointer` better than `RWMutex`?</summary>


Readers write nothing to shared memory and do not wait for the writer.


</details>

<details>
<summary>Does the exit of a goroutine guarantee the visibility of its writes?</summary>


No, synchronization is needed.


</details>

<details>
<summary>Is there a relaxed order in Go?</summary>


No, all atomic operations are sequentially consistent.


</details>

<details>
<summary>How to prove that lock-free code is right?</summary>


Find a "happens before" chain for every read, check under `-race` and a load. If there is no chain, take a mutex.


</details>

## Code review checklist

- The synchronization is named for every shared read.
- The types `atomic.Int64` are used and not functions over `int64`.
- A published object does not change.
- Connected fields are not spread over two atomics.
- There is no waiting in a loop.
- Your own lock-free algorithm is justified by a measurement.

## Related materials

- [07 · Shared state](../07-shared-state/overview.en.md)
- [Go: the scheduler and the memory model](../../../golang/modules/16-scheduler-and-memory-model/overview.en.md)
- [Computer architecture](../../../computer-architecture/overview.en.md)

## Sources

- [The Go Memory Model](https://go.dev/ref/mem)
- [sync/atomic](https://pkg.go.dev/sync/atomic)
- [Updating the Go Memory Model](https://research.swtch.com/gomm)
