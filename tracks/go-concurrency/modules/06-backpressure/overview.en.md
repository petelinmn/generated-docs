---
title: "06 · Backpressure"
lang: en
track: go-concurrency
kind: module
doc: overview
slug: 06-backpressure
part: 2
levels: [1, 2, 3, 4]
tags: [go, backpressure, rate-limiting, load-shedding]
versions: "Go 1.27, golang.org/x/time"
status: draft
updated: 2027-01-01
---

# 06 · Backpressure

🌐 [Русский](overview.ru.md) · **English**

> If orders come faster than they are processed, the queue grows until memory runs out. Backpressure passes the overload back: the source waits, gets a refusal or loses what is unimportant.

## In brief

The module is about how a service stays alive under an excess of work.

## Key ideas

- Every queue is limited; the question is only who chose the limit.
- With a full queue there are three answers: wait, refuse, drop.
- A quick refusal is better than an answer nobody waits for any more.
- A limit of simultaneous requests protects yourself, a rate limit is a contract with others.
- With a load close to 100% the waiting time grows like an avalanche.

## Minimal example

```go
package main

import "fmt"

func main() {
	queue := make(chan int, 2)
	for order := range 4 {
		select {
		case queue <- order:
			fmt.Println("accepted", order)
		default:
			fmt.Println("busy, try later", order)
		}
	}
}
```

```text
accepted 0
accepted 1
busy, try later 2
busy, try later 3
```

## When to use it and when not

| Situation | Solution |
|---|---|
| reading a file, an inner pipeline | wait |
| a request of a client | refuse with 503 or 429 |
| telemetry, a position on a map | drop the old |
| must not be lost and must not wait | write to a [broker](../../../kafka/overview.en.md) or a database |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a limited queue: wait, refuse or drop |
| [2. Advanced](advanced.en.md) | rate limiting, a limit of simultaneous requests, keeping the latest |
| [3. Expert](expert.en.md) | queueing theory, algorithms, an adaptive limit, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-concurrency 06-backpressure level 5` |
| 6. Tests | not created yet — `/learn go-concurrency 06-backpressure level 6` |

## Related materials

- [05 · Pipelines](../05-pipelines/overview.en.md)
- [04 · Worker pools and bounded parallelism](../04-worker-pools/overview.en.md)
- [Microservices](../../../microservices/overview.en.md)
- [07 · Resilience (Go microservices)](../../../go-microservices/modules/07-resilience/overview.en.md)
