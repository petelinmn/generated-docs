---
title: "Exercises: 08 · Testing concurrent code"
lang: en
track: go-concurrency
kind: module
doc: exercises
slug: 08-testing-concurrency
part: 2
tags: [go, synctest, race-detector, testing, goroutine-leak]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Exercises: 08 · Testing concurrent code

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. A search with a pause

**Task:** `Debounce` sends the last entered value when the input has been still for 300 ms. Check the exact moment of sending.

<details>
<summary>Hint</summary>


The timer is started anew at every value.


</details>

<details>
<summary>Solution</summary>


```go
package shop

import (
	"testing"
	"testing/synctest"
	"time"
)

// Debounce sends the last value when there have been no new ones for the pause.
func Debounce(in <-chan string, pause time.Duration) <-chan string {
	out := make(chan string)
	go func() {
		defer close(out)
		var last string
		var quiet <-chan time.Time
		for {
			select {
			case value, ok := <-in:
				if !ok {
					return
				}
				last, quiet = value, time.After(pause)
			case <-quiet:
				out <- last
				quiet = nil
			}
		}
	}()
	return out
}

func TestDebounce(t *testing.T) {
	synctest.Test(t, func(t *testing.T) {
		in := make(chan string)
		defer close(in)
		out := Debounce(in, 300*time.Millisecond)
		start := time.Now()
		for _, text := range []string{"t", "te", "tea"} {
			in <- text
			time.Sleep(100 * time.Millisecond)
		}
		if got := <-out; got != "tea" || time.Since(start) != 500*time.Millisecond {
			t.Error(got, time.Since(start))
		}
	})
}
```

```bash
go test .
```

```text
ok  	demo/gcc08h	0.3s
```

The last value came at the 200th millisecond, the sending is at the 500th.


</details>

## 2. Fix a leak

**Task:** fix `firstPrice` from advanced so that the test in a bubble passes.

<details>
<summary>Hint</summary>


Every answer needs a place even if it is not read.


</details>

<details>
<summary>Solution</summary>


```go
package shop

import (
	"testing"
	"testing/synctest"
	"time"
)

func firstPrice(shops ...func() int) int {
	prices := make(chan int, len(shops)) // a place for every answer
	for _, ask := range shops {
		go func() { prices <- ask() }()
	}
	return <-prices
}

func TestFirstPrice(t *testing.T) {
	synctest.Test(t, func(t *testing.T) {
		start := time.Now()
		got := firstPrice(
			func() int { time.Sleep(time.Second); return 100 },
			func() int { time.Sleep(time.Minute); return 90 },
		)
		if got != 100 || time.Since(start) != time.Second {
			t.Error(got, time.Since(start))
		}
		time.Sleep(time.Hour) // let the slower shop answer and leave
	})
}
```

```bash
go test .
```

```text
ok  	demo/gcc08i	0.3s
```

The second goroutine slept through its minute of fake time, put the answer into the buffer and left.


</details>

## 3. Moments of retries

**Task:** check that `Retry` with a pause of 1 s makes attempts at seconds 0, 1, 3 and 7.

<details>
<summary>Hint</summary>


Record `time.Since(start)` inside the function.


</details>

<details>
<summary>Solution</summary>


```go
package shop

import (
	"context"
	"errors"
	"slices"
	"testing"
	"testing/synctest"
	"time"
)

func Retry(ctx context.Context, attempts int, pause time.Duration, fn func() error) error {
	var err error
	for i := range attempts {
		if err = fn(); err == nil {
			return nil
		}
		if i < attempts-1 {
			select {
			case <-time.After(pause << i):
			case <-ctx.Done():
				return ctx.Err()
			}
		}
	}
	return err
}

func TestPauses(t *testing.T) {
	synctest.Test(t, func(t *testing.T) {
		start := time.Now()
		var moments []time.Duration
		err := Retry(t.Context(), 4, time.Second, func() error {
			moments = append(moments, time.Since(start))
			return errors.New("busy")
		})
		want := []time.Duration{0, time.Second, 3 * time.Second, 7 * time.Second}
		if err == nil || !slices.Equal(moments, want) {
			t.Error(err, moments)
		}
	})
}
```

```bash
go test .
```

```text
ok  	demo/gcc08j	0.3s
```


</details>

## 4. Cancellation during a payment

**Task:** prove with a test that an order cancelled while the bank is thinking does not become paid.

<details>
<summary>Hint</summary>


The bank waits for a channel; `synctest.Wait` guarantees that the payment has reached it.


</details>

<details>
<summary>Solution</summary>


```go
package shop

import (
	"sync"
	"testing"
	"testing/synctest"
)

type Order struct {
	mu    sync.Mutex
	state string
}

// Pay asks the bank without the lock and checks the state again afterwards.
func (o *Order) Pay(bank func()) bool {
	bank()
	o.mu.Lock()
	defer o.mu.Unlock()
	if o.state != "new" {
		return false
	}
	o.state = "paid"
	return true
}

func (o *Order) Cancel() {
	o.mu.Lock()
	defer o.mu.Unlock()
	if o.state == "new" {
		o.state = "cancelled"
	}
}

func TestCancelDuringPayment(t *testing.T) {
	synctest.Test(t, func(t *testing.T) {
		order := &Order{state: "new"}
		answer := make(chan struct{})
		var paid bool
		go func() { paid = order.Pay(func() { <-answer }) }()
		synctest.Wait() // the payment is waiting for the bank
		order.Cancel()
		close(answer)
		synctest.Wait()
		if paid || order.state != "cancelled" {
			t.Error(paid, order.state)
		}
	})
}
```

```bash
go test .
```

```text
ok  	demo/gcc08k	0.3s
```

In a real shop the money has been charged by this moment: a refund is needed too.


</details>
