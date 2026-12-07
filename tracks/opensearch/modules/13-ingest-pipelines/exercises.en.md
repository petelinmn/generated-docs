---
title: "Exercises: Ingest pipelines"
lang: en
track: opensearch
kind: module
doc: exercises
slug: 13-ingest-pipelines
part: 3
tags: [opensearch, ingest-pipeline, data-prepper, etl]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2026-12-07
---

# Exercises: Ingest pipelines

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Remove a secret

**Task:** remove the `password` field with simulate.

**Expected result:** only `user`.

<details><summary>Hint</summary>

the `remove` processor.

</details>

<details><summary>Solution</summary>

```python
r = client.ingest.simulate(body={"pipeline": {"processors": [{"remove": {"field": "password"}}]},
                                 "docs": [{"_source": {"user": "ann", "password": "x"}}]})
print(r["docs"][0]["doc"]["_source"])
```

```text
{'user': 'ann'}
```

</details>

## 2. Masking

**Task:** mask all but the last four card digits with `gsub`.

**Expected result:** `************1111`.

<details><summary>Hint</summary>

a lookahead.

</details>

<details><summary>Solution</summary>

```python
r = client.ingest.simulate(body={"pipeline": {"processors": [
    {"gsub": {"field": "card", "pattern": "\\d(?=\\d{4})", "replacement": "*"}}]},
    "docs": [{"_source": {"card": "4111111111111111"}}]})
print(r["docs"][0]["doc"]["_source"]["card"])
```

```text
************1111
```

</details>

## 3. Recompute old documents

**Task:** add a field to existing documents with `_update_by_query` and a pipeline.

**Expected result:** `1 True`.

<details><summary>Hint</summary>

the `pipeline` parameter.

</details>

<details><summary>Solution</summary>

```python
client.index(index="old", body={"n": 1}, refresh=True)
client.ingest.put_pipeline(id="mark", body={"processors": [{"set": {"field": "migrated", "value": True}}]})
r = client.update_by_query(index="old", params={"pipeline": "mark", "refresh": "true"})
print(r["updated"], client.search(index="old")["hits"]["hits"][0]["_source"]["migrated"])
```

```text
1 True
```

</details>
