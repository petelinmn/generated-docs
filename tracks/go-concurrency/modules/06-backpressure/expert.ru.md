---
title: "06 · Обратное давление: экспертная теория"
lang: ru
track: go-concurrency
kind: module
doc: expert
slug: 06-backpressure
part: 2
tags: [go, backpressure, rate-limiting, load-shedding]
versions: "Go 1.27, golang.org/x/time"
status: draft
updated: 2027-01-01
---

# 06 · Обратное давление: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Почему нельзя грузить на 100 %

```go
package main

import "fmt"

func main() {
	const service = 10.0 // ms for one order
	for _, load := range []float64{0.5, 0.8, 0.9, 0.95, 0.99} {
		// the M/M/1 model: random arrivals, one worker
		fmt.Printf("load %.0f%%: average time %4.0f ms\n", load*100, service/(1-load))
	}
}
```

```text
load 50%: average time   20 ms
load 80%: average time   50 ms
load 90%: average time  100 ms
load 95%: average time  200 ms
load 99%: average time 1000 ms
```

При случайных поступлениях время в системе равно времени обработки, делённому на свободную долю. От 50 % до 90 % оно растёт впятеро, у 99 % — в сто раз относительно пустой системы. Поэтому мощность планируют на 60–80 % загрузки. Модель упрощена (один обработчик, случайные интервалы), но форма кривой верна для любых очередей.

Отсюда размер очереди: если клиент ждёт не дольше секунды, а обработка 10 мс, то больше 100 мест в очереди бессмысленны — остальные не дождутся.

## Справочник алгоритмов

| Алгоритм | Поведение | Недостаток |
|---|---|---|
| ведро с жетонами | средняя скорость и всплеск | всплеск проходит целиком |
| дырявое ведро | ровный выход | задержка |
| фиксированное окно | N за минуту | двойной поток на границе окон |
| скользящее окно | точнее | больше памяти |
| предел одновременных | следует за скоростью ответа | число надо подобрать |
| адаптивный предел | подстраивается | колебания |

## Адаптивный предел

```go
package main

import (
	"fmt"
	"sync"
	"time"
)

// Adaptive raises the limit slowly and lowers it sharply, like TCP.
type Adaptive struct {
	mu           sync.Mutex
	limit, inUse int
	low, high    int
	target       time.Duration
}

func (a *Adaptive) Start() bool {
	a.mu.Lock()
	defer a.mu.Unlock()
	if a.inUse >= a.limit {
		return false
	}
	a.inUse++
	return true
}

func (a *Adaptive) Done(took time.Duration) {
	a.mu.Lock()
	defer a.mu.Unlock()
	full := a.inUse >= a.limit
	a.inUse--
	switch {
	case took > a.target:
		a.limit = max(a.low, a.limit*3/4)
	case full: // the limit really restrained us
		a.limit = min(a.high, a.limit+1)
	}
}

func main() {
	a := &Adaptive{limit: 10, low: 2, high: 100, target: 100 * time.Millisecond}
	round := func(took time.Duration) {
		n := 0
		for a.Start() {
			n++
		}
		for range n {
			a.Done(took)
		}
		fmt.Println(took, "-> limit", a.limit)
	}
	round(20 * time.Millisecond)
	round(20 * time.Millisecond)
	round(300 * time.Millisecond)
	round(20 * time.Millisecond)
}
```

```text
20ms -> limit 11
20ms -> limit 12
300ms -> limit 2
20ms -> limit 3
```

Правильное число одновременных запросов меняется вместе с зависимостью. Схема «прибавлять понемногу, убавлять резко» (AIMD) — та же, что в [TCP](../../../networks/overview.ru.md). Предел растёт, только если он действительно сдерживал: иначе в тихое время он станет огромным. После замедления каждый поздний ответ урезал его на четверть, пока предел не дошёл до нижней границы; дальше он снова осторожно растёт. Чтобы одна заминка не обрушивала предел до минимума, рабочие реализации уменьшают его не чаще раза за период измерения.

