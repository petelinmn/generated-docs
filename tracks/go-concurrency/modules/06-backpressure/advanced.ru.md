---
title: "06 · Обратное давление: продвинутая теория"
lang: ru
track: go-concurrency
kind: module
doc: advanced
slug: 06-backpressure
part: 2
tags: [go, backpressure, rate-limiting, load-shedding]
versions: "Go 1.27, golang.org/x/time"
status: draft
updated: 2027-01-01
---

# 06 · Обратное давление: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Подождать немного, потом отказать

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"time"
)

var ErrOverloaded = errors.New("overloaded")

// enqueue smooths a short burst but does not hold the client for long.
func enqueue(ctx context.Context, queue chan<- int, order int, patience time.Duration) error {
	select {
	case queue <- order: // the usual case without a timer
		return nil
	default:
	}
	timer := time.NewTimer(patience)
	defer timer.Stop()
	select {
	case queue <- order:
		return nil
	case <-timer.C:
		return ErrOverloaded
	case <-ctx.Done():
		return ctx.Err()
	}
}

func main() {
	queue := make(chan int, 1)
	ctx := context.Background()
	fmt.Println(enqueue(ctx, queue, 1, 10*time.Millisecond))
	time.AfterFunc(5*time.Millisecond, func() { <-queue })
	fmt.Println(enqueue(ctx, queue, 2, 100*time.Millisecond))
	fmt.Println(enqueue(ctx, queue, 3, 10*time.Millisecond))
}
```

```text
<nil>
<nil>
overloaded
```

Короткий всплеск сглаживается, долгая перегрузка превращается в отказ. Терпение — доли секунды: дольше клиент всё равно не ждёт. Первый `select` без таймера экономит работу в обычном случае.

## Ограничение частоты

Чужой сервис разрешает 100 запросов в секунду. Число одновременных запросов здесь не подходит: быстрые ответы дадут больше.

```go
package main

import (
	"context"
	"fmt"
	"time"

	"golang.org/x/time/rate"
)

func main() {
	limiter := rate.NewLimiter(100, 5) // 100 per second, up to 5 at once
	allowed := 0
	for range 20 {
		if limiter.Allow() {
			allowed++
		}
	}
	fmt.Println("at once:", allowed)

	start := time.Now()
	for range 10 {
		limiter.Wait(context.Background())
	}
	fmt.Println("10 more took about 100 ms:", time.Since(start) > 80*time.Millisecond)

	ctx, cancel := context.WithTimeout(context.Background(), time.Millisecond)
	defer cancel()
	fmt.Println(limiter.Wait(ctx))
}
```

```text
at once: 5
10 more took about 100 ms: true
rate: Wait(n=1) would exceed context deadline
```

`golang.org/x/time/rate` — **ведро с жетонами** (token bucket). Жетоны капают с заданной скоростью, в ведре их не больше `burst`. Запрос берёт жетон.

| Метод | Когда жетона нет |
|---|---|
| `Allow` | `false`: отказать или отбросить |
| `Wait(ctx)` | ждёт; если не успеть до срока — ошибка сразу |
| `Reserve` | говорит, сколько ждать |

## Предел на каждого клиента

```go
package main

import (
	"fmt"
	"sync"
	"time"

	"golang.org/x/time/rate"
)

type client struct {
	limiter *rate.Limiter
	seen    time.Time
}

type Limits struct {
	mu      sync.Mutex
	clients map[string]*client
}

func (l *Limits) Allow(key string, now time.Time) bool {
	l.mu.Lock()
	defer l.mu.Unlock()
	c, ok := l.clients[key]
	if !ok {
		c = &client{limiter: rate.NewLimiter(1, 2)}
		l.clients[key] = c
	}
	c.seen = now
	return c.limiter.AllowN(now, 1)
}

// Clean forgets those who have not come for a long time: the map must not grow forever.
func (l *Limits) Clean(now time.Time, idle time.Duration) {
	l.mu.Lock()
	defer l.mu.Unlock()
	for key, c := range l.clients {
		if now.Sub(c.seen) > idle {
			delete(l.clients, key)
		}
	}
}

func main() {
	limits := &Limits{clients: map[string]*client{}}
	now := time.Date(2027, 1, 1, 12, 0, 0, 0, time.UTC)
	fmt.Println(limits.Allow("Ann", now), limits.Allow("Ann", now), limits.Allow("Ann", now), limits.Allow("Bob", now))
	now = now.Add(time.Second)
	fmt.Println(limits.Allow("Ann", now))
	limits.Clean(now.Add(time.Minute), 30*time.Second)
	fmt.Println(len(limits.clients))
}
```

```text
true true false true
true
0
```

Один жадный клиент не отбирает место у других. Записи о давно не приходивших удаляют, иначе `map` растёт вечно — это удобная цель для атаки. Ограничитель живёт в памяти одного экземпляра; общий для нескольких хранят в [Redis](../../../redis/overview.ru.md) или на шлюзе.

## Одновременность или частота

| | Предел одновременных | Предел частоты |
|---|---|---|
| Защищает | память, соединения, процессор | договор, деньги, чужой сервис |
| При замедлении зависимости | сам уменьшает поток | поток тот же, запросы копятся |
| Единица | запросы в работе | запросы в секунду |

Часто нужны оба.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| отказ после долгой работы | силы потрачены впустую | проверять на входе |
| проверки живости под общим пределом | перегруженный сервис перезапустят | исключить их |
| повторы на всех уровнях | 3 × 3 × 3 = 27 запросов | повторять в одном месте |
| ограничитель создаётся на запрос | предела нет | один на ресурс или клиента |

## Связанные материалы

- [05 · Конвейеры](../05-pipelines/overview.ru.md)
- [04 · Пулы и ограничение параллелизма](../04-worker-pools/overview.ru.md)
- [Микросервисы](../../../microservices/overview.ru.md)

## Источники

- [rate](https://pkg.go.dev/golang.org/x/time/rate)
- [RFC 6585: 429 Too Many Requests](https://www.rfc-editor.org/rfc/rfc6585.html#section-4)
- [AWS: Using load shedding to avoid overload](https://aws.amazon.com/builders-library/using-load-shedding-to-avoid-overload/)
