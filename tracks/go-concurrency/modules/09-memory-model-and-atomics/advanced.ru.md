---
title: "09 · Модель памяти и атомарные операции: продвинутая теория"
lang: ru
track: go-concurrency
kind: module
doc: advanced
slug: 09-memory-model-and-atomics
part: 3
tags: [go, memory-model, atomic, happens-before, lock-free]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 09 · Модель памяти и атомарные операции: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Сравнение с обменом

```go
package main

import (
	"fmt"
	"sync"
	"sync/atomic"
)

// take decreases the stock only if there is something to take.
func take(left *atomic.Int64) bool {
	for {
		current := left.Load()
		if current == 0 {
			return false
		}
		if left.CompareAndSwap(current, current-1) {
			return true
		} // somebody was faster: look at the new value
	}
}

func main() {
	var left, sold atomic.Int64
	left.Store(5)
	var wg sync.WaitGroup
	for range 1000 {
		wg.Go(func() {
			if take(&left) {
				sold.Add(1)
			}
		})
	}
	wg.Wait()
	fmt.Println("sold", sold.Load(), "left", left.Load())
}
```

```text
sold 5 left 0
```

`CompareAndSwap(old, new)` запишет `new`, только если там всё ещё `old`. Неудача значит, что кто-то успел раньше: читаем заново и решаем заново. Проверка «больше нуля» и уменьшение стали одним действием — без мьютекса.

Цикл не бесконечен в целом: чья-то попытка всегда удаётся. Но отдельная горутина при сильном соперничестве может повторять много раз, и тогда мьютекс быстрее.

## Ровно один раз

```go
package main

import (
	"fmt"
	"sync"
	"sync/atomic"
)

type Order struct {
	refunded atomic.Bool
}

func (o *Order) Refund() bool {
	return o.refunded.CompareAndSwap(false, true) // exactly one caller gets true
}

func main() {
	var order Order
	var refunds atomic.Int64
	var wg sync.WaitGroup
	for range 100 {
		wg.Go(func() {
			if order.Refund() {
				refunds.Add(1)
			}
		})
	}
	wg.Wait()
	fmt.Println("refunds:", refunds.Load())
}
```

```text
refunds: 1
```

Флаг с обменом решает, кто выполнит возврат денег. Остальные узнают, что опоздали, но не ждут окончания; если нужно ждать — `sync.Once`.

## Снимок для читателей

```go
package main

import (
	"fmt"
	"maps"
	"sync"
	"sync/atomic"
)

// Prices: many readers without locks, rare writers.
type Prices struct {
	current atomic.Pointer[map[string]int]
	mu      sync.Mutex // writers take turns
}

func NewPrices() *Prices {
	p := &Prices{}
	p.current.Store(&map[string]int{})
	return p
}

func (p *Prices) Get(name string) int { return (*p.current.Load())[name] }

func (p *Prices) Set(name string, price int) {
	p.mu.Lock()
	defer p.mu.Unlock()
	next := maps.Clone(*p.current.Load()) // the published map is never changed
	next[name] = price
	p.current.Store(&next)
}

func main() {
	prices := NewPrices()
	prices.Set("tea", 250)
	old := *prices.current.Load()
	prices.Set("tea", 300)
	fmt.Println("an old reader sees", old["tea"], "a new one", prices.Get("tea"))
}
```

```text
an old reader sees 250 a new one 300
```

- Читатели берут указатель одной операцией и читают обычный `map`.
- Писатель не трогает опубликованное, а делает копию и подменяет указатель.
- Старый читатель спокойно дочитывает старую версию; память освободит сборщик мусора.

Цена — копия при каждой записи. Для настроек, каталога цен, таблицы маршрутов это выгодно, для часто меняемых данных — нет.

## Два атомарных поля — не одно

```go
package main

import (
	"fmt"
	"sync"
	"sync/atomic"
)

type stats struct{ count, sum int64 }

func main() {
	var count, sum atomic.Int64 // two variables: each is right, the pair is not
	var both atomic.Pointer[stats]
	both.Store(&stats{})
	stop := make(chan struct{})
	var wg sync.WaitGroup
	wg.Go(func() {
		for {
			select {
			case <-stop:
				return
			default:
			}
			count.Add(1)
			sum.Add(100)
			old := both.Load() // one writer: no CAS is needed
			both.Store(&stats{old.count + 1, old.sum + 100})
		}
	})
	broken, whole := 0, 0
	for range 1_000_000 {
		c, s := count.Load(), sum.Load()
		if s != c*100 {
			broken++
		}
		if b := both.Load(); b.sum != b.count*100 {
			whole++
		}
	}
	close(stop)
	wg.Wait()
	fmt.Println("two atomics disagree:", broken > 0, "| one snapshot disagrees:", whole > 0)
}
```

```text
two atomics disagree: true | one snapshot disagrees: false
```

Каждый счётчик точен, но между двумя `Load` писатель успевает вклиниться. Согласованную пару даёт один указатель на неизменяемую структуру или мьютекс.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| изменить объект после публикации | гонка у читателей | новая копия |
| ожидание в цикле с `Load` | занятое ядро | канал |
| `CompareAndSwap` без цикла, где нужен результат | обновление пропущено | повторять или учесть отказ |
| тяжёлая работа внутри цикла обмена | выполняется много раз | считать до цикла или мьютекс |

## Связанные материалы

- [07 · Общее состояние](../07-shared-state/overview.ru.md)
- [Go: планировщик и модель памяти](../../../golang/modules/16-scheduler-and-memory-model/overview.ru.md)
- [Архитектура компьютера](../../../computer-architecture/overview.ru.md)

## Источники

- [sync/atomic](https://pkg.go.dev/sync/atomic)
- [The Go Memory Model](https://go.dev/ref/mem)
