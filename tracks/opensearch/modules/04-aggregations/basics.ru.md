---
title: "Агрегации: базовая теория"
lang: ru
track: opensearch
kind: module
doc: basics
slug: 04-aggregations
part: 1
tags: [aggregations, buckets, metrics, cardinality, composite-aggregation]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-11-25
---

# Агрегации: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Запрос из [модуля 03](../03-search-queries/basics.ru.md) отвечает «какие документы подходят». Аналитику нужен другой ответ: сколько продаж в каждом городе, какая средняя цена, как менялась выручка по месяцам. Это делают агрегации: они считают сводки на стороне сервера, не передавая документы. К концу модуля читатель умеет:

- считать метрики: `stats`, `cardinality`, `sum`;
- группировать документы в корзины: `terms`, `range`, `date_histogram`;
- вкладывать агрегации друг в друга и сортировать корзины по метрике;
- управлять областью действия: запрос сужает агрегации, `global` игнорирует запрос;
- замечать, что `terms` возвращает лишь верхушку, и не агрегировать по `text`.

## Модель: сводная таблица

**Агрегация (aggregation)** — вычисление над найденными документами. **Метрика (metric)** возвращает число или набор чисел (сумма, среднее). **Корзина (bucket)** — группа документов с общим признаком (город, диапазон цены, месяц); внутри корзины можно считать ещё метрики или корзины. Аналогия: сводная таблица в электронной таблице, где строки — корзины, а столбцы — метрики. В SQL это `GROUP BY` с агрегатными функциями.

```mermaid
flowchart TB
  Q[query: which documents] --> D[documents]
  D --> B1["bucket: Oslo"]
  D --> B2["bucket: Riga"]
  D --> B3["bucket: Bern"]
  B1 --> M1["metric: sum of revenue"]
  B2 --> M2["metric: sum of revenue"]
  B3 --> M3["metric: sum of revenue"]
```

## Данные для примеров

```python
from opensearchpy import helpers

client.indices.create(index="sales", body={"settings": {"number_of_shards": 1, "number_of_replicas": 0},
    "mappings": {"properties": {"city": {"type": "keyword"}, "product": {"type": "keyword"},
        "price": {"type": "double"}, "qty": {"type": "integer"}, "day": {"type": "date"},
        "tags": {"type": "keyword"}}}})
rows = [("Riga", "mug", 10, 2, "2026-01-05", ["a", "b"]), ("Riga", "lamp", 30, 1, "2026-01-20", ["a"]),
        ("Riga", "mug", 10, 5, "2026-03-02", []), ("Oslo", "mug", 12, 1, "2026-01-11", ["b"]),
        ("Oslo", "desk", 100, 1, "2026-03-15", ["c"]), ("Oslo", "lamp", 35, 2, "2026-03-16", []),
        ("Bern", "desk", 120, 1, "2026-03-30", ["a"])]
fields = ("city", "product", "price", "qty", "day", "tags")
helpers.bulk(client, [{"_index": "sales", "_id": str(i), **dict(zip(fields, row))}
                      for i, row in enumerate(rows, 1)], refresh=True)

def agg(aggs, query=None):
    body = {"size": 0, "aggs": aggs}
    if query:
        body["query"] = query
    return client.search(index="sales", body=body)["aggregations"]
```

`size: 0` отключает выдачу самих документов: нужны только сводки.

## Метрики

```python
agg({"s": {"stats": {"field": "price"}}})
# count 7, min 10.0, max 120.0, avg 45.29, sum 317.0
agg({"u": {"cardinality": {"field": "city"}}})                          # 3
agg({"p": {"percentiles": {"field": "price", "percents": [50, 95]}}})    # 50: 30.0, 95: 120.0
```

Также `avg`, `min`, `max`, `sum`, `value_count`, `extended_stats`.

## Корзины

```python
agg({"c": {"terms": {"field": "city"}}})            # Oslo 3, Riga 3, Bern 1
agg({"c": {"terms": {"field": "city", "size": 1}}}) # Oslo 3, sum_other_doc_count 4
agg({"h": {"histogram": {"field": "price", "interval": 50}}})   # 0: 5, 50: 0, 100: 2
agg({"r": {"range": {"field": "price", "ranges": [{"to": 30}, {"from": 30, "to": 100}, {"from": 100}]}}})
# *-30: 3, 30-100: 2, 100-*: 2     ("from" is included, "to" is not)
agg({"h": {"date_histogram": {"field": "day", "calendar_interval": "month", "format": "yyyy-MM"}}})
# 2026-01: 3, 2026-02: 0, 2026-03: 4
```

