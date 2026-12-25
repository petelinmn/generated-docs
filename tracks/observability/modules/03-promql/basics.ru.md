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
updated: 2026-12-24
---

# PromQL: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

[Модуль 02](../02-prometheus/basics.ru.md) собрал метрики в базу временных рядов. PromQL — язык, которым к ним обращаются: для графиков, алертов и расчёта SLO. К концу модуля читатель умеет:

- выбирать ряды селекторами и фильтровать по значению и меткам;
- считать скорость счётчиков (`rate`, `increase`) и агрегировать (`sum`, `avg`, `topk`, `by`);
- считать долю ошибок и процентили гистограмм;
- проверять запросы тестами без работающего сервера.

## Модель: электронная таблица с осями времени и меток

В PromQL у каждого выражения есть **тип**. **Мгновенный вектор** (instant vector) — набор рядов, у каждого одно значение «сейчас»; `http_requests_total{service="api"}` — это он. **Диапазонный вектор** (range vector) — для каждого ряда значения за окно, например `[1m]`; из него функции вроде `rate` делают мгновенный вектор. **Скаляр** — одно число. Аналогия — таблица, где строки — ряды (комбинации меток), а столбцы — моменты времени: селектор выбирает строки, `[1m]` берёт столбцы за последнюю минуту, `rate` сводит их в число, `sum by (service)` склеивает строки с одинаковым `service`. Счётчик только растёт (и обнуляется при перезапуске), поэтому интересна его **скорость**: `rate(x[1m])` — среднее прирост в секунду, `increase(x[1m])` — прирост за окно, оба учитывают сбросы.

```mermaid
flowchart LR
  S["http_requests_total{...}<br/>мгновенный вектор"] --> W["[1m]<br/>диапазонный вектор"]
  W --> R["rate(...)<br/>мгновенный вектор"]
  R --> A["sum by (service)(...)"]
  A --> D["деление: доля ошибок"]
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

## Подготовка к сценарию

Нужен Docker: образ `prom/prometheus:v3.17.0` содержит `promtool`, которым запускается тест. Тест не требует работающего Prometheus и сети. Интервал данных (`interval: 15s`) и `eval_time` задают, в какой момент вычисляется выражение; ряды записываются в сокращённой нотации `начало+шагxчисло` (`0+90x40` — 41 значение с шагом 90).

## Сценарий: запросы PromQL как тесты на заданных рядах

Запросы проверяются на искусственных данных без работающего сервера: `promtool test rules` загружает ряды, описанные в `input_series`, вычисляет выражения в заданные моменты и сравнивает с ожидаемыми значениями. Ряды: счётчики запросов двух сервисов (каждые 15 секунд `api` получает 90 успешных и 10 неуспешных запросов, `web` — 45 и 5), счётчик заданий со сбросом, температура трёх комнат и гистограмма времени ответа. Такой файл — одновременно и пример, и регрессионный тест для запросов и правил.

`promql_test.yml`:

```yaml
evaluation_interval: 15s
tests:
  - interval: 15s
    input_series:
      - series: 'http_requests_total{service="api",code="200"}'
        values: '0+90x40'
      - series: 'http_requests_total{service="api",code="500"}'
        values: '0+10x40'
      - series: 'http_requests_total{service="web",code="200"}'
        values: '0+45x40'
      - series: 'http_requests_total{service="web",code="500"}'
        values: '0+5x40'
      - series: 'jobs_total{queue="mail"}'
        values: '0 10 20 30 40 0 10 20 30 40 50'
      - series: 'temperature{room="a"}'
        values: '21x40'
      - series: 'temperature{room="b"}'
        values: '25x40'
      - series: 'temperature{room="c"}'
        values: '19x40'
      - series: 'http_request_duration_seconds_bucket{service="api",le="0.1"}'
        values: '0+60x40'
      - series: 'http_request_duration_seconds_bucket{service="api",le="0.5"}'
        values: '0+90x40'
      - series: 'http_request_duration_seconds_bucket{service="api",le="1"}'
        values: '0+100x40'
      - series: 'http_request_duration_seconds_bucket{service="api",le="+Inf"}'
        values: '0+100x40'
    promql_expr_test:
      - expr: temperature > 20
        eval_time: 5m
        exp_samples:
          - labels: 'temperature{room="a"}'
            value: 21
          - labels: 'temperature{room="b"}'
            value: 25
      - expr: sum by (service) (rate(http_requests_total[1m]))
        eval_time: 5m
        exp_samples:
          - labels: '{service="api"}'
            value: 6.666666666666666
          - labels: '{service="web"}'
            value: 3.333333333333333
      - expr: sum by (service) (rate(http_requests_total{code="500"}[1m])) / sum by (service) (rate(http_requests_total[1m]))
        eval_time: 5m
        exp_samples:
          - labels: '{service="api"}'
            value: 0.1
          - labels: '{service="web"}'
            value: 0.1
      - expr: increase(jobs_total[2m])
        eval_time: 2m
        exp_samples:
          - labels: '{queue="mail"}'
            value: 68.57142857142857
      - expr: histogram_quantile(0.95, sum by (le) (rate(http_request_duration_seconds_bucket[1m])))
        eval_time: 5m
        exp_samples:
          - value: 0.7499999999999997
      - expr: avg(temperature)
        eval_time: 5m
        exp_samples:
          - value: 21.666666666666668
      - expr: absent(nonexistent_metric)
        eval_time: 5m
        exp_samples:
          - labels: '{}'
            value: 1
```

```console
docker run --rm --entrypoint promtool -v "$PWD:/w" -w /w prom/prometheus:v3.17.0 test rules promql_test.yml
# a deliberately wrong expectation to see how a failure looks
sed 's/value: 21.666666666666668/value: 22/' promql_test.yml > promql_bad.yml
docker run --rm --entrypoint promtool -v "$PWD:/w" -w /w prom/prometheus:v3.17.0 test rules promql_bad.yml
```

```text
Processing test file: promql_test.yml
  SUCCESS
