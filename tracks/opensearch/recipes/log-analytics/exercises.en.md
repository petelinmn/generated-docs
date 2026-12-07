---
title: "Exercises: Log analytics"
lang: en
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

# Exercises: Log analytics

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Errors per service

**Task:** count `error` events per service.

**Expected result:** `billing` is present.

<details><summary>Hint</summary>

a filter and `terms`.

</details>

<details><summary>Solution</summary>

```python
r = client.search(index="logs-app", body={"size": 0, "query": {"term": {"level": "error"}},
                                          "aggs": {"s": {"terms": {"field": "service", "order": {"_key": "asc"}}}}})
print([(b["key"], b["doc_count"]) for b in r["aggregations"]["s"]["buckets"]])
```

```text
[('billing', 1), ('catalog', 10), ('orders', 10)]
```

</details>

## 2. Slow requests

**Task:** count events slower than 500 ms.

**Expected result:** `20`.

<details><summary>Hint</summary>

`count` with `range`.

</details>

<details><summary>Solution</summary>

```python
print(client.count(index="logs-app", body={"query": {"range": {"ms": {"gt": 500}}}})["count"])
```

```text
20
```

</details>

## 3. Testing the pipeline

**Task:** simulate a line with status 200.

**Expected result:** `info 200`.

<details><summary>Hint</summary>

`_ingest/pipeline/app-logs/_simulate`.

</details>

<details><summary>Solution</summary>

```python
r = client.ingest.simulate(id="app-logs", body={"docs": [{"_source": {"line": "2026-12-07T12:00:00Z catalog 200 7 /api/items"}}]})
source = r["docs"][0]["doc"]["_source"]
print(source["level"], source["status"])
```

```text
info 200
```

</details>