- `terms` по умолчанию возвращает 10 самых частых значений; остальные суммируются в `sum_other_doc_count`.
- Документ с массивом попадает в несколько корзин, поэтому сумма по корзинам может превышать число документов.

## Вложенные агрегации

```python
agg({"c": {"terms": {"field": "city", "order": {"rev": "desc"}}, "aggs": {
    "rev": {"sum": {"script": "doc['price'].value * doc['qty'].value"}},
    "top": {"terms": {"field": "product", "size": 1}}}}})
# Oslo: rev 182, top desk · Bern: rev 120, top desk · Riga: rev 100, top mug
```

## Область действия

```python
riga = {"term": {"city": "Riga"}}
agg({"a": {"avg": {"field": "price"}},
     "all": {"global": {}, "aggs": {"a": {"avg": {"field": "price"}}}}}, riga)
# a: 16.67 (Riga only)     all.a: 45.29 (ignores the query)
agg({"in_riga": {"filter": riga, "aggs": {"a": {"avg": {"field": "price"}}}}})   # 3 docs, avg 16.67
agg({"f": {"filters": {"filters": {"cheap": {"range": {"price": {"lt": 30}}}, "riga": riga}}}})
# cheap 3, riga 3
agg({"t": {"terms": {"field": "tags", "missing": "none"}}})   # a 3, b 2, none 2, c 1
agg({"m": {"missing": {"field": "tags"}}})                    # 2
```

Пустой массив считается отсутствующим значением.

## Сценарий: продажи по городам и месяцам

Скрипт загружает семь продаж в индекс `sales` и выполняет агрегации с `size: 0` (документы не возвращаются). Функция `agg` печатает только раздел `aggregations`. Для демонстрации ошибки в первый документ добавлено текстовое поле `note`, получившее динамическое отображение. Результаты получены на OpenSearch 3.10.1:

`agg.sh`:

```bash
#!/usr/bin/env bash
# Metric, bucket and nested aggregations over a small sales index.
set -u
exec 2>&1
OSURL=${OSURL:-http://localhost:19200}
J='Content-Type: application/json'
curl -s -X DELETE "$OSURL/sales" >/dev/null
curl -s -X PUT "$OSURL/sales" -H "$J" -o /dev/null -d '{"settings":{"number_of_shards":1,"number_of_replicas":0},
 "mappings":{"properties":{"city":{"type":"keyword"},"product":{"type":"keyword"},"price":{"type":"double"},
 "qty":{"type":"integer"},"day":{"type":"date"},"tags":{"type":"keyword"}}}}'
curl -s -X POST "$OSURL/_bulk?refresh=true" -H 'Content-Type: application/x-ndjson' -o /dev/null --data-binary '{"index":{"_index":"sales"}}
{"city":"Riga","product":"mug","price":10,"qty":2,"day":"2026-01-05","tags":["a","b"],"note":"fast delivery"}
{"index":{"_index":"sales"}}
{"city":"Riga","product":"lamp","price":30,"qty":1,"day":"2026-01-20","tags":["a"]}
{"index":{"_index":"sales"}}
{"city":"Riga","product":"mug","price":10,"qty":5,"day":"2026-03-02","tags":[]}
{"index":{"_index":"sales"}}
{"city":"Oslo","product":"mug","price":12,"qty":1,"day":"2026-01-11","tags":["b"]}
{"index":{"_index":"sales"}}
{"city":"Oslo","product":"desk","price":100,"qty":1,"day":"2026-03-15","tags":["c"]}
{"index":{"_index":"sales"}}
{"city":"Oslo","product":"lamp","price":35,"qty":2,"day":"2026-03-16","tags":[]}
{"index":{"_index":"sales"}}
{"city":"Bern","product":"desk","price":120,"qty":1,"day":"2026-03-30","tags":["a"]}
'
# agg <title> <aggs JSON> [query JSON]: only the aggregations part of the answer
agg() {
  echo "--- $1"
  curl -s "$OSURL/sales/_search?filter_path=aggregations" -H "$J" -d "{\"size\":0,\"aggs\":$2${3:+,\"query\":$3}}"; echo
}
agg "stats on price"          '{"s":{"stats":{"field":"price"}}}'
agg "distinct cities"         '{"u":{"cardinality":{"field":"city"}}}'
agg "terms on city"           '{"c":{"terms":{"field":"city"}}}'
agg "terms, size 1"           '{"c":{"terms":{"field":"city","size":1}}}'
agg "range buckets on price"  '{"r":{"range":{"field":"price","ranges":[{"to":30},{"from":30,"to":100},{"from":100}]}}}'
agg "date_histogram by month" '{"h":{"date_histogram":{"field":"day","calendar_interval":"month","format":"yyyy-MM"}}}'
agg "revenue per city, top product" '{"c":{"terms":{"field":"city","order":{"rev":"desc"}},"aggs":{"rev":{"sum":{"script":"doc[\"price\"].value * doc[\"qty\"].value"}},"top":{"terms":{"field":"product","size":1}}}}}'
agg "query narrows the aggregation, global ignores it" '{"a":{"avg":{"field":"price"}},"all":{"global":{},"aggs":{"a":{"avg":{"field":"price"}}}}}' '{"term":{"city":"Riga"}}'
agg "terms on tags, missing" '{"t":{"terms":{"field":"tags","missing":"none"}}}'
echo "--- aggregating a dynamically mapped text field"
for f in note note.keyword; do
  echo -n "terms on $f: "
  curl -s -o /dev/null -w 'HTTP %{http_code}\n' "$OSURL/sales/_search" -H "$J" -d "{\"size\":0,\"aggs\":{\"x\":{\"terms\":{\"field\":\"$f\"}}}}"
done
curl -s -X DELETE "$OSURL/sales" >/dev/null
```

