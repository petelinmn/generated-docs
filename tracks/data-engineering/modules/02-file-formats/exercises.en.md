---
title: "Exercises: File formats"
lang: en
track: data-engineering
kind: module
doc: exercises
slug: 02-file-formats
part: 1
tags: [data-engineering, file-formats, parquet, avro, schema-evolution, compression]
versions: "Python 3.13; pyarrow 27; fastavro 1.15"
status: draft
updated: 2026-12-30
---

# Exercises: File formats

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 One column

**Task:** read only `total` from Parquet and sum it.

**Expected result:** a number; other columns are not read.

<details><summary>Hint</summary>

The `columns` parameter.

</details>

<details><summary>Solution</summary>

```python
import pyarrow.compute as pc
table = pq.read_table("orders.parquet", columns=["total"])
print(pc.sum(table["total"]).as_py())
```

</details>

## 2. 🟡 Skipping groups

**Task:** find which groups can contain `id = 60000`.

**Expected result:** `[2]`.

<details><summary>Hint</summary>

`statistics.min` and `max`.

</details>

<details><summary>Solution</summary>

```python
meta = pq.ParquetFile("orders.parquet").metadata
print([i for i in range(meta.num_row_groups)
       if meta.row_group(i).column(0).statistics.min <= 60000 <= meta.row_group(i).column(0).statistics.max])
```

</details>

## 3. 🔴 A new Avro field

**Task:** read the old file with a schema having a `coupon` field defaulting to `""`.

**Expected result:** old records have an empty string.

<details><summary>Hint</summary>

The second argument of `reader`.

</details>

<details><summary>Solution</summary>

```python
new_schema = parse_schema({"type": "record", "name": "Order", "fields": [
    {"name": "id", "type": "long"}, {"name": "city", "type": "string"}, {"name": "total", "type": "double"},
    {"name": "coupon", "type": "string", "default": ""}]})
with open("orders.avro", "rb") as f:
    print(next(iter(reader(f, new_schema))))
```

</details>
