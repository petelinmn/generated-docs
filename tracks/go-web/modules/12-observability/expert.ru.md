---
title: "12 · Наблюдаемость: экспертная теория"
lang: ru
track: go-web
kind: module
doc: expert
slug: 12-observability
part: 3
tags: [go, observability, logging, metrics, tracing, opentelemetry, profiling]
versions: "Go 1.27, client_golang 1.25, OpenTelemetry Go 1.48"
status: draft
updated: 2026-12-31
---

# 12 · Наблюдаемость: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Цена метки

Каждое сочетание меток — отдельный **ряд** (series) в памяти программы и Prometheus:

```go
package main

import (
	"fmt"

	"github.com/prometheus/client_golang/prometheus"
	"github.com/prometheus/client_golang/prometheus/testutil"
)

func main() {
	byPath := prometheus.NewCounterVec(prometheus.CounterOpts{Name: "by_path_total"}, []string{"path"})
	byRoute := prometheus.NewCounterVec(prometheus.CounterOpts{Name: "by_route_total"}, []string{"route"})
	for id := range 10_000 {
		byPath.WithLabelValues(fmt.Sprintf("/teas/%d", id)).Inc()
		byRoute.WithLabelValues("GET /teas/{id}").Inc()
	}
	fmt.Println("series by path: ", testutil.CollectAndCount(byPath))
	fmt.Println("series by route:", testutil.CollectAndCount(byRoute))
	fmt.Println("value:", testutil.ToFloat64(byRoute.WithLabelValues("GET /teas/{id}")))
}
```

```text
series by path:  10000
series by route: 1
value: 10000
```

Номер пользователя, адрес, текст ошибки, идентификатор заказа меткой быть не могут. Гистограмма умножает ряды ещё на число границ.

## Границы гистограммы

Перцентиль вычисляется внутри границы приблизительно: если цель — 300 мс, граница 0.3 должна существовать. `prometheus.DefBuckets` идёт от 5 мс до 10 с. Собственные гистограммы Prometheus (native histograms) подбирают границы сами: `NativeHistogramBucketFactor: 1.1`; их поддержку включают на сервере.

## Виды метрик

| Вид | Для чего | Функция PromQL |
|---|---|---|
| counter | события, только растёт | `rate`, `increase` |
| gauge | текущее значение | как есть, `max_over_time` |
| histogram | распределение | `histogram_quantile` |
| summary | перцентили одной копии | складывать копии нельзя |

Готовые наборы: `collectors.NewGoCollector` (горутины, память, сборщик мусора), `NewProcessCollector`, `NewDBStatsCollector` для пула `database/sql`.

## Цена журнала

- `slog.Debug("x", "data", expensive())` вычислит `expensive()`, даже если уровень выключен. Проверьте `logger.Enabled` или отложите работу в `slog.LogValuer`.
- `LogAttrs` с готовыми `slog.Attr` выделяет меньше памяти.
- Частое событие записывают выборочно или превращают в метрику.
- Уровень меняют на ходу через `slog.LevelVar`.

## Цель и тревога

**SLO** — обещание: 99,9 % запросов успешны за 30 дней. Остаток, 0,1 %, — бюджет ошибок. Тревога срабатывает, когда бюджет тратится слишком быстро, а не на каждую ошибку. Подробнее — в [наблюдаемости](../../../observability/overview.ru.md).

## Подвохи

- Middleware видит `r.Pattern` только после `next.ServeHTTP` и только если передала дальше тот же `*http.Request`: `WithContext` создаёт копию, читайте из неё.
- `promauto` с общим реестром паникует при повторной регистрации: в тестах — новый `NewRegistry`.
- Профиль процессора показывает работу, а не ожидание: ждущие запросы ищут в `goroutine`, `block` и трассах.
- Полезен профиль под нагрузкой; собранный по нему `default.pgo` ускоряет сборку программы (PGO).
- Одинаковое время в журнале и метриках требует UTC и синхронных часов.

## Вопросы с собеседований

<details>
<summary>Чем отличаются журнал, метрики и трассы?</summary>


Подробность одного события, числа обо всех, путь одного запроса.


</details>

<details>
<summary>Что такое кардинальность?</summary>


Число сочетаний меток; растёт — кончается память.


</details>

<details>
<summary>Почему перцентиль, а не среднее?</summary>


Среднее скрывает медленную долю запросов.


</details>

<details>
<summary>Как трасса проходит между сервисами?</summary>


Заголовком `traceparent` через `context`.


</details>

<details>
<summary>Как искать утечку горутин?</summary>


Рост `go_goroutines` и профиль `goroutine`.


</details>

<details>
<summary>Как безопасно открыть `pprof`?</summary>


Отдельный порт внутри сети, доступ по правам.


</details>

<details>
<summary>Что такое RED?</summary>


Частота, ошибки, задержка.


</details>

<details>
<summary>Как снизить цену трасс?</summary>


Доля в начале или решение в коллекторе после завершения.


</details>

<details>
<summary>Как менять уровень журнала без перезапуска?</summary>


`slog.LevelVar` и закрытый адрес.


</details>

<details>
<summary>О чём поднимать тревогу?</summary>


О вреде пользователям: быстро расходуется бюджет ошибок.


</details>

## Чек-лист code review

- Сообщения постоянны, данные в полях.
- Нет секретов и личных данных.
- Метки ограничены по числу значений.
- `ctx` доходит до журнала, базы и клиентов.
- `pprof` и `/metrics` закрыты снаружи.
- Трассы отправляются при остановке.

## Связанные материалы

- [Middleware](../03-middleware/overview.ru.md)
- [Инструментирование приложений](../../../observability/modules/09-instrumenting-applications/overview.ru.md)
- [Наблюдаемость в Rust](../../../rust-web/modules/11-observability/overview.ru.md)

## Источники

- [Prometheus: metric and label naming](https://prometheus.io/docs/practices/naming/)
- [Go diagnostics](https://go.dev/doc/diagnostics)
- [Profile-guided optimization](https://go.dev/doc/pgo)
