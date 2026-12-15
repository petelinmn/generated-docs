---
title: "PromQL: базовая теория"
lang: ru
track: observability
kind: module
doc: basics
slug: 03-promql
part: 1
tags: [observability, promql, prometheus, rate, aggregation, histogram-quantile, vector-matching, query]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-15
---

# PromQL: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Запросы проверены на Prometheus 3.17.0 через HTTP API. Данные дал тестовый сервис на Python: каждый опрос (раз в 2 с) увеличивает счётчики на фиксированное число, поэтому скорости получаются круглыми.

```text
# data exposed by the test service (one scrape adds 100 requests to api and 50 to web)
http_requests_total{service="api",code="200"}  90 per scrape
http_requests_total{service="api",code="500"}  10 per scrape
http_requests_total{service="web",code="200"}  45 per scrape
http_requests_total{service="web",code="500"}   5 per scrape
temperature{room="a"} 21
temperature{room="b"} 25
temperature{room="c"} 19
http_request_duration_seconds_bucket{service="api",le="0.1"|"0.5"|"1"|"+Inf"}  60 | 90 | 100 | 100 per scrape
```

## Селекторы

```promql
temperature                          # an instant vector: one value per series
  {room="a"} 21   {room="b"} 25   {room="c"} 19
temperature > 20                     # filtering by value
  {room="a"} 21   {room="b"} 25
temperature{room=~"a|b"}             # a regular expression on a label
  {room="a"} 21   {room="b"} 25
temperature unless temperature > 20  # set operation: what is left
  {room="c"} 19
```

- Имя метрики и метки в `{}` выбирают ряды.
- `=` — равно, `!=` — не равно, `=~` — регулярное выражение (целиком), `!~` — не подходит.
- Сравнение (`> 20`) фильтрует ряды по значению; результат — ряды, для которых условие истинно.

## rate и агрегации

```promql
sum by (service) (rate(http_requests_total[10s]))
  {service="api"} 50   {service="web"} 25
sum by (service) (rate(http_requests_total{code="500"}[10s]))
  / sum by (service) (rate(http_requests_total[10s]))
  {service="api"} 0.1   {service="web"} 0.1
topk(1, sum by (service) (rate(http_requests_total[10s])))
  {service="api"} 50
```

- `rate(http_requests_total[10s])` — средняя скорость роста счётчика в секунду за окно 10 с.
- `sum by (service) (...)` складывает ряды, оставляя метку `service`. Метка `code` исчезает.
- Деление двух агрегатов с одинаковыми метками даёт долю ошибок: 0,1 — каждый десятый запрос неудачный.
- `topk(1, ...)` оставляет один ряд с наибольшим значением.

Другие агрегации:

```promql
avg(temperature)                     # 21.667
count(temperature)                   # 3
quantile(0.5, temperature)           # 21
max by (room) (temperature)          # one series per room
sort_desc(temperature)               # b, a, c
count by (code) (http_requests_total)
  {code="200"} 2   {code="500"} 2
clamp_min(temperature - 20, 0)       # a 1, b 5, c 0
```

## Типы результатов

Через HTTP API результат имеет тип: `vector` (мгновенный вектор), `matrix` (диапазонный вектор), `scalar`, `string`. Запрос `metric[4s]` возвращает диапазонный вектор — все значения за 4 секунды:

```promql
temperature{room="a"}[4s]            # a range vector: all samples of the last 4 s (2 samples at a 2 s scrape)
avg_over_time(temperature{room="a"}[10s])   # 21
temperature offset 10s               # the value 10 seconds ago
delta(temperature[10s])              # change of a gauge: 0 for all rooms
absent(nonexistent_metric)           # {} 1: the series does not exist
vector(1) or temperature             # 4 series: the left side plus those not matched
```

## Ошибки новичка

- ❌ `rate(metric)` без окна → ✅ `rate(metric[5m])`.
- ❌ `avg(rate(...))` вместо `sum` для общего потока → ✅ для суммарной скорости нужен `sum`.
- ❌ Ожидать ошибку при несовпадении меток → ✅ результат будет пустым, проверьте метки.

```console
$ rate(http_requests_total)
bad_data | invalid parameter "query": 1:6: parse error: expected type range vector in call to function "rate", got instant vector
$ sum(rate(http_requests_total[10s])
bad_data | invalid parameter "query": 1:35: parse error: unclosed left parenthesis
$ http_requests_total[10s]            # via the HTTP API the result type is a matrix, not a vector
resultType: matrix
$ temperature + http_requests_total   # the label sets do not match: an empty vector, no error
resultType: vector, 0 series
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [02 · Prometheus](../02-prometheus/basics.ru.md)

## Источники

- [PromQL: Basics](https://prometheus.io/docs/prometheus/latest/querying/basics/)
- [PromQL: Operators](https://prometheus.io/docs/prometheus/latest/querying/operators/)
- [PromQL: Functions](https://prometheus.io/docs/prometheus/latest/querying/functions/)
- [HTTP API](https://prometheus.io/docs/prometheus/latest/querying/api/)