```text
--- stats on price
{"aggregations":{"s":{"count":7,"min":10.0,"max":120.0,"avg":45.285714285714285,"sum":317.0}}}
--- distinct cities
{"aggregations":{"u":{"value":3}}}
--- terms on city
{"aggregations":{"c":{"doc_count_error_upper_bound":0,"sum_other_doc_count":0,"buckets":[{"key":"Oslo","doc_count":3},{"key":"Riga","doc_count":3},{"key":"Bern","doc_count":1}]}}}
--- terms, size 1
{"aggregations":{"c":{"doc_count_error_upper_bound":0,"sum_other_doc_count":4,"buckets":[{"key":"Oslo","doc_count":3}]}}}
--- range buckets on price
{"aggregations":{"r":{"buckets":[{"key":"*-30.0","to":30.0,"doc_count":3},{"key":"30.0-100.0","from":30.0,"to":100.0,"doc_count":2},{"key":"100.0-*","from":100.0,"doc_count":2}]}}}
--- date_histogram by month
{"aggregations":{"h":{"buckets":[{"key_as_string":"2026-01","key":1767225600000,"doc_count":3},{"key_as_string":"2026-02","key":1769904000000,"doc_count":0},{"key_as_string":"2026-03","key":1772323200000,"doc_count":4}]}}}
--- revenue per city, top product
{"aggregations":{"c":{"doc_count_error_upper_bound":0,"sum_other_doc_count":0,"buckets":[{"key":"Oslo","doc_count":3,"rev":{"value":182.0},"top":{"doc_count_error_upper_bound":0,"sum_other_doc_count":2,"buckets":[{"key":"desk","doc_count":1}]}},{"key":"Bern","doc_count":1,"rev":{"value":120.0},"top":{"doc_count_error_upper_bound":0,"sum_other_doc_count":0,"buckets":[{"key":"desk","doc_count":1}]}},{"key":"Riga","doc_count":3,"rev":{"value":100.0},"top":{"doc_count_error_upper_bound":0,"sum_other_doc_count":1,"buckets":[{"key":"mug","doc_count":2}]}}]}}}
--- query narrows the aggregation, global ignores it
{"aggregations":{"all":{"doc_count":7,"a":{"value":45.285714285714285}},"a":{"value":16.666666666666668}}}
--- terms on tags, missing
{"aggregations":{"t":{"doc_count_error_upper_bound":0,"sum_other_doc_count":0,"buckets":[{"key":"a","doc_count":3},{"key":"b","doc_count":2},{"key":"none","doc_count":2},{"key":"c","doc_count":1}]}}}
--- aggregating a dynamically mapped text field
terms on note: HTTP 400
terms on note.keyword: HTTP 200
```

