---
title: "Упражнения: PromQL"
lang: ru
track: observability
kind: module
doc: exercises
slug: 03-promql
part: 1
tags: [observability, promql, prometheus, rate, aggregation, histogram-quantile, vector-matching, query]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-15
---

# Упражнения: PromQL

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. 🟢 Выбрать и отфильтровать

**Задача:** выберите комнаты с температурой выше 20 и исключите комнату `c`.

**Ожидаемый результат:** комнаты a и b.

<details><summary>Подсказка</summary>

Сравнение и регулярное выражение по метке.

</details>

<details><summary>Решение</summary>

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

</details>

## 2. 🟡 Доля ошибок

**Задача:** посчитайте долю ответов 5xx по каждому сервису.

**Ожидаемый результат:** 0,1 для api и для web.

<details><summary>Подсказка</summary>

Два `sum by (service) (rate(...))` и деление.

</details>

<details><summary>Решение</summary>

```promql
sum by (service) (rate(http_requests_total[10s]))
  {service="api"} 50   {service="web"} 25
sum by (service) (rate(http_requests_total{code="500"}[10s]))
  / sum by (service) (rate(http_requests_total[10s]))
  {service="api"} 0.1   {service="web"} 0.1
topk(1, sum by (service) (rate(http_requests_total[10s])))
  {service="api"} 50
```

</details>

## 3. 🟡 Процентиль и среднее

**Задача:** найдите 90-й процентиль и среднюю задержку.

**Ожидаемый результат:** 0,5 и 0,25 секунды.

<details><summary>Подсказка</summary>

`histogram_quantile` и деление суммы на количество.

</details>

<details><summary>Решение</summary>

```promql
histogram_quantile(0.9, sum by (le) (rate(http_request_duration_seconds_bucket[10s])))
  {} 0.5
rate(http_request_duration_seconds_sum[10s]) / rate(http_request_duration_seconds_count[10s])
  {service="api"} 0.25            # mean latency
```

</details>

## 4. 🔴 Доля сервиса в потоке

**Задача:** выразите долю каждого сервиса в общем потоке.

**Ожидаемый результат:** api — 0,667, web — 0,333.

<details><summary>Подсказка</summary>

`group_left` и `ignoring(service)` или `on()`.

</details>

<details><summary>Решение</summary>

```promql
sum by (service) (http_requests_total) / ignoring(service) group_left sum(http_requests_total)
  {service="api"} 0.667   {service="web"} 0.333     # share of each service
sum(rate(http_requests_total[10s])) by (service) / on() group_left sum(rate(http_requests_total[10s]))
  {service="api"} 0.667   {service="web"} 0.333     # the same through rate
temperature * on(room) group_left() temperature     # many-to-one join by the room label
```

</details>

## 5. 🔴 Диагностика пустого результата

**Задача:** объясните, почему три запроса ниже ведут себя по-разному, и исправьте ошибочный.

**Ожидаемый результат:** понимание ошибки типа, ошибки скобок и пустого результата.

<details><summary>Подсказка</summary>

Тип аргумента, парность скобок, общие метки.

</details>

<details><summary>Решение</summary>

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

</details>
