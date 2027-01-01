---
title: "07 · Resilience: basics"
lang: en
track: go-microservices
kind: module
doc: basics
slug: 07-resilience
part: 2
tags: [go, microservices, resilience, timeout, retry, circuit-breaker, rate-limiting]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 07 · Resilience: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [cancellation and context](../../../go-concurrency/modules/03-cancellation/overview.en.md), [an HTTP client in Go](../../../go-web/modules/08-http-client/overview.en.md), [resilience without code](../../../microservices/modules/06-resilience/overview.en.md) · **Time:** ~50 min

## What this module is about

The bank began to answer in 30 seconds instead of 50 ms. Orders wait for it, goroutines and connections pile up, memory grows, and in a minute nothing works, not even browsing the catalogue that does not need the bank. One service fell, and all went down. By the end of the module the reader can:

- limit waiting;
- repeat without finishing the neighbour off;
- install a circuit breaker.

## Model: calling a repair shop

You call a repair shop. It rings, and in a minute you hang up (a **timeout**). It is busy, and you call again in five minutes, then in ten, and not every second (a **retry with a pause**). They have not answered for three days, and you stop calling and check once a week whether they have opened (a **circuit breaker**).

```mermaid
stateDiagram-v2
  direction LR
  closed --> open: many failures in a row
  open --> probe: time has passed
  probe --> closed: success
  probe --> open: failure
```

"Closed" is as in electricity: the circuit is complete, the calls go.

## A timeout

The example is in the [overview](overview.en.md). Two thoughts:

- The caller sets the limit: the bank may hang as long as it likes, we wait for 200 ms.
- Contexts combine: if the customer has 50 ms left, the call gets 50 and not 200. The context of a request is always passed down.

How much to set? See how long the neighbour takes in 99% of cases and take a little more. `http.DefaultClient` has **no** limit.

## A retry

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"math/rand/v2"
	"time"
)

var ErrTemporary = errors.New("temporary failure")

// Retry repeats only temporary failures, waits longer every time and stops with the context.
func Retry(ctx context.Context, attempts int, base time.Duration, call func(context.Context) error) error {
	var err error
	for attempt := range attempts {
		if err = call(ctx); err == nil || !errors.Is(err, ErrTemporary) {
			return err
		}
		if attempt == attempts-1 {
			break
		}
		pause := rand.N(base << attempt) // from zero to base, 2×base, 4×base…
		select {
		case <-time.After(pause):
		case <-ctx.Done():
			return errors.Join(ctx.Err(), err)
		}
	}
	return fmt.Errorf("after %d attempts: %w", attempts, err)
}

func main() {
	ctx := context.Background()
	calls := 0
	fmt.Println(Retry(ctx, 4, 50*time.Millisecond, func(context.Context) error {
		calls++
		if calls < 3 {
			return ErrTemporary
		}
		return nil
	}), "calls:", calls)

	calls = 0
	fmt.Println(Retry(ctx, 4, 50*time.Millisecond, func(context.Context) error {
		calls++
		return errors.New("the card is blocked")
	}), "calls:", calls)

	calls = 0
	fmt.Println(Retry(ctx, 3, 10*time.Millisecond, func(context.Context) error { calls++; return ErrTemporary }), "calls:", calls)
}
```

```text
<nil> calls: 3
the card is blocked calls: 1
after 3 attempts: temporary failure calls: 3
```

1. A temporary failure: the third attempt succeeded.
2. "The card is blocked" is an answer and not a failure: there is one call.
3. It did not help: an error with the number of attempts.

The pause is random (**jitter**): from zero to 50, 100, 200 ms. Without randomness a thousand clients that failed together return together too and bring the bank down again.

Only what is [safe to repeat](../05-data-and-outbox/overview.en.md) may be repeated: reading or writing with an idempotency key.

| Answer | Repeat? |
|---|---|
| no connection, 502, 503, 504, `Unavailable` | yes |
| 429 | yes, after `Retry-After` |
| a timeout | if there is a key |
| 400, 401, 404, 409 | no |

## A circuit breaker

The package: `go get github.com/sony/gobreaker/v2`.

```go
package main

