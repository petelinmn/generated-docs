---
title: "01 · The goroutine lifecycle"
lang: en
track: go-concurrency
kind: module
doc: overview
slug: 01-goroutine-lifecycle
part: 1
levels: [1, 2, 3, 4]
tags: [go, goroutines, concurrency, panic, goroutine-leak]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 01 · The goroutine lifecycle

🌐 [Русский](overview.ru.md) · **English**

> Starting a goroutine is easy, it is harder to say when it will finish. Every goroutine must have an owner that stops it and waits for it.

## In brief

The module is about the birth and death of goroutines: how to wait, how to ask to stop, what a panic does and where leaks come from.

## Key ideas

- The program ends together with `main` without waiting for the other goroutines.
- `sync.WaitGroup` waits for a group, `wg.Go` starts and counts a goroutine.
- A goroutine cannot be stopped from outside: it is asked by a signal and leaves by itself.
- A panic in any goroutine ends the whole program.
- A goroutine stuck on a channel forever is a memory leak.

## Minimal example

```go
package main

import (
	"fmt"
	"sync"
)

func main() {
	var wg sync.WaitGroup
	wg.Go(func() { fmt.Println("order is packed") })
	wg.Wait() // without it main could finish first
	fmt.Println("done")
}
```

```text
order is packed
done
```

## When to use it and when not

| Situation | Solution |
|---|---|
| several independent waits: the network, the disk | goroutines and a `WaitGroup` |
| a short calculation | an ordinary call |
| background work for the whole life of the program | a goroutine with an owner and a `Close` method |
| thousands of tasks with heavy work | a limited pool |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | starting, waiting, the owner, a stop signal |
| [2. Advanced](advanced.en.md) | panics, errors, leaks and the `goroutineleak` profile |
| [3. Expert](expert.en.md) | states and the stack, `Goexit`, structured concurrency, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-concurrency 01-goroutine-lifecycle level 5` |
| 6. Tests | not created yet — `/learn go-concurrency 01-goroutine-lifecycle level 6` |

## Related materials

- [Go: goroutines and channels](../../../golang/modules/09-goroutines-and-channels/overview.en.md)
- [Go: the scheduler and the memory model](../../../golang/modules/16-scheduler-and-memory-model/overview.en.md)
