---
title: "03 · Cancellation and deadlines: expert"
lang: en
track: go-concurrency
kind: module
doc: expert
slug: 03-cancellation
part: 1
tags: [go, context, cancellation, timeouts]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 03 · Cancellation and deadlines: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## Reference

| Function | Purpose |
|---|---|
| `Background`, `TODO` | the root; "not decided yet" |
| `WithCancel`, `WithCancelCause` | manual cancellation, with a cause |
| `WithTimeout`, `WithDeadline`, `…Cause` | a deadline; a duration or a moment |
| `WithValue` | a value of the request |
| `WithoutCancel` | the values without the cancellation and the deadline |
| `AfterFunc` | an action on cancellation |
| `Cause` | the cause |
| `signal.NotifyContext` | cancellation by an OS signal |
| `errgroup.WithContext` | cancellation on the first error |
| `t.Context()`, `b.Context()` | the context of a test, cancelled before `Cleanup` |

## How the tree is built

Every `With…` creates a node with a reference to the parent. A cancellable node writes itself into the list of descendants of the nearest cancellable ancestor; `cancel` closes its own `Done` channel and walks over the descendants. So the cancellation of a wide tree takes time proportional to the number of descendants, and a forgotten `cancel` leaves the node in the list of a long-living parent: this is the leak of a context.

`Value` goes up the chain to the root comparing keys: the search is linear, and deep chains in a hot place are noticeable. The `Done` channel is created at the first access; for `Background` it is `nil`, and a `select` on it just waits for the rest.

## Values

```go
package main

import (
	"context"
	"fmt"
)

type userKey struct{} // a private type: no one else can have the same key

func WithUser(ctx context.Context, name string) context.Context {
	return context.WithValue(ctx, userKey{}, name)
}

func User(ctx context.Context) (string, bool) {
	name, ok := ctx.Value(userKey{}).(string)
	return name, ok
}

func main() {
	ctx := WithUser(context.Background(), "Ann")
	inner := WithUser(ctx, "admin")
	fmt.Println(User(ctx))
	fmt.Println(User(inner))
	fmt.Println(User(context.Background()))
}
```

```text
Ann true
admin true
 false
```

The key is your own unexported type, outside there are access functions. A context holds what belongs to the request and passes through the layers: the trace number, the user, the language. What is optional for the work of a function goes there; what it cannot work without is a parameter.

## Gotchas

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"time"
)

func main() {
	parent, cancelParent := context.WithTimeout(context.Background(), 10*time.Millisecond)
	defer cancelParent()
	child, cancelChild := context.WithTimeout(parent, time.Hour) // cannot outlive the parent
	defer cancelChild()
	deadline, _ := child.Deadline()
	fmt.Println("an hour for the child:", time.Until(deadline) > time.Minute)

	done, cancel := context.WithCancel(context.Background())
	cancel()
	wins := 0
	ready := make(chan int, 1000)
	for range 1000 {
		ready <- 1
	}
	for range 1000 {
		select { // both are ready: cancellation is not preferred
		case <-done.Done():
		case <-ready:
			wins++
		}
	}
	fmt.Println("work after cancellation:", wins > 0)

	fmt.Println(errors.Is(context.DeadlineExceeded, context.Canceled))
	late, stop := context.WithTimeoutCause(context.Background(), 0, errors.New("the bank is slow"))
	defer stop()
	<-late.Done()
	fmt.Println(late.Err(), "|", context.Cause(late))
}
```

```text
an hour for the child: false
work after cancellation: true
false
context deadline exceeded | the bank is slow
```

- A descendant cannot extend the deadline of the parent.
- When both are ready, `select` may choose the work and not the cancellation: check `ctx.Err()` before an expensive step.
- `DeadlineExceeded` does not equal `Canceled`. Errors of network packages are checked with `errors.Is`.
- `WithTimeout(ctx, 0)` is cancelled at once.
- Cancellation does not roll back what has been done: what was written to the database before it remains if there was no transaction.

The outcome of a cancelled request is unknown: the server might have done the work. Only [idempotent](../../../distributed-systems/overview.en.md) operations may be repeated.

## Interview questions

<details>
<summary>Why is a context passed as a parameter and not kept in a structure?</summary>


It belongs to one call; the lifetime of a stored one is unclear. The exception is objects that themselves represent a request.


</details>

<details>
<summary>Why call `cancel` if the deadline will expire anyway?</summary>


To free the timer and the place in the parent's list at once.


</details>

<details>
<summary>How to cancel a loop of calculations?</summary>


Check `ctx.Err()` from time to time.


</details>

<details>
<summary>What is cancelled when a descendant is cancelled?</summary>


Only it and its descendants.


</details>

<details>
<summary>How does `Err` differ from `Cause`?</summary>


`Err` is one of two standard errors, `Cause` is the cause passed on cancellation.


</details>

<details>
<summary>How to stop a service on SIGTERM?</summary>


`signal.NotifyContext`, wait for `Done`, call `Shutdown` with a new context and its own deadline: the old one is already cancelled.


</details>

<details>
<summary>May a context be passed to a background task?</summary>


The context of a request may not: it is cancelled with the answer. `WithoutCancel` and a new deadline.


</details>

<details>
<summary>What to put into `WithValue`?</summary>


Data of the request for cross-cutting needs. Not dependencies and not parameters.


</details>

<details>
<summary>Is a context safe for several goroutines?</summary>


Yes, its methods can be called simultaneously.


</details>

<details>
<summary>How to tell a cancellation by the client from your own timeout?</summary>


Through `Cause` or by checking `ctx.Err()` of the outer context separately from the inner one.


</details>

## Code review checklist

- `ctx` is the first parameter and is passed to all waits.
- `defer cancel()` stands right after `With…`.
- There is no `context.Background()` inside a request without an explanation.
- The common deadline is set at the entrance, the nested ones are shorter.
- A cancellation by the client is not counted as an error of the service.
- The keys of values are private types.
- Background work has its own deadline.

## Related materials

- [02 · Channel patterns](../02-channel-patterns/overview.en.md)
- [Go: synchronization and context](../../../golang/modules/10-synchronization-and-context/overview.en.md)
- [Go: the pool and the context in a database](../../../go-databases/modules/03-pool-and-context/overview.en.md)

## Sources

- [context](https://pkg.go.dev/context)
- [Contexts and structs](https://go.dev/blog/context-and-structs)
- [os/signal.NotifyContext](https://pkg.go.dev/os/signal#NotifyContext)
