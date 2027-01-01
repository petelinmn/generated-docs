---
title: "07 · Shared state"
lang: en
track: go-concurrency
kind: module
doc: overview
slug: 07-shared-state
part: 2
levels: [1, 2, 3, 4]
tags: [go, mutex, sync, singleflight, shared-state]
versions: "Go 1.27, golang.org/x/sync"
status: draft
updated: 2027-01-01
---

# 07 · Shared state

🌐 [Русский](overview.ru.md) · **English**

> If several goroutines change memory, the access must be put in order. A mutex makes a check and a change one action.

## In brief

The module is about protecting shared data and about the ready tools of the `sync` package.

## Key ideas

- A race is a simultaneous access to memory where at least one writes.
- A mutex protects a rule about data and not a single variable.
- Under a lock one does not wait for the network and does not call someone else's code.
- `OnceValue` is a one-time preparation, `singleflight` is one request for all who wait.
- Several mutexes are always locked in the same order.

## Minimal example

```go
package main

import (
	"fmt"
	"sync"
)

type Stock struct {
	mu   sync.Mutex
	left int
}

func (s *Stock) Take() bool {
	s.mu.Lock()
	defer s.mu.Unlock()
	if s.left == 0 {
		return false
	}
	s.left--
	return true
}

func main() {
	stock := &Stock{left: 5}
	var wg sync.WaitGroup
	for range 100 {
		wg.Go(func() { stock.Take() })
	}
	wg.Wait()
	fmt.Println("left:", stock.left)
}
```

```text
left: 0
```

## When to use it and when not

| Situation | Solution |
|---|---|
| a counter, a flag | an atomic variable |
| several connected fields | a mutex |
| passing the ownership of data | a channel |
| the data does not change after creation | no protection is needed |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a race, a mutex, protecting an invariant |
| [2. Advanced](advanced.en.md) | `RWMutex`, `Once`, `Pool`, `singleflight`, a cache |
| [3. Expert](expert.en.md) | `sync` reference, how a mutex works, lock order, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-concurrency 07-shared-state level 5` |
| 6. Tests | not created yet — `/learn go-concurrency 07-shared-state level 6` |

## Related materials

- [02 · Channel patterns](../02-channel-patterns/overview.en.md)
- [Go: synchronization and context](../../../golang/modules/10-synchronization-and-context/overview.en.md)
- [Operating systems](../../../operating-systems/overview.en.md)
