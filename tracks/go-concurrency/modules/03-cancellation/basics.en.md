---
title: "03 · Cancellation and deadlines: basics"
lang: en
track: go-concurrency
kind: module
doc: basics
slug: 03-cancellation
part: 1
tags: [go, context, cancellation, timeouts]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 03 · Cancellation and deadlines: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [channel patterns](../02-channel-patterns/overview.en.md) · **Time:** ~1 h

## What this module is about

A customer opened the page of an order and closed it in a second. The service goes on asking the warehouse, computing recommendations, holding a connection to the database, for nobody. Under load such work pushes the useful one out. After the module the reader can:

- set a deadline for a whole chain of calls;
- cancel work by hand;
- write a function that reacts to cancellation.

## The model: an assignment with a note

A note is attached to an assignment: "needed by 15:00; if I call, drop it". The employee makes a copy of the note for every assistant. An assistant can shorten the deadline ("I need it by 14:30") but not extend it. The call cancels the work of everyone who got a copy.

A **context** is such a note: a deadline, a cancellation signal and a little information about the request.

```mermaid
flowchart TB
  B["Background"] --> R["a request: 2 s"]
  R --> A["the warehouse: 500 ms"]
  R --> P["the payment"]
  P --> D["a database query"]
  R -. "cancellation goes down" .-> D
```

The root of the tree is `context.Background()`. Every `With…` function creates a descendant.

## Cancelling by hand

```go
package main

import (
	"context"
	"fmt"
	"sync"
	"time"
)

// watch checks the stock until it is asked to stop.
func watch(ctx context.Context, shop string) {
	ticker := time.NewTicker(10 * time.Millisecond)
	defer ticker.Stop()
	for {
		select {
		case <-ctx.Done():
			fmt.Println(shop, "stopped:", ctx.Err())
			return
		case <-ticker.C:
			// ask the warehouse
		}
	}
}

func main() {
	ctx, cancel := context.WithCancel(context.Background())
	var wg sync.WaitGroup
	wg.Go(func() { watch(ctx, "Riga") })
	time.Sleep(25 * time.Millisecond)
	cancel() // everyone who got ctx is notified
	wg.Wait()
}
```

```text
Riga stopped: context canceled
```

- `ctx.Done()` is a channel that closes on cancellation. So it stands in `select` next to the work.
- `cancel()` does not wait: it only gives the signal. Waiting for the exit is the job of a `WaitGroup`.
- `ctx.Err()` tells the reason: `context canceled`.

## A deadline for a chain

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"time"
)

func query(ctx context.Context, name string, takes time.Duration) (string, error) {
	select {
	case <-time.After(takes): // the work itself
		return name, nil
	case <-ctx.Done():
		return "", fmt.Errorf("%s: %w", name, ctx.Err())
	}
}

func orderPage(ctx context.Context) error {
	if _, err := query(ctx, "client", 10*time.Millisecond); err != nil {
		return err
	}
	_, err := query(ctx, "recommendations", time.Second)
	return err
}

func main() {
	ctx, cancel := context.WithTimeout(context.Background(), 50*time.Millisecond)
	defer cancel()
	err := orderPage(ctx)
	fmt.Println(err)
	fmt.Println("timed out:", errors.Is(err, context.DeadlineExceeded))
}
```

```text
recommendations: context deadline exceeded
timed out: true
```

- The deadline of 50 ms is set once at the top and covers both operations together.
- Every function takes `ctx` as the **first parameter** and passes it on. This is a convention of the whole ecosystem.
- The error is wrapped with `%w`: it is visible where the work stopped, and `errors.Is` still recognizes an expired deadline.

## A real network call

The standard library already knows how to stop: the HTTP client, `database/sql`, `exec.CommandContext`.

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"net/http"
	"net/http/httptest"
	"time"
)

func main() {
	left := make(chan string, 1)
	warehouse := httptest.NewServer(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		select {
		case <-time.After(time.Second):
			fmt.Fprint(w, "5 pieces")
		case <-r.Context().Done(): // the client has gone
			left <- "the server stopped working too"
		}
	}))
	defer warehouse.Close()

	ctx, cancel := context.WithTimeout(context.Background(), 50*time.Millisecond)
	defer cancel()
	request, _ := http.NewRequestWithContext(ctx, http.MethodGet, warehouse.URL, nil)
	_, err := http.DefaultClient.Do(request)
	fmt.Println("timed out:", errors.Is(err, context.DeadlineExceeded))
	fmt.Println(<-left)
}
```

