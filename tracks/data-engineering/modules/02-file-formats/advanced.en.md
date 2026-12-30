---
title: "File formats: advanced"
lang: en
track: data-engineering
kind: module
doc: advanced
slug: 02-file-formats
part: 1
tags: [data-engineering, file-formats, parquet, avro, schema-evolution, compression]
versions: "Python 3.13; pyarrow 27; fastavro 1.15"
status: draft
updated: 2026-12-30
---

# File formats: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Schema evolution

| Change in Avro | New code reads old data | Old code reads new data |
|---|---|---|
| add a field with a default | yes | yes |
| add a field without a default | no | yes |
| remove a field with a default | yes | yes |

Avro matches the writer's and reader's schemas by name. In Parquet new columns are absent from old files: the reader has to substitute nulls.

## Schema registry

In streams the schema is kept in a registry and the message carries its identifier. The registry rejects an incompatible change.

## Partitioning

```text
orders/year=2026/month=03/day=01/part-0.parquet
```

A condition on the date cuts off whole directories. Do not partition by a field with a huge number of values.

## File size

A guideline is hundreds of megabytes; small files are merged (compaction).

> ⚠️ Check: the optimal size depends on the engine and storage.

## Best practices

- `decimal` for money.
- Time in UTC with an explicit type.
- Sort by the frequent filter.

## Common mistakes

- ❌ Renaming a field and calling it compatible.
- ❌ Different types of one column in different files.

## Related materials

- [Kafka](../../../kafka/overview.en.md)

## Sources

- [Avro: Schema resolution](https://avro.apache.org/docs/current/specification/#schema-resolution)
- [Confluent: Schema evolution](https://docs.confluent.io/platform/current/schema-registry/fundamentals/schema-evolution.html)
