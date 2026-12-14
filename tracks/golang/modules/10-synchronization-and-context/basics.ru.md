---
title: "10 · Синхронизация и context: базовая теория"
lang: ru
track: golang
kind: module
doc: basics
slug: 10-synchronization-and-context
part: 2
tags: [golang, mutex, atomic, context, synchronization]
versions: "Go 1.27; golang.org/x/sync 0.25.0"
status: draft
updated: 2026-12-08
---

# 10 · Синхронизация и context: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Гонки, мьютексы и отмена.

## Гонка данных

```go
package main

import (
	"fmt"
	"sync"
)

func main() {
	unsafeCount, safeCount := 0, 0
	var mu sync.Mutex
	var wg sync.WaitGroup

	for range 100 {
		wg.Go(func() {
			for range 10_000 {
				unsafeCount++ // data race: read, add and write are separate steps
				mu.Lock()
				safeCount++
				mu.Unlock()
			}
		})
	}
	wg.Wait()
	fmt.Println("safe:", safeCount)
	fmt.Println("unsafe lost updates:", unsafeCount < 1_000_000)
}
```

```text
safe: 1000000
unsafe lost updates: true
```

Гонка — одновременный доступ к памяти, когда хотя бы один пишет и порядок ничем не задан. Её ищет детектор: `go run -race .` или `go test -race ./...`.

> ⚠️ Проверить: 

## Мьютекс рядом с данными

```go
package main

import (
	"fmt"
	"maps"
	"sync"
)

type Counter struct {
	mu     sync.Mutex // guards counts
	counts map[string]int
}

func (c *Counter) Inc(key string) {
	c.mu.Lock()
	defer c.mu.Unlock()
	if c.counts == nil {
		c.counts = map[string]int{}
	}
	c.counts[key]++
}

// Snapshot returns a copy: callers never touch the guarded map.
func (c *Counter) Snapshot() map[string]int {
	c.mu.Lock()
	defer c.mu.Unlock()
	return maps.Clone(c.counts)
}

func main() {
	var c Counter // the zero value is ready to use
	var wg sync.WaitGroup
	for i := range 100 {
		wg.Go(func() { c.Inc([]string{"a", "b"}[i%2]) })
	}
	wg.Wait()
	fmt.Println(c.Snapshot())
}
```

```text
map[a:50 b:50]
```

Держите блокировку коротко: не выполняйте под ней ввод-вывод и чужие callback. `sync.Mutex` не реентерабелен: повторный `Lock` той же горутиной зависнет.

## context: отмена и сроки

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"time"
)

func work(ctx context.Context, name string, d time.Duration) error {
	select {
	case <-time.After(d):
		fmt.Println(name, "finished")
		return nil
	case <-ctx.Done():
		fmt.Println(name, "cancelled")
		return ctx.Err()
	}
}

func main() {
	ctx, cancel := context.WithTimeout(context.Background(), 100*time.Millisecond)
	defer cancel() // always: releases the timer

	fmt.Println(work(ctx, "short", 10*time.Millisecond))
	err := work(ctx, "long", time.Second)
	fmt.Println(err, errors.Is(err, context.DeadlineExceeded))
}
```

```text
short finished
<nil>
long cancelled
context deadline exceeded true
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [09 · Горутины и каналы](../../modules/09-goroutines-and-channels/overview.ru.md)
- [07 · Тестирование](../../modules/07-testing/overview.ru.md)
- [Примитивы синхронизации в C#](../../../csharp/modules/18a-synchronization-primitives/overview.ru.md)
- [Конкурентность в Python](../../../python/modules/15-concurrency/overview.ru.md)
- [Паттерны надёжности](../../../system-design/modules/09-reliability-patterns/overview.ru.md)

## Источники

- [sync package](https://pkg.go.dev/sync)
- [sync/atomic](https://pkg.go.dev/sync/atomic)
- [context package](https://pkg.go.dev/context)
- [Context blog](https://go.dev/blog/context)
- [errgroup](https://pkg.go.dev/golang.org/x/sync/errgroup)
- [Race detector](https://go.dev/doc/articles/race_detector)
