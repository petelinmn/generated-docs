---
title: "08 · Тестирование конкурентного кода: базовая теория"
lang: ru
track: go-concurrency
kind: module
doc: basics
slug: 08-testing-concurrency
part: 2
tags: [go, synctest, race-detector, testing, goroutine-leak]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 08 · Тестирование конкурентного кода: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [общее состояние](../07-shared-state/overview.ru.md), [тесты в Go](../../../golang/modules/07-testing/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Магазин обновляет цены каждую минуту в фоне. Тест, который ждёт минуту, никто не запускает. Тест с `time.Sleep(50 * time.Millisecond)` падает раз в сто запусков на занятом сервере, и его начинают перезапускать не глядя. После модуля читатель умеет:

- проверить код с таймерами мгновенно и точно;
- дождаться горутины без `Sleep`;
- запускать детектор гонок и понимать его пределы.

## Модель: съёмочная площадка

В кино часы на стене переводит помощник. Сцена «прошли сутки» снимается сразу: когда все актёры договорили и замерли, он переводит стрелки к ближайшему событию. **Пузырь** (bubble) `synctest` — такая площадка: свои часы, свои горутины, и время движется, только когда ждут все.

```mermaid
flowchart LR
  A["все горутины пузыря ждут"] --> B["часы прыгают к ближайшему таймеру"]
  B --> C["проснувшаяся горутина работает"]
  C --> A
```

## Фоновое обновление

```go
package shop

import (
	"context"
	"sync"
	"time"
)

// Prices refreshes the price in the background every minute until ctx is cancelled.
type Prices struct {
	mu    sync.Mutex
	value int
	done  chan struct{}
}

func Start(ctx context.Context, load func() int) *Prices {
	p := &Prices{value: load(), done: make(chan struct{})}
	go func() {
		defer close(p.done)
		ticker := time.NewTicker(time.Minute)
		defer ticker.Stop()
		for {
			select {
			case <-ticker.C:
				value := load()
				p.mu.Lock()
				p.value = value
				p.mu.Unlock()
			case <-ctx.Done():
				return
			}
		}
	}()
	return p
}

func (p *Prices) Get() int {
	p.mu.Lock()
	defer p.mu.Unlock()
	return p.value
}
```

```go
package shop

import (
	"context"
	"testing"
	"testing/synctest"
	"time"
)

func TestRefresh(t *testing.T) {
	synctest.Test(t, func(t *testing.T) {
		ctx, cancel := context.WithCancel(t.Context())
		price := 100
		prices := Start(ctx, func() int { price += 10; return price })

		time.Sleep(59 * time.Second)
		if got := prices.Get(); got != 110 {
			t.Errorf("before a minute: %d", got)
		}
		time.Sleep(time.Second)
		synctest.Wait() // the refresher has finished its step
		if got := prices.Get(); got != 120 {
			t.Errorf("after a minute: %d", got)
		}

		cancel()
		synctest.Wait()
		select {
		case <-prices.done:
		default:
			t.Error("the goroutine is still running")
		}
	})
}
```

```bash
go test -v .
```

```text
=== RUN   TestRefresh
--- PASS: TestRefresh (0.00s)
PASS
ok  	demo/gcc08b	0.3s
```

- `time.Sleep(59 * time.Second)` внутри пузыря не занимает настоящего времени и длится **ровно** 59 секунд.
- Сразу после 60-й секунды проснулись двое: тест и обновление. `synctest.Wait()` ждёт, пока фоновая горутина доделает шаг и снова заснёт. Только затем проверка имеет смысл.
- Код магазина ничего не знает о тесте: он вызывает обычный `time.NewTicker`.
- После `cancel()` и `Wait` канал `done` закрыт: горутина вышла. Не выйди она, тест бы сам упал.

## Детектор гонок

```go
package shop

import (
	"sync"
	"testing"
)

type Counter struct{ n int }

func (c *Counter) Add() { c.n++ } // no protection

func TestCounter(t *testing.T) {
	var c Counter
	var wg sync.WaitGroup
	for range 2 {
		wg.Go(c.Add)
	}
	wg.Wait()
	if c.n != 2 {
		t.Error(c.n)
	}
}
```

```bash
go test .
```

```text
ok  	demo/gcc08c	0.3s
```

Тест проходит, хотя `Add` не защищён. Две горутины почти никогда не сталкиваются. Детектор смотрит не на результат, а на сами обращения к памяти:

```bash
go test -race ./...
```

Он выведет `WARNING: DATA RACE`, два места в коде — запись и мешающий доступ — и завершит тест с ошибкой.

> ⚠️ Проверить: детектору нужен cgo и компилятор C; команда `-race` в этом материале не запускалась.

Находит он только гонки, которые произошли при запуске. Поэтому тест должен действительно работать в нескольких горутинах, а `-race` включают в сборке постоянно.

## Когда использовать

**Подходит:** повторы, таймауты, кеши со сроком, пачки по времени, остановка сервиса.

**Не подходит, лучше взять другое:**

- код обращается к настоящей сети или процессу → заменить на `net.Pipe`, `httptest.NewTestServer` или ждать условие с пределом;
- логика без времени и горутин → отделить её и проверить обычным тестом.

| | `Sleep` в тесте | Часы параметром | `synctest` |
|---|---|---|---|
| Скорость | медленно | быстро | быстро |
| Случайные падения | да | нет | нет |
| Изменение кода | нет | да | нет |
| Дождаться горутины | догадка | отдельный канал | `Wait` |

## Попробуйте сами

<details>
<summary>Уберите `synctest.Wait()` после 60-й секунды. Что изменится?</summary>


Тест может прочитать старую цену: порядок двух проснувшихся не определён.


</details>

<details>
<summary>Уберите `cancel()` и вызов `Wait` после него. Пройдёт ли тест?</summary>


Да: `t.Context()` отменяется при завершении теста, и горутина выйдет. С `context.Background()` тест упал бы.


</details>

<details>
<summary>Замените `24 * time.Hour` в первом примере на год. Насколько дольше пойдёт тест?</summary>


Так же мгновенно.


</details>

## Ошибки новичка

- ❌ `Sleep` «чтобы точно успело» → ✅ `synctest.Wait` или канал завершения.
- ❌ `t.Fatal` из другой горутины → ✅ `t.Error` или вернуть ошибку в тест.
- ❌ Перезапуск упавшего теста до зелёного → ✅ искать гонку.
- ❌ «Тест прошёл, значит, гонок нет» → ✅ `-race` и параллельная нагрузка.

## Итоги

- `synctest` делает тесты со временем мгновенными и точными.
- `Wait` заменяет догадки о том, что горутина успела.
- Детектор гонок дополняет тесты, но видит только выполненное.

**Дальше:** почему незащищённое чтение может вернуть что угодно — [модуль 09](../09-memory-model-and-atomics/overview.ru.md).

## Связанные материалы

- [07 · Общее состояние](../07-shared-state/overview.ru.md)
- [Go: тестирование](../../../golang/modules/07-testing/overview.ru.md)
- [Go: веб-разработка — тестирование](../../../go-web/modules/09-testing/overview.ru.md)

## Источники

- [testing/synctest](https://pkg.go.dev/testing/synctest)
- [Testing concurrent code with testing/synctest](https://go.dev/blog/synctest)
- [Data Race Detector](https://go.dev/doc/articles/race_detector)
