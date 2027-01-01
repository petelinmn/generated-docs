---
title: "08 · Тестирование конкурентного кода: продвинутая теория"
lang: ru
track: go-concurrency
kind: module
doc: advanced
slug: 08-testing-concurrency
part: 2
tags: [go, synctest, race-detector, testing, goroutine-leak]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 08 · Тестирование конкурентного кода: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Утечка роняет тест

```go
package shop

import (
	"testing"
	"testing/synctest"
	"time"
)

// firstPrice leaks: the slower shop waits for a reader forever.
func firstPrice(shops ...func() int) int {
	prices := make(chan int)
	for _, ask := range shops {
		go func() { prices <- ask() }()
	}
	return <-prices
}

func TestFirstPrice(t *testing.T) {
	synctest.Test(t, func(t *testing.T) {
		got := firstPrice(
			func() int { time.Sleep(time.Second); return 100 },
			func() int { time.Sleep(time.Minute); return 90 },
		)
		if got != 100 {
			t.Error(got)
		}
		time.Sleep(time.Hour) // the slower shop has answered too
	})
}
```

```bash
go test . 2>&1 | grep -m 1 deadlock
```

```text
panic: deadlock: main bubble goroutine has exited but blocked goroutines remain [recovered, repanicked]
```

Ответ верен, но вторая горутина навсегда осталась на отправке. `Sleep` в конце нужен, чтобы медленный магазин успел ответить: когда функция теста вышла, часы пузыря больше не идут. Пузырь не может закончиться, пока в нём кто-то ждёт без надежды, и сообщает об этом. Исправление — в упражнении 2. Вне пузыря утечки ищут профилем горутин: [модуль 10](../10-debugging/overview.ru.md).

## Управляемый порядок

Редкое совпадение — отмена заказа во время оплаты — не ждут, а **строят**: подставной банк стоит на канале, тест делает `synctest.Wait()`, отменяет заказ и лишь потом отпускает банк. Готовый тест — в упражнении 4. Так каждое опасное чередование получает свой тест.

## Нагрузка с проверкой правила

Когда чередований слишком много, проверяют свойство: что бы ни происходило, сумма товара та же.

```go
package shop

import (
	"math/rand/v2"
	"sync"
	"testing"
)

type Stock struct {
	mu   sync.Mutex
	left map[string]int
}

func (s *Stock) Move(from, to string, n int) {
	s.mu.Lock()
	defer s.mu.Unlock()
	if s.left[from] >= n {
		s.left[from] -= n
		s.left[to] += n
	}
}

func TestTotalIsKept(t *testing.T) {
	stock := &Stock{left: map[string]int{"Riga": 500, "Oslo": 500, "Bonn": 0}}
	cities := []string{"Riga", "Oslo", "Bonn"}
	start := make(chan struct{})
	var wg sync.WaitGroup
	for range 8 {
		wg.Go(func() {
			<-start // all begin together
			for range 10_000 {
				stock.Move(cities[rand.IntN(3)], cities[rand.IntN(3)], rand.IntN(20))
			}
		})
	}
	close(start)
	wg.Wait()
	total := 0
	for city, n := range stock.left {
		if n < 0 {
			t.Errorf("%s: %d", city, n)
		}
		total += n
	}
	if total != 1000 {
		t.Errorf("total = %d", total)
	}
}
```

```bash
go test -count=20 .
```

```text
ok  	demo/gcc08e	0.5s
```

- Канал `start` запускает всех одновременно и увеличивает число столкновений.
- `-count=20` повторяет тест; вместе с `-race` это лучшая проверка структур с блокировками.
- `-cpu=1,2,8` меняет число исполняющих потоков и тем самым чередование.

## HTTP в пузыре

Настоящий сокет не даёт времени прыгнуть: ядро ОС вне пузыря. С Go 1.27 есть `httptest.NewTestServer` с сетью в памяти:

```go
package shop

import (
	"context"
	"errors"
	"net/http"
	"net/http/httptest"
	"testing"
	"testing/synctest"
	"time"
)

func TestTimeout(t *testing.T) {
	synctest.Test(t, func(t *testing.T) {
		server := httptest.NewTestServer(t, http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
			select {
			case <-time.After(time.Hour): // the shop has hung
			case <-r.Context().Done():
			}
		}))
		ctx, cancel := context.WithTimeout(t.Context(), 30*time.Second)
		defer cancel()
		start := time.Now()
		request, _ := http.NewRequestWithContext(ctx, "GET", "http://shop.example/price", nil)
		_, err := server.Client().Do(request)
		if !errors.Is(err, context.DeadlineExceeded) || time.Since(start) != 30*time.Second {
			t.Error(err, time.Since(start))
		}
	})
}
```

```bash
go test -v .
```

```text
=== RUN   TestTimeout
--- PASS: TestTimeout (0.00s)
PASS
ok  	demo/gcc08f	0.3s
```

Клиент, сервер и таймаут в 30 секунд проверены мгновенно.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| канал создан вне пузыря | время не движется, паника | создавать всё внутри |
| `t.Parallel` внутри пузыря | запрещено | снаружи |
| `-race` только ночью | гонка попадает в основную ветку | на каждый PR |
| проверка «не случилось» через `Sleep` | зависит от удачи | `Sleep` в пузыре и `Wait` |

## Связанные материалы

- [07 · Общее состояние](../07-shared-state/overview.ru.md)
- [Go: тестирование](../../../golang/modules/07-testing/overview.ru.md)
- [Go: веб-разработка — тестирование](../../../go-web/modules/09-testing/overview.ru.md)

## Источники

- [testing/synctest](https://pkg.go.dev/testing/synctest)
- [httptest.NewTestServer](https://pkg.go.dev/net/http/httptest#NewTestServer)
- [go test flags](https://pkg.go.dev/cmd/go#hdr-Testing_flags)
