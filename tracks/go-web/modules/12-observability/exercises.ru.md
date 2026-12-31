---
title: "Упражнения: 12 · Наблюдаемость"
lang: ru
track: go-web
kind: module
doc: exercises
slug: 12-observability
part: 3
tags: [go, observability, logging, metrics, tracing, opentelemetry, profiling]
versions: "Go 1.27, client_golang 1.25, OpenTelemetry Go 1.48"
status: draft
updated: 2026-12-31
---

# Упражнения: 12 · Наблюдаемость

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Журнал без секретов

**Задача:** сделайте так, чтобы почта и токен покупателя не попали в журнал, даже если передать туда всю структуру.

<details>
<summary>Подсказка</summary>


`slog.LogValuer` и `ReplaceAttr`.


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"log/slog"
	"os"
)

type Customer struct {
	ID    int
	Email string
	Token string
}

// LogValue decides what of a customer gets into the log.
func (c Customer) LogValue() slog.Value {
	return slog.GroupValue(slog.Int("id", c.ID))
}

func main() {
	logger := slog.New(slog.NewTextHandler(os.Stdout, &slog.HandlerOptions{
		ReplaceAttr: func(_ []string, a slog.Attr) slog.Attr {
			switch a.Key {
			case slog.TimeKey:
				return slog.Attr{}
			case "password", "authorization", "token":
				return slog.String(a.Key, "***")
			}
			return a
		},
	}))
	logger.Info("login", "customer", Customer{7, "anna@example.com", "s3cret"}, "password", "qwerty")
}
```

```text
level=INFO msg=login customer.id=7 password=***
```


</details>

## 2. Метрика лавки

**Задача:** считайте оформленные заказы и выручку по способу оплаты. Какой вид метрик и какие метки?

<details>
<summary>Решение</summary>


```go
orders := promauto.NewCounterVec(prometheus.CounterOpts{
	Name: "teastall_orders_total", Help: "Orders placed.",
}, []string{"payment"}) // card, cash: a short closed list
revenue := promauto.NewCounterVec(prometheus.CounterOpts{
	Name: "teastall_revenue_cents_total", Help: "Revenue in cents.",
}, []string{"payment"})
```

Счётчики: они только растут, а скорость посчитает `rate`. Точную выручку для бухгалтерии берут из базы: счётчик обнуляется при перезапуске.


</details>

## 3. Найти медленный запрос

**Задача:** 99-й перцентиль вырос с 200 мс до 2 с, среднее почти не изменилось. Опишите поиск.

<details>
<summary>Решение</summary>


Метрики по маршрутам: какой именно вырос. Трассы этого маршрута дольше секунды: какой отрезок длинный. База — план запроса и ожидание соединения из пула. Внешний сервис — его задержка и повторы. Отрезков нет, а время идёт — профиль и блокировки. Журнал по номеру трассы: общие черты медленных запросов (большой заказ, один покупатель).


</details>
