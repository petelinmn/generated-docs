---
title: "03 · Cancellation and deadlines: advanced"
lang: en
track: go-concurrency
kind: module
doc: advanced
slug: 03-cancellation
part: 1
tags: [go, context, cancellation, timeouts]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 03 · Cancellation and deadlines: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## The cause of cancellation

```go
package main

import (
	"context"
	"errors"
	"fmt"
)

var errClientLeft = errors.New("the client closed the page")

func main() {
	ctx, cancel := context.WithCancelCause(context.Background())
	cancel(errClientLeft)
	cancel(errors.New("the second cause is ignored"))

	fmt.Println(ctx.Err())
	fmt.Println(context.Cause(ctx))
	child, stop := context.WithCancel(ctx)
	defer stop()
	fmt.Println(errors.Is(context.Cause(child), errClientLeft))
}
```

```text
context canceled
the client closed the page
true
```

`ctx.Err()` answers only "cancelled" or "the deadline has expired". `context.Cause` returns the real cause, and descendants see it too. The first one counts. For deadlines there are `WithTimeoutCause` and `WithDeadlineCause`.

## Making cancellable what is not

```go
package main

import (
	"context"
	"fmt"
	"io"
	"net"
	"time"
)

// read makes a blocking read cancellable: the connection knows nothing about ctx.
func read(ctx context.Context, conn net.Conn) error {
	stop := context.AfterFunc(ctx, func() { conn.SetReadDeadline(time.Now()) })
	defer stop()
	_, err := io.ReadAll(conn)
	if ctx.Err() != nil {
		return context.Cause(ctx)
	}
	return err
}

func main() {
	silent, other := net.Pipe()
	defer other.Close()
	ctx, cancel := context.WithTimeout(context.Background(), 20*time.Millisecond)
	defer cancel()
	fmt.Println(read(ctx, silent))
}
```

```text
context deadline exceeded
```

`context.AfterFunc` runs a function in its own goroutine when the context is cancelled. Here it breaks a blocking read through the deadline of the connection. `stop` removes the subscription if the work finished earlier. `sync.Cond` is woken and files are closed in the same way.

## Work that must not be dropped

```go
package main

import (
	"context"
	"fmt"
	"sync"
	"time"
)

type traceKey struct{}

func main() {
	request, cancel := context.WithCancel(context.WithValue(context.Background(), traceKey{}, "trace-7"))
	var wg sync.WaitGroup
	wg.Go(func() { // the audit must be written even if the client has left
		ctx, stop := context.WithTimeout(context.WithoutCancel(request), time.Second)
		defer stop()
		time.Sleep(20 * time.Millisecond)
		fmt.Println("audit:", ctx.Value(traceKey{}), ctx.Err())
	})
	cancel()
	fmt.Println("request:", request.Err())
	wg.Wait()
}
```

```text
request: context canceled
audit: trace-7 <nil>
```

`context.WithoutCancel` keeps the values (the trace number, the user) but not the cancellation and the deadline. Be sure to add your own deadline: otherwise such work may last forever. If the result must not be lost at all, a background goroutine is not enough, a queue is needed.

## A time budget

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"time"
)

var errNoTime = errors.New("not enough time to start")

// withReserve leaves part of the time for the caller's own work.
func withReserve(ctx context.Context, reserve, minimum time.Duration) (context.Context, context.CancelFunc, error) {
	deadline, ok := ctx.Deadline()
	if !ok {
		ctx, cancel := context.WithCancel(ctx)
		return ctx, cancel, nil
	}
	if time.Until(deadline)-reserve < minimum {
		return nil, nil, errNoTime
	}
	ctx, cancel := context.WithDeadline(ctx, deadline.Add(-reserve))
	return ctx, cancel, nil
}

func main() {
	for _, limit := range []time.Duration{200 * time.Millisecond, 60 * time.Millisecond} {
		ctx, cancel := context.WithTimeout(context.Background(), limit)
		call, stop, err := withReserve(ctx, 50*time.Millisecond, 20*time.Millisecond)
		if err != nil {
			fmt.Println(limit, err)
		} else {
			deadline, _ := call.Deadline()
			fmt.Println(limit, "the call gets", time.Until(deadline).Round(10*time.Millisecond))
			stop()
		}
		cancel()
	}
}
```

```text
200ms the call gets 150ms
60ms not enough time to start
```

If 10 ms are left for the answer, there is no sense in starting a call of 50 ms: it will only load the neighboring service. From top to bottom the deadline shrinks, and at every level a reserve remains for processing the answer or for a fallback.

Deadlines between services are passed by gRPC; for HTTP you pass the deadline in a header yourself.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| every call has a timeout and there is no common one | the sum exceeds what the client waits | a common deadline from above |
| the `ctx` of a request in a background goroutine | the work is cut after the answer | `WithoutCancel` and your own deadline |
| a cancellation error is logged as a failure | false alarms | distinguish `context.Canceled` |
| `cancel` in a loop through `defer` | the release only at the end of the function | move the step to a function |

## Related materials

- [02 · Channel patterns](../02-channel-patterns/overview.en.md)
- [Go: synchronization and context](../../../golang/modules/10-synchronization-and-context/overview.en.md)
- [Go: the pool and the context in a database](../../../go-databases/modules/03-pool-and-context/overview.en.md)

## Sources

- [context.Cause](https://pkg.go.dev/context#Cause)
- [context.AfterFunc](https://pkg.go.dev/context#AfterFunc)
- [context.WithoutCancel](https://pkg.go.dev/context#WithoutCancel)
