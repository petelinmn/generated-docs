---
title: "07 · Устойчивость: экспертная теория"
lang: ru
track: go-microservices
kind: module
doc: expert
slug: 07-resilience
part: 2
tags: [go, microservices, resilience, timeout, retry, circuit-breaker, rate-limiting]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 07 · Устойчивость: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Бюджет повторов

Пауза растёт, но если сломано всё, повторов всё равно вчетверо больше. Бюджет ограничивает их долей обычных вызовов:

```go
package main

import (
	"fmt"
)

// RetryBudget lets repeats be only a small part of ordinary calls.
type RetryBudget struct {
	tokens, share, limit float64
}

func (b *RetryBudget) OnCall() { b.tokens = min(b.tokens+b.share, b.limit) }
func (b *RetryBudget) MayRetry() bool {
	if b.tokens < 1 {
		return false
	}
	b.tokens--
	return true
}

func main() {
	calls := func(budget *RetryBudget) int { // the bank is down: everything fails
		total := 0
		for range 1000 {
			budget.OnCall()
			total++
			for range 3 {
				if !budget.MayRetry() {
					break
				}
				total++
			}
		}
		return total
	}
	fmt.Println("three repeats without a budget:", calls(&RetryBudget{tokens: 1e9, limit: 1e9}))
	fmt.Println("repeats within 10%:", calls(&RetryBudget{share: 0.1, limit: 10}))
}
```

```text
three repeats without a budget: 4000
repeats within 10%: 1099
```

Каждый вызов приносит десятую часть жетона, повтор тратит целый. В спокойное время хватает на всё, в аварию лишних — 10%, а не 300%. Такой же способ встроен в gRPC (`retryThrottling`).

## Второй запрос

Одна копия каталога собирает мусор, и 1% запросов длится секунды. Для чтения можно спросить вторую копию, не дождавшись первой:

```go
package main

import (
	"context"
	"fmt"
	"time"
)

// Hedge sends the same read to a second copy if the first one is late.
func Hedge[T any](ctx context.Context, delay time.Duration, call func(ctx context.Context, copy int) (T, error)) (T, error) {
	ctx, cancel := context.WithCancel(ctx)
	defer cancel() // the loser stops
	type result struct {
		value T
		err   error
	}
	results := make(chan result, 2)
	start := func(copy int) {
		go func() {
			value, err := call(ctx, copy)
			results <- result{value, err}
		}()
	}
	start(1)
	timer := time.NewTimer(delay)
	defer timer.Stop()
	running := 1
	var last result
	for running > 0 {
		select {
		case last = <-results:
			if last.err == nil {
				return last.value, nil
			}
			running--
		case <-timer.C:
			start(2)
			running++
		}
	}
	return last.value, last.err
}

func main() {
	begin := time.Now()
	price, err := Hedge(context.Background(), 50*time.Millisecond, func(ctx context.Context, copy int) (string, error) {
		pause := 20 * time.Millisecond
		if copy == 1 {
			pause = 2 * time.Second // this copy is collecting garbage
		}
		select {
		case <-time.After(pause):
			return fmt.Sprintf("900 from copy %d", copy), nil
		case <-ctx.Done():
			return "", ctx.Err()
		}
	})
	fmt.Println(price, err, "fast:", time.Since(begin) < 500*time.Millisecond)
}
```

```text
900 from copy 2 <nil> fast: true
```

Если задержка равна 95-му процентилю, лишних запросов будет около 5%, а худшие ответы станут намного быстрее. Только для чтения или действий с ключом; при перегрузке выключать: дополнительные запросы её усилят.

## Запасной ответ

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"time"
)

type Rates struct {
	fetch  func(context.Context) (float64, error)
	maxAge time.Duration
	now    func() time.Time

	value float64
	at    time.Time
}

// Get returns a fresh rate or, if the neighbour is silent, the last known one while it is not too old.
func (r *Rates) Get(ctx context.Context) (value float64, stale bool, err error) {
	ctx, cancel := context.WithTimeout(ctx, 100*time.Millisecond)
	defer cancel()
	value, err = r.fetch(ctx)
	if err == nil {
		r.value, r.at = value, r.now()
		return value, false, nil
	}
	if !r.at.IsZero() && r.now().Sub(r.at) <= r.maxAge {
		return r.value, true, nil
	}
	return 0, false, fmt.Errorf("rate: %w", err)
}

