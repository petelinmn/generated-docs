---
title: "Упражнения: 07 · Устойчивость"
lang: ru
track: go-microservices
kind: module
doc: exercises
slug: 07-resilience
part: 2
tags: [go, microservices, resilience, timeout, retry, circuit-breaker, rate-limiting]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Упражнения: 07 · Устойчивость

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Курс с запасным ответом

**Задача:** верните свежий курс; если сосед молчит — последний известный, но не старше часа, с пометкой.

<details>
<summary>Подсказка</summary>


Часы передайте функцией, тогда тест не будет ждать.


</details>

<details>
<summary>Решение</summary>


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

Для горутин понадобится мьютекс, а чтобы сотня запросов не пошла к соседу разом — `singleflight`.


</details>

## 2. Расставить пределы

**Задача:** покупатель ждёт не больше 2 с. Заказы вызывают склад (p99 = 80 мс), банк (p99 = 600 мс), рекомендации (p99 = 200 мс, необязательны). Назначьте таймауты, повторы и запасные ответы.

<details>
<summary>Подсказка</summary>


Сложите худший случай.


</details>

<details>
<summary>Решение</summary>

- Общий срок: 1,8 с.
- Склад: 150 мс, одна повторная попытка с паузой до 50 мс → до 350 мс.
- Банк: 900 мс, без повтора внутри запроса: вместо него сага повторит позже с ключом.
- Рекомендации: 200 мс, без повтора, параллельно со складом; запасной ответ — пустой список.

Худший случай: 350 + 900 = 1250 мс: в срок укладываемся.

</details>

## 3. Разобрать каскад

**Задача:** банк замедлился на 10 секунд. Через минуту упали заказы, затем шлюз, затем каталог. Таймаутов нет, повторов по 5 на каждом уровне, пул соединений общий. Опишите, что происходило и что исправить первым.

<details>
<summary>Подсказка</summary>


Какие ресурсы кончились?


</details>

<details>
<summary>Решение</summary>

1. Вызовы банка копятся: горутины, память, соединения.
2. Шлюз не дожидается и повторяет: нагрузка ×5, затем ×25.
3. Общий пул занят вызовами банка — каталогу соединений не досталось.

Порядок исправления: таймаут на вызов банка (минуты работы, наибольший выигрыш) → повторы только в одном слое → отдельный предел на каждого соседа → предохранитель → сброс нагрузки на входе.

</details>
