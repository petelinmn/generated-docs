---
title: "08 · Наблюдаемость: экспертная теория"
lang: ru
track: go-microservices
kind: module
doc: expert
slug: 08-observability
part: 2
tags: [go, microservices, observability, opentelemetry, tracing, metrics, slog]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 08 · Наблюдаемость: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Выборка

Хранить все трассы дорого. Но если каждый сервис бросает монету сам, трассы получатся рваными.

```go
package main

import (
	"context"
	"fmt"

	sdktrace "go.opentelemetry.io/otel/sdk/trace"
)

func main() {
	provider := sdktrace.NewTracerProvider(sdktrace.WithSampler(
		sdktrace.ParentBased(sdktrace.TraceIDRatioBased(0.1)))) // one trace in ten
	tracer := provider.Tracer("shop")
	sampled, torn := 0, 0
	for range 10_000 {
		ctx, root := tracer.Start(context.Background(), "order")
		_, child := tracer.Start(ctx, "stock")
		if root.SpanContext().IsSampled() {
			sampled++
		}
		if root.SpanContext().IsSampled() != child.SpanContext().IsSampled() {
			torn++
		}
	}
	fmt.Println("about a tenth:", sampled > 800 && sampled < 1200, "torn traces:", torn)
}
```

```text
about a tenth: true torn traces: 0
```

`ParentBased`: решает первый, остальные читают его решение из заголовка. Рваных нет.

| Где решать | Плюс | Минус |
|---|---|---|
| в начале (head) | просто, дёшево | редкая ошибка не попадёт в 10% |
| в конце (tail), в Collector | сохранить все ошибки и медленные | нужна память и сборка трассы в одном месте |

Обычное сочетание: сервис пишет всё или много, Collector оставляет ошибки, долгие и 5% остальных.

## Число рядов

Ряд — каждое сочетание меток. Маршрутов 30, кодов 8, копий 20, корзин 12:

30 × 8 × 20 × 12 = 57 600 рядов от одной гистограммы. Добавьте метку «город» из 100 значений — 5,7 миллиона. Поэтому каждую новую метку сначала умножают.

Уменьшают так: убрать лишние коды (`2xx`), меньше корзин, нативные гистограммы Prometheus — один ряд вместо двенадцати.

## Бюджет ошибок

Обещание: 99,9% запросов успешны за 30 дней. Значит, 0,1% — **бюджет**, который можно потратить. Оповещают о скорости траты:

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

| Скорость | Окна | Действие |
|---|---|---|
| 14,4 | 1 час и 5 минут | разбудить: 2% бюджета за час |
| 6 | 6 часов и 30 минут | разбудить |
| 1 | 3 дня | задача на рабочее время |

Второе, короткое окно нужно, чтобы тревога погасла вскоре после починки. Бюджет кончился — выпуски останавливают и чинят надёжность.

## Exemplars и профили

Exemplar — номер трассы, приложенный к корзине гистограммы: с пика на графике один щелчок до примера медленного запроса. В Go: `ObserveWithExemplar`. Непрерывное профилирование (Pyroscope) добавляет ответ «какая строка».

## Сколько это стоит

- Спан — микросекунды и несколько сотен байт. На запросе в 20 мс незаметно, в цикле на миллион — заметно.
- Сервер трасс упал: `WithBatcher` выбросит лишнее, а не остановит заказы. Проверьте это нарочно.
- Журнал уровня `debug` на всех — часто самая дорогая статья.

## Подвохи

- **Часы серверов расходятся:** ребёнок «начался раньше» родителя. Синхронизация, NTP.
- **`r.Pattern` пуст до маршрутизатора:** читайте его после `next.ServeHTTP`, как в примере.
- **Обёртка `ResponseWriter`** прячет `http.Flusher`: потоковые ответы сломаются. Добавьте метод `Unwrap`.
- **Горутина после ответа** с `r.Context()`: контекст отменён. Нужен `context.WithoutCancel`, он сохраняет трассу.
- **Заголовки трассы от чужих:** на внешней границе начинайте новую трассу, иначе посторонний включит запись всех своих запросов.

## Вопросы с собеседований

<details>
<summary>Чем трасса отличается от журнала?</summary>


Связывает операции разных сервисов по времени и вложенности.


</details>

<details>
<summary>Как номер трассы попадает к соседу?</summary>


В заголовке `traceparent`, который пишет обёртка клиента.


</details>

<details>
<summary>Трассы не связаны. Что проверить?</summary>


Propagator, передачу контекста, обёртку клиента, прокси, который режет заголовки.


</details>

<details>
<summary>Почему номер покупателя нельзя в метку?</summary>


Каждое значение — новый ряд.


</details>

<details>
<summary>Чем плохо среднее время?</summary>


Прячет худшие случаи; смотрят процентили.


</details>

<details>
<summary>Можно ли усреднить p99 десяти копий?</summary>


Нет; складывают корзины гистограмм и считают заново.


</details>

<details>
<summary>Head или tail sampling?</summary>


Первый дешевле, второй сохраняет ошибки и медленное.


</details>

<details>
<summary>Что такое бюджет ошибок?</summary>


Допустимая доля неудач по обещанию.


</details>

<details>
<summary>На что ставить тревогу?</summary>


На скорость траты бюджета: это беда покупателя.


</details>

<details>
<summary>Как связать пачку сообщений с исходными трассами?</summary>


Ссылками (links).


</details>

## Чек-лист code review

- Исходящие вызовы обёрнуты, контекст передан.
- Журнал пишется с контекстом, без личных данных.
- Метки посчитаны: произведение значений разумно.
- Спаны закрываются, ошибки отмечены.
- Сбой сервера трасс не мешает работе.
- При остановке данные отправляются.

## Связанные материалы

- [Устойчивость](../07-resilience/overview.ru.md)
- [Наблюдаемость](../../../observability/overview.ru.md)
- [Наблюдаемость веб-сервиса на Go](../../../go-web/modules/12-observability/overview.ru.md)
- [Наблюдаемость микросервисов](../../../microservices/modules/09-observability/overview.ru.md)

## Источники

- [OpenTelemetry: sampling](https://opentelemetry.io/docs/concepts/sampling/)
- [Google SRE Workbook: Alerting on SLOs](https://sre.google/workbook/alerting-on-slos/)
- [Prometheus: histograms and summaries](https://prometheus.io/docs/practices/histograms/)
