---
title: "09 · The memory model and atomics"
lang: en
track: go-concurrency
kind: module
doc: overview
slug: 09-memory-model-and-atomics
part: 3
levels: [1, 2, 3, 4]
tags: [go, memory-model, atomic, happens-before, lock-free]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 09 · The memory model and atomics

🌐 [Русский](overview.ru.md) · **English**

> The memory model says when a write of one goroutine is guaranteed to be visible to another. Without such a guarantee a read may return an old value or never see the change.

## In brief

The module is about what orders the actions of goroutines and how to use `sync/atomic`.

## Key ideas

- "Earlier by the clock" does not mean "visible": the order is created by channels, mutexes and atomic operations.
- Unprotected access is an error even if the variable takes one word.
- An atomic operation is indivisible, a sequence of two is not.
- `CompareAndSwap` in a loop changes a value with a check.
- An immutable snapshot behind an atomic pointer gives reading without locks.

## Minimal example

```go
package main

import (
	"fmt"
	"sync"
	"sync/atomic"
)

func main() {
	var sold atomic.Int64
	var wg sync.WaitGroup
	for range 1000 {
		wg.Go(func() { sold.Add(1) })
	}
	wg.Wait()
	fmt.Println(sold.Load())
}
```

```text
1000
```

## When to use it and when not

| Situation | Solution |
|---|---|
| a counter, a flag, a maximum | `sync/atomic` |
| settings: read often, changed rarely | an `atomic.Pointer` to a snapshot |
| several connected fields | a mutex |
| your own lock-free structure | almost never |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | the "happens before" order, atomic variables |
| [2. Advanced](advanced.en.md) | compare-and-swap, a snapshot through a pointer, flags |
| [3. Expert](expert.en.md) | the rules of the model, a lock-free structure, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-concurrency 09-memory-model-and-atomics level 5` |
| 6. Tests | not created yet — `/learn go-concurrency 09-memory-model-and-atomics level 6` |

## Related materials

- [07 · Shared state](../07-shared-state/overview.en.md)
- [Go: the scheduler and the memory model](../../../golang/modules/16-scheduler-and-memory-model/overview.en.md)
- [Computer architecture](../../../computer-architecture/overview.en.md)
- [06 · Atomics (Rust systems)](../../../rust-systems/modules/06-atomics/overview.en.md)