```text
timed out: true
the server stopped working too
```

The client stopped waiting and closed the connection. The server learned about it through `r.Context()` and stopped working too. The context went through the network without additional code.

## A calculation

A loop without waiting will not notice cancellation by itself. It needs a check:

```go
package main

import (
	"context"
	"fmt"
	"time"
)

func sumPrices(ctx context.Context, prices []int) (int, error) {
	total := 0
	for i, price := range prices {
		if i%1000 == 0 { // a check on every step would cost more
			if err := ctx.Err(); err != nil {
				return 0, fmt.Errorf("stopped at %d: %w", i, err)
			}
		}
		total += price
	}
	return total, nil
}

func main() {
	ctx, cancel := context.WithTimeout(context.Background(), time.Minute)
	fmt.Println(sumPrices(ctx, make([]int, 5000)))
	cancel()
	fmt.Println(sumPrices(ctx, make([]int, 5000)))
}
```

```text
0 <nil>
0 stopped at 0: context canceled
```

## When to use it

**Suitable:** everything that waits for the network, the disk, a lock, a queue; background goroutines; long calculations.

**Not suitable, take something else:**

- keeping a context in a field of a structure → pass it as a parameter: every call has its own;
- passing settings and dependencies through a context → explicit parameters;
- stopping a whole service → a context from `signal.NotifyContext` plus waiting.

| | A context | A `stop` channel | A client timeout |
|---|---|---|---|
| A deadline | yes | separately | yes |
| A chain of calls | yes | passed by hand | only one call |
| The reason | `Err`, `Cause` | no | a timeout error |
| A counterpart | [CancellationToken in C#](../../../csharp/modules/10-async-await/overview.en.md) | — | — |

## Try it yourself

<details>
<summary>Reduce the deadline in `chain` to 5 ms. Where does the work stop?</summary>


At the first step: `client: context deadline exceeded`.


</details>

<details>
<summary>What does `errors.Is(err, context.Canceled)` print in the same example?</summary>


`false`: an expired deadline is `DeadlineExceeded`.


</details>

<details>
<summary>Remove `defer cancel()` and run `go vet`. What does it say?</summary>


`the cancel function is not used on all paths (possible context leak)`. The timer and the link to the parent would live until the deadline expires.


</details>

## Beginner mistakes

- ❌ `cancel()` is not called → ✅ `defer cancel()` right after the creation.
- ❌ `context.Background()` inside a handler → ✅ pass the `ctx` that came, otherwise the chain breaks.
- ❌ Expecting cancellation to kill a goroutine → ✅ the code checks `Done` itself.
- ❌ `nil` instead of a context → ✅ `context.TODO()` if it is not clear yet.

## Summary

- A context is a deadline and a cancellation signal for a tree of calls.
- The first parameter, passed on, `cancel` is always called.
- Waiting and a long loop check cancellation themselves.

**Next:** there are thousands of tasks, and the database can stand twenty connections, in [module 04](../04-worker-pools/overview.en.md).

## Related materials

- [02 · Channel patterns](../02-channel-patterns/overview.en.md)
- [Go: synchronization and context](../../../golang/modules/10-synchronization-and-context/overview.en.md)
- [Go: the pool and the context in a database](../../../go-databases/modules/03-pool-and-context/overview.en.md)

## Sources

- [context](https://pkg.go.dev/context)
- [Go Concurrency Patterns: Context](https://go.dev/blog/context)
- [Canceling in-progress operations](https://go.dev/doc/database/cancel-operations)
