---
title: "08 · Testing concurrent code: basics"
lang: en
track: go-concurrency
kind: module
doc: basics
slug: 08-testing-concurrency
part: 2
tags: [go, synctest, race-detector, testing, goroutine-leak]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 08 · Testing concurrent code: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [shared state](../07-shared-state/overview.en.md), [tests in Go](../../../golang/modules/07-testing/overview.en.md) · **Time:** ~1 h

## What this module is about

The shop refreshes prices every minute in the background. Nobody runs a test that waits for a minute. A test with `time.Sleep(50 * time.Millisecond)` fails once in a hundred runs on a busy server, and people begin to rerun it without looking. After the module the reader can:

- check code with timers instantly and precisely;
- wait for a goroutine without `Sleep`;
- run the race detector and understand its limits.

## The model: a film set

In a film an assistant moves the hands of the wall clock. The scene "a day has passed" is shot at once: when all actors have finished talking and frozen, the assistant moves the hands to the nearest event. A `synctest` **bubble** is such a set: its own clock, its own goroutines, and time moves only when everyone waits.

```mermaid
flowchart LR
  A["all goroutines of the bubble wait"] --> B["the clock jumps to the nearest timer"]
  B --> C["the awakened goroutine works"]
  C --> A
```

## A background refresh

```go
package shop

import (
	"context"
	"sync"
	"time"
)

// Prices refreshes the price in the background every minute until ctx is cancelled.
type Prices struct {
	mu    sync.Mutex
	value int
	done  chan struct{}
}

func Start(ctx context.Context, load func() int) *Prices {
	p := &Prices{value: load(), done: make(chan struct{})}
	go func() {
		defer close(p.done)
		ticker := time.NewTicker(time.Minute)
		defer ticker.Stop()
		for {
			select {
			case <-ticker.C:
				value := load()
				p.mu.Lock()
				p.value = value
				p.mu.Unlock()
			case <-ctx.Done():
				return
			}
		}
	}()
	return p
}

func (p *Prices) Get() int {
	p.mu.Lock()
	defer p.mu.Unlock()
	return p.value
}
```

```go
package shop

import (
	"context"
	"testing"
	"testing/synctest"
	"time"
)

func TestRefresh(t *testing.T) {
	synctest.Test(t, func(t *testing.T) {
		ctx, cancel := context.WithCancel(t.Context())
		price := 100
		prices := Start(ctx, func() int { price += 10; return price })

		time.Sleep(59 * time.Second)
		if got := prices.Get(); got != 110 {
			t.Errorf("before a minute: %d", got)
		}
		time.Sleep(time.Second)
		synctest.Wait() // the refresher has finished its step
		if got := prices.Get(); got != 120 {
			t.Errorf("after a minute: %d", got)
		}

		cancel()
		synctest.Wait()
		select {
		case <-prices.done:
		default:
			t.Error("the goroutine is still running")
		}
	})
}
```

```bash
go test -v .
```

```text
=== RUN   TestRefresh
--- PASS: TestRefresh (0.00s)
PASS
ok  	demo/gcc08b	0.3s
```

- `time.Sleep(59 * time.Second)` inside a bubble takes no real time and lasts **exactly** 59 seconds.
- Right after the 60th second two woke up: the test and the refresher. `synctest.Wait()` waits until the background goroutine finishes its step and falls asleep again. Only then does the check make sense.
- The code of the shop knows nothing about the test: it calls the ordinary `time.NewTicker`.
- After `cancel()` and `Wait` the channel `done` is closed: the goroutine has left. If it had not, the test would fail by itself.

## The race detector

```go
package shop

import (
	"sync"
	"testing"
)

type Counter struct{ n int }

func (c *Counter) Add() { c.n++ } // no protection

func TestCounter(t *testing.T) {
	var c Counter
	var wg sync.WaitGroup
	for range 2 {
		wg.Go(c.Add)
	}
	wg.Wait()
	if c.n != 2 {
		t.Error(c.n)
	}
}
```

```bash
go test .
```

```text
ok  	demo/gcc08c	0.3s
```

The test passes although `Add` is not protected. Two goroutines almost never collide. The detector looks not at the result but at the memory accesses themselves:

```bash
go test -race ./...
```

It prints `WARNING: DATA RACE`, two places in the code, the write and the interfering access, and ends the test with an error.

> ⚠️ Check: the detector needs cgo and a C compiler; the `-race` command was not run in this material.

It finds only the races that happened during the run. So a test must really work in several goroutines, and `-race` is always on in the build.

## When to use it

**Suitable:** retries, timeouts, caches with a lifetime, batches by time, stopping a service.

**Not suitable, take something else:**

- the code accesses a real network or a process → replace it with `net.Pipe`, `httptest.NewTestServer` or wait for a condition with a limit;
- logic without time and goroutines → separate it and check with an ordinary test.

| | `Sleep` in a test | A clock as a parameter | `synctest` |
|---|---|---|---|
| Speed | slow | fast | fast |
| Random failures | yes | no | no |
| Changing the code | no | yes | no |
| Waiting for a goroutine | a guess | a separate channel | `Wait` |

## Try it yourself

<details>
<summary>Remove `synctest.Wait()` after the 60th second. What changes?</summary>


The test may read the old price: the order of the two awakened ones is not defined.


</details>

<details>
<summary>Remove `cancel()` and the `Wait` after it. Does the test pass?</summary>


Yes: `t.Context()` is cancelled at the end of the test, and the goroutine leaves. With `context.Background()` the test would fail.


</details>

<details>
<summary>Replace `24 * time.Hour` in the first example with a year. How much longer does the test run?</summary>


Just as instantly.


</details>

## Beginner mistakes

- ❌ A `Sleep` "to be sure it is in time" → ✅ `synctest.Wait` or a completion channel.
- ❌ `t.Fatal` from another goroutine → ✅ `t.Error` or return the error to the test.
- ❌ Rerunning a failed test until it is green → ✅ look for a race.
- ❌ "The test passed, so there are no races" → ✅ `-race` and a parallel load.

## Summary

- `synctest` makes tests with time instant and precise.
- `Wait` replaces guesses that a goroutine was in time.
- The race detector complements tests but sees only what was executed.

**Next:** why an unprotected read may return anything, in [module 09](../09-memory-model-and-atomics/overview.en.md).

## Related materials

- [07 · Shared state](../07-shared-state/overview.en.md)
- [Go: testing](../../../golang/modules/07-testing/overview.en.md)
- [Go web: testing](../../../go-web/modules/09-testing/overview.en.md)

## Sources

- [testing/synctest](https://pkg.go.dev/testing/synctest)
- [Testing concurrent code with testing/synctest](https://go.dev/blog/synctest)
- [Data Race Detector](https://go.dev/doc/articles/race_detector)
