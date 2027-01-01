---
title: "04 · Пулы и ограничение параллелизма: базовая теория"
lang: ru
track: go-concurrency
kind: module
doc: basics
slug: 04-worker-pools
part: 1
tags: [go, worker-pool, semaphore, errgroup]
versions: "Go 1.27, golang.org/x/sync"
status: draft
updated: 2027-01-01
---

# 04 · Пулы и ограничение параллелизма: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [отмена и сроки](../03-cancellation/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Ночью нужно обновить цены 10 000 заказов. Запустить 10 000 горутин легко, но база откроет 10 000 соединений и откажет. По одному — слишком долго. После модуля читатель умеет:

- написать пул работников и правильно его закрыть;
- ограничить число одновременных горутин семафором;
- собрать ошибки через `errgroup`.

## Модель: кассы в магазине

Покупателей много, касс пять. Можно завести пять кассиров, которые зовут следующего из очереди, — это **пул**. Можно выдать пять жетонов: кто взял жетон, обслуживается сам и возвращает его, — это **семафор**. Одновременно обслуживаются пятеро в обоих случаях.

```mermaid
flowchart LR
  P["поставщик"] --> T["канал задач"]
  T --> W1["работник 1"]
  T --> W2["работник 2"]
  T --> W3["работник 3"]
  W1 --> R["канал результатов"]
  W2 --> R
  W3 --> R
```

## Пул работников

```go
package main

import (
	"fmt"
	"sync"
	"time"
)

type Order struct{ ID, Price int }

func process(o Order) int {
	time.Sleep(10 * time.Millisecond) // a call to the warehouse
	return o.Price * 2
}

func main() {
	orders := make(chan Order)
	results := make(chan int)

	var workers sync.WaitGroup
	for range 3 {
		workers.Go(func() {
			for order := range orders { // ends when orders is closed
				results <- process(order)
			}
		})
	}
	go func() {
		defer close(orders)
		for i := range 9 {
			orders <- Order{ID: i, Price: i * 10}
		}
	}()
	go func() {
		workers.Wait()
		close(results) // all senders have finished
	}()

	start, total := time.Now(), 0
	for result := range results {
		total += result
	}
	fmt.Println("total:", total)
	fmt.Println("faster than one by one:", time.Since(start) < 80*time.Millisecond)
}
```

```text
total: 720
faster than one by one: true
```

Порядок закрытия — самое важное здесь:

1. Поставщик раздал задачи и закрыл `orders`.
2. Работники дочитали канал, их `range` закончился.
3. Отдельная горутина дождалась всех (`workers.Wait()`) и закрыла `results`.
4. Читатель вышел из своего `range`.

Закрывать `results` из работника нельзя: остальные ещё пишут, и это паника. Ждать `workers.Wait()` в `main` до чтения результатов тоже нельзя: работники встанут на отправке, и все заблокируются.

Результаты приходят в произвольном порядке.

## Семафор из канала

```go
package main

import (
	"fmt"
	"sync"
	"sync/atomic"
	"time"
)

func main() {
	slots := make(chan struct{}, 3) // three places
	var now, most atomic.Int64
	var wg sync.WaitGroup
	for range 20 {
		slots <- struct{}{} // take a place, wait if there is none
		wg.Go(func() {
			defer func() { <-slots }() // free the place
			current := now.Add(1)
			for old := most.Load(); current > old && !most.CompareAndSwap(old, current); old = most.Load() {
			}
			time.Sleep(time.Millisecond)
			now.Add(-1)
		})
	}
	wg.Wait()
	fmt.Println("at most at once:", most.Load())
}
```

```text
at most at once: 3
```

- Буфер канала — число мест. Запись занимает место, чтение освобождает.
- Место берётся **до** запуска горутины: иначе 20 горутин уже созданы и просто ждут.
- Наибольшее число одновременных задач — 3, как и задано.

## errgroup

