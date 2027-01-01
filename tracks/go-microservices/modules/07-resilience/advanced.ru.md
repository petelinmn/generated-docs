---
title: "07 · Устойчивость: продвинутая теория"
lang: ru
track: go-microservices
kind: module
doc: advanced
slug: 07-resilience
part: 2
tags: [go, microservices, resilience, timeout, retry, circuit-breaker, rate-limiting]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 07 · Устойчивость: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~40 мин

## Не брать лишнего

Распродажа: пришло в двадцать раз больше покупателей. Если принять всех, каждый ждёт минуту, уходит и нажимает снова. Лучше сразу сказать части «попробуйте через секунду».

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
	"sync"
	"time"

	"golang.org/x/time/rate"
)

// Shed answers 503 at once when too many requests are already being served.
func Shed(limit int, next http.Handler) http.Handler {
	slots := make(chan struct{}, limit)
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		select {
		case slots <- struct{}{}:
			defer func() { <-slots }()
			next.ServeHTTP(w, r)
		default:
			w.Header().Set("Retry-After", "1")
			http.Error(w, "busy", http.StatusServiceUnavailable)
		}
	})
}

func main() {
	slow := http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) { time.Sleep(100 * time.Millisecond) })
	server := httptest.NewServer(Shed(5, slow))
	defer server.Close()

	var mu sync.Mutex
	codes := map[int]int{}
	var wg sync.WaitGroup
	for range 20 {
		wg.Go(func() {
			resp, err := http.Get(server.URL)
			if err != nil {
				return
			}
			resp.Body.Close()
			mu.Lock()
			defer mu.Unlock()
			codes[resp.StatusCode]++
		})
	}
	wg.Wait()
	fmt.Println("20 at once, 5 places:", codes)

	perCustomer := rate.NewLimiter(rate.Limit(10), 3) // 10 a second, up to 3 in a row
	allowed := 0
	for range 10 {
		if perCustomer.Allow() {
			allowed++
		}
	}
	fmt.Println("10 in a row, allowed:", allowed)
}
```

```text
20 at once, 5 places: map[200:5 503:15]
10 in a row, allowed: 3
```

- **Сброс нагрузки** (load shedding): пять мест, остальным — 503 с `Retry-After` сразу. Число мест подбирают нагрузочным тестом.
- **Ограничение частоты** (`rate.Limiter`) — ведро жетонов: 10 в секунду, запас 3. Это о справедливости: один покупатель не должен занять всё. Ответ — 429.

Счётчик частоты живёт в памяти одной копии. Общий на всех держат в Redis или на шлюзе.

## Отсеки

У корабля переборки: пробоина заливает один отсек. Сервис отзывов завис — пусть займёт свои два места, а не все соединения.

```go
package main

import (
	"context"
	"fmt"
	"time"

	"golang.org/x/sync/semaphore"
)

type Bulkhead struct {
	places *semaphore.Weighted
	wait   time.Duration
}

func (b Bulkhead) Do(ctx context.Context, call func(context.Context) error) error {
	waitCtx, cancel := context.WithTimeout(ctx, b.wait)
	defer cancel()
	if err := b.places.Acquire(waitCtx, 1); err != nil {
		return fmt.Errorf("no free place: %w", err)
	}
	defer b.places.Release(1)
	return call(ctx)
}

func main() {
	reviews := Bulkhead{semaphore.NewWeighted(2), 20 * time.Millisecond}
	bank := Bulkhead{semaphore.NewWeighted(10), 20 * time.Millisecond}
	hang := func(ctx context.Context) error { <-ctx.Done(); return ctx.Err() }

	ctx, cancel := context.WithCancel(context.Background())
	defer cancel()
	for range 2 {
		go reviews.Do(ctx, hang) // the reviews service hangs
	}
	time.Sleep(20 * time.Millisecond)
	fmt.Println("reviews:", reviews.Do(ctx, hang))
	fmt.Println("bank:", bank.Do(ctx, func(context.Context) error { return nil }))
}
```

```text
reviews: no free place: context deadline exceeded
bank: <nil>
```

Отзывы заняты и отказывают через 20 мс, банк работает. Каждому соседу — свой предел. Ожидание места тоже ограничено.

## Порядок слоёв

Снаружи внутрь:

1. общий срок запроса;
2. отсек;
3. повтор;
4. предохранитель;
5. таймаут одной попытки.

Предохранитель внутри повтора видит каждую попытку, а повтор прекращается на `ErrOpenState`: это не временный сбой. Наоборот — предохранитель снаружи — считает три неудачные попытки одним сбоем и открывается позже.

## Повторы умножаются

Покупатель → шлюз → заказы → банк. На каждом из трёх звеньев по 3 попытки:

| Звеньев с повторами | Вызовов банка на один клик |
|---|---|
| 1 | 3 |
| 2 | 9 |
| 3 | 27 |

Больной банк получает в 27 раз больше работы. Повторяют в **одном** месте, обычно ближе всего к сбою, а остальные передают ошибку.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| очередь без предела «чтобы не терять» | ответ придёт, когда не нужен | предел и отказ |
| таймаут больше, чем у вызывающего | работа впустую | срок сверху, меньше книзу |
| предохранитель на процент при трёх запросах | открывается от случая | минимум запросов в окне |
| `time.Sleep` в повторе | не прервать | `select` с `ctx.Done()` |
| повтор без журнала | беда не видна | счётчик повторов |

## Связанные материалы

- [Саги](../06-sagas/overview.ru.md)
- [Наблюдаемость](../08-observability/overview.ru.md)
- [Обратное давление](../../../go-concurrency/modules/06-backpressure/overview.ru.md)
- [Устойчивость микросервисов](../../../microservices/modules/06-resilience/overview.ru.md)

## Источники

- [golang.org/x/time/rate](https://pkg.go.dev/golang.org/x/time/rate)
- [golang.org/x/sync/semaphore](https://pkg.go.dev/golang.org/x/sync/semaphore)
- [Google SRE: Handling overload](https://sre.google/sre-book/handling-overload/)
