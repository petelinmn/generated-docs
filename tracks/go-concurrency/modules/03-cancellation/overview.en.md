---
title: "03 · Cancellation and deadlines"
lang: en
track: go-concurrency
kind: module
doc: overview
slug: 03-cancellation
part: 1
levels: [1, 2, 3, 4]
tags: [go, context, cancellation, timeouts]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 03 · Cancellation and deadlines

🌐 [Русский](overview.ru.md) · **English**

> A `context.Context` is a common signal "no longer needed" with a deadline. It is passed as the first parameter from the entrance to the service to the last network call.

## In brief

The module is about stopping unneeded work: by a timeout, when the client leaves, when the service stops.

## Key ideas

- A context does not interrupt code by itself: the code checks `ctx.Done()` or `ctx.Err()`.
- Cancelling a parent cancels all descendants, and not the other way round.
- `cancel` is always called, usually through `defer`.
- An expired deadline and a manual cancellation are different errors.
- Work that must finish in spite of cancellation needs its own context.

## Minimal example

```go
package main

import (
	"context"
	"fmt"
	"time"
)

func main() {
	ctx, cancel := context.WithTimeout(context.Background(), 20*time.Millisecond)
	defer cancel()
	select {
	case <-time.After(time.Second):
		fmt.Println("the warehouse answered")
	case <-ctx.Done():
		fmt.Println("stopped:", ctx.Err())
	}
}
```

```text
stopped: context deadline exceeded
```

## When to use it and when not

| Situation | Solution |
|---|---|
| a network call, a database query | a context with a deadline |
| stopping a background goroutine | a context with cancellation |
| a fast function without waiting | no context is needed |
| passing parameters of a function | ordinary parameters |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `context`: cancellation, a deadline, passing along the chain |
| [2. Advanced](advanced.en.md) | causes of cancellation, `AfterFunc`, `WithoutCancel`, a time budget |
| [3. Expert](expert.en.md) | reference, the structure of the tree, values, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-concurrency 03-cancellation level 5` |
| 6. Tests | not created yet — `/learn go-concurrency 03-cancellation level 6` |

## Related materials

- [02 · Channel patterns](../02-channel-patterns/overview.en.md)
- [Go: synchronization and context](../../../golang/modules/10-synchronization-and-context/overview.en.md)
- [Go: the pool and the context in a database](../../../go-databases/modules/03-pool-and-context/overview.en.md)
