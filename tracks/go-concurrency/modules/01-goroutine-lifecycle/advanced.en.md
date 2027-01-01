---
title: "01 · The goroutine lifecycle: advanced"
lang: en
track: go-concurrency
kind: module
doc: advanced
slug: 01-goroutine-lifecycle
part: 1
tags: [go, goroutines, concurrency, panic, goroutine-leak]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 01 · The goroutine lifecycle: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## A panic does not leave its goroutine

```go
package main

import (
	"fmt"
	"os"
	"sync"
)

func main() {
	defer fmt.Println("this line is not printed")
	defer func() { recover() }() // does not see panics of other goroutines
	var wg sync.WaitGroup
	wg.Go(func() {
		var stock map[string]int
		defer func() {
			if value := recover(); value != nil {
				fmt.Println("only the goroutine itself can catch:", value)
				os.Exit(1)
			}
		}()
		stock["tea"]++
	})
	wg.Wait()
}
```

```text
only the goroutine itself can catch: assignment to entry in nil map
exit status 1
```

`recover` in `main` did not help: only the goroutine where the panic happened sees it. Without catching inside the goroutine the runtime prints the stack and ends **the whole process** with code 2, without running deferred calls of other goroutines. One bad order would stop the shop. In an HTTP server `net/http` catches a panic of the handler itself, but not of goroutines started by the handler.

## Errors and panics as values

```go
package main

import (
	"errors"
	"fmt"
	"sync"
)

// safe turns a panic of fn into an error.
func safe(fn func() error) (err error) {
	defer func() {
		if value := recover(); value != nil {
			err = fmt.Errorf("panic: %v", value)
		}
	}()
	return fn()
}

func handle(order int) error {
	switch order {
	case 2:
		return errors.New("order 2: no stock")
	case 3:
		var prices []int
		_ = prices[order]
	}
	return nil
}

func main() {
	errs := make([]error, 4)
	var wg sync.WaitGroup
	for i := range errs {
		wg.Go(func() { errs[i] = safe(func() error { return handle(i) }) })
	}
	wg.Wait()
	fmt.Println(errors.Join(errs...))
}
```

```text
order 2: no stock
panic: runtime error: index out of range [3] with length 0
```

The boundary `safe` turns a panic into an error. It is put where a failure of one task must not affect the others: a message handler, a pool task. Panics should not be hidden everywhere: after the internal state is broken it is dangerous to continue. The stack from `debug.Stack()` is added to the log.

## Leaks

```go
package main

import (
	"fmt"
	"runtime"
	"time"
)

func price(shop string, delay time.Duration) string {
	time.Sleep(delay)
	return shop
}

func first() string {
	answers := make(chan string) // nobody will read the second answer
	go func() { answers <- price("near", 10*time.Millisecond) }()
	go func() { answers <- price("far", 20*time.Millisecond) }()
	return <-answers
}

func firstFixed() string {
	answers := make(chan string, 2) // there is room for every answer
	go func() { answers <- price("near", 10*time.Millisecond) }()
	go func() { answers <- price("far", 20*time.Millisecond) }()
	return <-answers
}

func main() {
	for _, function := range []func() string{first, firstFixed} {
		before := runtime.NumGoroutine()
		for range 5 {
			function()
		}
		time.Sleep(100 * time.Millisecond)
		fmt.Println("left behind:", runtime.NumGoroutine()-before)
	}
}
```

```text
left behind: 5
left behind: 0
```

`first` returns the first answer, and the second goroutine waits for a reader forever: every call leaves one. A buffer for the number of senders solves the task. Another way is cancellation through `context`.

| Where they get stuck | Why | What to do |
|---|---|---|
| sending to a channel | the reader has gone | a buffer or `select` with cancellation |
| reading from a channel | nobody will close it | the sender closes |
| `for range` over a channel | the same | `close` after the last value |
| a `time.Ticker` in a loop | there is no stop signal | `select` with `ctx.Done()` |
| a network call | no deadline | a timeout or a context |

## The `goroutineleak` profile

```go
package main

import (
	"bytes"
	"fmt"
	"runtime/pprof"
	"strings"
	"time"
)

func report() {
	result := make(chan int)
	go func() { result <- 42 }() // the channel is unreachable after return
}

func main() {
	for range 3 {
		report()
	}
	time.Sleep(20 * time.Millisecond)

	var out bytes.Buffer
	pprof.Lookup("goroutineleak").WriteTo(&out, 1)
	for line := range strings.Lines(out.String()) {
		if strings.Contains(line, "total") {
			fmt.Print(line)
		} else if _, place, found := strings.Cut(line, "main.report"); found {
			fmt.Println("stuck in main.report" + strings.Split(place, "+")[0])
		}
	}
}
```

```text
goroutineleak profile: total 3
stuck in main.report.func1
```

Since Go 1.27 the runtime finds leaks itself: if a channel is unreachable from running goroutines, the one waiting on it will never wake up. In a service with `net/http/pprof` the profile is at `/debug/pprof/goroutineleak`. It does not see those stuck on global channels and on input and output. For them look at the ordinary `goroutine` profile and the growth of `runtime.NumGoroutine()`.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| a panic in a background goroutine | the process falls | a boundary with `recover` and a log |
| the error result is lost | a "success" without saving | a slice of errors, `errgroup` |
| `Close` without waiting | a race at the stop | a signal and `Wait` |
| `log.Fatal` in a goroutine | deferred calls are not run | return the error to the owner |

## Related materials

- [Go: goroutines and channels](../../../golang/modules/09-goroutines-and-channels/overview.en.md)
- [Go: the scheduler and the memory model](../../../golang/modules/16-scheduler-and-memory-model/overview.en.md)

## Sources

- [Defer, Panic, and Recover](https://go.dev/blog/defer-panic-and-recover)
- [Go 1.27: Goroutine leak profile](https://go.dev/doc/go1.27)
- [runtime/pprof](https://pkg.go.dev/runtime/pprof)
