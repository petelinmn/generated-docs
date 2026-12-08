---
title: "10 · Synchronization and context: expert"
lang: en
track: golang
kind: module
doc: expert
slug: 10-synchronization-and-context
part: 2
tags: [golang, mutex, atomic, context, synchronization]
versions: "Go 1.27; golang.org/x/sync 0.25.0"
status: draft
updated: 2026-12-08
---

# 10 · Synchronization and context: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Subtleties of the primitives.

## RWMutex

```go
package main

import (
	"fmt"
	"sync"
)

func main() {
	var mu sync.RWMutex
	mu.RLock()
	fmt.Println("second reader:", mu.TryRLock())
	fmt.Println("writer while reading:", mu.TryLock())
	mu.RUnlock()
	mu.RUnlock()
	fmt.Println("writer now:", mu.TryLock())
	fmt.Println("reader while writing:", mu.TryRLock())
}
```

```text
second reader: true
writer while reading: false
writer now: true
reader while writing: false
```

`RWMutex` pays off with long and frequent reads; for short ones a plain mutex is often faster. A waiting writer keeps new readers out, so a recursive `RLock` can deadlock. A read lock cannot be upgraded to a write lock.

## Copying

`main.go`:

```go
package main

import "sync"

type Counter struct {
	mu sync.Mutex
	n  int
}

func (c Counter) Value() int { // value receiver copies the mutex
	c.mu.Lock()
	defer c.mu.Unlock()
	return c.n
}

func main() {
	var c Counter
	println(c.Value())
}
```

```console
$ go vet ./...
main.go:10:9: Value passes lock by value: learn.Counter contains sync.Mutex
```

The same applies to `WaitGroup`, `Once`, `Cond` and atomics: do not copy them after first use. Hence pointer receivers for such types.

## The rest of the toolbox

| Type | For | Catch |
|---|---|---|
| `sync.Map` | keys written once and read often, or goroutines using disjoint keys | otherwise worse than a `map` plus mutex |
| `sync.Pool` | reusing temporary objects | contents may vanish at any GC |
| `sync.Cond` | waiting for a condition, `Wait` in a loop | a channel is often simpler |
| `atomic.Value` | a value of any type | the type cannot change |
| `context.WithDeadline` | an absolute deadline | a child cannot extend its parent's |

- Never pass `nil` as a context: there are `context.Background()` and `context.TODO()`.
- Cancellation is cooperative: code that does not check `ctx` carries on.
- Prevent deadlocks with a single lock acquisition order.

## Interview questions

<details><summary>1. What is a data race?</summary>

Unordered access involving a write.

→ [basics](basics.en.md#a-data-race)

</details>

<details><summary>2. Is `sync.Mutex` reentrant?</summary>

No.

→ [basics](basics.en.md#a-mutex-next-to-its-data)

</details>

<details><summary>3. Why `defer cancel()`?</summary>

It releases the context's resources.

→ [basics](basics.en.md#context-cancellation-and-deadlines)

</details>

<details><summary>4. Does cancelling a child cancel the parent?</summary>

No.

→ [advanced](advanced.en.md#the-context-tree)

</details>

<details><summary>5. What belongs in context values?</summary>

Request-scoped data.

→ [advanced](advanced.en.md#causes-values-and-afterfunc)

</details>

<details><summary>6. When is an atomic not enough?</summary>

When an invariant spans several values.

→ [advanced](advanced.en.md#atomics)

</details>

<details><summary>7. What does `errgroup.WithContext` do?</summary>

Cancels the context on the first error.

→ [advanced](advanced.en.md#errgroup)

</details>

<details><summary>8. Can `RLock` be upgraded to `Lock`?</summary>

No.

→ [expert](expert.en.md#rwmutex)

</details>

<details><summary>9. Why not copy a struct with a mutex?</summary>

The copy has its own mutex state.

→ [expert](expert.en.md#copying)

</details>

<details><summary>10. What is `sync.Pool` for?</summary>

Reusing temporary objects.

→ [expert](expert.en.md#the-rest-of-the-toolbox)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [09 · Goroutines and channels](../../modules/09-goroutines-and-channels/overview.en.md)
- [07 · Testing](../../modules/07-testing/overview.en.md)
- [C# synchronization primitives](../../../csharp/modules/18a-synchronization-primitives/overview.en.md)
- [Python concurrency](../../../python/modules/15-concurrency/overview.en.md)
- [Reliability patterns](../../../system-design/modules/09-reliability-patterns/overview.en.md)

## Sources

- [sync package](https://pkg.go.dev/sync)
- [sync/atomic](https://pkg.go.dev/sync/atomic)
- [context package](https://pkg.go.dev/context)
- [Context blog](https://go.dev/blog/context)
- [errgroup](https://pkg.go.dev/golang.org/x/sync/errgroup)
- [Race detector](https://go.dev/doc/articles/race_detector)
