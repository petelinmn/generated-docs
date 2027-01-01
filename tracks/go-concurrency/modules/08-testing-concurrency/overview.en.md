---
title: "08 · Testing concurrent code"
lang: en
track: go-concurrency
kind: module
doc: overview
slug: 08-testing-concurrency
part: 2
levels: [1, 2, 3, 4]
tags: [go, synctest, race-detector, testing, goroutine-leak]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 08 · Testing concurrent code

🌐 [Русский](overview.ru.md) · **English**

> A test with goroutines and time is often slow and random. `testing/synctest` gives a fake clock and a point "everyone has frozen", the race detector finds unprotected access.

## In brief

The module is about fast and repeatable tests for code with goroutines, timers and cancellation.

## Key ideas

- Inside `synctest.Test` time moves only when all goroutines wait: a day passes instantly.
- `synctest.Wait` waits until the other goroutines stop.
- A remaining goroutine fails the test: leaks are visible at once.
- `-race` finds races only in what was executed.
- `time.Sleep` for waiting for a goroutine is a source of random failures.

## Minimal example

```go
package shop

import "time"

// Remind calls send if the order has not been paid in a day.
func Remind(paid <-chan struct{}, send func()) {
	select {
	case <-paid:
	case <-time.After(24 * time.Hour):
		send()
	}
}
```

```go
package shop

import (
	"testing"
	"testing/synctest"
	"time"
)

func TestRemindAfterDay(t *testing.T) {
	synctest.Test(t, func(t *testing.T) {
		start, sent := time.Now(), false
		Remind(make(chan struct{}), func() { sent = true })
		if !sent || time.Since(start) != 24*time.Hour {
			t.Fatal("sent:", sent, "after", time.Since(start))
		}
	})
}
```

```bash
go test -v .
```

```text
=== RUN   TestRemindAfterDay
--- PASS: TestRemindAfterDay (0.00s)
PASS
ok  	demo/gcc08a	0.3s
```

## When to use it and when not

| Situation | Solution |
|---|---|
| timers, cancellation, background goroutines | `synctest` |
| unprotected access to memory | `go test -race` |
| a real network, processes, a database | an ordinary test that waits for a condition |
| sequential code | an ordinary test |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `testing/synctest`, the race detector |
| [2. Advanced](advanced.en.md) | finding leaks, a controlled order, a stress test, HTTP |
| [3. Expert](expert.en.md) | how a bubble works, durable blocking, limits of the detector, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-concurrency 08-testing-concurrency level 5` |
| 6. Tests | not created yet — `/learn go-concurrency 08-testing-concurrency level 6` |

## Related materials

- [07 · Shared state](../07-shared-state/overview.en.md)
- [Go: testing](../../../golang/modules/07-testing/overview.en.md)
- [Go web: testing](../../../go-web/modules/09-testing/overview.en.md)
