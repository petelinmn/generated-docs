---
title: "Exercises: 11 · Reliability"
lang: en
track: go-web
kind: module
doc: exercises
slug: 11-reliability
part: 3
tags: [go, reliability, rate-limiting, graceful-shutdown, circuit-breaker, timeouts]
versions: "Go 1.27, golang.org/x/time"
status: draft
updated: 2026-12-31
---

# Exercises: 11 · Reliability

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. An idempotency key

**Task:** a repeated `POST /orders` with the same `Idempotency-Key` returns the first answer and does not create a second order even if the copies came at the same time.

<details>
<summary>Hint</summary>


A `sync.Once` per key makes the second copy wait.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
	"sync"
)

type saved struct {
	once   sync.Once
	status int
	body   []byte
}

type Idempotent struct {
	mu      sync.Mutex
	answers map[string]*saved // in production: a table with a unique key and a lifetime
	next    http.Handler
}

func (i *Idempotent) ServeHTTP(w http.ResponseWriter, r *http.Request) {
	key := r.Header.Get("Idempotency-Key")
	if key == "" {
		http.Error(w, "Idempotency-Key is required", http.StatusBadRequest)
		return
	}
	i.mu.Lock()
	answer, found := i.answers[key]
	if !found {
		answer = &saved{}
		i.answers[key] = answer
	}
	i.mu.Unlock()

	answer.once.Do(func() { // a parallel copy of the request waits here
		record := httptest.NewRecorder()
		i.next.ServeHTTP(record, r)
		answer.status, answer.body = record.Code, record.Body.Bytes()
	})
	w.WriteHeader(answer.status)
	w.Write(answer.body)
}

func main() {
	orders := 0
	handler := &Idempotent{answers: map[string]*saved{}, next: http.HandlerFunc(func(w http.ResponseWriter, _ *http.Request) {
		orders++
		w.WriteHeader(http.StatusCreated)
		fmt.Fprintf(w, "order %d", orders)
	})}
	for _, key := range []string{"a1", "a1", "b2"} {
		r := httptest.NewRequest("POST", "/orders", nil)
		r.Header.Set("Idempotency-Key", key)
		w := httptest.NewRecorder()
		handler.ServeHTTP(w, r)
		fmt.Println(key, w.Code, w.Body.String())
	}
}
```

```text
a1 201 order 1
a1 201 order 1
b2 201 order 2
```

In a production program the answer is kept in a database: a unique key, a user, a fingerprint of the body (the same key with another body is the error 422), a lifetime. Errors 5xx are not remembered: it must be possible to repeat them.


</details>

## 2. Different prices of requests

**Task:** a report is ten times heavier than a list of teas. How do you take this into account in the limiter and in the parallelism limit?

<details>
<summary>Solution</summary>


`limiter.AllowN(time.Now(), 10)` takes ten tokens. For parallelism use `semaphore.Weighted` from `golang.org/x/sync`: `TryAcquire(10)` for a report and `TryAcquire(1)` for a list. A separate limit for reports is simpler and often better: they do not push the others out.


</details>

## 3. The order of a stop

**Task:** a program has HTTP, background sending of letters and a database. Describe a stop within 25 seconds.

<details>
<summary>Solution</summary>


Readiness 503 and a pause of 5 s. `Shutdown` with a deadline of 10 s. Cancelling the context of the background tasks and waiting for their `WaitGroup` for no longer than 5 s: unfinished letters stay in the queue table. Close the database pool. Send the accumulated traces. The remaining seconds are a reserve before `SIGKILL`.


</details>
