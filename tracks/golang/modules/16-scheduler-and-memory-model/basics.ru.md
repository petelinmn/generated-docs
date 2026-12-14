---
title: "16 · Планировщик и модель памяти: базовая теория"
lang: ru
track: golang
kind: module
doc: basics
slug: 16-scheduler-and-memory-model
part: 3
tags: [golang, scheduler, memory-model, concurrency, data-race]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 16 · Планировщик и модель памяти: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Кто и как запускает горутины.

## Горутины и процессоры

```go
package main

import (
	"fmt"
	"runtime"
	"sync"
)

func main() {
	fmt.Println("CPUs:", runtime.NumCPU() > 0)
	fmt.Println("GOMAXPROCS equals CPUs here:", runtime.GOMAXPROCS(0) == runtime.NumCPU())
	fmt.Println("goroutines:", runtime.NumGoroutine())

	var wg sync.WaitGroup
	release := make(chan struct{})
	for range 10_000 {
		wg.Go(func() { <-release })
	}
	fmt.Println("goroutines:", runtime.NumGoroutine())
	close(release)
	wg.Wait()
}
```

```text
CPUs: true
GOMAXPROCS equals CPUs here: true
goroutines: 1
goroutines: 10001
```

Десять тысяч ожидающих горутин не занимают десять тысяч потоков: заблокированная горутина просто снимается с процессора. `GOMAXPROCS` по умолчанию равен числу доступных CPU; с Go 1.25 на Linux рантайм учитывает и лимит CPU cgroup, периодически обновляя значение.

## Порядок не гарантирован

```go
package main

import (
	"fmt"
	"runtime"
	"sync"
)

func main() {
	runtime.GOMAXPROCS(1)
	var wg sync.WaitGroup
	for i := range 5 {
		wg.Go(func() { fmt.Print(i, " ") })
	}
	wg.Wait()
	fmt.Println()
}
```

```text
4 0 1 2 3 
```

Это вывод конкретного запуска на одном процессоре. Спецификация не обещает никакого порядка: если порядок важен, задайте его каналами или соберите результаты по индексам.

## Вытеснение

```go
package main

import (
	"fmt"
	"runtime"
	"sync/atomic"
	"time"
)

func main() {
	runtime.GOMAXPROCS(1) // one goroutine runs at a time

	var stop atomic.Bool
	go func() {
		time.Sleep(20 * time.Millisecond)
		stop.Store(true)
	}()

	for !stop.Load() { // no blocking calls: the runtime has to preempt the loop
	}
	fmt.Println("the other goroutine got to run")
}
```

```text
the other goroutine got to run
```

С Go 1.14 рантайм вытесняет горутину асинхронно, даже если в цикле нет вызовов функций. Это не повод писать активное ожидание: используйте каналы.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [09 · Горутины и каналы](../../modules/09-goroutines-and-channels/overview.ru.md)
- [10 · Синхронизация и context](../../modules/10-synchronization-and-context/overview.ru.md)
- [15 · Память и сборщик мусора](../../modules/15-memory-and-gc/overview.ru.md)
- [Конкурентность в C#](../../../csharp/modules/18-concurrency/overview.ru.md)

## Источники

- [The Go Memory Model](https://go.dev/ref/mem)
- [Data Race Detector](https://go.dev/doc/articles/race_detector)
- [runtime scheduler source](https://go.dev/src/runtime/proc.go)
- [runtime: environment variables](https://pkg.go.dev/runtime#hdr-Environment_Variables)
- [Container-aware GOMAXPROCS](https://go.dev/blog/container-aware-gomaxprocs)
- [sync/atomic](https://pkg.go.dev/sync/atomic)
