---
title: "07 · Resilience: expert"
lang: en
track: go-microservices
kind: module
doc: expert
slug: 07-resilience
part: 2
tags: [go, microservices, resilience, timeout, retry, circuit-breaker, rate-limiting]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 07 · Resilience: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## A retry budget

The pause grows, but if everything is broken, there are still four times more calls. A budget limits retries to a share of ordinary calls:

```go
package main

import (
	"fmt"
)

// RetryBudget lets repeats be only a small part of ordinary calls.
type RetryBudget struct {
	tokens, share, limit float64
}

func (b *RetryBudget) OnCall() { b.tokens = min(b.tokens+b.share, b.limit) }
func (b *RetryBudget) MayRetry() bool {
	if b.tokens < 1 {
		return false
	}
	b.tokens--
	return true
}

func main() {
	calls := func(budget *RetryBudget) int { // the bank is down: everything fails
		total := 0
		for range 1000 {
			budget.OnCall()
			total++
			for range 3 {
				if !budget.MayRetry() {
					break
				}
				total++
			}
		}
		return total
	}
	fmt.Println("three repeats without a budget:", calls(&RetryBudget{tokens: 1e9, limit: 1e9}))
	fmt.Println("repeats within 10%:", calls(&RetryBudget{share: 0.1, limit: 10}))
}
```

```text
three repeats without a budget: 4000
repeats within 10%: 1099
```

Every call brings a tenth of a token, a retry spends a whole one. In quiet times there is enough for everything, in an accident the extra is 10% and not 300%. The same way is built into gRPC (`retryThrottling`).

## Hedging

One copy of the catalogue is collecting garbage, and 1% of requests lasts for seconds. For reading one can ask a second copy without waiting for the first:

```go
package main

import (
	"context"
	"fmt"
	"time"
)

// Hedge sends the same read to a second copy if the first one is late.
func Hedge[T any](ctx context.Context, delay time.Duration, call func(ctx context.Context, copy int) (T, error)) (T, error) {
	ctx, cancel := context.WithCancel(ctx)
	defer cancel() // the loser stops
	type result struct {
		value T
		err   error
	}
	results := make(chan result, 2)
	start := func(copy int) {
		go func() {
			value, err := call(ctx, copy)
			results <- result{value, err}
		}()
	}
	start(1)
	timer := time.NewTimer(delay)
	defer timer.Stop()
	running := 1
	var last result
	for running > 0 {
		select {
		case last = <-results:
			if last.err == nil {
				return last.value, nil
			}
			running--
		case <-timer.C:
			start(2)
			running++
		}
	}
	return last.value, last.err
}

func main() {
	begin := time.Now()
	price, err := Hedge(context.Background(), 50*time.Millisecond, func(ctx context.Context, copy int) (string, error) {
		pause := 20 * time.Millisecond
		if copy == 1 {
			pause = 2 * time.Second // this copy is collecting garbage
		}
		select {
		case <-time.After(pause):
			return fmt.Sprintf("900 from copy %d", copy), nil
		case <-ctx.Done():
			return "", ctx.Err()
		}
	})
	fmt.Println(price, err, "fast:", time.Since(begin) < 500*time.Millisecond)
}
```

```text
900 from copy 2 <nil> fast: true
```

If the delay equals the 95th percentile, there are about 5% of extra requests, and the worst answers become much faster. Only for reading or actions with a key; turn it off under overload: extra requests make it worse.

## A fallback answer

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"time"
)

type Rates struct {
	fetch  func(context.Context) (float64, error)
	maxAge time.Duration
	now    func() time.Time

	value float64
	at    time.Time
}

// Get returns a fresh rate or, if the neighbour is silent, the last known one while it is not too old.
func (r *Rates) Get(ctx context.Context) (value float64, stale bool, err error) {
	ctx, cancel := context.WithTimeout(ctx, 100*time.Millisecond)
	defer cancel()
	value, err = r.fetch(ctx)
	if err == nil {
		r.value, r.at = value, r.now()
		return value, false, nil
	}
	if !r.at.IsZero() && r.now().Sub(r.at) <= r.maxAge {
		return r.value, true, nil
	}
	return 0, false, fmt.Errorf("rate: %w", err)
}

