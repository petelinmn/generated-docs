---
title: "Columnar storage: advanced"
lang: en
track: databases-internals
kind: module
doc: advanced
slug: 10-columnar-storage
part: 2
tags: [columnar-storage, row-store, column-store, compression, run-length-encoding, dictionary-encoding, late-materialization, olap, oltp, delta-encoding]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Columnar storage: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Compression: the strength of the column layout

A column consists of values of one type, often similar to one another, and so it compresses much better than a row. Classic encodings:

- **Run-length encoding** (RLE): consecutive equal values are replaced by a pair "value, repeat count".
- **Dictionary encoding**: distinct values are collected into a dictionary and the column stores short numbers.
- **Delta encoding**: the first value is stored along with differences of neighbors — they are small and pack into a few bits.

```python
import math, zlib, struct, random

def rle(values):
    out = []
    for v in values:
        if out and out[-1][0] == v:
            out[-1][1] += 1
        else:
            out.append([v, 1])
    return out

def dictionary(values):
    d = sorted(set(values)); index = {v: i for i, v in enumerate(d)}
    bits = max(1, math.ceil(math.log2(len(d))))
    return d, [index[v] for v in values], bits

def delta(values):
    ds = [values[0]] + [b - a for a, b in zip(values, values[1:])]
    bits = max(1, max(abs(x) for x in ds[1:]).bit_length() + 1)         # +1 sign bit
    return ds, bits

def raw_bytes(values, fmt="q"):
    return struct.pack(f"<{len(values)}{fmt}", *values)
```

How they work on small data:

```python
# (functions from above)
vals = ["a", "a", "a", "b", "b", "c", "a", "a"]
runs = rle(vals)
print(runs)
print("decoded:", [v for v, n in runs for _ in range(n)] == vals)
d_, codes, bits = dictionary(["NL", "DE", "NL", "FR", "DE"])
print(d_, codes, "bits per code:", bits)
print(delta([100, 102, 103, 103, 107]))
```

```text
[['a', 3], ['b', 2], ['c', 1], ['a', 2]]
decoded: True
['DE', 'FR', 'NL'] [2, 0, 2, 1, 0] bits per code: 2
([100, 2, 1, 0, 4], 4)
```

And now on 100,000 values, compared with plain `zlib` over the "raw" column (the sizes of the encoded variants are estimates by the formulas in the code, not ready files):

```python
# (functions from above)
random.seed(7)
N = 100_000
status = sorted(random.choice(["new", "paid", "shipped", "returned"]) for _ in range(N))   # sorted, 4 values
country = [random.choice(["NL", "DE", "FR", "US", "GB", "PL", "SE", "ES"]) for _ in range(N)]   # unsorted, 8 values
ts = [1_700_000_000 + i * 2 + random.randint(0, 1) for i in range(N)]                    # increasing timestamps

raw_s = "".join(s.ljust(8) for s in status).encode()                  # fixed-width text, 8 bytes per value
print("status  raw:", len(raw_s), " rle:", len(rle(status)) * 12, " dictionary:", N * dictionary(status)[2] // 8 + 40, " zlib(raw):", len(zlib.compress(raw_s)))
raw_c = "".join(s.ljust(8) for s in country).encode()
dc = dictionary(country)
print("country raw:", len(raw_c), " rle:", len(rle(country)) * 12, " dictionary:", N * dc[2] // 8 + 50, " zlib(raw):", len(zlib.compress(raw_c)))
ds, bits = delta(ts)
print("ts      raw:", N * 8, " delta+bitpack:", N * bits // 8 + 8, f"({bits} bits per value)", " zlib(raw):", len(zlib.compress(raw_bytes(ts))))
print("rle runs in status:", len(rle(status)), " in country:", len(rle(country)))
```

```text
status  raw: 800000  rle: 48  dictionary: 25040  zlib(raw): 4323
country raw: 800000  rle: 1050072  dictionary: 37550  zlib(raw): 65637
ts      raw: 800000  delta+bitpack: 37508 (3 bits per value)  zlib(raw): 151716
rle runs in status: 4  in country: 87506
```

- **`status`** (4 values, the column is **sorted**): RLE gave only 4 runs, ≈ 48 bytes against 800,000. A sorted column compresses by more than 16,000 times.
- **`country`** (8 values, **not sorted**): RLE turned out **worse** than raw data (1,050,072 bytes, 87,506 runs): the runs are short. A dictionary with 3-bit codes gives 37,550 bytes — 21 times less than raw.
- **`ts`** (increasing timestamps): differences take 3 bits instead of 64, ≈ 37,508 bytes instead of 800,000.

The conclusion: the choice of encoding depends on the data, and row order affects compression. That is why column databases let you choose a sort key: sorting by a low-cardinality column turns it into a few long runs. A nice property of encoded data: many operations work without decompression (for example a filter by dictionary code compares numbers, not strings).

## Late materialization

The query `SELECT sum(price * qty) WHERE country = 'NL'` touches three columns. One can assemble rows at once (early materialization) or filter by one column and fetch the others only for matching positions (late materialization):

