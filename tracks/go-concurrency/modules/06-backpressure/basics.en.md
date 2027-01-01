---
title: "06 · Backpressure: basics"
lang: en
track: go-concurrency
kind: module
doc: basics
slug: 06-backpressure
part: 2
tags: [go, backpressure, rate-limiting, load-shedding]
versions: "Go 1.27, golang.org/x/time"
status: draft
updated: 2027-01-01
---

# 06 · Backpressure: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [pipelines](../05-pipelines/overview.en.md) · **Time:** ~1 h

## What this module is about

A sale: there are 500 orders per second, the service copes with 300. Every second 200 orders stay in memory. In a minute there are 12,000 of them, the clients left long ago, and the service is still processing their requests. In a few more minutes memory runs out and everything crashes. After the module the reader can:

- limit a queue;
- choose what to do at an overflow;
- answer the client with an honest refusal.

## The model: a cafe at rush hour

Thirty guests fit in the hall. When there are no places, there are three ways:

- **wait at the door**: the cook is not overloaded, but the queue in the street grows;
- **put up "no places"**: the guest goes to the next cafe at once;
- **not take trifles**: no coffee to go today.

The worst variant is to let everyone in: guests sit for three hours and leave hungry.

```mermaid
flowchart LR
  C["the source"] --> Q{"is the queue full?"}
  Q -->|no| W["processing"]
  Q -->|wait| C
  Q -->|refuse| E["503 or 429"]
  Q -->|drop| D["a counter of losses"]
```

## Wait

```go
package main

import (
	"fmt"
	"time"
)

func main() {
	queue := make(chan int, 2)
	done := make(chan struct{})
	go func() {
		defer close(done)
		for range queue {
			time.Sleep(10 * time.Millisecond) // the slow consumer
		}
	}()
	start := time.Now()
	for order := range 8 {
		queue <- order // waits when the queue is full
	}
	fmt.Println("the producer was slowed down:", time.Since(start) > 40*time.Millisecond)
	close(queue)
	<-done
}
```

```text
the producer was slowed down: true
```

A buffered channel already gives backpressure: sending stops the source when the consumer is late. Nothing is lost, memory is limited to two elements. It suits when the source **can** be stopped: reading a file, a selection from a database, the neighboring stage of a pipeline.

A customer cannot be stopped: they will go on pressing "refresh".

## Refuse

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
	"sync"
	"time"
)

// limit answers 503 at once instead of collecting a queue of requests.
func limit(n int, next http.Handler) http.Handler {
	slots := make(chan struct{}, n)
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		select {
		case slots <- struct{}{}:
			defer func() { <-slots }()
			next.ServeHTTP(w, r)
		default:
			w.Header().Set("Retry-After", "1")
			http.Error(w, "the shop is overloaded", http.StatusServiceUnavailable)
		}
	})
}

func main() {
	slow := http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		time.Sleep(50 * time.Millisecond)
	})
	handler := limit(3, slow)
	var mu sync.Mutex
	codes := map[int]int{}
	var wg sync.WaitGroup
	for range 10 {
		wg.Go(func() {
			w := httptest.NewRecorder()
			handler.ServeHTTP(w, httptest.NewRequest("GET", "/orders", nil))
			mu.Lock()
			codes[w.Code]++
			mu.Unlock()
		})
	}
	wg.Wait()
	fmt.Println(codes)
}
```

```text
map[200:3 503:7]
```

- Three requests are processed, the other seven got 503 instantly.
- The `Retry-After` header says when to come back.
- The accepted requests are served at the usual speed: the overload did not spoil life for everyone.

This technique is called **load shedding**. 503 is "the service is overloaded", 429 is "you personally exceeded the limit".

## Drop

```go
package main

import "fmt"

// pushLatest keeps the newest values. One goroutine writes.
func pushLatest(queue chan int, value int) {
	for {
		select {
		case queue <- value:
			return
		default:
		}
		select {
		case <-queue: // throw away the oldest one
		default:
		}
	}
}

func main() {
	courier := make(chan int, 2) // positions of a courier on the map
	for position := range 10 {
		pushLatest(courier, position)
	}
	fmt.Println(<-courier, <-courier)
}
```

```text
8 9
```

For the position of a courier the last point matters, the old ones are not needed. With a full queue the oldest value is removed. Losses are counted: the metric "dropped" shows that it is time to add capacity.

## When to use it

**Suitable:** any place where the source and the consumer work at different speeds: an HTTP server, reading from a broker, sending emails, collecting logs.

**Not suitable, take something else:**

- the overload is constant → more instances or faster code: pressure only protects;
- the task is important but can wait → save it and process later.

| | Wait | Refuse | Drop |
|---|---|---|---|
| Data | whole | the client decides | a part is lost |
| The source | slows down | learns at once | does not notice |
| The delay | grows up to the queue limit | small | small |
| An example | a pipeline | an API of orders | page views |

## Try it yourself

<details>
<summary>In `wait` replace the buffer with 100. Does the source slow down?</summary>


No, all 8 orders fit. The consumer lags in the same way, but the source does not know it.


</details>

<details>
<summary>In `refuse` set the limit to 10. What are the answers?</summary>


`map[200:10]`: there is a place for everyone.


</details>

<details>
<summary>In `drop` change the buffer to 1. What does one `<-courier` print?</summary>


`9`: only the last position.


</details>

## Beginner mistakes

- ❌ A slice instead of a queue grows without a limit → ✅ a buffered channel or a check of the length.
- ❌ A huge buffer "just in case" → ✅ a buffer for a few seconds of work.
- ❌ Dropping silently → ✅ count and show.
- ❌ Repeating immediately after a refusal → ✅ a pause with a spread, `Retry-After`.

## Summary

- A queue is limited beforehand.
- Wait, refuse, drop: the decision depends on the source and the value of the data.
- A quick refusal keeps the service for the others.

**Next:** several goroutines change the same stock in the warehouse, in [module 07](../07-shared-state/overview.en.md).

## Related materials

- [05 · Pipelines](../05-pipelines/overview.en.md)
- [04 · Worker pools and bounded parallelism](../04-worker-pools/overview.en.md)
- [Microservices](../../../microservices/overview.en.md)

## Sources

- [Effective Go: Channels](https://go.dev/doc/effective_go#channels)
- [RFC 9110: 503 Service Unavailable](https://www.rfc-editor.org/rfc/rfc9110.html#name-503-service-unavailable)
- [Google SRE: Handling Overload](https://sre.google/sre-book/handling-overload/)