## Подвохи

```go
package main

import (
	"context"
	"fmt"
	"time"

	"golang.org/x/time/rate"
)

func main() {
	none := rate.NewLimiter(rate.Every(time.Second), 0)
	fmt.Println("burst 0:", none.Allow(), none.Wait(context.Background()))

	limiter := rate.NewLimiter(rate.Every(time.Minute), 1)
	limiter.Allow()
	ctx, cancel := context.WithTimeout(context.Background(), time.Second)
	defer cancel()
	start := time.Now()
	err := limiter.Wait(ctx)
	fmt.Println(err != nil, "refused at once:", time.Since(start) < 100*time.Millisecond)

	r := limiter.Reserve()
	fmt.Println("the delay is large:", r.Delay() > 30*time.Second)
	r.Cancel() // return the token that is not needed
}
```

```text
burst 0: false rate: Wait(n=1) exceeds limiter's burst 0
true refused at once: true
the delay is large: true
```

- `burst` 0 не пропускает ничего; `Wait` возвращает ошибку.
- `Wait` сравнивает ожидание со сроком контекста и отказывает заранее.
- Неиспользованную бронь `Reserve` отменяют.
- Очередь «первым пришёл — первым обслужен» при перегрузке обслуживает самых старых, которые уже ушли. Помогает проверка срока перед началом работы или обслуживание новых первыми.
- Метрика длины очереди обманчива: 1000 быстрых задач лучше 10 медленных. Измеряйте **время ожидания**.

## Вопросы с собеседований

<details>
<summary>Что такое обратное давление?</summary>


Передача сведений о перегрузке от потребителя к источнику.


</details>

<details>
<summary>Почему большой буфер не решает проблему?</summary>


При постоянном избытке он заполнится всё равно, но с большей задержкой и потерями.


</details>

<details>
<summary>429 или 503?</summary>


429 — превышен предел этого клиента, 503 — перегружен сам сервис.


</details>

<details>
<summary>Чем предел частоты отличается от предела одновременных?</summary>


Первый не зависит от длительности запросов, второй — прямо связан с ней.


</details>

<details>
<summary>Как работает ведро с жетонами?</summary>


Жетоны добавляются с постоянной скоростью до предела; запрос тратит жетон.


</details>

<details>
<summary>Как ограничить частоту на десяти экземплярах?</summary>


Общий счётчик в Redis или на шлюзе, либо доля предела каждому.


</details>

<details>
<summary>Какие запросы отбрасывать первыми?</summary>


Наименее важные и те, чей срок уже истёк.


</details>

<details>
<summary>Как узнать, что очередь мала или велика?</summary>


По времени ожидания относительно терпения клиента.


</details>

<details>
<summary>Что такое лавина повторов?</summary>


Отказы вызывают повторы, которые усиливают перегрузку. Паузы с разбросом и бюджет повторов.


</details>

<details>
<summary>Как gRPC и HTTP/2 передают давление?</summary>


Окнами управления потоком: получатель сообщает, сколько готов принять.


</details>

## Чек-лист code review

- У каждой очереди есть предел и причина его величины.
- Поведение при переполнении выбрано явно.
- Отброшенное и отклонённое видно в метриках.
- Проверка стоит до дорогой работы.
- Ограничители общие для ресурса, их `map` очищается.
- Повторы имеют паузу, разброс и общий предел.

## Связанные материалы

- [05 · Конвейеры](../05-pipelines/overview.ru.md)
- [04 · Пулы и ограничение параллелизма](../04-worker-pools/overview.ru.md)
- [Микросервисы](../../../microservices/overview.ru.md)

## Источники

- [rate](https://pkg.go.dev/golang.org/x/time/rate)
- [Google SRE: Addressing Cascading Failures](https://sre.google/sre-book/addressing-cascading-failures/)
- [Netflix: concurrency-limits](https://github.com/Netflix/concurrency-limits)
