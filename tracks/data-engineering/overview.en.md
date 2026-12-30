---
title: "Data engineering"
lang: en
track: data-engineering
kind: track
doc: overview
slug: data-engineering
tags: [data-engineering, etl, data-warehouse, stream-processing]
versions: "Python 3.13; DuckDB 2.0"
default_level: 4
status: draft
updated: 2026-12-30
---

# Data engineering

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Data engineering delivers data from sources to where reports and models are built on it: on time, without losses or duplicates. The track connects databases, queues and analytical stores into pipelines and shows how to check and repair them.

## How to read the track

Read the modules in order: in each `basics` first, then `advanced`, `expert`, the quiz and exercises as wished. The through example is the data of the Tea Shop online store: orders, payments and advertising costs. The examples run locally in Python with DuckDB, without servers. Unfamiliar terms are explained in the [track glossary](glossary.en.md).

## Environment

| What | Tool |
|---|---|
| Language and runtime | Python and SQL |
| Tools | DuckDB and PostgreSQL; Apache Airflow, Apache Spark and dbt in their modules; servers in Docker |
| Tests | pytest (from level 6) |
| Module code | levels 1–4 without `code/`; examples inside the documents |

## Roadmap

The default detail level of modules is **4** (theory and self-check, no `code/`), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · Data pipelines](modules/01-data-pipelines/overview.en.md) — sources and sinks, batch and stream, ETL and ELT
- [02 · File formats](modules/02-file-formats/overview.en.md) — CSV, JSON, Avro, Parquet, compression, schemas
- [03 · Warehouse modelling](modules/03-data-warehouse-modeling/overview.en.md) — OLTP and OLAP, facts and dimensions, SCD
- [04 · Loading strategies](modules/04-loading-strategies/overview.en.md) — incremental loads, CDC, idempotency, backfill

### Part 2. Advanced topics

- [05 · Orchestration](modules/05-orchestration/overview.en.md) — Airflow: DAGs, schedules, retries, dependencies
- [06 · Transformations with dbt](modules/06-transformations-with-dbt/overview.en.md) — models, tests, documentation, lineage
- [07 · Distributed processing](modules/07-distributed-processing/overview.en.md) — Spark: partitions, shuffle, data skew
- [08 · Stream processing](modules/08-stream-processing/overview.en.md) — windows, watermarks, state, delivery guarantees

### Part 3. Expert topics

- [09 · Data lake and lakehouse](modules/09-data-lake-and-lakehouse/overview.en.md) — object storage, Iceberg and Delta, compaction
- [10 · Data quality](modules/10-data-quality/overview.en.md) — checks, contracts, pipeline observability
- [11 · Governance and cost](modules/11-governance-and-cost/overview.en.md) — catalogue, access, personal data, spend

## Related tracks

- [Kafka](../kafka/overview.en.md) — event streams
- [ClickHouse](../clickhouse/overview.en.md) — a columnar store
- [SQL](../sql/overview.en.md) — the query language
- [PostgreSQL](../postgresql/overview.en.md) — a data source

## Sources

- [Apache Airflow documentation](https://airflow.apache.org/docs/)
- [Apache Spark documentation](https://spark.apache.org/docs/latest/)
- [dbt documentation](https://docs.getdbt.com/docs/introduction)
