---
title: "PromQL: продвинутая теория"
lang: ru
track: observability
kind: module
doc: advanced
slug: 03-promql
part: 1
tags: [observability, promql, prometheus, rate, aggregation, histogram-quantile, vector-matching, query]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-15
---

# PromQL: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Соединение рядов

Операции между двумя векторами сопоставляют ряды с одинаковым набором меток. Управляют этим `on(...)`, `ignoring(...)` и модификаторы `group_left` / `group_right` (для связи «многие к одному»):

```promql
sum by (service) (http_requests_total) / ignoring(service) group_left sum(http_requests_total)
  {service="api"} 0.667   {service="web"} 0.333     # share of each service
sum(rate(http_requests_total[10s])) by (service) / on() group_left sum(rate(http_requests_total[10s]))
  {service="api"} 0.667   {service="web"} 0.333     # the same through rate
temperature * on(room) group_left() temperature     # many-to-one join by the room label
```

Доля сервиса в общем потоке: числитель имеет метку `service`, знаменатель — нет, поэтому `ignoring(service)` / `on()` с `group_left` сопоставляет каждый из рядов слева с единственным справа. Результат: api — 0,667, web — 0,333.

## Гистограммы

```promql
histogram_quantile(0.9, sum by (le) (rate(http_request_duration_seconds_bucket[10s])))
  {} 0.5
rate(http_request_duration_seconds_sum[10s]) / rate(http_request_duration_seconds_count[10s])
  {service="api"} 0.25            # mean latency
```

- 90-й процентиль — 0,5 с: девять из десяти запросов укладываются в корзину до 0,5 с.
- Среднюю задержку считают делением скорости суммы на скорость количества: 0,25 с.
- Агрегировать нужно **корзины** (`sum by (le)`), а не готовые квантили: усреднение процентилей математически неверно.

## Окна и функции

```promql
temperature{room="a"}[4s]            # a range vector: all samples of the last 4 s (2 samples at a 2 s scrape)
avg_over_time(temperature{room="a"}[10s])   # 21
temperature offset 10s               # the value 10 seconds ago
delta(temperature[10s])              # change of a gauge: 0 for all rooms
absent(nonexistent_metric)           # {} 1: the series does not exist
vector(1) or temperature             # 4 series: the left side plus those not matched
```

- `avg_over_time`, `max_over_time` и подобные работают по диапазонному вектору.
- `offset 10s` смещает вычисление в прошлое: удобно сравнивать «сейчас» и «десять минут назад».
- `delta` — изменение датчика, `rate` и `increase` — только для счётчиков.
- `absent(метрика)` возвращает 1, если рядов нет: основа алертов «метрика пропала».

## Запросы через API

```console
$ curl -s localhost:9090/api/v1/query --data-urlencode 'query=avg(temperature)'
{"status":"success","data":{"resultType":"vector","result":[{"metric":{},"value":[1797326400.1,"21.666666666666668"]}]}}
$ curl -s localhost:9090/api/v1/query_range --data-urlencode 'query=avg(temperature)' \
    --data-urlencode start=2026-12-15T09:20:00Z --data-urlencode end=2026-12-15T09:20:10Z --data-urlencode step=5s
```

`/api/v1/query` вычисляет в момент времени, `/api/v1/query_range` — набор точек с шагом (для графиков).

## Лучшие практики

- Выбирайте окно `rate` не меньше четырёх интервалов сбора.
- Сначала `rate`, потом `sum` — но не наоборот: сумма счётчиков теряет информацию о сбросах отдельных рядов.
- Тяжёлые выражения выносите в записывающие правила.
- Проверяйте метки: пустой результат часто означает несовпадение.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [02 · Prometheus](../02-prometheus/advanced.ru.md)

## Источники

- [PromQL: Vector matching](https://prometheus.io/docs/prometheus/latest/querying/operators/#vector-matching)
- [PromQL: histogram_quantile](https://prometheus.io/docs/prometheus/latest/querying/functions/#histogram_quantile)
- [PromQL: Aggregation operators](https://prometheus.io/docs/prometheus/latest/querying/operators/#aggregation-operators)
- [Prometheus: Histograms and summaries](https://prometheus.io/docs/practices/histograms/)
