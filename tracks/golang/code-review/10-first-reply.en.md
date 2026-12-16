---
title: "10 · The first successful reply"
lang: en
track: golang
kind: code-review
doc: task
slug: 10-first-reply
part: 3
tags: [code-review]
versions: "Go 1.27"
status: draft
updated: 2026-12-16
---


# 10 · The first successful reply 🔴

🌐 [Русский](10-first-reply.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A request is sent to several replicas. Requirements:

- The first **successful** reply is returned.
- If every replica replied with an error, an error is returned.
- The caller's `context` cancels the wait.
- After returning, the other requests are cancelled and no goroutine is left hanging.
- An empty list of replicas is an error.

## Code

`firstreply.go`:

```go
package firstreply

import "context"

type Replica func(ctx context.Context) (string, error)

func First(ctx context.Context, replicas []Replica) (string, error) {
	results := make(chan string)

	for _, replica := range replicas {
		go func() {
			value, err := replica(context.Background())
			if err == nil {
				results <- value
			}
		}()
	}

	return <-results, nil
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**3 problems:** 2 blockers and 1 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 8 · blocker · the losing goroutines hang for ever**

The unbuffered channel is read once. Every other successful goroutine blocks on send and never ends: a leak on every call. Give it a buffer of `len(replicas)`.

**PR comment:** "Blocker: leaked goroutines, add a buffer"

</details>

<details><summary>Problem 2</summary>

**Line 12 · important · the caller's context is not passed**

The replicas get `Background` and never learn of cancellation; superfluous requests keep loading the servers. Do `ctx, cancel := context.WithCancel(ctx)`, `defer cancel()` and pass it.

**PR comment:** "Pass a cancellable `ctx`"

</details>

<details><summary>Problem 3</summary>

**Line 19 · blocker · the wait may never end**

If every replica fails or the list is empty, nobody writes to the channel. Cancellation has no effect either. Send errors too, count the replies and wait with `select` on `ctx.Done()`.

**PR comment:** "Blocker: hangs if all replicas fail"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 10.** Since Go 1.22 every iteration has its own `replica` variable, so the goroutines get different replicas. Passing it as an argument is no longer needed.

</details>

<details><summary>Comments that do not count</summary>

Sending to all replicas at once multiplies the load; the second one is often added after a delay (hedged requests). A panic in a replica takes the process down.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/firstreply/firstreply.go](code/fixed/firstreply/firstreply.go), [code/tests/firstreply/firstreply_test.go](code/tests/firstreply/firstreply_test.go).

```bash
cd tracks/golang/code-review/code
go test ./tests/firstreply
```

</details>

<details><summary>Related materials</summary>

- [09 · Goroutines and channels](../modules/09-goroutines-and-channels/overview.en.md)
- [10 · Synchronization and context](../modules/10-synchronization-and-context/overview.en.md)

</details>

<details><summary>Sources</summary>

- [context.WithCancel](https://pkg.go.dev/context#WithCancel)
- [Go Concurrency Patterns: Context](https://go.dev/blog/context)

</details>
