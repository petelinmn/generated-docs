---
title: "Exercises: 07 · Resilience"
lang: en
track: go-microservices
kind: module
doc: exercises
slug: 07-resilience
part: 2
tags: [go, microservices, resilience, timeout, retry, circuit-breaker, rate-limiting]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Exercises: 07 · Resilience

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. A rate with a fallback

**Task:** return a fresh rate; if the neighbour is silent, the last known one, but no older than an hour, with a mark.

<details>
<summary>Hint</summary>


Pass the clock as a function, then the test does not wait.


</details>

<details>
<summary>Solution</summary>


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

Goroutines need a mutex, and `singleflight` keeps a hundred requests from going to the neighbour at once.


</details>

## 2. Set the limits

**Task:** a customer waits for no more than 2 s. Orders call the warehouse (p99 = 80 ms), the bank (p99 = 600 ms), recommendations (p99 = 200 ms, optional). Assign timeouts, retries and fallbacks.

<details>
<summary>Hint</summary>


Add up the worst case.


</details>

<details>
<summary>Solution</summary>

- The common deadline: 1.8 s.
- The warehouse: 150 ms, one repeated attempt with a pause of up to 50 ms → up to 350 ms.
- The bank: 900 ms, no retry inside the request: a saga repeats later with a key instead.
- Recommendations: 200 ms, no retry, in parallel with the warehouse; the fallback is an empty list.

The worst case: 350 + 900 = 1250 ms, which is within the deadline.

</details>

## 3. Look into a cascade

**Task:** the bank slowed down to 10 seconds. In a minute orders fell, then the gateway, then the catalogue. There are no timeouts, 5 retries at each level, a common connection pool. Describe what was happening and what to fix first.

<details>
<summary>Hint</summary>


Which resources ran out?


</details>

<details>
<summary>Solution</summary>

1. Calls of the bank pile up: goroutines, memory, connections.
2. The gateway does not wait and repeats: the load is ×5, then ×25.
3. The common pool is taken by calls of the bank, and the catalogue got no connections.

The order of fixing: a timeout on the call of the bank (minutes of work, the biggest gain) → retries only in one layer → a separate limit for every neighbour → a breaker → load shedding at the entrance.

</details>
