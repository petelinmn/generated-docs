---
title: "Glossary: ClickHouse"
lang: en
track: clickhouse
kind: track
doc: glossary
slug: clickhouse
tags: [clickhouse, glossary]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2026-12-10
---

# Glossary: ClickHouse

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of the concepts. On the site these words are slightly tinted in the text, and a click opens the explanation. The "Hints" switch in the site header turns the tint off.

## Columnar storage

<!-- match: columnar, column-oriented, columnar storage -->

Data is stored by column rather than by row: a query reads only the columns it needs and similar values compress well. [More](modules/01-clickhouse-basics/basics.en.md)

## OLAP

<!-- match: =OLAP -->

Analytical processing: few heavy queries over large volumes of data, as opposed to many short transactions (OLTP). [More](modules/01-clickhouse-basics/basics.en.md)

## MergeTree

<!-- match: mergetree -->

The main ClickHouse engine family: data is written in immutable parts that are merged in the background. [More](modules/03-mergetree-and-primary-key/basics.en.md)

## Data part

<!-- match: part, parts, data part, data parts -->

An immutable set of files holding the data of one insert or merge inside a table partition. [More](modules/03-mergetree-and-primary-key/basics.en.md)

## Merge

<!-- match: ~merge, ~merges, ~merged -->

A background operation that combines several parts into one; collapsing and aggregation in special engines happen on it. [More](modules/03-mergetree-and-primary-key/basics.en.md)

## Primary key

<!-- match: primary key, primary keys -->

In ClickHouse it defines data ordering and the sparse index; it does not enforce uniqueness. [More](modules/03-mergetree-and-primary-key/basics.en.md)

## Sorting key

<!-- match: sorting key, `order by` -->

The `ORDER BY` expression of a MergeTree table: the physical row order inside a part. [More](modules/03-mergetree-and-primary-key/basics.en.md)

## Sparse index

<!-- match: sparse index, sparse primary index -->

An index with one entry per granule rather than per row: it fits in memory and quickly skips irrelevant granules. [More](modules/03-mergetree-and-primary-key/basics.en.md)

## Granule

<!-- match: granule, granules -->

The smallest batch of rows (8192 by default) that ClickHouse reads from disk. [More](modules/03-mergetree-and-primary-key/basics.en.md)

## Partition

<!-- match: partition, partitions -->

A logical split of a table (usually by month) that makes it cheap to drop or move data as a whole. [More](modules/09-partitioning-ttl-and-storage/basics.en.md)

## TTL

<!-- match: =TTL -->

A lifetime rule: once expired, rows or columns are deleted, moved or aggregated. [More](modules/09-partitioning-ttl-and-storage/basics.en.md)

## Materialized view

<!-- match: materialized view, materialized views -->

An insert trigger: it transforms every inserted block and writes the result into a target table. [More](modules/06-materialized-views-and-projections/basics.en.md)

## Projection

<!-- match: projection, projections -->

A hidden copy of part of a table with another ordering or pre-aggregation that the optimizer picks on its own. [More](modules/06-materialized-views-and-projections/basics.en.md)

## Dictionary

<!-- match: ~dictionary, ~dictionaries -->

An in-memory key → values table for fast lookups instead of a JOIN. [More](modules/07-joins-and-dictionaries/basics.en.md)

## ReplacingMergeTree

<!-- match: replacingmergetree -->

An engine that keeps one row per sorting key (the latest version) when merging. [More](modules/08-updates-deletes-and-engines/basics.en.md)

## SummingMergeTree

<!-- match: summingmergetree -->

An engine that sums numeric columns of rows with the same key when merging. [More](modules/08-updates-deletes-and-engines/basics.en.md)

## AggregatingMergeTree

<!-- match: aggregatingmergetree -->

An engine that combines aggregate function states when merging. [More](modules/08-updates-deletes-and-engines/basics.en.md)

## Mutation

<!-- match: mutation, mutations -->

An asynchronous `ALTER … UPDATE/DELETE` that rewrites the affected parts entirely. [More](modules/08-updates-deletes-and-engines/basics.en.md)

## Lightweight delete

<!-- match: lightweight delete, lightweight deletes -->

`DELETE FROM` that only marks rows as deleted; they are physically removed on merge. [More](modules/08-updates-deletes-and-engines/basics.en.md)

## LowCardinality

<!-- match: lowcardinality -->

A type wrapper that dictionary-encodes values; useful when the number of distinct values is small. [More](modules/02-data-types-and-schema/basics.en.md)

## Codec

<!-- match: codec, codecs -->

A column compression method (LZ4, ZSTD, Delta, Gorilla…); they can be chained. [More](modules/02-data-types-and-schema/basics.en.md)

## Batch insert

<!-- match: batch insert, batch inserts, async_insert, asynchronous insert -->

Inserting in large blocks: each insert creates a part, so frequent small inserts overload merges. [More](modules/05-inserting-data/basics.en.md)

## Replication

<!-- match: replication -->

Keeping copies of data on several nodes; in ClickHouse it is coordinated by Keeper. [More](modules/11-replication-and-sharding/basics.en.md)

