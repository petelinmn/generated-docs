---
title: "PromQL"
lang: ru
track: observability
kind: module
doc: overview
slug: 03-promql
part: 1
levels: [1, 2, 3, 4]
tags: [observability, promql, prometheus, rate, aggregation, histogram-quantile, vector-matching, query]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-30
---

# PromQL

🌐 **Русский** · [English](overview.en.md)

> Модуль: язык запросов PromQL: селекторы, rate, агрегации, соединение рядов, квантили из гистограмм.

## Коротко

PromQL — язык запросов Prometheus, предназначенный для временных рядов. Запрос вычисляется в **момент времени** и возвращает либо мгновенный вектор (по одному значению на ряд), либо диапазонный вектор (все значения за окно), либо число. Из этого строятся графики, правила записи и алерты.

## Ключевые идеи

- Селектор `metric{label="x"}` выбирает ряды; операторы `=`, `!=`, `=~`, `!~` сопоставляют метки.
- Счётчик читают через `rate(metric[окно])` — скорость в секунду, с учётом сбросов.
- `sum`, `avg`, `max`, `count` и другие агрегируют ряды; `by (...)` оставляет метки, `without (...)` убирает.
- Операции между векторами сопоставляют ряды по меткам; `on`, `ignoring`, `group_left` управляют сопоставлением.
- `histogram_quantile` считает процентили из корзин гистограммы.
- Ошибка типа (передан мгновенный вектор вместо диапазонного) — самая частая ошибка новичка.
- Несовпавшие метки при операции дают пустой результат без ошибки.

## Минимальный пример

```promql
sum by (service) (rate(http_requests_total[10s]))
  {service="api"} 50   {service="web"} 25
sum by (service) (rate(http_requests_total{code="500"}[10s]))
  / sum by (service) (rate(http_requests_total[10s]))
  {service="api"} 0.1   {service="web"} 0.1
topk(1, sum by (service) (rate(http_requests_total[10s])))
  {service="api"} 50
```

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| Скорость и доля ошибок | `rate` + `sum by` |
| Процентиль задержки | `histogram_quantile` по гистограмме |
| Точный список событий | логи, а не PromQL |
| Тяжёлый запрос на каждом дашборде | записывающее правило |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | селекторы, rate, агрегации |
| [2. Продвинутая теория](advanced.ru.md) | соединение рядов, гистограммы, функции, окна |
| [3. Экспертная теория](expert.ru.md) | справочник функций, типы, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не созданы — `/learn observability 03-promql level 5` |
| 6. Тесты | пока не созданы — `/learn observability 03-promql level 6` |
| [Практикум](practice.ru.md) | все команды модуля подряд: от пустого терминала до очистки |

## Связанные материалы

- Раньше: [02 · Prometheus](../02-prometheus/overview.ru.md), [01 · Основы наблюдаемости](../01-fundamentals/overview.ru.md)
- Трек: [Observability](../../overview.ru.md)
- Дальше: [04 · Grafana](../04-grafana/overview.ru.md)
