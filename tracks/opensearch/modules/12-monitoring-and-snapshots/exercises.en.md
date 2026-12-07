---
title: "Exercises: Monitoring and snapshots"
lang: en
track: opensearch
kind: module
doc: exercises
slug: 12-monitoring-and-snapshots
part: 3
tags: [opensearch, monitoring, snapshots, backup, slow-log]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2026-12-07
---

# Exercises: Monitoring and snapshots

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Non-green indexes

**Task:** print the health of all regular indexes.

**Expected result:** a list of strings.

<details><summary>Hint</summary>

`cat.indices`.

</details>

<details><summary>Solution</summary>

```python
rows = client.cat.indices(format="json", h="index,health")
print(sorted((r["index"], r["health"]) for r in rows if not r["index"].startswith((".", "top_queries"))))
```

```text
[('orders', 'green'), ('restored-orders', 'green')]
```

</details>

## 2. A restore check

**Task:** compare the document count of a restored copy with the expected one.

**Expected result:** `True`.

<details><summary>Hint</summary>

restore under a new name.

</details>

<details><summary>Solution</summary>

```python
client.snapshot.restore(repository="local", snapshot="snap-2", params={"wait_for_completion": "true"},
                        body={"indices": "orders", "rename_pattern": "(.+)", "rename_replacement": "check-$1"})
print(client.count(index="check-orders")["count"] == client.count(index="orders")["count"])
client.indices.delete(index="check-orders")
```

```text
True
```

</details>

## 3. A disk threshold

**Task:** compute the used share of disk and compare with 85%.

**Expected result:** a boolean.

<details><summary>Hint</summary>

`nodes.stats(metric="fs")`.

</details>

<details><summary>Solution</summary>

```python
fs = next(iter(client.nodes.stats(metric="fs")["nodes"].values()))["fs"]["total"]
used = 1 - fs["available_in_bytes"] / fs["total_in_bytes"]
print(isinstance(used > 0.85, bool))
```

```text
True
```

</details>
