---
title: "04 · Worker pools and bounded parallelism"
lang: en
track: go-concurrency
kind: module
doc: overview
slug: 04-worker-pools
part: 1
levels: [1, 2, 3, 4]
tags: [go, worker-pool, semaphore, errgroup]
versions: "Go 1.27, golang.org/x/sync"
status: draft
updated: 2027-01-01
---

# 04 · Worker pools and bounded parallelism

🌐 [Русский](overview.ru.md) · **English**

> Goroutines are cheap, and connections to a database, memory and other people's services are not. Parallelism is limited by a number of workers or places.

## In brief

The module is about doing many tasks without starting all of them at once and without losing errors.

## Key ideas

- A pool is N goroutines reading one channel of tasks.
- A semaphore is N places; a goroutine starts when a place is free.
- `errgroup` is waiting, the first error, cancellation and a limit in one type.
- The size is set by the narrowest resource and not by the number of tasks.
- The channel of results is closed by the one who waited for all workers.

## Minimal example

```go
package main

import (
	"fmt"

	"golang.org/x/sync/errgroup"
)

func main() {
	var g errgroup.Group
	g.SetLimit(2) // at most two at the same time
	totals := make([]int, 5)
	for i := range totals {
		g.Go(func() error {
			totals[i] = (i + 1) * 100
			return nil
		})
	}
	fmt.Println(g.Wait(), totals)
}
```

```text
<nil> [100 200 300 400 500]
```

## When to use it and when not

| Situation | Solution |
|---|---|
| thousands of requests to the network or a database | `errgroup` with a limit |
| a constant stream of tasks in a service | a long-living pool |
| three independent calls | `errgroup` without a limit |
| tasks of microseconds | process in a row or in batches |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a worker pool, a semaphore from a channel, `errgroup` |
| [2. Advanced](advanced.en.md) | errors of tasks, the size of a pool, a long-living pool, weights |
| [3. Expert](expert.en.md) | reference, a comparison, gotchas, a review example, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-concurrency 04-worker-pools level 5` |
| 6. Tests | not created yet — `/learn go-concurrency 04-worker-pools level 6` |

## Related materials

- [03 · Cancellation and deadlines](../03-cancellation/overview.en.md)
- [Go: goroutines and channels](../../../golang/modules/09-goroutines-and-channels/overview.en.md)
- [Go: the pool and the context in a database](../../../go-databases/modules/03-pool-and-context/overview.en.md)
