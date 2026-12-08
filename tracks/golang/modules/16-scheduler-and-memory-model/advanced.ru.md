---
title: "16 · Планировщик и модель памяти: продвинутая теория"
lang: ru
track: golang
kind: module
doc: advanced
slug: 16-scheduler-and-memory-model
part: 3
tags: [golang, scheduler, memory-model, concurrency, data-race]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 16 · Планировщик и модель памяти: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Happens-before

Запись гарантированно видна чтению, если запись произошла до него в смысле happens-before. Порядок внутри одной горутины — по программе; между горутинами его создают только операции синхронизации:

| Раньше | Позже |
|---|---|
| оператор `go` | начало новой горутины |
| отправка в канал | завершение соответствующего получения |
| закрытие канала | получение, вернувшееся из-за закрытия |
| получение из небуферизованного канала | завершение соответствующей отправки |
| `Unlock` | следующий `Lock` |
| функция в `once.Do` | возврат любого `Do` |
| atomic-запись | atomic-чтение, увидевшее это значение |

Завершение горутины само по себе ни с чем не синхронизировано.

```go
package main

import (
	"fmt"
	"sync"
)

func main() {
	var (
		mu    sync.Mutex
		count int
		wg    sync.WaitGroup
	)
	for range 100 {
		wg.Go(func() {
			mu.Lock()
			defer mu.Unlock()
			count++
		})
	}
	wg.Wait() // everything the goroutines did happens before this returns
	fmt.Println(count)
}
```

```text
100
```

## Публикация данных

```go
package main

import (
	"fmt"
	"runtime"
	"sync/atomic"
)

var (
	config map[string]string
	ready  atomic.Bool
)

func main() {
	done := make(chan struct{})
	go func() {
		defer close(done)
		for !ready.Load() {
			runtime.Gosched()
		}
		fmt.Println(config["mode"]) // guaranteed to see the write
	}()

	config = map[string]string{"mode": "fast"} // plain write...
	ready.Store(true)                          // ...published by the atomic store
	<-done
}
```

```text
fast
```

С обычным `bool` вместо `atomic.Bool` это была бы гонка: компилятор вправе вынести чтение флага из цикла, а читатель — увидеть флаг без данных.

```go
package main

import (
	"fmt"
	"sync"
	"sync/atomic"
)

type Once struct {
	done  atomic.Bool
	value string
	mu    sync.Mutex
}

// Get uses double-checked locking, which is correct only with an atomic flag.
func (o *Once) Get(load func() string) string {
	if !o.done.Load() {
		o.mu.Lock()
		defer o.mu.Unlock()
		if !o.done.Load() {
			o.value = load()
			o.done.Store(true) // after the value is written
		}
	}
	return o.value
}

func main() {
	var o Once
	var wg sync.WaitGroup
	var loads atomic.Int32
	for range 100 {
		wg.Go(func() {
			o.Get(func() string { loads.Add(1); return "value" })
		})
	}
	wg.Wait()
	fmt.Println(o.Get(nil), loads.Load())
}
```

```text
value 1
```

Готовые `sync.Once`, `OnceFunc` и `OnceValue` лучше самодельной двойной проверки.

## Гонки данных

Гонка — одновременный доступ к одной памяти, где хотя бы один доступ — запись и нет happens-before. Последствия — не только устаревшее значение: гонка на интерфейсе, срезе, строке или карте может повредить память. Детектор запускают так:

```console
go test -race ./...
go run -race .
```

Он находит только гонки, случившиеся во время запуска, и заметно замедляет программу.

На машине, где проверялся этот материал, детектор не работает:

```console
$ go run -race .
go: -race requires cgo; enable cgo by setting CGO_ENABLED=1
```

> ⚠️ Проверить: 

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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