import (
	"errors"
	"fmt"
	"time"

	"github.com/sony/gobreaker/v2"
)

func main() {
	breaker := gobreaker.NewCircuitBreaker[string](gobreaker.Settings{
		Name:        "bank",
		Timeout:     200 * time.Millisecond, // how long to stay open
		ReadyToTrip: func(c gobreaker.Counts) bool { return c.ConsecutiveFailures >= 3 },
		OnStateChange: func(name string, from, to gobreaker.State) {
			fmt.Printf("  %s: %s → %s\n", name, from, to)
		},
	})
	bankWorks, reached := false, 0
	pay := func() (string, error) {
		return breaker.Execute(func() (string, error) {
			reached++
			if !bankWorks {
				return "", errors.New("the bank is down")
			}
			return "paid", nil
		})
	}

	for range 6 {
		_, err := pay()
		fmt.Println(err)
	}
	fmt.Println("the bank was called", reached, "times of 6")
	bankWorks = true
	time.Sleep(250 * time.Millisecond)
	fmt.Println(pay())
}
```

```text
the bank is down
the bank is down
  bank: closed → open
the bank is down
circuit breaker is open
circuit breaker is open
circuit breaker is open
the bank was called 3 times of 6
  bank: open → half-open
  bank: half-open → closed
paid <nil>
```

After three failures in a row the circuit opened: the next three calls were refused at once, the bank did not see them. In 200 ms one probe went through, it succeeded, and the circuit is closed.

Both sides win: the customer gets a refusal in microseconds, and the bank gets silence to get up.

## When to use

| Where | Plus | Minus |
|---|---|---|
| the code of a service (this module) | knows the meaning of errors | repeated in every language |
| a [service mesh](../../../microservices/modules/14-sidecar-and-service-mesh/overview.en.md) | the same for everyone | does not know what is safe to repeat |
| [gRPC](../02-grpc/overview.en.md) settings | without code | only retries |

Ready sets for Go: `failsafe-go` (everything together), `cenkalti/backoff` (pauses).

**Does not fit:** a circuit breaker inside one program or in front of your own database: if it is impossible to work without it, the breaker gives nothing.

## Try it yourself

<details>
<summary>Remove `rand.N` and make the pause exactly `base << attempt`.</summary>


One program does not notice the difference. A thousand simultaneous clients come in waves.


</details>

<details>
<summary>Let the probe of the breaker fail.</summary>


It opens for 200 ms again.


</details>

## Beginner mistakes

- ❌ A client without a timeout → ✅ a context with a deadline.
- ❌ Repeating everything → ✅ only the temporary and safe.
- ❌ Counting "no money" as a failure for the breaker → ✅ only failures of the neighbour itself (`IsSuccessful`).
- ❌ One breaker for all neighbours → ✅ one for each.

## Summary

- Waiting is limited, the deadline is passed down.
- The pause grows and is random.
- The breaker protects both sides.

**Next:** to understand which of three services is slow, see [module 08](../08-observability/overview.en.md).

## Related materials

- [Sagas](../06-sagas/overview.en.md)
- [Observability](../08-observability/overview.en.md)
- [Backpressure](../../../go-concurrency/modules/06-backpressure/overview.en.md)
- [Resilience of microservices](../../../microservices/modules/06-resilience/overview.en.md)

## Sources

- [gobreaker](https://pkg.go.dev/github.com/sony/gobreaker/v2)
- [AWS: Timeouts, retries and backoff with jitter](https://aws.amazon.com/builders-library/timeouts-retries-and-backoff-with-jitter/)
- [Azure: Circuit breaker](https://learn.microsoft.com/azure/architecture/patterns/circuit-breaker)