Пул и семафор ничего не говорят об ошибках. Пакет `golang.org/x/sync/errgroup` (`go get golang.org/x/sync`) собирает всё вместе:

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"sync/atomic"
	"time"

	"golang.org/x/sync/errgroup"
)

func reserve(ctx context.Context, id int) error {
	if id == 3 {
		return errors.New("no such product")
	}
	select {
	case <-time.After(5 * time.Millisecond):
		return nil
	case <-ctx.Done():
		return ctx.Err()
	}
}

func main() {
	g, ctx := errgroup.WithContext(context.Background())
	g.SetLimit(2)
	var done atomic.Int64
	for id := range 1000 {
		if ctx.Err() != nil {
			break // do not start what is no longer needed
		}
		g.Go(func() error {
			if err := reserve(ctx, id); err != nil {
				return fmt.Errorf("order %d: %w", id, err)
			}
			done.Add(1)
			return nil
		})
	}
	fmt.Println(g.Wait())
	fmt.Println("most were not started:", done.Load() < 10)
}
```

```text
order 3: no such product
most were not started: true
```

- `SetLimit(2)` — `g.Go` ждёт свободного места.
- Первая ошибка отменяет `ctx`, и остальные прекращают работу.
- `Wait` дожидается всех и возвращает первую ошибку.
- Проверка `ctx.Err()` в цикле не даёт запускать оставшиеся задачи.

## Когда использовать

**Подходит:** массовые запросы к базе и сервисам, обработка файлов, фоновые очереди.

**Не подходит, лучше взять другое:**

- вызовов два-три → `errgroup` без предела;
- задачи нельзя терять при перезапуске → [брокер сообщений](../../../kafka/overview.ru.md);
- предел задан в запросах в секунду → ограничитель частоты из [модуля 06](../06-backpressure/overview.ru.md).

| | Пул с каналом | Семафор | `errgroup` |
|---|---|---|---|
| Горутин | N постоянных | по одной на задачу, не больше N | так же |
| Ошибки | сами | сами | первая, с отменой |
| Состояние работника | есть (соединение, буфер) | нет | нет |
| Код | больше всех | мало | меньше всех |

## Попробуйте сами

<details>
<summary>В `pool` увеличьте число работников до 9. Как изменится время?</summary>


Все задачи выполнятся одновременно, около 10 мс: они только ждут.


</details>

<details>
<summary>Уберите горутину с `workers.Wait()` и `close(results)`. Что произойдёт?</summary>


`range results` не закончится: `fatal error: all goroutines are asleep - deadlock!`.


</details>

<details>
<summary>В `sem` перенесите `slots <- struct{}{}` внутрь горутины. Изменится ли максимум?</summary>


Нет, останется 3, но сразу создадутся все 20 горутин. При миллионе задач это гигабайты стеков.


</details>

## Ошибки новичка

- ❌ Горутина на каждую задачу без предела → ✅ предел по узкому ресурсу.
- ❌ Канал результатов закрывает работник → ✅ тот, кто дождался всех.
- ❌ Ошибка только в журнале → ✅ вернуть вызвавшему.
- ❌ `g.Go` с контекстом снаружи группы → ✅ `ctx` из `errgroup.WithContext`.

## Итоги

- Пул — постоянные работники, семафор — места.
- Закрывают каналы в порядке движения данных.
- Для разовой пачки задач берут `errgroup` с `SetLimit`.

**Дальше:** заказ проходит несколько этапов с разной скоростью — [модуль 05](../05-pipelines/overview.ru.md).

## Связанные материалы

- [03 · Отмена и сроки](../03-cancellation/overview.ru.md)
- [Go: горутины и каналы](../../../golang/modules/09-goroutines-and-channels/overview.ru.md)
- [Go: пул и контекст в базе данных](../../../go-databases/modules/03-pool-and-context/overview.ru.md)

## Источники

- [errgroup](https://pkg.go.dev/golang.org/x/sync/errgroup)
- [Go Concurrency Patterns: Pipelines and cancellation](https://go.dev/blog/pipelines)
- [Effective Go: Channels](https://go.dev/doc/effective_go#channels)
