---
title: "10 · Synchronization and context: advanced"
lang: en
track: golang
kind: module
doc: advanced
slug: 10-synchronization-and-context
part: 2
tags: [golang, mutex, atomic, context, synchronization]
versions: "Go 1.27; golang.org/x/sync 0.25.0"
status: draft
updated: 2026-12-08
---

# 10 · Synchronization and context: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). The context tree, primitives and errgroup.

## The context tree

```go
package main

import (
	"context"
	"fmt"
	"time"
)

func main() {
	parent, cancelParent := context.WithCancel(context.Background())
	child, cancelChild := context.WithTimeout(parent, time.Hour)
	defer cancelChild()
	sibling, cancelSibling := context.WithCancel(parent)

	cancelSibling()
	fmt.Println("parent:", parent.Err(), "| child:", child.Err(), "| sibling:", sibling.Err())
	cancelParent() // cancellation flows downwards only
	fmt.Println("parent:", parent.Err(), "| child:", child.Err())
}
```

```text
parent: <nil> | child: <nil> | sibling: context canceled
parent: context canceled | child: context canceled
```

## Causes, values and AfterFunc

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"time"
)

var errShutdown = errors.New("server is shutting down")

type key struct{} // an unexported type prevents key collisions

func main() {
	base := context.WithValue(context.Background(), key{}, "request-42")
	ctx, cancel := context.WithCancelCause(base)

	stop := context.AfterFunc(ctx, func() { fmt.Println("after func: closing resources") })
	defer stop()
	detached := context.WithoutCancel(ctx) // keeps values, ignores cancellation

	cancel(errShutdown)
	time.Sleep(10 * time.Millisecond)

	fmt.Println("err:", ctx.Err())
	fmt.Println("cause:", context.Cause(ctx))
	fmt.Println("detached:", detached.Err(), detached.Value(key{}))
}
```

```text
after func: closing resources
err: context canceled
cause: server is shutting down
detached: <nil> request-42
```

Context values are for request-scoped data (a trace id, the user), not for optional function parameters.

## One-time initialization

```go
package main

import (
	"fmt"
	"sync"
)

var config = sync.OnceValue(func() string {
	fmt.Println("loading configuration")
	return "debug=false"
})

func main() {
	var wg sync.WaitGroup
	for range 5 {
		wg.Go(func() { config() })
	}
	wg.Wait()
	fmt.Println(config())
}
```

```text
loading configuration
debug=false
```

There are also `sync.Once`, `sync.OnceFunc` and `sync.OnceValues`. If the function panics, later `OnceValue` calls panic too.

## Atomics

```go
package main

import (
	"fmt"
	"sync"
	"sync/atomic"
)

type Settings struct{ Limit int }

func main() {
	var requests atomic.Int64
	var current atomic.Pointer[Settings]
	current.Store(&Settings{Limit: 10})

	var wg sync.WaitGroup
	for range 1000 {
		wg.Go(func() {
			requests.Add(1)
			_ = current.Load().Limit // readers see a whole old or new value
		})
	}
	wg.Go(func() { current.Store(&Settings{Limit: 20}) })
	wg.Wait()
	fmt.Println(requests.Load(), current.Load().Limit)
}
```

```text
1000 20
```

An atomic protects one value. If an invariant ties several fields together, use a mutex or swap the whole struct atomically, as with `Settings` here.

## errgroup

`main.go`:

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"time"

	"golang.org/x/sync/errgroup"
)

func fetch(ctx context.Context, name string, d time.Duration, fail bool) error {
	select {
	case <-time.After(d):
	case <-ctx.Done():
		fmt.Println(name, "stopped early")
		return ctx.Err()
	}
	if fail {
		return errors.New(name + " failed")
	}
	fmt.Println(name, "done")
	return nil
}

func main() {
	group, ctx := errgroup.WithContext(context.Background())
	group.Go(func() error { return fetch(ctx, "users", 10*time.Millisecond, false) })
	group.Go(func() error { return fetch(ctx, "orders", 50*time.Millisecond, true) })
	group.Go(func() error { return fetch(ctx, "reports", 5*time.Second, false) })
	fmt.Println("first error:", group.Wait())
}
```

```console
$ go run .
users done
reports stopped early
first error: orders failed
```

The first error cancels the shared context, the other tasks stop, and `Wait` returns that error. `group.SetLimit(n)` bounds concurrency. The package lives outside the standard library: `golang.org/x/sync`.

## Related materials

- [Expert theory](expert.en.md)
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