func main() {
	clock := time.Date(2027, 1, 1, 12, 0, 0, 0, time.UTC)
	works := true
	rates := &Rates{maxAge: time.Hour, now: func() time.Time { return clock }, fetch: func(context.Context) (float64, error) {
		if !works {
			return 0, errors.New("no answer")
		}
		return 90.5, nil
	}}
	fmt.Println(rates.Get(context.Background()))
	works = false
	clock = clock.Add(30 * time.Minute)
	fmt.Println(rates.Get(context.Background()))
	clock = clock.Add(time.Hour)
	fmt.Println(rates.Get(context.Background()))
}
```

```text
90.5 false <nil>
90.5 true <nil>
0 false rate: no answer
```

The second value `stale` matters: the caller knows that the rate is old and decides itself. It shows the shop window and delays a big payment.

Kinds of fallback: the last known; a default value; a reduced answer without recommendations; "we accept it and handle it later", a record in a [queue](../04-messaging/overview.en.md). A fallback that turns on once a year is broken: check it on purpose.

## A metastable failure

The reason is gone, and the service does not get up. The queue is full of old requests, customers repeat, the cache is empty: the load keeps itself going.

| What helps | Why |
|---|---|
| dropping the expired from the queue | nobody needs the answer any more |
| serving the last ones first | they are still waiting |
| letting in little by little | the cache has time to fill |
| turning retries off | removes the feed |

## Reference of gobreaker

| Field | Meaning | By default |
|---|---|---|
| `MaxRequests` | probes in the half-open state | 1 |
| `Interval` | when to reset the counters of the closed state | never |
| `Timeout` | how long to be open | 60 s |
| `ReadyToTrip` | when to open | more than 5 failures in a row |
| `IsSuccessful` | what counts as a failure | any error |
| `IsExcluded` | what not to count at all | nothing |

A cancellation by the customer (`context.Canceled`) is not a failure of the neighbour: exclude it.

## Gotchas

- **Every copy has its own breaker:** ten copies mean ten times three failures.
- **The default `http.Transport`** keeps two idle connections per address: under a load they are opened anew all the time. Increase `MaxIdleConnsPerHost`.
- **The answer's body is not read**: the connection does not return to the pool.
- **`http.Client.Timeout`** includes reading the body: a big file is broken off.
- **A readiness check** that depends on a neighbour switches a healthy service off together with the ill one.

## Interview questions

<details>
<summary>Why does the pause need randomness?</summary>


So that clients do not return at the same time.


</details>

<details>
<summary>What does a breaker do in the half-open state?</summary>


Lets a probe through and, by its result, closes or opens again.


</details>

<details>
<summary>How does load shedding differ from rate limiting?</summary>


The first protects the service by how busy it is, the second divides access between clients.


</details>

<details>
<summary>Why are retries at all levels dangerous?</summary>


Their number multiplies.


</details>

<details>
<summary>What to choose as a timeout?</summary>


A little more than the neighbour's 99th percentile but within the deadline of the request.


</details>

<details>
<summary>May a POST be repeated after a timeout?</summary>


Only with an idempotency key.


</details>

<details>
<summary>What is a bulkhead?</summary>


A separate limit of simultaneous calls for every neighbour.


</details>

<details>
<summary>Why is a short queue better than a long one?</summary>


In a long one a request becomes outdated before it is taken.


</details>

<details>
<summary>When is hedging useful?</summary>


Reading with a long tail of delays and spare capacity.


</details>

<details>
<summary>A service does not get up after an accident. Why?</summary>


The load keeps itself going with retries and an old queue.


</details>

## Code review checklist

- Every call has a deadline, the context is passed.
- A retry is in one layer, with a pause, randomness and a limit.
- Repeated actions are safe.
- The breaker tells a refusal on the merits from a failure.
- Queues and concurrency are limited.
- A fallback answer is marked and tested.

## Related materials

- [Sagas](../06-sagas/overview.en.md)
- [Observability](../08-observability/overview.en.md)
- [Backpressure](../../../go-concurrency/modules/06-backpressure/overview.en.md)
- [Resilience of microservices](../../../microservices/modules/06-resilience/overview.en.md)

## Sources

- [Google SRE: Addressing cascading failures](https://sre.google/sre-book/addressing-cascading-failures/)
- [The Tail at Scale](https://research.google/pubs/the-tail-at-scale/)
- [gRPC: Retry and throttling](https://grpc.io/docs/guides/retry/)
