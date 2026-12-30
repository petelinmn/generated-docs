---
title: "File formats: expert"
lang: en
track: data-engineering
kind: module
doc: expert
slug: 02-file-formats
part: 1
tags: [data-engineering, file-formats, parquet, avro, schema-evolution, compression]
versions: "Python 3.13; pyarrow 27; fastavro 1.15"
status: draft
updated: 2026-12-30
---

# File formats: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Inside Parquet

A file: row groups → column chunks → pages. Metadata and statistics are at the end (the footer). Encodings: dictionary, RLE, bit packing, delta; then page compression. Nested structures are encoded with definition and repetition levels.

## Indexes

Page statistics (the page index) and Bloom filters complement group statistics if the writer enabled them.

## Codecs

| Codec | Character |
|---|---|
| snappy | fast, moderate compression |
| zstd | good compression at acceptable speed |
| gzip | strong, slow; the file is not splittable |

## Gotchas

- A large gzip file cannot be read in parallel.
- A `timestamp` without a time zone is interpreted differently.
- String statistics depend on the comparison order.
- Dictionary encoding switches off with a large dictionary.
- `NaN` and null are different things.

## Trade-offs

Compression ratio against CPU time; large groups are good for scans and need memory when writing.

## Code review

Bad:

```python
df = pd.read_csv("orders.csv")
df.to_parquet(f"lake/{uuid4()}.parquet")
```

Comments: types are guessed; a file per run without a period, a retry duplicates.

Better: explicit `dtype` and dates; a path by period; replace the period's file.

## Code review checklist

- Are types and time zone given?
- Is the schema change compatible?
- Is the write path idempotent?
- Are files not too small?

## Interview questions

**1. Row versus columnar?**

<details><summary>Answer</summary>

Whole records versus reading separate columns.

</details>

**2. What is predicate pushdown?**

<details><summary>Answer</summary>

Skipping data by statistics before reading.

</details>

**3. Why do columns compress better?**

<details><summary>Answer</summary>

Values are of one type and repeat.

</details>

**4. What is a row group?**

<details><summary>Answer</summary>

A portion of rows with its own column chunks.

</details>

**5. How to add a field compatibly?**

<details><summary>Answer</summary>

With a default value.

</details>

**6. Why are small files bad?**

<details><summary>Answer</summary>

Overhead of opening and metadata.

</details>

**7. Can a row be changed in Parquet?**

<details><summary>Answer</summary>

No, the file is rewritten.

</details>

**8. Why a schema registry?**

<details><summary>Answer</summary>

Compatibility control.

</details>

**9. What is wrong with `double` for money?**

<details><summary>Answer</summary>

A binary approximation.

</details>

**10. Why does sorting help?**

<details><summary>Answer</summary>

Narrow ranges in statistics.

</details>

**11. JSON Lines versus a JSON array?**

<details><summary>Answer</summary>

It can be appended to and read line by line.

</details>

## Cheat sheet

- Transfer — Avro; analysis — Parquet; people — CSV.

## Related materials

- [Data lake and lakehouse](../09-data-lake-and-lakehouse/overview.en.md)

## Sources

- [Parquet: Encodings](https://parquet.apache.org/docs/file-format/data-pages/encodings/)
- [Parquet: Page index](https://parquet.apache.org/docs/file-format/pageindex/)