Processing test file: promql_bad.yml
  FAILED:
    expr: "avg(temperature)", time: 5m,
        exp: {} 2.2E+01
        got: {} 2.1666666666666668E+01
```

### Разбор

- `temperature > 20` оставляет ряды, где условие истинно: комнаты `a` (21) и `b` (25); `c` (19) исключена. Сравнение в PromQL — фильтр, а не булево значение.
- `sum by (service) (rate(http_requests_total[1m]))` даёт 6,67 запроса в секунду для `api` и 3,33 для `web`: за 15 секунд `api` получает 100 запросов (90 + 10), а `rate` — средняя скорость роста счётчика за окно. Метка `code` при суммировании исчезает, `service` остаётся.
- Деление двух агрегатов с одинаковыми метками даёт долю ошибок 0,1 у обоих сервисов: это стандартная запись метрики «ошибки» в RED. Результат не зависит от абсолютной скорости.
- `increase(jobs_total[2m])` вернул примерно 68,6 при росте 0→40, сбросе в 0 и росте 0→30: `increase` учитывает сброс счётчика (иначе получилось бы отрицательное число), а значение экстраполируется на границы окна, поэтому оно не целое.
- `histogram_quantile(0.95, ...)` равен 0,75: 95-й процентиль лежит в корзине от 0,5 до 1 с и вычисляется линейной интерполяцией. Скорости корзин суммируются по `le`, а не по всем меткам, иначе функция не получит корзины.
- `avg(temperature)` = 21,67, а `absent(nonexistent_metric)` равен 1: функция возвращает единицу, когда ряда нет, и на ней строят алерты «метрика пропала».
- Намеренно неверное ожидание (22 вместо 21,67) даёт `FAILED` с обоими значениями: так проверка ловит изменение запроса. Числа в тесте сравниваются точно, поэтому в файле стоят полные значения с плавающей точкой.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| скорость запросов, ошибок | `rate` по счётчику в окне | значение самого счётчика |
| доля ошибок сервиса | `sum(rate(5xx)) / sum(rate(all))` | отношение сырых счётчиков за всё время |
| задержка на пользователях | `histogram_quantile` по `rate` корзин | `avg` задержки |
| общий итог по сервису | `sum by (service)` | `avg` скоростей |
| текущее значение датчика | сам ряд, `avg_over_time` для сглаживания | `rate` по датчику |
| алерт «метрика пропала» | `absent(...)` | сравнение с нулём |
| проверка запросов и правил | `promtool test rules` | ручная проверка по графикам |

Сравнение с аналогами: `rate` сглаживает всплески окном, а `irate` смотрит на последние два значения и подходит для быстро меняющихся графиков, но не для алертов. `increase` — то же самое, что `rate` · окно: удобнее для людей («за час»), но не целое. Агрегация `by` оставляет перечисленные метки, `without` удаляет перечисленные. Метрики-датчики (`gauge`) сравнивают и усредняют, счётчики дифференцируют. Языки других систем похожи на SQL (логи — LogQL в [модуле 05](../05-logging/overview.ru.md)); PromQL работает над временными рядами, а не над таблицами ([SQL](../../../sql/overview.ru.md)). Панели строятся из запросов ([модуль 04](../04-grafana/overview.ru.md)).

## Попробуйте сами

1. Замените окно `[1m]` на `[30s]` в запросе скорости. Изменится ли результат для постоянно растущих счётчиков?
2. Уберите `sum by (le)` и вычислите `histogram_quantile(0.95, rate(http_request_duration_seconds_bucket[1m]))`. Что вернёт запрос?
3. Чем `increase(jobs_total[2m])` отличается от разности `jobs_total - jobs_total offset 2m` и почему?

<details>
<summary>Ответы</summary>

1. По сути нет: результат тот же (отличаются лишь последние знаки числа с плавающей точкой), потому что счётчик растёт равномерно (6,67 в секунду), и средняя скорость не зависит от размера окна. Окно влияет на сглаживание и на чувствительность к всплескам; оно должно включать не менее двух опросов.
2. В данном примере результат тот же (0,75): ряд один, уже с нужной меткой `le`. При нескольких сервисах без суммирования по `le` получится ответ по каждому сервису отдельно, а не общий.
3. Разность с `offset` не учитывает сброс счётчика и в примере дала бы 30 вместо примерно 70; `increase` складывает приросты после сброса. Поэтому для счётчиков пользуются `rate` и `increase`.

</details>

## Итоги

- Выражение PromQL имеет тип: мгновенный вектор, диапазонный вектор, скаляр.
- Счётчики смотрят через `rate` или `increase`: они учитывают сбросы и дают скорость.
- `sum by (...)` складывает ряды и оставляет перечисленные метки; деление агрегатов даёт долю ошибок.
- Процентили гистограмм считает `histogram_quantile` по скоростям корзин, просуммированным по `le`.
- Запросы можно тестировать на синтетических рядах: `promtool test rules`.

**Дальше:** как показать результаты запросов на панелях и дашбордах — Grafana в [модуле 04](../04-grafana/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [02 · Prometheus](../02-prometheus/basics.ru.md)

## Источники

- [PromQL: Basics](https://prometheus.io/docs/prometheus/latest/querying/basics/)
- [PromQL: Operators](https://prometheus.io/docs/prometheus/latest/querying/operators/)
- [PromQL: Functions](https://prometheus.io/docs/prometheus/latest/querying/functions/)
- [HTTP API](https://prometheus.io/docs/prometheus/latest/querying/api/)