## ClickHouse Keeper

<!-- match: clickhouse keeper, keeper, zookeeper -->

A Raft-based coordination service in which replicas synchronise metadata and the operation log. [More](modules/11-replication-and-sharding/basics.en.md)

## Shard

<!-- match: shard, shards -->

A slice of a table's data on a separate group of nodes; together the shards hold the full data set. [More](modules/11-replication-and-sharding/basics.en.md)

## Distributed

<!-- match: distributed table, distributed tables, =Distributed -->

A virtual table that fans queries and inserts out to the shards of a cluster. [More](modules/11-replication-and-sharding/basics.en.md)

## Cluster

<!-- match: ~cluster, ~clusters -->

A set of shards and replicas described in the server configuration. [More](modules/11-replication-and-sharding/basics.en.md)

## System tables

<!-- match: system tables, system table -->

Tables in the `system` database that expose server state: queries, parts, merges, metrics. [More](modules/12-operations-and-security/basics.en.md)

## Settings profile and quota

<!-- match: settings profile, settings profiles, quota, quotas -->

A profile sets query limits and settings for users; a quota limits consumption over an interval. [More](modules/12-operations-and-security/basics.en.md)

## Data skipping index

<!-- match: data skipping index, data skipping indexes, skipping index -->

A secondary index that stores a summary over several granules so irrelevant ones can be skipped. [More](modules/10-query-performance/basics.en.md)

## Aggregate state

<!-- match: aggregate state, aggregate states, -State, -Merge -->

An intermediate aggregate value (`-State`) that can be stored and merged later (`-Merge`). [More](modules/06-materialized-views-and-projections/basics.en.md)

## FINAL

<!-- match: `final` -->

The `SELECT … FINAL` modifier: applies merge logic at read time to see the current state, at a cost in speed. [More](modules/08-updates-deletes-and-engines/basics.en.md)

## Table engine

<!-- match: table engine, table engines -->

Determines how and where table data is stored and which queries and indexes are supported. [More](modules/01-clickhouse-basics/basics.en.md)

## clickhouse-local

<!-- match: clickhouse-local, `clickhouse-local`, clickhouse local -->

ClickHouse without a server: the same query engine in a single command, for running SQL over local CSV, JSON and Parquet files. [More](tools/clickhouse-client/basics.en.md)

## Native protocol

<!-- match: native protocol -->

ClickHouse's binary TCP protocol (port 9000, or 9440 with TLS), used by `clickhouse-client` and the drivers' TCP clients. [More](tools/clickhouse-client/basics.en.md)

## HTTP interface

<!-- match: HTTP interface -->

Access to ClickHouse over HTTP (port 8123, or 8443 with TLS): the query in the body or a parameter, settings and parameters in the URL. clickhouse-connect and ClickHouse.Driver work on top of it. [More](libraries/clickhouse-connect/expert.en.md)

## Query parameters

<!-- match: server-side parameters, server-side parameter, query parameters -->

`{name:Type}` placeholders in the query text: the values are sent separately from the SQL and the server substitutes them with the given type, so injection is impossible. [More](libraries/clickhouse-connect/basics.en.md)

## Session

<!-- match: `session_id`, `UseSession`, `autogenerate_session_id` -->

A server-side context that ties together one client's queries: temporary tables and `SET` survive between queries, but two queries of one session cannot run at the same time. [More](libraries/clickhouse-connect/advanced.en.md)

## Asynchronous insert

<!-- match: asynchronous inserts, asynchronous insert, `async_insert` -->

A mode in which the server buffers small inserts and writes them as one part; on by default in 26.8. [More](modules/05-inserting-data/advanced.en.md)

## Full-text index

<!-- match: full-text index, text index -->

A skip index of type `text`: it stores the words of a column and, for each word, the granules that contain it; it speeds up `hasToken` and word search. [More](recipes/log-analytics/advanced.en.md)

## Funnel

<!-- match: funnel, funnels, `windowFunnel` -->
<!-- in: recipes/product-analytics -->

A sequence of steps (view → cart → purchase) and the number of users who went through each step in order; in ClickHouse it is computed with `windowFunnel`. [More](recipes/product-analytics/basics.en.md)

## Cohort and retention

<!-- match: cohort, cohorts, retention, `retention` -->
<!-- in: recipes/product-analytics -->

A cohort is the users who started using the product in the same period; retention is the share of a cohort that came back after N days. [More](recipes/product-analytics/basics.en.md)

## DAU, WAU, MAU

<!-- match: =DAU, =WAU, =MAU -->

The number of unique active users per day, week and month. Unique counts do not add up: WAU is not the sum of DAU. [More](recipes/product-analytics/basics.en.md)

## Approximate distinct count

<!-- match: `uniq`, `uniqCombined`, `uniqHLL12`, HyperLogLog -->

`uniq`, `uniqCombined` and similar functions count distinct values in bounded memory with an error of a fraction of a percent — instead of the exact `uniqExact`. [More](recipes/product-analytics/advanced.en.md)
