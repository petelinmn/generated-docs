---
title: "PromQL: экспертная теория"
lang: ru
track: observability
kind: module
doc: expert
slug: 03-promql
part: 1
tags: [observability, promql, prometheus, rate, aggregation, histogram-quantile, vector-matching, query]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-15
---

# PromQL: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Запрос вычисляется для набора моментов времени. Для мгновенного селектора Prometheus берёт последнее значение ряда не старше окна «устаревания» (staleness, по умолчанию 5 минут); ряд, который исчез при последнем сборе, помечается устаревшим и пропадает сразу. Для диапазонного селектора берутся все значения в окне `[w]`.

`rate` берёт первое и последнее значение в окне, учитывает сбросы счётчика (значение уменьшилось — считается, что был сброс в ноль) и **экстраполирует** результат к границам окна. Поэтому на малых окнах значения могут быть дробными даже у «ровного» потока.

Типы выражений: мгновенный вектор, диапазонный вектор, скаляр, строка. Функция принимает строго определённые типы: `rate` — только диапазонный вектор.

## Справочник

### Селекторы меток

| Оператор | Значение |
|---|---|
| `=` | равно |
| `!=` | не равно |
| `=~` | совпадает с регулярным выражением (целиком) |
| `!~` | не совпадает |

### Агрегации

| Оператор | Результат |
|---|---|
| `sum`, `avg`, `min`, `max` | сумма, среднее, минимум, максимум |
| `count`, `count_values` | число рядов, число по значениям |
| `topk`, `bottomk` | k наибольших, k наименьших |
| `quantile` | квантиль значений |
| `stddev`, `stdvar` | разброс |
| `by (...)` / `without (...)` | какие метки оставить / убрать |

### Функции

| Функция | Для чего |
|---|---|
| `rate`, `irate`, `increase` | скорость и прирост счётчика |
| `delta`, `deriv`, `predict_linear` | изменение, производная и прогноз датчика |
| `avg_over_time`, `max_over_time` и др. | агрегат по окну |
| `histogram_quantile` | квантиль из корзин |
| `absent`, `absent_over_time` | проверка пропажи ряда |
| `label_replace`, `label_join` | преобразование меток |
| `clamp_min`, `clamp_max`, `round`, `abs` | ограничение и округление |
| `sort`, `sort_desc` | порядок |
| `vector`, `scalar`, `time` | преобразования типов, время |

### Бинарные операторы

| Группа | Операторы |
|---|---|
| Арифметика | `+ - * / % ^` |
| Сравнение | `== != > < >= <=` (с `bool` возвращают 0/1) |
| Логика над множествами | `and`, `or`, `unless` |

## Подвохи

### Пустой результат вместо ошибки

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

`temperature + http_requests_total` не даёт ошибки: у рядов нет общих меток, и сопоставлять нечего. Результат пустой.

### Тип аргумента

`rate(http_requests_total)` вызывает ошибку разбора: ожидался диапазонный вектор, получен мгновенный.

### Усреднение процентилей

```promql
histogram_quantile(0.9, sum by (le) (rate(http_request_duration_seconds_bucket[10s])))
  {} 0.5
rate(http_request_duration_seconds_sum[10s]) / rate(http_request_duration_seconds_count[10s])
  {service="api"} 0.25            # mean latency
```

`avg(histogram_quantile(...))` по нескольким экземплярам даёт неверный процентиль. Корректно: сначала `sum by (le) (rate(...bucket...))`, затем `histogram_quantile`.

### `rate` на датчике

`rate` предназначена для счётчиков и «лечит» сбросы; на датчике она даст бессмыслицу. Для датчика — `delta`, `deriv`, `avg_over_time`.

### Окно меньше двух сборов

Если в окне меньше двух значений, `rate` ничего не возвращает. При сборе раз в 2 секунды окно `[1s]` пусто.

### Булевы сравнения

`temperature > 20` фильтрует ряды (оставляет те, где истинно); `temperature > bool 20` возвращает 0 или 1 для всех рядов. Для алертов нужен фильтр, для вычислений — `bool`.

