---
title: "08 · Testing concurrent code: expert"
lang: en
track: go-concurrency
kind: module
doc: expert
slug: 08-testing-concurrency
part: 2
tags: [go, synctest, race-detector, testing, goroutine-leak]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 08 · Testing concurrent code: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## synctest reference

| Call | What it does |
|---|---|
| `synctest.Test(t, fn)` | runs `fn` in a new bubble, waits for the exit of all goroutines |
| `synctest.Wait()` | waits until all other goroutines are durably blocked |
| `synctest.Sleep(d)` | `time.Sleep(d)` and `Wait` together, since Go 1.27 |

The time starts at midnight UTC on January 1, 2000. The functions `T.Run`, `T.Parallel` and `T.Deadline` must not be called inside a bubble.

## What "durably blocked" means

A goroutine is blocked **durably** if only a goroutine of the same bubble can wake it.

| Durably | Not durably |
|---|---|
| sending to and reading a channel created in the bubble | `sync.Mutex`, `RWMutex` |
| a `select` of such channels | network and file input-output |
| `time.Sleep`, `sync.Cond.Wait` | system calls, cgo |
| `WaitGroup.Wait` if the group is from the bubble | a channel created outside |

If all are durably blocked and there is a timer, the time jumps. If there is no timer, it is a deadlock and the test fails. If at least one waits not durably, the bubble waits for a real event.

```go
package shop

import (
	"sync"
	"testing"
	"testing/synctest"
	"time"
)

func TestStartTime(t *testing.T) {
	synctest.Test(t, func(t *testing.T) {
		t.Log(time.Now().UTC())
	})
}

func TestMutexIsNotDurable(t *testing.T) {
	synctest.Test(t, func(t *testing.T) {
		var mu sync.Mutex
		mu.Lock()
		go func() {
			mu.Lock() // the bubble does not count this as durable waiting
			mu.Unlock()
		}()
		start := time.Now()
		time.AfterFunc(0, mu.Unlock)
		time.Sleep(time.Second)
		t.Log("slept", time.Since(start))
	})
}
```

```bash
go test -v .
```

```text
    gotcha_test.go:12: 2000-01-01 00:00:00 +0000 UTC
--- PASS: TestStartTime (0.00s)
    gotcha_test.go:27: slept 1s
--- PASS: TestMutexIsNotDurable (0.00s)
PASS
ok  	demo/gcc08g	0.3s
```

A sleeping goroutine left after the function of the test has returned is an error too: the clock has stopped, and it will not wake up.

The mutex is excluded deliberately: it is held briefly, and a goroutine outside the bubble may own a common lock.

## How the race detector works

The compiler inserts a call before every memory access. The library (ThreadSanitizer) keeps a vector clock for every goroutine and the last accesses for every cell. If two accesses are not ordered and one of them is a write, it is a race even if they did not happen at the same time.

- Memory grows 5–10 times, time 2–20 times (data of the documentation).
- There are no false alarms for ordinary Go code: every message is an error.
- It does not see a logical race: two locks are right separately, and the stock is negative ([module 07](../07-shared-state/overview.en.md)).
- The limit is 8128 simultaneously living goroutines.

## Interview questions

<details>
<summary>Why is `time.Sleep` in a test bad?</summary>


It is either too long or, on a busy machine, not enough.


</details>

<details>
<summary>How does `synctest` understand that the clock can be moved?</summary>


All goroutines of the bubble are durably blocked.


</details>

<details>
<summary>Why `Wait` if there is `Sleep` inside a bubble?</summary>


Several goroutines wake up at once after a `Sleep`; `Wait` lets the others finish.


</details>

<details>
<summary>The detector found nothing. Are there no races?</summary>


None on the executed paths of this run.


</details>

<details>
<summary>Can a service be released with `-race`?</summary>


On one instance with a part of the load yes, at the price of memory and speed. Everywhere no.


</details>

<details>
<summary>How to check that a goroutine has not leaked?</summary>


A `synctest` bubble, the goleak library or a goroutine profile.


</details>

<details>
<summary>Why is a mutex not considered durable waiting?</summary>


It may be shared with code outside the bubble, and it is usually awaited for moments.


</details>

<details>
<summary>How to check a rare interleaving?</summary>


Stop one participant on a channel at the right place and run the other.


</details>

<details>
<summary>How does a logical race differ from a data race?</summary>


The access is protected, but the decision is made on an outdated check.


</details>

<details>
<summary>How to test code with a real socket?</summary>


A connection in memory (`net.Pipe`, `NewTestServer`) or waiting for a condition with a time limit.


</details>

## Code review checklist

- There is no `Sleep` for waiting for goroutines outside a bubble in tests.
- A test ends all its goroutines.
- Structures with locks have a parallel property test.
- The build runs `-race`.
- Dangerous interleavings have separate tests.
- `t.Fatal` is called only from the goroutine of the test.

## Related materials

- [07 · Shared state](../07-shared-state/overview.en.md)
- [Go: testing](../../../golang/modules/07-testing/overview.en.md)
- [Go web: testing](../../../go-web/modules/09-testing/overview.en.md)

## Sources

- [testing/synctest](https://pkg.go.dev/testing/synctest)
- [Data Race Detector](https://go.dev/doc/articles/race_detector)
- [Go 1.27 Release Notes](https://go.dev/doc/go1.27)
