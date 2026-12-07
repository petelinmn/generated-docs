---
title: "Exercises: OpenSearch Dashboards"
lang: en
track: opensearch
kind: library
doc: exercises
slug: opensearch-dashboards
part: 2
tags: [opensearch, opensearch-dashboards, visualization, dev-tools, saved-objects]
versions: "OpenSearch Dashboards 3.10.0; OpenSearch 3.10.1"
status: draft
updated: 2026-12-07
---

# Exercises: OpenSearch Dashboards

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Listing objects

**Task:** print the titles of all index patterns.

**Expected result:** `['web-*']`.

<details><summary>Hint</summary>

`_find?type=index-pattern`.

</details>

<details><summary>Solution</summary>

```python
found = json.loads(call("GET", "/api/saved_objects/_find?type=index-pattern"))
print([item["attributes"]["title"] for item in found["saved_objects"]])
```

```text
['web-*']
```

</details>

## 2. The console proxy

**Task:** get cluster health through the proxy, only the `status` field.

**Expected result:** `green` or `yellow`.

<details><summary>Hint</summary>

`filter_path` encoded into the path.

</details>

<details><summary>Solution</summary>

```python
raw = call("POST", "/api/console/proxy?path=_cluster%2Fhealth%3Ffilter_path%3Dstatus&method=GET")
print(raw)
```

```text
{"status":"yellow"}
```

</details>

## 3. Deleting

**Task:** delete the `errors` saved search and show none remain.

**Expected result:** `0`.

<details><summary>Hint</summary>

`DELETE /api/saved_objects/search/errors`.

</details>

<details><summary>Solution</summary>

```python
call("DELETE", "/api/saved_objects/search/errors")
print(json.loads(call("GET", "/api/saved_objects/_find?type=search"))["total"])
```

```text
0
```

</details>
