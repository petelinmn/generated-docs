---
title: "07 · Устойчивость: базовая теория"
lang: ru
track: go-microservices
kind: module
doc: basics
slug: 07-resilience
part: 2
tags: [go, microservices, resilience, timeout, retry, circuit-breaker, rate-limiting]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 07 · Устойчивость: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [отмена и context](../../../go-concurrency/modules/03-cancellation/overview.ru.md), [HTTP-клиент на Go](../../../go-web/modules/08-http-client/overview.ru.md), [устойчивость без кода](../../../microservices/modules/06-resilience/overview.ru.md) · **Время:** ~50 мин

## О чём этот модуль

Банк стал отвечать за 30 секунд вместо 50 мс. Заказы ждут его, горутины и соединения копятся, память растёт, и через минуту не работает ничего, даже просмотр каталога, которому банк не нужен. Упал один сервис — легли все. К концу модуля читатель умеет:

- ограничить ожидание;
- повторять, не добивая соседа;
- поставить предохранитель.

## Модель: звонок в мастерскую

Звоните в мастерскую. Гудки идут — через минуту вы кладёте трубку (**таймаут**). Занято — перезваниваете через пять минут, потом через десять, а не каждую секунду (**повтор с паузой**). Третий день не отвечают — перестаёте звонить и раз в неделю проверяете, не открылись ли (**предохранитель**).

```mermaid
stateDiagram-v2
  direction LR
  закрыт --> открыт: много сбоев подряд
  открыт --> проба: прошло время
  проба --> закрыт: удалось
  проба --> открыт: сбой
```

«Закрыт» — как в электрике: цепь замкнута, вызовы идут.

## Таймаут

Пример — в [обзоре](overview.ru.md). Две мысли:

- Предел задаёт вызывающий: банк может висеть сколько угодно, мы ждём 200 мс.
- Контексты складываются: если у покупателя осталось 50 мс, вызов получит 50, а не 200. Контекст запроса передают вниз всегда.

Сколько ставить? Смотрят, за сколько сосед отвечает в 99% случаев, и берут чуть больше. У `http.DefaultClient` предела **нет**.

## Повтор

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"math/rand/v2"
	"time"
)

var ErrTemporary = errors.New("temporary failure")

// Retry repeats only temporary failures, waits longer every time and stops with the context.
func Retry(ctx context.Context, attempts int, base time.Duration, call func(context.Context) error) error {
	var err error
	for attempt := range attempts {
		if err = call(ctx); err == nil || !errors.Is(err, ErrTemporary) {
			return err
		}
		if attempt == attempts-1 {
			break
		}
		pause := rand.N(base << attempt) // from zero to base, 2×base, 4×base…
		select {
		case <-time.After(pause):
		case <-ctx.Done():
			return errors.Join(ctx.Err(), err)
		}
	}
	return fmt.Errorf("after %d attempts: %w", attempts, err)
}

func main() {
	ctx := context.Background()
	calls := 0
	fmt.Println(Retry(ctx, 4, 50*time.Millisecond, func(context.Context) error {
		calls++
		if calls < 3 {
			return ErrTemporary
		}
		return nil
	}), "calls:", calls)

	calls = 0
	fmt.Println(Retry(ctx, 4, 50*time.Millisecond, func(context.Context) error {
		calls++
		return errors.New("the card is blocked")
	}), "calls:", calls)

	calls = 0
	fmt.Println(Retry(ctx, 3, 10*time.Millisecond, func(context.Context) error { calls++; return ErrTemporary }), "calls:", calls)
}
```

```text
<nil> calls: 3
the card is blocked calls: 1
after 3 attempts: temporary failure calls: 3
```

1. Временный сбой: третья попытка удалась.
2. «Карта заблокирована» — ответ, а не сбой: вызов один.
3. Не помогло — ошибка с числом попыток.

Пауза случайна (**jitter**): от нуля до 50, 100, 200 мс. Без случайности тысяча клиентов, упавших вместе, вернётся тоже вместе и снова уронит банк.

Повторять можно только то, что [безопасно повторить](../05-data-and-outbox/overview.ru.md): чтение или запись с ключом идемпотентности.

| Ответ | Повторять? |
|---|---|
| нет соединения, 502, 503, 504, `Unavailable` | да |
| 429 | да, через `Retry-After` |
| таймаут | если есть ключ |
| 400, 401, 404, 409 | нет |

## Предохранитель

Пакет: `go get github.com/sony/gobreaker/v2`.

```go
package main

