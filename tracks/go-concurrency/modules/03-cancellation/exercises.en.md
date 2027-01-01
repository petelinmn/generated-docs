---
title: "Exercises: 03 · Cancellation and deadlines"
lang: en
track: go-concurrency
kind: module
doc: exercises
slug: 03-cancellation
part: 1
tags: [go, context, cancellation, timeouts]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Exercises: 03 · Cancellation and deadlines

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. A sleep with cancellation

**Task:** `sleep(ctx, d)` waits for the given time or returns the cause of cancellation.

<details>
<summary>Hint</summary>


`time.NewTimer` and `select`.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"context"
	"fmt"
	"time"
)

func sleep(ctx context.Context, d time.Duration) error {
	timer := time.NewTimer(d)
	defer timer.Stop()
	select {
	case <-timer.C:
		return nil
	case <-ctx.Done():
		return context.Cause(ctx)
	}
}

func main() {
	ctx, cancel := context.WithTimeout(context.Background(), 20*time.Millisecond)
	defer cancel()
	fmt.Println(sleep(ctx, time.Millisecond), sleep(ctx, time.Minute))
}
```

```text
<nil> context deadline exceeded
```


</details>

## 2. Retries with a growing pause

**Task:** `retry` calls a function up to N times with pauses 1, 2, 4…, stops waiting on cancellation and keeps the last error.

<details>
<summary>Hint</summary>


`pause << i` doubles the pause; `errors.Join` joins two errors.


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

func retry(ctx context.Context, attempts int, pause time.Duration, fn func(context.Context) error) error {
	var err error
	for i := range attempts {
		if err = fn(ctx); err == nil {
			return nil
		}
		if i == attempts-1 {
			break
		}
		select {
		case <-time.After(pause << i): // 1, 2, 4 ... pauses
		case <-ctx.Done():
			return errors.Join(context.Cause(ctx), err)
		}
	}
	return fmt.Errorf("after %d attempts: %w", attempts, err)
}

func main() {
	calls := 0
	flaky := func(context.Context) error {
		if calls++; calls < 3 {
			return errors.New("busy")
		}
		return nil
	}
	fmt.Println(retry(context.Background(), 5, time.Millisecond, flaky), calls)

	ctx, cancel := context.WithTimeout(context.Background(), 20*time.Millisecond)
	defer cancel()
	always := func(context.Context) error { return errors.New("no connection") }
	fmt.Println(retry(ctx, 100, 15*time.Millisecond, always))
}
```

```text
<nil> 3
context deadline exceeded
no connection
```

In production code a random part is added to the pause so that clients do not repeat requests at the same moment.


</details>

## 3. The first answer and the cancellation of the rest

**Task:** return the name of the shop that answered first and stop waiting for the others.

<details>
<summary>Hint</summary>


Your own child context and `defer cancel()`.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"context"
	"fmt"
	"runtime"
	"time"
)

func fastest(ctx context.Context, shops map[string]time.Duration) (string, error) {
	ctx, cancel := context.WithCancel(ctx)
	defer cancel() // the losers stop at once
	answers := make(chan string, len(shops))
	for name, delay := range shops {
		go func() {
			select {
			case <-time.After(delay):
				answers <- name
			case <-ctx.Done():
			}
		}()
	}
	select {
	case name := <-answers:
		return name, nil
	case <-ctx.Done():
		return "", ctx.Err()
	}
}

func main() {
	before := runtime.NumGoroutine()
	fmt.Println(fastest(context.Background(), map[string]time.Duration{"near": 5 * time.Millisecond, "far": time.Hour}))
	time.Sleep(10 * time.Millisecond)
	fmt.Println("left:", runtime.NumGoroutine()-before)
}
```

```text
near <nil>
left: 0
```


</details>

## 4. Two sources of cancellation

**Task:** a context that is cancelled when the request is cancelled **or** the service is stopping. The cause is kept.

<details>
<summary>Hint</summary>


`WithCancelCause` of the first and `AfterFunc` on the second.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"context"
	"fmt"
)

// merge is cancelled when either of the contexts is.
func merge(a, b context.Context) (context.Context, context.CancelFunc) {
	ctx, cancel := context.WithCancelCause(a)
	stop := context.AfterFunc(b, func() { cancel(context.Cause(b)) })
	return ctx, func() {
		stop()
		cancel(context.Canceled)
	}
}

func main() {
	request := context.Background()
	shutdown, turnOff := context.WithCancelCause(context.Background())
	ctx, cancel := merge(request, shutdown)
	defer cancel()
	turnOff(fmt.Errorf("the service is stopping"))
	<-ctx.Done()
	fmt.Println(context.Cause(ctx))
}
```

```text
the service is stopping
```


</details>
