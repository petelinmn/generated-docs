---
title: "Glossary: Data engineering"
lang: en
track: data-engineering
kind: track
doc: glossary
slug: data-engineering
tags: [data-engineering, glossary]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Glossary: Data engineering

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of concepts. On the site these words are lightly highlighted, a click opens the explanation. The highlighting can be switched off with the "Hints" toggle in the site header.

## Data pipeline

<!-- match: data pipeline, data pipelines -->

A regular process that takes data from sources, transforms it and stores it for use. [More](modules/01-data-pipelines/basics.en.md)

## ETL and ELT

<!-- match: =ETL, =ELT -->

Transforming data before loading into a warehouse (ETL) or after, inside it (ELT). [More](modules/01-data-pipelines/basics.en.md)

## Idempotency

<!-- match: idempotency, idempotent -->

Running an operation again does not change the result. [More](modules/01-data-pipelines/basics.en.md)

## Parquet

<!-- match: =Parquet -->

A binary columnar file format with a schema and statistics. [More](modules/02-file-formats/basics.en.md)

## Avro

<!-- match: =Avro -->

A binary row format with a schema, common in event streams. [More](modules/02-file-formats/basics.en.md)

## Fact table

<!-- match: fact table, fact tables -->

A table of events with numbers: sales, payments. [More](modules/03-data-warehouse-modeling/basics.en.md)

## SCD

<!-- match: =SCD -->

A rule for keeping changes of slowly changing dimensions. [More](modules/03-data-warehouse-modeling/basics.en.md)

## CDC

<!-- match: =CDC -->

Obtaining all changes from the database log. [More](modules/04-loading-strategies/basics.en.md)

## Watermark

<!-- match: watermark, watermarks -->

A mark of how far data has been loaded or processed. [More](modules/04-loading-strategies/basics.en.md)

## Backfill

<!-- match: ~backfill -->

Loading or recomputing past periods. [More](modules/04-loading-strategies/basics.en.md)

## DAG

<!-- match: =DAG -->

A graph of tasks with dependencies and no cycles. [More](modules/05-orchestration/basics.en.md)

## Orchestrator

<!-- match: orchestrator, orchestrators -->

A system that runs tasks on a schedule in dependency order. [More](modules/05-orchestration/basics.en.md)

## Lineage

<!-- match: ~lineage -->

Which data every table was derived from. [More](modules/06-transformations-with-dbt/basics.en.md)

## Shuffle

<!-- match: ~shuffle -->

Redistribution of rows between machines by key. [More](modules/07-distributed-processing/basics.en.md)

## Data skew

<!-- match: skew, data skew -->

A few parts of the data are much larger than the rest. [More](modules/07-distributed-processing/basics.en.md)

## Window

<!-- match: tumbling window, time window -->

A time segment over which a stream total is computed. [More](modules/08-stream-processing/basics.en.md)

## Lakehouse

<!-- match: ~lakehouse -->

A data lake with tables and transactions over files. [More](modules/09-data-lake-and-lakehouse/basics.en.md)

## Compaction

<!-- match: compaction -->

Merging small files into large ones. [More](modules/09-data-lake-and-lakehouse/basics.en.md)

## Data contract

<!-- match: data contract -->

An agreement of producer and consumer on schema and guarantees. [More](modules/10-data-quality/basics.en.md)

## Pseudonymization

<!-- match: pseudonymization, pseudonymized -->

Replacing an identifier with a stable code. [More](modules/11-governance-and-cost/basics.en.md)