## Компромиссы и альтернативы

| Подход | Плюс | Минус |
|---|---|---|
| PromQL | мощный, встроен | крутая кривая обучения |
| Записывающие правила | быстрые дашборды | нужно сопровождать |
| SQL-подобные языки (LogQL — для логов, TraceQL — для трасс) | привычнее для своих данных | другой язык для каждого сигнала |
| VictoriaMetrics MetricsQL | расширения PromQL | не стандарт |

> ⚠️ Проверить: особенности MetricsQL приведены из общих знаний и в лаборатории не проверялись.

## Вопросы с собеседований

**1. Чем `rate` отличается от `increase` и `irate`?**

<details><summary>Ответ</summary>

`rate` — средняя скорость в секунду за окно; `increase` — прирост за окно; `irate` — мгновенная скорость по двум последним точкам.

</details>

**2. Почему нельзя усреднять процентили?**

<details><summary>Ответ</summary>

Процентиль агрегата не равен среднему процентилей частей. Нужно суммировать корзины и считать квантиль по сумме.

</details>

**3. Что делает `by` и `without`?**

<details><summary>Ответ</summary>

`by` оставляет только перечисленные метки, `without` — все, кроме перечисленных.

</details>

**4. Что даёт `group_left`?**

<details><summary>Ответ</summary>

Позволяет сопоставить много рядов слева с одним справа (many-to-one), перенося метки.

</details>

**5. Зачем `absent()`?**

<details><summary>Ответ</summary>

Определяет, что ряд пропал: возвращает 1, если подходящих рядов нет.

</details>

**6. Подвох: `rate(x[1s])` ничего не вернул. Почему?**

<details><summary>Ответ</summary>

В окно попало меньше двух значений при данном интервале сбора.

</details>

**7. Как посчитать долю ошибок?**

<details><summary>Ответ</summary>

`sum(rate(req{code=~"5.."}[5m])) / sum(rate(req[5m]))`.

</details>

**8. Что такое устаревание (staleness)?**

<details><summary>Ответ</summary>

Если ряд пропал при очередном сборе, Prometheus помечает его устаревшим, и мгновенный запрос перестаёт возвращать старое значение.

</details>

**9. Чем фильтр `> 20` отличается от `> bool 20`?**

<details><summary>Ответ</summary>

Первый отбрасывает ряды, второй возвращает 0/1 для всех.

</details>

**10. Как посмотреть значение «10 минут назад»?**

<details><summary>Ответ</summary>

Модификатор `offset 10m`.

</details>

**11. Как найти топ-3 сервисов по трафику?**

<details><summary>Ответ</summary>

`topk(3, sum by (service) (rate(http_requests_total[5m])))`.

</details>

**12. Почему при пустом ответе нельзя сразу сказать, что метрики нет?**

<details><summary>Ответ</summary>

Возможно, не совпали метки при операции, окно слишком мало или значения устарели; проверьте селектор отдельно.

</details>

## Шпаргалка

```promql
rate(http_requests_total[5m])
sum by (service) (rate(http_requests_total[5m]))
sum(rate(req{code=~"5.."}[5m])) / sum(rate(req[5m]))
histogram_quantile(0.95, sum by (le) (rate(duration_bucket[5m])))
topk(3, sum by (service) (rate(http_requests_total[5m])))
absent(up{job="app"})
metric offset 1h
```

## Связанные материалы

- [Квиз](quiz.ru.md)
- [02 · Prometheus](../02-prometheus/expert.ru.md)

## Источники

- [PromQL: Query functions](https://prometheus.io/docs/prometheus/latest/querying/functions/)
- [PromQL: Basics (staleness)](https://prometheus.io/docs/prometheus/latest/querying/basics/#staleness)
- [PromQL: Operators](https://prometheus.io/docs/prometheus/latest/querying/operators/)
- [Prometheus: Query best practices](https://prometheus.io/docs/practices/rules/)
