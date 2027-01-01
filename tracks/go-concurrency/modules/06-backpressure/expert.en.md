---
title: "06 · Backpressure: expert"
lang: en
track: go-concurrency
kind: module
doc: expert
slug: 06-backpressure
part: 2
tags: [go, backpressure, rate-limiting, load-shedding]
versions: "Go 1.27, golang.org/x/time"
status: draft
updated: 2027-01-01
---

# 06 · Backpressure: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## Why 100% load is impossible

```go
package main

import "fmt"

func main() {
	const service = 10.0 // ms for one order
	for _, load := range []float64{0.5, 0.8, 0.9, 0.95, 0.99} {
		// the M/M/1 model: random arrivals, one worker
		fmt.Printf("load %.0f%%: average time %4.0f ms\n", load*100, service/(1-load))
	}
}
```

```text
load 50%: average time   20 ms
load 80%: average time   50 ms
load 90%: average time  100 ms
load 95%: average time  200 ms
load 99%: average time 1000 ms
```

With random arrivals the time in the system equals the processing time divided by the free share. From 50% to 90% it grows five times, at 99% it is a hundred times that of an empty system. So capacity is planned for a load of 60–80%. The model is simplified (one worker, random intervals), but the shape of the curve is right for any queues.

Hence the size of a queue: if a client waits no longer than a second and the processing takes 10 ms, more than 100 places in the queue make no sense, the rest will not wait long enough.

## Reference of algorithms

| Algorithm | Behavior | Drawback |
|---|---|---|
| a token bucket | an average speed and a burst | a burst passes whole |
| a leaky bucket | an even output | a delay |
| a fixed window | N per minute | a double flow at the border of windows |
| a sliding window | more precise | more memory |
| a limit of simultaneous | follows the speed of answers | the number must be chosen |
| an adaptive limit | adjusts itself | oscillations |

## An adaptive limit

```go
package main

import (
	"fmt"
	"sync"
	"time"
)

// Adaptive raises the limit slowly and lowers it sharply, like TCP.
type Adaptive struct {
	mu           sync.Mutex
	limit, inUse int
	low, high    int
	target       time.Duration
}

func (a *Adaptive) Start() bool {
	a.mu.Lock()
	defer a.mu.Unlock()
	if a.inUse >= a.limit {
		return false
	}
	a.inUse++
	return true
}

func (a *Adaptive) Done(took time.Duration) {
	a.mu.Lock()
	defer a.mu.Unlock()
	full := a.inUse >= a.limit
	a.inUse--
	switch {
	case took > a.target:
		a.limit = max(a.low, a.limit*3/4)
	case full: // the limit really restrained us
		a.limit = min(a.high, a.limit+1)
	}
}

func main() {
	a := &Adaptive{limit: 10, low: 2, high: 100, target: 100 * time.Millisecond}
	round := func(took time.Duration) {
		n := 0
		for a.Start() {
			n++
		}
		for range n {
			a.Done(took)
		}
		fmt.Println(took, "-> limit", a.limit)
	}
	round(20 * time.Millisecond)
	round(20 * time.Millisecond)
	round(300 * time.Millisecond)
	round(20 * time.Millisecond)
}
```

```text
20ms -> limit 11
20ms -> limit 12
300ms -> limit 2
20ms -> limit 3
```

The right number of simultaneous requests changes together with the dependency. The scheme "add a little, cut sharply" (AIMD) is the same as in [TCP](../../../networks/overview.en.md). The limit grows only if it really restrained: otherwise it becomes huge in a quiet time. After the slowdown every late answer cut it by a quarter until the limit reached the lower bound; then it cautiously grows again. So that one hitch does not bring the limit down to the minimum, production implementations reduce it at most once per measuring period.

## Gotchas

```go
package main

import (
	"context"
	"fmt"
	"time"

	"golang.org/x/time/rate"
)

func main() {
	none := rate.NewLimiter(rate.Every(time.Second), 0)
	fmt.Println("burst 0:", none.Allow(), none.Wait(context.Background()))

	limiter := rate.NewLimiter(rate.Every(time.Minute), 1)
	limiter.Allow()
	ctx, cancel := context.WithTimeout(context.Background(), time.Second)
	defer cancel()
	start := time.Now()
	err := limiter.Wait(ctx)
	fmt.Println(err != nil, "refused at once:", time.Since(start) < 100*time.Millisecond)

	r := limiter.Reserve()
	fmt.Println("the delay is large:", r.Delay() > 30*time.Second)
	r.Cancel() // return the token that is not needed
}
```

```text
burst 0: false rate: Wait(n=1) exceeds limiter's burst 0
true refused at once: true
the delay is large: true
```

- A `burst` of 0 lets nothing through; `Wait` returns an error.
- `Wait` compares the waiting with the deadline of the context and refuses beforehand.
- An unused reservation of `Reserve` is cancelled.
- A "first come, first served" queue under overload serves the oldest ones, who have already left. A check of the deadline before the start of work helps, or serving the new ones first.
- The metric of queue length is deceptive: 1000 fast tasks are better than 10 slow ones. Measure the **waiting time**.

## Interview questions

<details>
<summary>What is backpressure?</summary>


Passing information about an overload from the consumer to the source.


</details>

<details>
<summary>Why does a large buffer not solve the problem?</summary>


With a constant excess it fills anyway, but with a greater delay and losses.


</details>

<details>
<summary>429 or 503?</summary>


429 is that the limit of this client is exceeded, 503 is that the service itself is overloaded.


</details>

<details>
<summary>How does a rate limit differ from a limit of simultaneous requests?</summary>


The first does not depend on the duration of requests, the second is directly connected with it.


</details>

<details>
<summary>How does a token bucket work?</summary>


Tokens are added at a constant speed up to a limit; a request spends a token.


</details>

<details>
<summary>How to limit the rate over ten instances?</summary>


A common counter in Redis or at the gateway, or a share of the limit for each.


</details>

<details>
<summary>Which requests to drop first?</summary>


The least important ones and those whose deadline has passed.


</details>

<details>
<summary>How to learn that a queue is small or large?</summary>


By the waiting time relative to the patience of the client.


</details>

<details>
<summary>What is a retry storm?</summary>


Refusals cause retries that strengthen the overload. Pauses with a spread and a budget of retries.


</details>

<details>
<summary>How do gRPC and HTTP/2 pass pressure?</summary>


With flow control windows: the receiver tells how much it is ready to accept.


</details>

## Code review checklist

- Every queue has a limit and a reason for its size.
- The behavior at an overflow is chosen explicitly.
- What is dropped and refused is visible in metrics.
- The check stands before expensive work.
- Limiters are common for a resource, their `map` is cleaned.
- Retries have a pause, a spread and a common limit.

## Related materials

- [05 · Pipelines](../05-pipelines/overview.en.md)
- [04 · Worker pools and bounded parallelism](../04-worker-pools/overview.en.md)
- [Microservices](../../../microservices/overview.en.md)

## Sources

- [rate](https://pkg.go.dev/golang.org/x/time/rate)
- [Google SRE: Addressing Cascading Failures](https://sre.google/sre-book/addressing-cascading-failures/)
- [Netflix: concurrency-limits](https://github.com/Netflix/concurrency-limits)
