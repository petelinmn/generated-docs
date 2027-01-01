---
title: "01 · The goroutine lifecycle: expert"
lang: en
track: go-concurrency
kind: module
doc: expert
slug: 01-goroutine-lifecycle
part: 1
tags: [go, goroutines, concurrency, panic, goroutine-leak]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 01 · The goroutine lifecycle: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## How much a goroutine costs

```go
package main

import (
	"fmt"
	"runtime"
	"sync"
)

func main() {
	const count = 100_000
	stop := make(chan struct{})
	var before, after runtime.MemStats
	runtime.ReadMemStats(&before)

	var wg sync.WaitGroup
	for range count {
		wg.Go(func() { <-stop })
	}
	runtime.ReadMemStats(&after)
	each := (after.StackInuse - before.StackInuse) / count
	fmt.Println("goroutines:", runtime.NumGoroutine() > count)
	fmt.Println("stack of each, bytes: about", each/1024*1024)
	close(stop)
	wg.Wait()
}
```

```text
goroutines: true
stack of each, bytes: about 8192
```

The output is from Windows: the stack starts at 8 KB there, at 2 KB on Linux and macOS. A hundred thousand waiting goroutines take hundreds of megabytes, not hundreds of gigabytes. The stack grows by copying into a new one, twice as large; the limit on a 64-bit system is 1 GB. The garbage collector can shrink a stack. Copying means that the address of a local variable may change, so pointers into the stack are fixed by the runtime.

| The state in a dump | Meaning |
|---|---|
| `running`, `runnable` | is executed; waits for a processor |
| `chan send`, `chan receive`, `select` | waits for a channel |
| `sync.Mutex.Lock`, `sync.WaitGroup.Wait` | waits for a lock, a group |
| `IO wait` | waits for the network |
| `syscall` | in a system call |
| `sleep` | `time.Sleep` |
| `… (nil chan)` | forever |

If the wait is longer than a minute, the dump has its duration: `[chan receive, 12 minutes]`. The scheduler is covered in [module 16 of the Go track](../../../golang/modules/16-scheduler-and-memory-model/overview.en.md).

## `runtime.Goexit`

```go
package main

import (
	"fmt"
	"runtime"
	"sync"
)

func main() {
	var wg sync.WaitGroup
	wg.Go(func() {
		defer fmt.Println("deferred calls run")
		defer func() { fmt.Println("recover sees:", recover()) }()
		runtime.Goexit()
		fmt.Println("never")
	})
	wg.Wait()
	fmt.Println("main continues")
}
```

```text
recover sees: <nil>
deferred calls run
main continues
```

`Goexit` ends a goroutine running its `defer` calls and without a panic. This is how `t.FailNow()` works: so it must not be called from a goroutine started by a test, because that goroutine ends and not the test. `Goexit` in the main goroutine leaves the program alive without `main` until a deadlock.

## Structured concurrency

The rule: goroutines do not outlive the function that started them. Then a call looks ordinary from outside: it has returned, so no background work is left.

```text
func loadPage()            func startCache() *Cache
  ├─ go prices               └─ go refresh   lives longer than the call
  ├─ go reviews                 owner: Cache, the end: Cache.Close
  └─ Wait  <- all are done
```

Goroutines that live longer than the call belong to an object with `Close`. The third option, "fire and forget", is left only for what is not a pity to lose at a shutdown.

A goroutine has no name or number in the language: `runtime` deliberately does not give the number. For debugging there are `pprof.Do` labels; since Go 1.27 they are also visible in the headers of stacks at a panic.

## Gotchas

```go
package main

import (
	"fmt"
	"sync"
	"time"
)

func main() {
	// 1. Add inside the goroutine: Wait may not notice it.
	var wg sync.WaitGroup
	done := false
	go func() {
		time.Sleep(10 * time.Millisecond)
		wg.Add(1)
		defer wg.Done()
		done = true
	}()
	wg.Wait()
	fmt.Println("waited for the goroutine:", done)

	// 2. The arguments of go are computed at once, the body runs later.
	order := "first"
	results := make(chan string, 2)
	go func(value string) { results <- "argument: " + value }(order)
	first := <-results
	order = "second"
	go func() { results <- "closure: " + order }()
	fmt.Println(first, "|", <-results)

	// 3. Since Go 1.22 each iteration has its own variable.
	var mu sync.Mutex
	sum := 0
	for i := range 4 {
		wg.Go(func() { mu.Lock(); sum += i; mu.Unlock() })
	}
	wg.Wait()
	fmt.Println("sum:", sum)
}
```

```text
waited for the goroutine: false
argument: first | closure: second
sum: 6
```

- `Add` inside the goroutine: `Wait` saw zero and returned.
- The arguments of `go f(x)` are computed at once, a variable in a closure at the moment of execution.
- Before Go 1.22 the loop variable was shared; the version in `go.mod` defines the behavior.
- A `WaitGroup` must not be copied: a pointer is passed. `go vet` catches this.
- The function passed to `wg.Go` must not panic.

## Interview questions

<details>
<summary>How does a goroutine differ from a thread?</summary>


It is managed by the Go runtime: a small growing stack, a cheap switch, many goroutines on several threads.


</details>

<details>
<summary>How to stop a goroutine?</summary>


Only ask: close a channel, cancel a context. The function itself must check the signal and return.


</details>

<details>
<summary>What happens at a panic in a goroutine?</summary>


Without `recover` in the same goroutine the whole process ends.


</details>

<details>
<summary>How to find a leak?</summary>


The growth of `NumGoroutine`, the profiles `goroutine` and `goroutineleak`, in tests `synctest` or `goleak`.


</details>

<details>
<summary>Why does a buffer of one place save from a leak on a timeout?</summary>


A late sender puts the value into the buffer and finishes even if there is nobody to read it.


</details>

<details>
<summary>Who should start a goroutine: the function or the caller?</summary>


Better the caller: a synchronous function is simpler in tests and gives a choice.


</details>

<details>
<summary>What happens with a negative counter of a `WaitGroup`?</summary>


The `Done` that made the counter negative panics: `sync: negative WaitGroup counter`.


</details>

<details>
<summary>Can a `WaitGroup` be reused?</summary>


Yes, when the previous `Wait` has returned. New `Add` calls must not go at the same time as waiting for zero.


</details>

<details>
<summary>Are `defer` calls run on `os.Exit`?</summary>


No, in no goroutine. At a panic only the deferred calls of the panicking goroutine run.


</details>

<details>
<summary>How many goroutines can be started?</summary>


The limit is memory: thousands and hundreds of thousands are real. But the work, not the goroutines, is limited by the bounds of the database and the network.


</details>

## Code review checklist

- For every `go` it is clear when the goroutine ends.
- There is an owner with waiting, not only with a signal.
- A panic of background work is caught at a boundary and logged.
- Errors reach the owner.
- Sending to a channel does not hang if the reader has gone.
- There is no `time.Sleep` in tests to wait for goroutines.
- Library functions are synchronous or document their goroutines.

## Related materials

- [Go: goroutines and channels](../../../golang/modules/09-goroutines-and-channels/overview.en.md)
- [Go: the scheduler and the memory model](../../../golang/modules/16-scheduler-and-memory-model/overview.en.md)

## Sources

- [runtime.Goexit](https://pkg.go.dev/runtime#Goexit)
- [The Go Memory Model: Goroutine creation](https://go.dev/ref/mem)
- [Fixing for loops in Go 1.22](https://go.dev/blog/loopvar-preview)
- [Diagnostics](https://go.dev/doc/diagnostics)
