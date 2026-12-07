---
title: "Exercises: Performance"
lang: en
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

# Exercises: Performance

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Ids only

**Task:** return three error `_id`s without `_source`.

**Expected result:** three strings.

<details><summary>Hint</summary>

`_source: False`.

</details>

<details><summary>Solution</summary>

```python
r = client.search(index="events", body={"size": 3, "_source": False, "sort": [{"ms": "asc"}, {"user": "asc"}],
                                        "query": {"bool": {"filter": [{"term": {"status": "error"}}]}}})
print([h["_id"] for h in r["hits"]["hits"]])
```

```text
['0', '4500', '9000']
```

</details>

## 2. An exact count

**Task:** get the exact number of errors with the count API.

**Expected result:** `2000`.

<details><summary>Hint</summary>

`client.count`.

</details>

<details><summary>Solution</summary>

```python
print(client.count(index="events", body={"query": {"term": {"status": "error"}}})["count"])
```

```text
2000
```

</details>

## 3. Composite

**Task:** page through all users in batches of 200.

**Expected result:** `500`.

<details><summary>Hint</summary>

`after_key`.

</details>

<details><summary>Solution</summary>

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
