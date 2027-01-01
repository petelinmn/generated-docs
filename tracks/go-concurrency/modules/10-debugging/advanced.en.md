---
title: "10 · Debugging: advanced"
lang: en
track: go-concurrency
kind: module
doc: advanced
slug: 10-debugging
part: 3
tags: [go, debugging, pprof, deadlock, execution-trace]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 10 · Debugging: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## Who makes others wait

```go
package main

import (
	"os"
	"runtime"
	"runtime/pprof"
	"sync"
	"time"
)

type Stock struct{ mu sync.Mutex }

func (s *Stock) Reserve() {
	s.mu.Lock()
	defer s.mu.Unlock()
	time.Sleep(5 * time.Millisecond) // the network under the lock
}

func save(name string) {
	file, err := os.Create(name + ".out")
	if err != nil {
		panic(err)
	}
	defer file.Close()
	pprof.Lookup(name).WriteTo(file, 0)
}

func main() {
	runtime.SetMutexProfileFraction(1) // every event; 100 or more in production
	runtime.SetBlockProfileRate(1)
	var stock Stock
	var wg sync.WaitGroup
	for range 10 {
		wg.Go(stock.Reserve)
	}
	wg.Wait()
	save("mutex")
	save("block")
}
```

```bash
go run .
go tool pprof -top mutex.out
```

```text
Type: delay
Showing nodes accounting for 251.05ms, 100% of 251.05ms total
      flat  flat%   sum%        cum   cum%
  251.05ms   100%   100%   251.05ms   100%  sync.(*Mutex).Unlock
         0     0%   100%   251.05ms   100%  main.(*Stock).Reserve
         0     0%   100%   251.05ms   100%  main.(*Stock).Reserve-fm
         0     0%   100%   251.05ms   100%  sync.(*WaitGroup).Go.func1
```

- Ten calls of 5 ms went one after another; together they waited for about 225 ms and more (5 + 10 + … + 45).
- The `mutex` profile assigns the waiting to the **culprit**, the one who held the lock and releases it. The line `Reserve` with the `cum` column is the place searched for.
- The `block` profile assigns it to the **victim**, the place of waiting, and also counts channels and `select`.

Collecting is off by default. In a production service it is turned on selectively: `SetMutexProfileFraction(100)` records on average one event of a hundred.

## Labels

There are a thousand equal goroutines in the stacks. Whose order is this?

```go
package main

import (
	"context"
	"os"
	"runtime/pprof"
	"time"
)

func handle(ctx context.Context, order string) {
	pprof.Do(ctx, pprof.Labels("order", order), func(ctx context.Context) {
		go waitBank() // a new goroutine inherits the labels
	})
}

func waitBank() { time.Sleep(time.Hour) }

func main() {
	handle(context.Background(), "42")
	time.Sleep(10 * time.Millisecond)
	pprof.Lookup("goroutine").WriteTo(os.Stdout, 2)
}
```

```bash
go run . | grep -A 4 "order"
```

```text
goroutine N [sleep] {order: 42}:
time.Sleep(0x...)
	/usr/local/go/src/runtime/time.go:368 +0x...
main.waitBank()
	/app/main.go:16 +0x...
```

Labels are visible in stacks (since Go 1.27 right in the header) and in the CPU profile, where the consumption can be filtered by them: `go tool pprof -tagfocus=order=42`. Do not write personal data into them: stacks get into logs.

## Execution tracing

A profile sums up, a trace records the **sequence**: when a goroutine worked, waited, who woke it.

```go
package main

import (
	"os"
	"runtime/trace"
	"sync"
	"time"
)

var mu sync.Mutex

func reserve() {
	mu.Lock()
	defer mu.Unlock()
	time.Sleep(5 * time.Millisecond)
}

func main() {
	file, err := os.Create("trace.out")
	if err != nil {
		panic(err)
	}
	defer file.Close()
	if err := trace.Start(file); err != nil {
		panic(err)
	}
	defer trace.Stop()
	var wg sync.WaitGroup
	for range 10 {
		wg.Go(reserve)
	}
	wg.Wait()
}
```

```bash
go run .
go tool trace -pprof=sync trace.out > sync.out
go tool pprof -top sync.out
```

```text
Main binary filename not available.
Type: delay
Showing nodes accounting for 299.27ms, 100% of 299.27ms total
      flat  flat%   sum%        cum   cum%
  244.58ms 81.73% 81.73%   244.58ms 81.73%  sync.(*Mutex).Lock
   54.69ms 18.27%   100%    54.69ms 18.27%  sync.(*WaitGroup).Wait
         0     0%   100%    54.69ms 18.27%  main.main
         0     0%   100%   244.58ms 81.73%  main.reserve
         0     0%   100%   244.58ms 81.73%  sync.(*WaitGroup).Go.func1
```

`go tool trace trace.out` opens a timeline in a browser. Here a profile of synchronization waits is made from the record.

## The flight recorder

A slow payment happens once an hour. Writing a trace continuously is expensive, and it cannot be turned on beforehand. `FlightRecorder` (since Go 1.25) keeps the last seconds in memory and saves them **after** the event:

```go
package main

import (
	"bytes"
	"context"
	"fmt"
	"runtime/trace"
	"time"
)

func pay(ctx context.Context, bank time.Duration) {
	ctx, task := trace.NewTask(ctx, "payment")
	defer task.End()
	trace.WithRegion(ctx, "bank", func() { time.Sleep(bank) })
}

func main() {
	recorder := trace.NewFlightRecorder(trace.FlightRecorderConfig{MinAge: 5 * time.Second})
	if err := recorder.Start(); err != nil {
		fmt.Println(err)
		return
	}
	defer recorder.Stop()
	for _, bank := range []time.Duration{time.Millisecond, 120 * time.Millisecond} {
		start := time.Now()
		pay(context.Background(), bank)
		if time.Since(start) > 100*time.Millisecond { // too slow: save what has led to it
			var file bytes.Buffer // in a service: os.Create("slow.trace")
			_, err := recorder.WriteTo(&file)
			fmt.Println("slow payment, the trace is saved:", file.Len() > 0, err)
		}
	}
}
```

```text
slow payment, the trace is saved: true <nil>
```

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| `SetBlockProfileRate(1)` in production | a noticeable slowdown | a larger value, for a time |
| searching for a mutex in the CPU profile | a waiting goroutine spends no processor | `mutex`, `block` |
| a label with a unique value forever | a huge profile | labels for the time of a request |
| tracing for minutes | gigabytes | 5–10 seconds |

## Related materials

- [01 · The goroutine lifecycle](../01-goroutine-lifecycle/overview.en.md)
- [08 · Testing concurrent code](../08-testing-concurrency/overview.en.md)
- [Go: performance and profiling](../../../golang/modules/17-performance-and-profiling/overview.en.md)
- [Go web: observability](../../../go-web/modules/12-observability/overview.en.md)

## Sources

- [runtime/trace](https://pkg.go.dev/runtime/trace)
- [Flight Recorder in Go](https://go.dev/blog/flight-recorder)
- [runtime.SetMutexProfileFraction](https://pkg.go.dev/runtime#SetMutexProfileFraction)
