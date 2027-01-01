---
title: "Упражнения: 08 · Тестирование конкурентного кода"
lang: ru
track: go-concurrency
kind: module
doc: exercises
slug: 08-testing-concurrency
part: 2
tags: [go, synctest, race-detector, testing, goroutine-leak]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Упражнения: 08 · Тестирование конкурентного кода

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Поиск с паузой

**Задача:** `Debounce` отправляет последнее введённое значение, когда ввод замер на 300 мс. Проверьте точный момент отправки.

<details>
<summary>Подсказка</summary>


Таймер заводится заново при каждом значении.


</details>

<details>
<summary>Решение</summary>


```go
package shop

import (
	"testing"
	"testing/synctest"
	"time"
)

// Debounce sends the last value when there have been no new ones for the pause.
func Debounce(in <-chan string, pause time.Duration) <-chan string {
	out := make(chan string)
	go func() {
		defer close(out)
		var last string
		var quiet <-chan time.Time
		for {
			select {
			case value, ok := <-in:
				if !ok {
					return
				}
				last, quiet = value, time.After(pause)
			case <-quiet:
				out <- last
				quiet = nil
			}
		}
	}()
	return out
}

func TestDebounce(t *testing.T) {
	synctest.Test(t, func(t *testing.T) {
		in := make(chan string)
		defer close(in)
		out := Debounce(in, 300*time.Millisecond)
		start := time.Now()
		for _, text := range []string{"t", "te", "tea"} {
			in <- text
			time.Sleep(100 * time.Millisecond)
		}
		if got := <-out; got != "tea" || time.Since(start) != 500*time.Millisecond {
			t.Error(got, time.Since(start))
		}
	})
}
```

```bash
go test .
```

```text
ok  	demo/gcc08h	0.3s
```

Последнее значение пришло на 200-й миллисекунде, отправка — на 500-й.


</details>

## 2. Исправить утечку

**Задача:** исправьте `firstPrice` из продвинутой теории так, чтобы тест в пузыре прошёл.

<details>
<summary>Подсказка</summary>


Каждому ответу нужно место, даже если его не читают.


</details>

<details>
<summary>Решение</summary>


```go
package shop

import (
	"testing"
	"testing/synctest"
	"time"
)

func firstPrice(shops ...func() int) int {
	prices := make(chan int, len(shops)) // a place for every answer
	for _, ask := range shops {
		go func() { prices <- ask() }()
	}
	return <-prices
}

func TestFirstPrice(t *testing.T) {
	synctest.Test(t, func(t *testing.T) {
		start := time.Now()
		got := firstPrice(
			func() int { time.Sleep(time.Second); return 100 },
			func() int { time.Sleep(time.Minute); return 90 },
		)
		if got != 100 || time.Since(start) != time.Second {
			t.Error(got, time.Since(start))
		}
		time.Sleep(time.Hour) // let the slower shop answer and leave
	})
}
```

```bash
go test .
```

```text
ok  	demo/gcc08i	0.3s
```

Вторая горутина доспала минуту ложного времени, положила ответ в буфер и вышла.


</details>

## 3. Моменты повторов

**Задача:** проверьте, что `Retry` с паузой 1 с делает попытки на 0, 1, 3 и 7-й секунде.

<details>
<summary>Подсказка</summary>


Записывайте `time.Since(start)` внутри функции.


</details>

<details>
<summary>Решение</summary>


```go
package shop

import (
	"context"
	"errors"
	"slices"
	"testing"
	"testing/synctest"
	"time"
)

func Retry(ctx context.Context, attempts int, pause time.Duration, fn func() error) error {
	var err error
	for i := range attempts {
		if err = fn(); err == nil {
			return nil
		}
		if i < attempts-1 {
			select {
			case <-time.After(pause << i):
			case <-ctx.Done():
				return ctx.Err()
			}
		}
	}
	return err
}

func TestPauses(t *testing.T) {
	synctest.Test(t, func(t *testing.T) {
		start := time.Now()
		var moments []time.Duration
		err := Retry(t.Context(), 4, time.Second, func() error {
			moments = append(moments, time.Since(start))
			return errors.New("busy")
		})
		want := []time.Duration{0, time.Second, 3 * time.Second, 7 * time.Second}
		if err == nil || !slices.Equal(moments, want) {
			t.Error(err, moments)
		}
	})
}
```

```bash
go test .
```

```text
ok  	demo/gcc08j	0.3s
```


</details>

## 4. Отмена во время оплаты

**Задача:** докажите тестом, что заказ, отменённый, пока банк думает, не станет оплаченным.

<details>
<summary>Подсказка</summary>


Банк ждёт канал; `synctest.Wait` гарантирует, что оплата дошла до него.


</details>

<details>
<summary>Решение</summary>


```go
package shop

import (
	"sync"
	"testing"
	"testing/synctest"
)

type Order struct {
	mu    sync.Mutex
	state string
}

// Pay asks the bank without the lock and checks the state again afterwards.
func (o *Order) Pay(bank func()) bool {
	bank()
	o.mu.Lock()
	defer o.mu.Unlock()
	if o.state != "new" {
		return false
	}
	o.state = "paid"
	return true
}

func (o *Order) Cancel() {
	o.mu.Lock()
	defer o.mu.Unlock()
	if o.state == "new" {
		o.state = "cancelled"
	}
}

func TestCancelDuringPayment(t *testing.T) {
	synctest.Test(t, func(t *testing.T) {
		order := &Order{state: "new"}
		answer := make(chan struct{})
		var paid bool
		go func() { paid = order.Pay(func() { <-answer }) }()
		synctest.Wait() // the payment is waiting for the bank
		order.Cancel()
		close(answer)
		synctest.Wait()
		if paid || order.state != "cancelled" {
			t.Error(paid, order.state)
		}
	})
}
```

```bash
go test .
```

```text
ok  	demo/gcc08k	0.3s
```

В настоящем магазине деньги к этому моменту списаны: нужен ещё и возврат.


</details>
