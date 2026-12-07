---
title: "Упражнения: Аналитика логов"
lang: ru
track: opensearch
kind: recipe
doc: exercises
slug: log-analytics
part: 2
tags: [opensearch, log-analytics, data-stream, index-state-management, observability]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-12-07
---

# Упражнения: Аналитика логов

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Ошибки по сервисам

**Задача:** посчитайте события уровня `error` по сервисам.

**Ожидаемый результат:** `billing` присутствует.

<details><summary>Подсказка</summary>

фильтр и `terms`.

</details>

<details><summary>Решение</summary>

```python
r = client.search(index="logs-app", body={"size": 0, "query": {"term": {"level": "error"}},
                                          "aggs": {"s": {"terms": {"field": "service", "order": {"_key": "asc"}}}}})
print([(b["key"], b["doc_count"]) for b in r["aggregations"]["s"]["buckets"]])
```

```text
[('billing', 1), ('catalog', 10), ('orders', 10)]
```

</details>

## 2. Медленные запросы

**Задача:** найдите число событий медленнее 500 мс.

**Ожидаемый результат:** `20`.

<details><summary>Подсказка</summary>

`count` с `range`.

</details>

<details><summary>Решение</summary>

```python
print(client.count(index="logs-app", body={"query": {"range": {"ms": {"gt": 500}}}})["count"])
```

```text
20
```

</details>

## 3. Проверка конвейера

**Задача:** через simulate проверьте строку со статусом 200.

**Ожидаемый результат:** `info 200`.

<details><summary>Подсказка</summary>

`_ingest/pipeline/app-logs/_simulate`.

</details>

<details><summary>Решение</summary>

```python
r = client.ingest.simulate(id="app-logs", body={"docs": [{"_source": {"line": "2026-12-07T12:00:00Z catalog 200 7 /api/items"}}]})
source = r["docs"][0]["doc"]["_source"]
print(source["level"], source["status"])
```

```text
info 200
```

</details>
