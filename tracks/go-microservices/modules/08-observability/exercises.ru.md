---
title: "Упражнения: 08 · Наблюдаемость"
lang: ru
track: go-microservices
kind: module
doc: exercises
slug: 08-observability
part: 2
tags: [go, microservices, observability, opentelemetry, tracing, metrics, slog]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Упражнения: 08 · Наблюдаемость

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Скорость траты бюджета

**Задача:** обещано 99,9%. По числу неудач и запросов скажите, во сколько раз быстрее дозволенного тратится бюджет и пора ли будить дежурного.

<details>
<summary>Подсказка</summary>


Доля ошибок, делённая на дозволенную долю.


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"fmt"
	"math"
)

// BurnRate shows how many times faster than allowed the error budget is being spent.
func BurnRate(failed, total int, objective float64) float64 {
	if total == 0 {
		return 0
	}
	return float64(failed) / float64(total) / (1 - objective)
}

func main() {
	const objective = 0.999 // one failure in a thousand is allowed
	for _, window := range []struct {
		name          string
		failed, total int
	}{{"quiet hour", 5, 10_000}, {"on the edge", 10, 10_000}, {"accident", 200, 10_000}} {
		rate := BurnRate(window.failed, window.total, objective)
		days := math.Inf(1)
		if rate > 0 {
			days = 30 / rate
		}
		fmt.Printf("%-12s burn rate %.1f, a month's budget lasts %.1f days, wake someone up: %t\n", window.name, rate, days, rate > 14)
	}
}
```

```text
quiet hour   burn rate 0.5, a month's budget lasts 60.0 days, wake someone up: false
on the edge  burn rate 1.0, a month's budget lasts 30.0 days, wake someone up: false
accident     burn rate 20.0, a month's budget lasts 1.5 days, wake someone up: true
```

При нуле запросов функция возвращает 0: ночью тревоги от деления на ноль не будет. Но и «запросов нет совсем» стоит отдельной тревоги.


</details>

## 2. Прочитать трассу

**Задача:** где потеряны 9 секунд?

```text
orders: create            0 ────────────────────────── 9100 мс
  call stock             10 ── 60
  call bank              70 ──────── 3070   ошибка: timeout
  call bank            3270 ──────── 6270   ошибка: timeout
  call bank            6670 ────── 9050
    bank: charge       8900 ─ 9040
```

<details>
<summary>Подсказка</summary>


Сравните последний вызов и работу банка внутри него.


</details>

<details>
<summary>Решение</summary>

Две попытки по 3 секунды закончились таймаутом, третья ждала больше двух секунд, хотя сам банк работал 140 мс. Время ушло **до** банка: очередь, соединение, балансировщик. Банк не медленный — до него не дойти.

Дальше: метрики пула соединений и балансировщика, число копий банка. Отдельно: таймаут 3 с при трёх попытках обещает покупателю 9 секунд — общий срок запроса должен быть короче.

</details>

## 3. Выбрать метрики

**Задача:** назначьте метрики и тревоги отправителю [outbox](../05-data-and-outbox/overview.ru.md).

<details>
<summary>Подсказка</summary>


Что заметит сосед, если отправитель встанет?


</details>

<details>
<summary>Решение</summary>

- `outbox_oldest_age_seconds` — возраст старейшего неотправленного. Тревога: больше 60 с. Это и есть беда соседа.
- `outbox_waiting` — длина очереди: показывает, успеваем ли.
- `outbox_sent_total` и `outbox_failed_total{reason}` с несколькими причинами.
- Длительность порции — гистограмма.

Тревога по числу ошибок не нужна: повторы их исправят, а если нет — вырастет возраст.

</details>