```python
import random
random.seed(1)
N = 200_000
country = [random.choice(["NL", "DE", "FR", "US", "GB", "PL", "SE", "ES"]) for _ in range(N)]
price = [random.randint(1, 100) for _ in range(N)]
qty = [random.randint(1, 5) for _ in range(N)]

# SELECT sum(price * qty) WHERE country = 'NL'
# early materialization: build whole rows first, then filter (touches every column of every row)
touched_early = 0
total_early = 0
for i in range(N):
    row = (country[i], price[i], qty[i]); touched_early += 3
    if row[0] == "NL":
        total_early += row[1] * row[2]

# late materialization: filter one column into a selection vector, fetch the others only for the survivors
sel = [i for i, c in enumerate(country) if c == "NL"]; touched_late = N
total_late = sum(price[i] * qty[i] for i in sel); touched_late += 2 * len(sel)
assert total_early == total_late
print("matching rows:", len(sel), " values read, early:", touched_early, " late:", touched_late)
```

```python
import random
random.seed(1)
N = 200_000
country = [random.choice(["NL", "DE", "FR", "US", "GB", "PL", "SE", "ES"]) for _ in range(N)]
price = [random.randint(1, 100) for _ in range(N)]
qty = [random.randint(1, 5) for _ in range(N)]

# SELECT sum(price * qty) WHERE country = 'NL'
# early materialization: build whole rows first, then filter (touches every column of every row)
touched_early = 0
total_early = 0
for i in range(N):
    row = (country[i], price[i], qty[i]); touched_early += 3
    if row[0] == "NL":
        total_early += row[1] * row[2]

# late materialization: filter one column into a selection vector, fetch the others only for the survivors
sel = [i for i, c in enumerate(country) if c == "NL"]; touched_late = N
total_late = sum(price[i] * qty[i] for i in sel); touched_late += 2 * len(sel)
assert total_early == total_late
print("matching rows:", len(sel), " values read, early:", touched_early, " late:", touched_late)
```

```text
matching rows: 24919  values read, early: 600000  late: 249838
```

24,919 rows of 200,000 matched. The early variant read 600,000 values (3 × 200,000), the late one 249,838: the whole `country` and two values for each matching position. The result of a filter is stored as a **selection vector** — a list of row numbers; subsequent operators work with this list. The more selective the condition, the bigger the saving.

## Vectorized execution

Columns are convenient to process in **batches**: an operator receives an array of a thousand values and applies a simple loop to it ([module 05](../05-query-execution/advanced.en.md)). This reduces function call overhead and lets the CPU use SIMD instructions and the cache. Together with compression and late materialization this explains why analytics on column systems is orders of magnitude faster.

## The price of the column layout

- **Writes**. Inserting one row is a write into every column. So column databases accept data in **batches** and write immutable blocks, while changes and deletions are handled later by merging blocks (as in an [LSM tree](../03-lsm/basics.en.md)).
- **Point queries**. Fetching a whole row is costlier than in a row database (verified by counting on the model).
- **Updates**. Changing one value in a compressed block requires rebuilding the block.

> ⚠️ Verify: statements about how specific systems (ClickHouse, Parquet, Vertica and others) accept data, store blocks and handle changes are based on documentation and literature (Stonebraker et al., 2005; Abadi et al., 2008); in this module only the models and PostgreSQL pages were verified by running.

## Hybrids and choice

Systems on the border: rows are grouped into blocks and inside a block values are stored by column (the PAX format; Parquet — row groups with columns inside); "hot" data in row form, "cold" in column form; PostgreSQL extensions add column tables. The choice:

| Workload | Storage |
|---|---|
| many short reads and writes by key, transactions | row |
| aggregates over large volumes, few columns of many, batch loading | column |
| mixed | a hybrid or two systems with data replicated from one to the other |

## Operations checklist

- Do not use `SELECT *` in analytical queries: every extra column is an extra read.
- Choose the sort key by frequently filtered low-cardinality columns.
- Load data in large batches, not row by row.
- Do not keep in a column database what is often updated one row at a time.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL 17: Database Page Layout](https://www.postgresql.org/docs/17/storage-page-layout.html)
- [PostgreSQL 17: Index-Only Scans and Covering Indexes](https://www.postgresql.org/docs/17/indexes-index-only-scans.html)
- [ClickHouse: MergeTree table engine](https://clickhouse.com/docs/engines/table-engines/mergetree-family/mergetree)
- [Apache Parquet: File Format (documentation)](https://parquet.apache.org/docs/file-format/)
- [Apache Parquet: Encodings](https://parquet.apache.org/docs/file-format/data-pages/encodings/)
- Abadi, Madden, Hachem. Column-Stores vs. Row-Stores: How Different Are They Really?, SIGMOD 2008
- Stonebraker et al. C-Store: A Column-oriented DBMS, VLDB 2005
- Alex Petrov. Database Internals, chapter 1 (O'Reilly)
