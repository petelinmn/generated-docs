---
title: "05 · Конвейеры: продвинутая теория"
lang: ru
track: go-concurrency
kind: module
doc: advanced
slug: 05-pipelines
part: 2
tags: [go, pipeline, fan-out, fan-in]
versions: "Go 1.27, golang.org/x/sync"
status: draft
updated: 2027-01-01
---

# 05 · Конвейеры: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Ошибка этапа останавливает всех

```go
package main

import (
	"context"
	"fmt"

	"golang.org/x/sync/errgroup"
)

func run(ctx context.Context, prices []int) (int, error) {
	g, ctx := errgroup.WithContext(ctx)
	raw := make(chan int)
	checked := make(chan int)

	g.Go(func() error { // stage 1
		defer close(raw)
		for _, price := range prices {
			select {
			case raw <- price:
			case <-ctx.Done():
				return ctx.Err()
			}
		}
		return nil
	})
	g.Go(func() error { // stage 2
		defer close(checked)
		for price := range raw {
			if price < 0 {
				return fmt.Errorf("check: negative price %d", price)
			}
			select {
			case checked <- price:
			case <-ctx.Done():
				return ctx.Err()
			}
		}
		return nil
	})
	total := 0
	g.Go(func() error { // stage 3
		for price := range checked {
			total += price
		}
		return nil
	})
	if err := g.Wait(); err != nil {
		return 0, err // a partial sum is not a result
	}
	return total, nil
}

func main() {
	fmt.Println(run(context.Background(), []int{100, 200}))
	fmt.Println(run(context.Background(), []int{100, -1, 200, 300}))
}
```

```text
300 <nil>
0 check: negative price -1
```

Каждый этап — задача `errgroup`. Второй вернул ошибку → контекст отменён → первый перестал писать. `Wait` гарантирует, что после возврата ни одна горутина не работает, поэтому `total` читается без блокировки.

Если плохая строка не повод останавливаться, ошибку передают вместе со значением (упражнение 4).

## Сохранить порядок

```go
package main

import (
	"fmt"
	"math/rand/v2"
	"time"
)

func main() {
	const parallel = 4
	// a queue of tickets: its order is the order of the input
	tickets := make(chan chan string, parallel)
	go func() {
		defer close(tickets)
		for id := range 8 {
			answer := make(chan string, 1)
			tickets <- answer // waits if too many are in progress
			go func() {
				time.Sleep(time.Duration(rand.IntN(5)) * time.Millisecond)
				answer <- fmt.Sprint("order-", id)
			}()
		}
	}()
	for answer := range tickets {
		fmt.Print(<-answer, " ")
	}
	fmt.Println()
}
```

```text
order-0 order-1 order-2 order-3 order-4 order-5 order-6 order-7
```

Идея — очередь билетов. Для каждого заказа создают канал ответа и ставят его в очередь в порядке поступления. Работа идёт параллельно, а читатель берёт билеты по порядку и ждёт каждый. Буфер очереди ограничивает число заказов в работе.

Цена: один медленный заказ задерживает выдачу всех следующих.

Часто нужен не общий порядок, а порядок **внутри одного заказа**. Тогда события раскладывают по горутинам по ключу (упражнение 3): так же устроены [разделы в Kafka](../../../kafka/overview.ru.md).

## Пачки

Запись в базу по одной строке тратит время на обмен по сети. Этап-накопитель отдаёт пачку, когда она полна **или** когда старший элемент ждёт слишком долго:

```go
package main

import (
	"fmt"
	"time"
)

// batch collects up to size elements but holds them no longer than wait.
func batch[T any](in <-chan T, size int, wait time.Duration) <-chan []T {
	out := make(chan []T)
	go func() {
		defer close(out)
		var items []T
		var timeout <-chan time.Time // nil: no waiting while the batch is empty
		flush := func() {
			if len(items) > 0 {
				out <- items
				items, timeout = nil, nil // a new slice: the old one was given away
			}
		}
		for {
			select {
			case item, ok := <-in:
				if !ok {
					flush()
					return
				}
				if items = append(items, item); len(items) == 1 {
					timeout = time.After(wait)
				}
				if len(items) == size {
					flush()
				}
			case <-timeout:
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
		for i := range 4 {
			orders <- i
		}
		time.Sleep(50 * time.Millisecond) // a pause in the stream
		orders <- 4
	}()
	for items := range batch(orders, 3, 10*time.Millisecond) {
		fmt.Println(items)
	}
}
```

```text
[0 1 2]
[3]
[4]
```

Первая пачка ушла по размеру, вторая — по времени, последняя — при закрытии входа. Пока пачка пуста, канал таймера равен `nil` и не участвует в `select`.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| пачка только по размеру | последние заказы ждут часами | добавить предел времени |
| отправленный срез используют снова | данные меняются у получателя | новый срез |
| частичный результат при ошибке | неверная сумма выдана за верную | вернуть ошибку |
| большой буфер «для скорости» | при сбое теряется больше | буфер под всплеск |

## Связанные материалы

- [04 · Пулы и ограничение параллелизма](../04-worker-pools/overview.ru.md)
- [02 · Паттерны каналов](../02-channel-patterns/overview.ru.md)
- [Go: обобщения и итераторы](../../../golang/modules/08-generics-and-iterators/overview.ru.md)

## Источники

- [errgroup](https://pkg.go.dev/golang.org/x/sync/errgroup)
- [Go Concurrency Patterns: Pipelines and cancellation](https://go.dev/blog/pipelines)
