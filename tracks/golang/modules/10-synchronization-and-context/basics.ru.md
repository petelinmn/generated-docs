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
updated: 2026-12-24
---

# 10 · Синхронизация и context: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

В [модуле 09](../09-goroutines-and-channels/basics.ru.md) данные передавались через каналы. Но иногда нужна общая переменная — счётчик, кеш, настройки, — и тогда несколько горутин, читающих и пишущих её одновременно, могут испортить данные. Кроме того, запущенную работу надо уметь остановить: по тайм-ауту или отмене запроса. К концу модуля читатель умеет:

- распознавать гонку данных (data race) и защищать данные `sync.Mutex`;
- применять `WaitGroup`, `Once` и атомарные типы;
- передавать отмену и срок через `context.Context`;
- не оставлять горутины без остановки.

## Модель: общая тетрадь и сигнал отбоя

**Гонка данных (data race)** — одновременный доступ к одному месту в памяти, где минимум один пишет, а порядок не задан: `count++` состоит из чтения, сложения и записи, и две горутины теряют обновление друг друга. Аналогия: два бухгалтера одновременно правят одну ячейку в тетради. **Мьютекс (mutex)** — «ключ от тетради»: один держит ключ и пишет, остальные ждут. **Контекст (context)** — объект, который несёт сигнал отмены и срок через цепочку вызовов: когда клиент закрыл соединение или истёк тайм-аут, все дочерние операции получают отбой через `ctx.Done()`.

```mermaid
flowchart LR
  subgraph race["without a lock"]
    G1["goroutine 1: read 5, write 6"] --> V1["counter = 6"]
    G2["goroutine 2: read 5, write 6"] --> V1
  end
  subgraph ok["with a mutex"]
    G3["Lock: read 5, write 6, Unlock"] --> V2["counter = 6"] --> G4["Lock: read 6, write 7, Unlock"]
  end
  CTX["ctx.Done()"] -.->|"cancel / deadline"| W["worker goroutines"]
```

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

## Сценарий: атомарный счётчик, `Once` и остановка горутины

Для простого счётчика мьютекс не нужен, а фоновую горутину нужно уметь останавливать, иначе она утечёт. Программа показывает три инструмента: `atomic`, `sync.Once` и `context.WithCancel`.

```go
package main

import (
	"context"
	"fmt"
	"sync"
	"sync/atomic"
	"time"
)

func main() {
	var hits atomic.Int64 // a lock-free counter
	var once sync.Once
	var wg sync.WaitGroup
	for range 100 {
		wg.Go(func() {
			once.Do(func() { fmt.Println("init runs once") })
			hits.Add(1)
		})
	}
	wg.Wait()
	fmt.Println("hits:", hits.Load())

	// A background loop that stops when its context is cancelled.
	ctx, cancel := context.WithCancel(context.Background())
	done := make(chan struct{})
	go func() {
		defer close(done)
		for {
			select {
			case <-ctx.Done():
				fmt.Println("stopped:", ctx.Err())
				return
			case <-time.After(5 * time.Millisecond):
				// do a unit of work
			}
		}
	}()
	time.Sleep(20 * time.Millisecond)
	cancel()
	<-done // wait for the goroutine: no leak
}
```

```text
init runs once
hits: 100
stopped: context canceled
```

### Разбор

- `atomic.Int64` выполняет увеличение как одну неделимую операцию: сто горутин дали ровно `100`, без блокировки. Атомарные типы подходят для одного значения, а для нескольких связанных полей нужен мьютекс.
- `once.Do` выполняет функцию один раз, сколько бы горутин ни вызывало её, и остальные вызовы ждут её завершения: так делают ленивую инициализацию.
- `cancel()` закрывает канал `ctx.Done()`; горутина видит это в `select`, печатает причину (`context canceled`) и возвращается. `<-done` ждёт её завершения: иначе функция `main` могла бы завершиться раньше.
- Остановку обязана поддерживать каждая долгая горутина: без `ctx.Done()` в `select` она работала бы до конца программы (утечка горутины).

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| общая структура (карта, несколько полей) | `sync.Mutex` рядом с данными | доступ без защиты |
| один счётчик или флаг | `atomic.Int64`, `atomic.Bool` | мьютекс (избыточно) |
| выполнить инициализацию один раз | `sync.Once` | флаг и ручная проверка |
| передача данных между этапами | канал ([модуль 09](../09-goroutines-and-channels/basics.ru.md)) | общая переменная |
| ограничить время и отменить цепочку работ | `context.WithTimeout`, `WithCancel` | собственные флаги отмены |

Сравнение с аналогами: `sync.Mutex` и `WaitGroup` соответствуют `lock` и `Task.WhenAll` в [C#](../../../csharp/modules/18a-synchronization-primitives/overview.ru.md), а `context.Context` — `CancellationToken`. В [Python](../../../python/modules/15-concurrency/overview.ru.md) глобальная блокировка интерпретатора скрывает часть гонок, в Go их скрыть нечем. Шаблоны надёжности — в [system design](../../../system-design/modules/09-reliability-patterns/overview.ru.md). Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что произойдёт при повторном `mu.Lock()` в той же горутине, пока замок не освобождён?
2. Почему после `context.WithTimeout` обязателен `defer cancel()`, даже если срок истёк сам?
3. Что вернёт `ctx.Err()` после `cancel()` и после истечения срока?

<details>
<summary>Ответы</summary>

1. Горутина зависнет навсегда: `sync.Mutex` не реентерабелен. Если больше нет работающих горутин, среда сообщит о взаимной блокировке.
2. `cancel` освобождает таймер и ресурсы контекста: без вызова они живут до срока, а при цепочке контекстов дольше; вызов безопасен повторно.
3. После `cancel()` — `context canceled` (`context.Canceled`), после срока — `context deadline exceeded` (`context.DeadlineExceeded`).

</details>

## Итоги

- Гонка данных — одновременный доступ к памяти без порядка, где хотя бы один пишет; находится запуском с `-race`.
- Мьютекс хранят рядом с защищаемыми данными, блокируют ненадолго и разблокируют через `defer`; он не реентерабелен.
- `WaitGroup` ждёт набор горутин, `Once` выполняет инициализацию один раз, `atomic` защищает отдельное значение.
- `context.Context` несёт отмену и срок: `ctx.Done()` закрывается при `cancel()` или истечении срока, `ctx.Err()` объясняет причину.
- Каждая долгая горутина слушает `ctx.Done()`, а `cancel` вызывают всегда (`defer cancel()`).

**Дальше:** как работать с потоками байтов, файлами, JSON и временем — в [модуле 11](../11-io-and-encoding/basics.ru.md).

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