import (
	"errors"
	"fmt"
	"time"

	"github.com/sony/gobreaker/v2"
)

func main() {
	breaker := gobreaker.NewCircuitBreaker[string](gobreaker.Settings{
		Name:        "bank",
		Timeout:     200 * time.Millisecond, // how long to stay open
		ReadyToTrip: func(c gobreaker.Counts) bool { return c.ConsecutiveFailures >= 3 },
		OnStateChange: func(name string, from, to gobreaker.State) {
			fmt.Printf("  %s: %s → %s\n", name, from, to)
		},
	})
	bankWorks, reached := false, 0
	pay := func() (string, error) {
		return breaker.Execute(func() (string, error) {
			reached++
			if !bankWorks {
				return "", errors.New("the bank is down")
			}
			return "paid", nil
		})
	}

	for range 6 {
		_, err := pay()
		fmt.Println(err)
	}
	fmt.Println("the bank was called", reached, "times of 6")
	bankWorks = true
	time.Sleep(250 * time.Millisecond)
	fmt.Println(pay())
}
```

```text
the bank is down
the bank is down
  bank: closed → open
the bank is down
circuit breaker is open
circuit breaker is open
circuit breaker is open
the bank was called 3 times of 6
  bank: open → half-open
  bank: half-open → closed
paid <nil>
```

После трёх сбоев подряд цепь разомкнулась: следующие три вызова отказали сразу, банк их не видел. Через 200 мс прошла одна проба, она удалась — цепь замкнута.

Выигрывают обе стороны: покупатель получает отказ за микросекунды, а банк — тишину, чтобы подняться.

## Когда использовать

| Где | Плюс | Минус |
|---|---|---|
| код сервиса (этот модуль) | знает смысл ошибок | повторить в каждом языке |
| [сетка сервисов](../../../microservices/modules/14-sidecar-and-service-mesh/overview.ru.md) | одинаково для всех | не знает, что безопасно повторять |
| настройки [gRPC](../02-grpc/overview.ru.md) | без кода | только повторы |

Готовые наборы для Go: `failsafe-go` (всё вместе), `cenkalti/backoff` (паузы).

**Не подходит:** предохранитель внутри одной программы или перед своей базой: если без неё работать нельзя, он ничего не даст.

## Попробуйте сами

<details>
<summary>Уберите `rand.N` и ставьте паузу ровно `base << attempt`.</summary>


Одна программа не заметит разницы. Тысяча одновременных клиентов будет приходить волнами.


</details>

<details>
<summary>Пусть проба предохранителя не удастся.</summary>


Он снова откроется на 200 мс.


</details>

## Ошибки новичка

- ❌ Клиент без таймаута → ✅ контекст со сроком.
- ❌ Повторять всё подряд → ✅ только временное и безопасное.
- ❌ Считать «нет денег» сбоем для предохранителя → ✅ только отказы самого соседа (`IsSuccessful`).
- ❌ Один предохранитель на всех соседей → ✅ по одному на каждого.

## Итоги

- Ожидание ограничено, срок передаётся вниз.
- Пауза растёт и случайна.
- Предохранитель бережёт обе стороны.

**Дальше:** понять, какой из трёх сервисов тормозит, — [модуль 08](../08-observability/overview.ru.md).

## Связанные материалы

- [Саги](../06-sagas/overview.ru.md)
- [Наблюдаемость](../08-observability/overview.ru.md)
- [Обратное давление](../../../go-concurrency/modules/06-backpressure/overview.ru.md)
- [Устойчивость микросервисов](../../../microservices/modules/06-resilience/overview.ru.md)

## Источники

- [gobreaker](https://pkg.go.dev/github.com/sony/gobreaker/v2)
- [AWS: Timeouts, retries and backoff with jitter](https://aws.amazon.com/builders-library/timeouts-retries-and-backoff-with-jitter/)
- [Azure: Circuit breaker](https://learn.microsoft.com/azure/architecture/patterns/circuit-breaker)