func main() {
	clock := time.Date(2027, 1, 1, 12, 0, 0, 0, time.UTC)
	works := true
	rates := &Rates{maxAge: time.Hour, now: func() time.Time { return clock }, fetch: func(context.Context) (float64, error) {
		if !works {
			return 0, errors.New("no answer")
		}
		return 90.5, nil
	}}
	fmt.Println(rates.Get(context.Background()))
	works = false
	clock = clock.Add(30 * time.Minute)
	fmt.Println(rates.Get(context.Background()))
	clock = clock.Add(time.Hour)
	fmt.Println(rates.Get(context.Background()))
}
```

```text
90.5 false <nil>
90.5 true <nil>
0 false rate: no answer
```

Второе значение `stale` важно: вызывающий знает, что курс старый, и решает сам. Витрину покажет, крупный платёж задержит.

Варианты запасного ответа: последнее известное; значение по умолчанию; урезанный ответ без рекомендаций; «примем и обработаем позже» — запись в [очередь](../04-messaging/overview.ru.md). Запасной путь, который включается раз в год, сломан: проверяйте его нарочно.

## Метастабильный сбой

Причина ушла, а сервис не поднимается. Очередь полна старых запросов, покупатели повторяют, кэш пуст — нагрузка держит сама себя.

| Что помогает | Почему |
|---|---|
| сбросить просроченное из очереди | ответ уже никому не нужен |
| обслуживать последних первыми | они ещё ждут |
| впускать понемногу | кэш успеет наполниться |
| отключить повторы | убрать подпитку |

## Справочник gobreaker

| Поле | Смысл | По умолчанию |
|---|---|---|
| `MaxRequests` | проб в полуоткрытом | 1 |
| `Interval` | когда сбрасывать счётчики закрытого | никогда |
| `Timeout` | сколько быть открытым | 60 с |
| `ReadyToTrip` | когда открыть | более 5 сбоев подряд |
| `IsSuccessful` | что считать сбоем | любая ошибка |
| `IsExcluded` | что не считать вовсе | ничего |

Отмена покупателем (`context.Canceled`) — не сбой соседа: исключите её.

## Подвохи

- **Предохранитель у каждой копии свой:** десять копий — десять раз по три сбоя.
- **`http.Transport` по умолчанию** держит два простаивающих соединения на адрес: под нагрузкой они постоянно открываются заново. Увеличьте `MaxIdleConnsPerHost`.
- **Тело ответа не прочитано** — соединение не вернётся в пул.
- **`http.Client.Timeout`** включает чтение тела: большой файл оборвётся.
- **Проверка готовности**, зависящая от соседа, выключит здоровый сервис вместе с больным.

## Вопросы с собеседований

<details>
<summary>Зачем паузе случайность?</summary>


Чтобы клиенты не возвращались одновременно.


</details>

<details>
<summary>Что делает предохранитель в полуоткрытом состоянии?</summary>


Пропускает пробу и по её итогу закрывается или открывается снова.


</details>

<details>
<summary>Чем сброс нагрузки отличается от ограничения частоты?</summary>


Первый защищает сервис по занятости, второй делит доступ между клиентами.


</details>

<details>
<summary>Почему повторы на всех уровнях опасны?</summary>


Их число перемножается.


</details>

<details>
<summary>Что выбрать таймаутом?</summary>


Немного больше 99-го процентиля соседа, но в пределах срока запроса.


</details>

<details>
<summary>Можно ли повторить POST после таймаута?</summary>


Только с ключом идемпотентности.


</details>

<details>
<summary>Что такое отсек?</summary>


Отдельный предел одновременных вызовов на каждого соседа.


</details>

<details>
<summary>Почему короткая очередь лучше длинной?</summary>


В длинной запрос устаревает раньше, чем его возьмут.


</details>

<details>
<summary>Когда полезен второй запрос?</summary>


Чтение с длинным хвостом задержек и запасом мощности.


</details>

<details>
<summary>Сервис не поднимается после аварии. Почему?</summary>


Нагрузка поддерживает себя повторами и старой очередью.


</details>

## Чек-лист code review

- У каждого вызова есть срок, контекст передан.
- Повтор — в одном слое, с паузой, случайностью и пределом.
- Повторяемые действия безопасны.
- Предохранитель различает отказ по делу и сбой.
- Очереди и одновременность ограничены.
- Запасной ответ помечен и проверен тестом.

## Связанные материалы

- [Саги](../06-sagas/overview.ru.md)
- [Наблюдаемость](../08-observability/overview.ru.md)
- [Обратное давление](../../../go-concurrency/modules/06-backpressure/overview.ru.md)
- [Устойчивость микросервисов](../../../microservices/modules/06-resilience/overview.ru.md)

## Источники

- [Google SRE: Addressing cascading failures](https://sre.google/sre-book/addressing-cascading-failures/)
- [The Tail at Scale](https://research.google/pubs/the-tail-at-scale/)
- [gRPC: Retry and throttling](https://grpc.io/docs/guides/retry/)
