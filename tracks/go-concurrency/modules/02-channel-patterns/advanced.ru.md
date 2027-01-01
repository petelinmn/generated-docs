---
title: "02 · Паттерны каналов: продвинутая теория"
lang: ru
track: go-concurrency
kind: module
doc: advanced
slug: 02-channel-patterns
part: 1
tags: [go, channels, select, concurrency]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 02 · Паттерны каналов: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Несколько отправителей

```go
package main

import (
	"fmt"
	"slices"
	"sync"
)

func main() {
	shops := map[string][]int{"Riga": {1, 2}, "Tartu": {3}, "Vilnius": {4, 5}}
	orders := make(chan int)

	var wg sync.WaitGroup
	for _, numbers := range shops {
		wg.Go(func() {
			for _, number := range numbers {
				orders <- number
			}
		})
	}
	go func() { // only this goroutine knows that all senders are done
		wg.Wait()
		close(orders)
	}()

	all := []int{}
	for number := range orders {
		all = append(all, number)
	}
	slices.Sort(all)
	fmt.Println(all)
}
```

```text
[1 2 3 4 5]
```

Ни один из магазинов не знает, последний ли он, поэтому закрывать канал никому из них нельзя: остальные получили бы панику. Закрывает отдельная горутина, дождавшись всех. Если читатель может уйти раньше, отправителям нужен ещё и сигнал отмены — [модуль 03](../03-cancellation/overview.ru.md).

## `nil`-канал выключает ветку

```go
package main

import "fmt"

func merge(a, b <-chan int) <-chan int {
	out := make(chan int)
	go func() {
		defer close(out)
		for a != nil || b != nil {
			select {
			case value, ok := <-a:
				if !ok {
					a = nil // this case is switched off
					continue
				}
				out <- value
			case value, ok := <-b:
				if !ok {
					b = nil
					continue
				}
				out <- value
			}
		}
	}()
	return out
}

func from(values ...int) <-chan int {
	out := make(chan int, len(values))
	for _, value := range values {
		out <- value
	}
	close(out)
	return out
}

func main() {
	sum := 0
	for value := range merge(from(1, 2, 3), from(10, 20)) {
		sum += value
	}
	fmt.Println(sum)
}
```

```text
36
```

Операция с `nil`-каналом ждёт вечно, поэтому в `select` такая ветка никогда не выбирается. Без `a = nil` закрытый канал был бы всегда готов, и цикл крутился бы впустую, отдавая нули.

## Пачки по размеру и времени

```go
package main

import (
	"fmt"
	"time"
)

// batches collects orders: size pieces or what has come within the limit.
func batches(orders <-chan int, size int, limit time.Duration) <-chan []int {
	out := make(chan []int)
	go func() {
		defer close(out)
		var batch []int
		var timer <-chan time.Time // nil: no batch, no timer
		flush := func() {
			if len(batch) > 0 {
				out <- batch
			}
			batch, timer = nil, nil
		}
		for {
			select {
			case order, ok := <-orders:
				if !ok {
					flush()
					return
				}
				if batch = append(batch, order); len(batch) == 1 {
					timer = time.After(limit)
				}
				if len(batch) == size {
					flush()
				}
			case <-timer:
				flush()
			}
		}
	}()
	return out
}

func main() {
	orders := make(chan int)
	go func() {
		defer close(orders)
		for i := 1; i <= 4; i++ {
			orders <- i
		}
		time.Sleep(60 * time.Millisecond)
		orders <- 5
	}()
	for batch := range batches(orders, 3, 20*time.Millisecond) {
		fmt.Println(batch)
	}
}
```

```text
[1 2 3]
[4]
[5]
```

Запись в базу пачками выгоднее одиночной, но ждать полной пачки нельзя бесконечно. Таймер запускается с первым элементом; пока пачки нет, `timer` равен `nil`, и ветка выключена. Отправлены `[1 2 3]` по размеру, `[4]` по времени, `[5]` при закрытии.

## Приоритет

```go
package main

import "fmt"

func main() {
	urgent := make(chan int, 1000)
	usual := make(chan int, 1000)
	for i := range 1000 {
		urgent <- i
		usual <- i
	}
	fromUrgent := 0
	for range 1000 {
		select { // both are ready: the choice is random
		case <-urgent:
			fromUrgent++
		case <-usual:
		}
	}
	fmt.Println("random, about a half:", fromUrgent > 400 && fromUrgent < 600)

	for len(urgent) < cap(urgent) {
		urgent <- 0
	}
	fromUrgent = 0
	for range 1000 {
		select {
		case <-urgent: // first look only here
			fromUrgent++
			continue
		default:
		}
		select {
		case <-urgent:
			fromUrgent++
		case <-usual:
		}
	}
	fmt.Println("with priority:", fromUrgent)
}
```

```text
random, about a half: true
with priority: 1000
```

Если готовы несколько веток, выбор случаен и равномерен: ни один канал не будет забыт. Для приоритета сначала проверяют срочный канал отдельно. Полной строгости это не даёт: срочное сообщение может прийти в момент второго `select`, — но обычно достаточно.

## Запрос и ответ

```go
package main

import "fmt"

type request struct {
	product string
	count   int
	answer  chan bool // the place for the reply
}

// warehouse owns the stock: no mutex is needed.
func warehouse(stock map[string]int, requests <-chan request) {
	for r := range requests {
		enough := stock[r.product] >= r.count
		if enough {
			stock[r.product] -= r.count
		}
		r.answer <- enough
	}
}

func main() {
	requests := make(chan request)
	go warehouse(map[string]int{"tea": 5}, requests)
	reserve := func(product string, count int) bool {
		answer := make(chan bool, 1)
		requests <- request{product, count, answer}
		return <-answer
	}
	fmt.Println(reserve("tea", 3), reserve("tea", 3), reserve("tea", 2))
}
```

```text
true false true
```

Остатком владеет одна горутина, остальные присылают запросы с каналом для ответа. Блокировка не нужна, проверка и списание неделимы. Для простых данных мьютекс короче и быстрее; приём уместен, если у владельца есть своя логика: таймеры, очередь, состояние.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `close` при нескольких отправителях | паника `send on closed channel` | `WaitGroup` и отдельная горутина |
| `time.After` в цикле для общего срока | срок начинается заново на каждом шаге | создать канал до цикла или контекст |
| читатель вышел по ошибке | отправитель застрял | отмена или дочитать канал |
| канал указателей, которые отправитель меняет | гонка данных | после отправки не трогать |

## Связанные материалы

- [01 · Жизненный цикл горутин](../01-goroutine-lifecycle/overview.ru.md)
- [Go: горутины и каналы](../../../golang/modules/09-goroutines-and-channels/overview.ru.md)
- [Go: обобщения и итераторы](../../../golang/modules/08-generics-and-iterators/overview.ru.md)

## Источники

- [Go Concurrency Patterns: Timing out, moving on](https://go.dev/blog/concurrency-timeouts)
- [Share Memory By Communicating](https://go.dev/blog/codelab-share)
- [time.After](https://pkg.go.dev/time#After)
