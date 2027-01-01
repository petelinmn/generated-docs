---
title: "08 · Testing concurrent code: advanced"
lang: en
track: go-concurrency
kind: module
doc: advanced
slug: 08-testing-concurrency
part: 2
tags: [go, synctest, race-detector, testing, goroutine-leak]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 08 · Testing concurrent code: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## A leak fails the test

```go
package shop

import (
	"testing"
	"testing/synctest"
	"time"
)

// firstPrice leaks: the slower shop waits for a reader forever.
func firstPrice(shops ...func() int) int {
	prices := make(chan int)
	for _, ask := range shops {
		go func() { prices <- ask() }()
	}
	return <-prices
}

func TestFirstPrice(t *testing.T) {
	synctest.Test(t, func(t *testing.T) {
		got := firstPrice(
			func() int { time.Sleep(time.Second); return 100 },
			func() int { time.Sleep(time.Minute); return 90 },
		)
		if got != 100 {
			t.Error(got)
		}
		time.Sleep(time.Hour) // the slower shop has answered too
	})
}
```

```bash
go test . 2>&1 | grep -m 1 deadlock
```

```text
panic: deadlock: main bubble goroutine has exited but blocked goroutines remain [recovered, repanicked]
```

The answer is right, but the second goroutine stayed at sending forever. The `Sleep` at the end is needed for the slow shop to answer: after the function of the test has returned, the clock of the bubble no longer runs. A bubble cannot end while someone in it waits without hope, and it reports this. The fix is in exercise 2. Outside a bubble leaks are searched for with a goroutine profile: [module 10](../10-debugging/overview.en.md).

## A controlled order

A rare coincidence, the cancellation of an order during the payment, is not waited for but **built**: a fake bank stands on a channel, the test calls `synctest.Wait()`, cancels the order and only then releases the bank. The finished test is in exercise 4. This way every dangerous interleaving gets its own test.

## A load with a check of a rule

When there are too many interleavings, a property is checked: whatever happens, the sum of goods is the same.

```go
package shop

import (
	"math/rand/v2"
	"sync"
	"testing"
)

type Stock struct {
	mu   sync.Mutex
	left map[string]int
}

func (s *Stock) Move(from, to string, n int) {
	s.mu.Lock()
	defer s.mu.Unlock()
	if s.left[from] >= n {
		s.left[from] -= n
		s.left[to] += n
	}
}

func TestTotalIsKept(t *testing.T) {
	stock := &Stock{left: map[string]int{"Riga": 500, "Oslo": 500, "Bonn": 0}}
	cities := []string{"Riga", "Oslo", "Bonn"}
	start := make(chan struct{})
	var wg sync.WaitGroup
	for range 8 {
		wg.Go(func() {
			<-start // all begin together
			for range 10_000 {
				stock.Move(cities[rand.IntN(3)], cities[rand.IntN(3)], rand.IntN(20))
			}
		})
	}
	close(start)
	wg.Wait()
	total := 0
	for city, n := range stock.left {
		if n < 0 {
			t.Errorf("%s: %d", city, n)
		}
		total += n
	}
	if total != 1000 {
		t.Errorf("total = %d", total)
	}
}
```

```bash
go test -count=20 .
```

```text
ok  	demo/gcc08e	0.5s
```

- The channel `start` starts everyone at once and increases the number of collisions.
- `-count=20` repeats the test; together with `-race` this is the best check of structures with locks.
- `-cpu=1,2,8` changes the number of executing threads and thereby the interleaving.

## HTTP in a bubble

A real socket does not let time jump: the OS kernel is outside the bubble. Since Go 1.27 there is `httptest.NewTestServer` with a network in memory:

```go
package shop

import (
	"context"
	"errors"
	"net/http"
	"net/http/httptest"
	"testing"
	"testing/synctest"
	"time"
)

func TestTimeout(t *testing.T) {
	synctest.Test(t, func(t *testing.T) {
		server := httptest.NewTestServer(t, http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
			select {
			case <-time.After(time.Hour): // the shop has hung
			case <-r.Context().Done():
			}
		}))
		ctx, cancel := context.WithTimeout(t.Context(), 30*time.Second)
		defer cancel()
		start := time.Now()
		request, _ := http.NewRequestWithContext(ctx, "GET", "http://shop.example/price", nil)
		_, err := server.Client().Do(request)
		if !errors.Is(err, context.DeadlineExceeded) || time.Since(start) != 30*time.Second {
			t.Error(err, time.Since(start))
		}
	})
}
```

```bash
go test -v .
```

```text
=== RUN   TestTimeout
--- PASS: TestTimeout (0.00s)
PASS
ok  	demo/gcc08f	0.3s
```

The client, the server and a timeout of 30 seconds are checked instantly.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| a channel is created outside the bubble | time does not move, a panic | create everything inside |
| `t.Parallel` inside a bubble | forbidden | outside |
| `-race` only at night | a race gets into the main branch | on every PR |
| checking "did not happen" with `Sleep` | depends on luck | `Sleep` in a bubble and `Wait` |

## Related materials

- [07 · Shared state](../07-shared-state/overview.en.md)
- [Go: testing](../../../golang/modules/07-testing/overview.en.md)
- [Go web: testing](../../../go-web/modules/09-testing/overview.en.md)

## Sources

- [testing/synctest](https://pkg.go.dev/testing/synctest)
- [httptest.NewTestServer](https://pkg.go.dev/net/http/httptest#NewTestServer)
- [go test flags](https://pkg.go.dev/cmd/go#hdr-Testing_flags)
