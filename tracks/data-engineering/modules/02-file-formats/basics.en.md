---
title: "File formats: basics"
lang: en
track: data-engineering
kind: module
doc: basics
slug: 02-file-formats
part: 1
tags: [data-engineering, file-formats, parquet, avro, schema-evolution, compression]
versions: "Python 3.13; pyarrow 27; fastavro 1.15"
status: draft
updated: 2026-12-30
---

# File formats: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-data-pipelines/overview.en.md) · **Time:** ~3 h

## What this module is about

The Tea Shop's raw layer grows: an export of orders every day. The [previous module](../01-data-pipelines/basics.en.md) said raw data must be kept; now the question is in what form. The storage bill, the speed of recomputation and whether the postcode `01234` turns into the number `1234` depend on it.

By the end you can choose a format for a task and explain how row storage differs from columnar.

## The model

A row format is a stack of questionnaires: to learn everything about one person you take one sheet, and to compute the average age you leaf through all of them. A columnar one is a card file where all ages lie separately and all cities separately.

```mermaid
flowchart TB
  subgraph row["row layout: CSV, JSON Lines, Avro"]
    R["id1 city1 total1 | id2 city2 total2"]
  end
  subgraph col["column layout: Parquet, ORC"]
    C["id1 id2 | city1 city2 | total1 total2"]
  end
```

## Key concepts

**Serialization** turns values in memory into the bytes of a file or message and back.

**A schema** is a description of fields and their types.

**A self-describing format** keeps the schema in the file itself.

**CSV** is rows with delimiters. Everything is text; quotes, line breaks and delimiters inside values are an eternal source of errors.

**JSON Lines** is one JSON object per line. It has nesting and distinguishes numbers from strings, but field names repeat in every line, and there are no dates or exact decimals.

**Avro** is a binary row format with a schema. Common in event streams.

**Parquet** is a binary columnar format. A file is divided into **row groups**, inside each values lie by column, and statistics are kept for them: minimum, maximum, number of nulls.

**Compression** — zstd, snappy, gzip: less space at the cost of CPU.

## The same data, four formats

A hundred thousand orders written in four ways.

```python
import csv, json, os, tempfile
import pyarrow as pa
import pyarrow.parquet as pq
from fastavro import parse_schema, reader, writer

n = 100_000
cities = ["Riga", "Tartu", "Vilnius"]
rows = [{"id": i, "city": cities[i % 3], "total": (i * 37 % 5000) / 100} for i in range(n)]
os.chdir(tempfile.mkdtemp())

with open("orders.csv", "w", newline="") as f:
    w = csv.DictWriter(f, ["id", "city", "total"]); w.writeheader(); w.writerows(rows)
with open("orders.jsonl", "w") as f:
    f.writelines(json.dumps(r) + "\n" for r in rows)
schema = parse_schema({"type": "record", "name": "Order", "fields": [
    {"name": "id", "type": "long"}, {"name": "city", "type": "string"}, {"name": "total", "type": "double"}]})
with open("orders.avro", "wb") as f:
    writer(f, schema, rows, codec="deflate")
pq.write_table(pa.Table.from_pylist(rows), "orders.parquet", compression="zstd", row_group_size=25_000)

for name in ["orders.csv", "orders.jsonl", "orders.avro", "orders.parquet"]:
    print(f"{name:15} {os.path.getsize(name) / 1024:7.0f} KB")

meta = pq.ParquetFile("orders.parquet").metadata
print("row groups:", meta.num_row_groups)
for i in range(meta.num_row_groups):
    s = meta.row_group(i).column(0).statistics
    print(f"  group {i}: id from {s.min} to {s.max}")

with open("orders.csv") as f:
    print("CSV value type:", type(next(csv.DictReader(f))["total"]).__name__)
print("Parquet column types:", [str(t) for t in pq.read_schema("orders.parquet").types])
```

```text
orders.csv         1848 KB
orders.jsonl       4680 KB
orders.avro         609 KB
orders.parquet      384 KB
row groups: 4
  group 0: id from 0 to 24999
  group 1: id from 25000 to 49999
  group 2: id from 50000 to 74999
  group 3: id from 75000 to 99999
CSV value type: str
Parquet column types: ['int64', 'string', 'double']
```

Reading it:

- JSON Lines is the largest: the names `id`, `city`, `total` are repeated a hundred thousand times.
- CSV is smaller but uncompressed and without types.
- Avro and Parquet are several times more compact: binary values and compression.
- Parquet is split into four groups, and the bounds of `id` are known in each. A query `id = 80000` needs only the last group.
- From CSV the total came back as `str`: the type has to be guessed or given at reading.

The size comparison is not equal: compression was not switched on for the text files. A gzipped CSV also shrinks a lot but still has no types and does not let you read one column.

## Why columnar is faster for analysis

The query `SELECT city, sum(total) FROM orders GROUP BY city` uses two columns out of many. From Parquet only they are read (projection pushdown), and groups not matching a `WHERE` condition are skipped using statistics (predicate pushdown). Same-typed values side by side also compress better.

The flip side: one row cannot be appended to Parquet — a file is written whole. So a stream of single events is accumulated first.

## When to use what

| Task | Format | Why not another |
|---|---|---|
| exchange with people, Excel | CSV | they cannot open binary |
| API responses, logs | JSON Lines | nesting, appending |
| events in a queue | Avro, Protobuf | compact, schema, evolution |
| analytics, a data lake | Parquet | reading columns |
| changing data | a database or a [table format](../09-data-lake-and-lakehouse/overview.en.md) | files are not edited |

## CSV traps

| What | What happens |
|---|---|
| `01234` | read as a number, the leading zero is lost |
| `1,5` and `1.5` | depends on locale |
| an empty string | null or an empty string? |
| a line break inside a value | there are more "rows" |
| encoding | non-Latin text turns into garbage |

## Try it yourself

<details>
<summary>Remove <code>compression="zstd"</code> from Parquet.</summary>

The file gets larger. Columnar layout and dictionary encoding still beat CSV.

</details>

<details>
<summary>Shuffle the rows before writing.</summary>

The bounds of `id` in each group cover almost the whole range, and there is nothing left to skip.

</details>

<details>
<summary>Set <code>row_group_size=100</code>.</summary>

There are 1000 groups: metadata inflates the file and reading slows down.

</details>

## Beginner mistakes

- ❌ CSV as a long-term storage format.
- ❌ Reading a whole Parquet file for two columns.
- ❌ Many tiny files.
- ❌ Not giving types when reading CSV.
- ❌ Keeping money in `double`.

## Summary

- Row formats for transfer, columnar for analysis.
- A schema removes type guessing.
- Row order affects group skipping.
- Parquet is not edited, it is rewritten.

**Next:** how to lay data out into tables to answer business questions — [module 03](../03-data-warehouse-modeling/overview.en.md). Schema changes are in [advanced theory](advanced.en.md).

## Related materials

- [PostgreSQL](../../../postgresql/overview.en.md)

## Sources

- [Apache Parquet: File format](https://parquet.apache.org/docs/file-format/)
- [Apache Avro: Specification](https://avro.apache.org/docs/current/specification/)
- [PyArrow: Reading and writing Parquet](https://arrow.apache.org/docs/python/parquet.html)