### Разбор

- `stats` одним запросом вернул `count` 7, `min` 10, `max` 120, `avg` ≈ 45.29 и `sum` 317; `cardinality` — 3 различных города (приблизительный подсчёт, на малых объёмах точный).
- `terms` по `city` вернул корзины Oslo 3, Riga 3, Bern 1. При `size: 1` осталась одна корзина, а `sum_other_doc_count = 4` показывает, сколько документов не попало в выдачу: `terms` возвращает не все значения.
- В `range` значение `from` входит в корзину, `to` — нет: цена 30 попала в «30–100», поэтому корзины дали 3, 2 и 2.
- `date_histogram` по месяцам создал и пустую корзину `2026-02` с `doc_count: 0`: для графика нужны непрерывные интервалы.
- Вложенные агрегации: внутри каждого города выручка `rev` (`price × qty` скриптом), корзины упорядочены по ней (Oslo 182, Bern 120, Riga 100), а `top` показывает самый частый товар города.
- Запрос `city = Riga` сузил агрегацию: среднее 16.67, а `global` проигнорировал запрос и дал 45.29 по всем 7 документам.
- Сумма корзин по `tags` — 8 при 7 документах: документ с двумя тегами попал в две корзины; `missing: none` собрал документы без тега (пустой массив считается отсутствием значения).
- Агрегация по `text`-полю `note` — `HTTP 400`, по `note.keyword` — `200`.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| сводка по большим данным, фасеты в каталоге | агрегации OpenSearch | выгрузка документов и расчёт в приложении |
| число уникальных значений | `cardinality` (приблизительно) | `terms` с большим `size` |
| график по времени | `date_histogram` | `terms` по строке с датой |
| точные финансовые итоги | реляционная база (`GROUP BY`) | агрегации: `cardinality` и `terms` приблизительны на больших объёмах |
| сколько документов с каждым значением | `terms` на `keyword` | `terms` на `text` |

Сравнение с аналогами: в [PostgreSQL](../../../postgresql/overview.ru.md) то же делает `GROUP BY` с точными итогами и транзакционной согласованностью, а OpenSearch быстрее на больших объёмах и умеет фасеты вместе с полнотекстовым запросом; для аналитики на миллиардах строк создан [ClickHouse](../../../clickhouse/overview.ru.md).

## Попробуйте сами

1. Посчитайте `sum` по `qty`. Какое значение получится?
2. Выполните `terms` по `city` с `size: 2`. Чему равен `sum_other_doc_count`?
3. Почему в `terms` по `tags` сумма `doc_count` больше числа документов?

<details>
<summary>Ответы</summary>

1. 13: 2 + 1 + 5 + 1 + 1 + 2 + 1.
2. 1: в выдачу попали Oslo и Riga (по 3 документа), а Bern с одним документом остался за пределами.
3. Документ с массивом тегов `["a", "b"]` попадает сразу в две корзины; в сценарии сумма равна 8 при 7 документах (в том числе 2 документа без тегов в корзине `none`).

</details>

## Частые ошибки новичков

- Агрегация по `text`: ошибка 400; нужно `keyword`-поле.
- Считать, что `terms` вернул все значения.
- Ожидать, что `post_filter` сузит агрегации (он применяется после них).

## Итоги

- Агрегации считают сводки на сервере; `size: 0` отключает выдачу документов.
- Метрики (`stats`, `sum`, `cardinality`) дают числа, корзины (`terms`, `range`, `date_histogram`) группируют; корзины вкладываются друг в друга.
- `terms` возвращает верхушку (`size`, по умолчанию 10): остаток виден в `sum_other_doc_count`.
- Запрос сужает агрегации, `global` его игнорирует; документ с массивом попадает в несколько корзин.
- Агрегировать можно по `keyword`, числам и датам, но не по `text`.

**Дальше:** все примеры работали на семи документах. Как записывать миллионы документов быстро и безопасно — в [модуле 05](../05-indexing-at-scale/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [03 · Поисковые запросы](../03-search-queries/basics.ru.md)

## Источники

- [Aggregations](https://docs.opensearch.org/latest/aggregations/)
- [Terms aggregation](https://docs.opensearch.org/latest/aggregations/bucket/terms/)
- [Date histogram](https://docs.opensearch.org/latest/aggregations/bucket/date-histogram/)
