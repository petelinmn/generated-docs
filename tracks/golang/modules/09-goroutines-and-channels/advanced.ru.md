---
title: "09 · Горутины и каналы: продвинутая теория"
lang: ru
track: golang
kind: module
doc: advanced
slug: 09-goroutines-and-channels
part: 2
tags: [golang, goroutines, channels, select, concurrency]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 09 · Горутины и каналы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## select

```go
package main

import (
	"fmt"
	"time"
)

func main() {
	fast := time.After(10 * time.Millisecond)
	slow := time.After(100 * time.Millisecond)
	timeout := time.After(50 * time.Millisecond)

	for range 3 {
		select {
		case <-fast:
			fmt.Println("fast")
			fast = nil // a nil channel is never ready: the case is switched off
		case <-slow:
			fmt.Println("slow")
		case <-timeout:
			fmt.Println("timeout")
			return
		}
	}
}
```

```text
fast
timeout
```

## Пул воркеров

```go
package main

import (
	"fmt"
	"slices"
	"strings"
	"sync"
)

func worker(jobs <-chan int, results chan<- string) { // direction in the type
	for j := range jobs {
		results <- fmt.Sprintf("job %d done", j)
	}
}

func main() {
	jobs := make(chan int)
	results := make(chan string)

	var wg sync.WaitGroup
	for range 3 {
		wg.Go(func() { worker(jobs, results) })
	}
	go func() {
		for j := range 5 {
			jobs <- j
		}
		close(jobs) // the sender closes
	}()
	go func() {
		wg.Wait()
		close(results) // closed once all workers are gone
	}()

	var all []string
	for r := range results {
		all = append(all, r)
	}
	slices.Sort(all) // completion order is not defined
	fmt.Println(strings.Join(all, "; "))
}
```

```text
job 0 done; job 1 done; job 2 done; job 3 done; job 4 done
```

`<-chan T` — только чтение, `chan<- T` — только запись: компилятор не даст закрыть канал получателю.

## Конвейер с отменой

```go
package main

import (
	"context"
	"fmt"
	"runtime"
	"time"
)

func produce(ctx context.Context) <-chan int {
	out := make(chan int)
	go func() {
		defer close(out)
		defer fmt.Println("producer stopped")
		for i := 1; ; i++ {
			select {
			case out <- i:
			case <-ctx.Done():
				return
			}
		}
	}()
	return out
}

func square(ctx context.Context, in <-chan int) <-chan int {
	out := make(chan int)
	go func() {
		defer close(out)
		for v := range in {
			select {
			case out <- v * v:
			case <-ctx.Done():
				return
			}
		}
	}()
	return out
}

func main() {
	ctx, cancel := context.WithCancel(context.Background())
	for v := range square(ctx, produce(ctx)) {
		fmt.Println(v)
		if v >= 9 {
			break
		}
	}
	cancel() // without this both goroutines would stay blocked forever
	time.Sleep(50 * time.Millisecond)
	fmt.Println("goroutines:", runtime.NumGoroutine())
}
```

```text
1
4
9
producer stopped
goroutines: 1
```

Каждая отправка стоит в `select` вместе с `ctx.Done()`: иначе стадия зависнет, когда потребитель перестанет читать.

## Ограничение параллелизма

```go
package main

import (
	"fmt"
	"sync"
	"sync/atomic"
	"time"
)

func main() {
	limit := make(chan struct{}, 2) // a semaphore with two slots
	var running, peak atomic.Int32
	var wg sync.WaitGroup

	for range 10 {
		limit <- struct{}{} // waits while two are running
		wg.Go(func() {
			defer func() { <-limit }()
			n := running.Add(1)
			for {
				old := peak.Load()
				if n <= old || peak.CompareAndSwap(old, n) {
					break
				}
			}
			time.Sleep(10 * time.Millisecond)
			running.Add(-1)
		})
	}
	wg.Wait()
	fmt.Println("peak concurrency:", peak.Load())
}
```

```text
peak concurrency: 2
```

## Утечки горутин

```go
package main

import (
	"bytes"
	"fmt"
	"runtime"
	"runtime/pprof"
	"strings"
	"time"
)

func noReceiver() {
	ch := make(chan int)
	go func() { ch <- 1 }() // nobody will ever receive
}

func first() int {
	results := make(chan int) // unbuffered
	for i := range 3 {
		go func() { results <- i }()
	}
	return <-results // the other two senders are stuck for good
}

func report(name string) {
	time.Sleep(50 * time.Millisecond)
	var profile bytes.Buffer
	// Go 1.27: the garbage collector looks for goroutines that can never wake up.
	pprof.Lookup("goroutineleak").WriteTo(&profile, 1)
	header, _, _ := strings.Cut(profile.String(), "\n")
	fmt.Printf("%s: goroutines=%d, %s\n", name, runtime.NumGoroutine(), header)
}

func main() {
	noReceiver()
	report("no receiver")
	first()
	report("first of three")
}
```

```text
no receiver: goroutines=2, goroutineleak profile: total 1
first of three: goroutines=4, goroutineleak profile: total 1
```

Всего горутин стало на две больше, а профиль по-прежнему сообщает об одной: двух зависших отправителей из `first` он в этом запуске не засчитал. Профиль находит не каждую утечку, поэтому следите и за `runtime.NumGoroutine`. Лечение здесь — канал с буфером на все результаты или отмена.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [07 · Тестирование](../../modules/07-testing/overview.ru.md)
- [02 · Срезы, словари, строки](../../modules/02-slices-maps-strings/overview.ru.md)
- [Async/await в C#](../../../csharp/modules/10-async-await/overview.ru.md)
- [Конкурентность в C#](../../../csharp/modules/18-concurrency/overview.ru.md)
- [Asyncio в Python](../../../python/modules/14-asyncio/overview.ru.md)

## Источники

- [Go statements](https://go.dev/ref/spec#Go_statements)
- [Channel types](https://go.dev/ref/spec#Channel_types)
- [Select statements](https://go.dev/ref/spec#Select_statements)
- [Pipelines and cancellation](https://go.dev/blog/pipelines)
- [Share memory by communicating](https://go.dev/blog/codelab-share)
- [Go 1.27 release notes](https://go.dev/doc/go1.27)
