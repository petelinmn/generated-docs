---
title: "Упражнения: Производительность"
lang: ru
track: opensearch
kind: module
doc: exercises
slug: 10-performance
part: 3
tags: [opensearch, performance, query-profiling, caching, pagination]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2026-12-07
---

# Упражнения: Производительность

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Только идентификаторы

**Задача:** верните три `_id` ошибок без `_source`.

**Ожидаемый результат:** три строки.

<details><summary>Подсказка</summary>

`_source: False`.

</details>

<details><summary>Решение</summary>

```python
r = client.search(index="events", body={"size": 3, "_source": False, "sort": [{"ms": "asc"}, {"user": "asc"}],
                                        "query": {"bool": {"filter": [{"term": {"status": "error"}}]}}})
print([h["_id"] for h in r["hits"]["hits"]])
```

```text
['0', '4500', '9000']
```

</details>

## 2. Точный счёт

**Задача:** получите точное число ошибок через count API.

**Ожидаемый результат:** `2000`.

<details><summary>Подсказка</summary>

`client.count`.

</details>

<details><summary>Решение</summary>

```python
print(client.count(index="events", body={"query": {"term": {"status": "error"}}})["count"])
```

```text
2000
```

</details>

## 3. Composite

**Задача:** пролистайте всех пользователей порциями по 200.

**Ожидаемый результат:** `500`.

<details><summary>Подсказка</summary>

`after_key`.

</details>

<details><summary>Решение</summary>

```python
after, total = None, 0
while True:
    comp = {"size": 200, "sources": [{"user": {"terms": {"field": "user"}}}]}
    if after:
        comp["after"] = after
    agg = client.search(index="events", body={"size": 0, "aggs": {"u": {"composite": comp}}})["aggregations"]["u"]
    if not agg["buckets"]:
        break
    total += len(agg["buckets"])
    after = agg["after_key"]
print(total)
```

```text
500
```

</details>
