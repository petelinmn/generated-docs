---
title: "ClickHouse"
lang: en
track: clickhouse
kind: track
doc: overview
slug: clickhouse
tags: [clickhouse, olap, columnar-storage, mergetree, sql, analytics]
versions: "ClickHouse 26.8 LTS"
default_level: 4
status: draft
updated: 2026-12-08
---

# ClickHouse

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

ClickHouse is an open-source (Apache 2.0) columnar DBMS for analytics (OLAP): reports and aggregations over billions of rows of events, logs and metrics. The values of each column are stored together and compress well, a query reads only the columns it needs and runs in parallel over blocks. The main engine family is MergeTree: data is written as immutable parts sorted by a key and merged in the background. You work with ClickHouse in SQL.

It is not a replacement for a transactional database: the primary key does not enforce uniqueness, point changes are expensive, and multi-statement transactions are not the usual way of working.

**Prerequisites:** SQL, for example the [PostgreSQL track](../postgresql/overview.en.md); Docker.

Unfamiliar concepts are explained in the [glossary](glossary.en.md): on the site they are tinted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| Server | `clickhouse:26.8` (LTS) in Docker, command below |
| Console | `docker exec -it clickhouse clickhouse-client` |
| HTTP | `http://localhost:8123` |
| Module code | as in the Python track: `code/` with `pyproject.toml` (the `clickhouse-connect` client), `examples/`, `solutions/`, `tests/` |
| Module tests | `uv run pytest` inside `code/`; tests needing a live server are marked `integration` and skipped without `localhost:8123` |
| Remove the server | `docker rm -f clickhouse` removes the data too |

```bash
docker run -d --name clickhouse -p 127.0.0.1:8123:8123 -p 127.0.0.1:9000:9000 \
  -e CLICKHOUSE_SKIP_USER_SETUP=1 --ulimit nofile=262144:262144 clickhouse:26.8
```

> `CLICKHOUSE_SKIP_USER_SETUP=1` leaves the `default` user without a password: for a local throwaway experiment **only**. That is why the ports are bound to `127.0.0.1`.

SQL examples in the modules run in `clickhouse-client`; the blocks of one document go in order and rely on tables created earlier. The output below them is real, in the `PrettyCompactMonoBlock` format. Before a second run drop the tables or work in a new database:

```bash
docker exec -it clickhouse clickhouse-client -q "CREATE DATABASE learn"
docker exec -it clickhouse clickhouse-client --database learn
```

## Roadmap

Learning progress is tracked in [PROGRESS.md](../../PROGRESS.md). Modules are generated at detail level **4** by default (theory and self-check), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · ClickHouse basics](modules/01-clickhouse-basics/overview.en.md) — columnar storage, `clickhouse-client` and HTTP, tables, inserts, first reports
- [02 · Data types and schema](modules/02-data-types-and-schema/overview.en.md) — numbers, strings, dates, `LowCardinality`, `Nullable`, `JSON`, compression codecs
- [03 · MergeTree and the primary key](modules/03-mergetree-and-primary-key/overview.en.md) — parts and merges, `ORDER BY`, the sparse index, partitions, `EXPLAIN`
- [04 · Queries and aggregations](modules/04-queries-and-aggregations/overview.en.md) — functions, `GROUP BY`, combinators, windows, arrays, approximate functions

### Part 2. Advanced topics

- [05 · Loading data](modules/05-inserting-data/overview.en.md) — batches, asynchronous inserts, formats, deduplication, retries
- [06 · Materialized views and projections](modules/06-materialized-views-and-projections/overview.en.md) — incremental views, `AggregatingMergeTree`, projections
- [07 · Joins and dictionaries](modules/07-joins-and-dictionaries/overview.en.md) — `JOIN` algorithms, denormalization, dictionaries
- [08 · Changing data and MergeTree engines](modules/08-updates-deletes-and-engines/overview.en.md) — mutations, lightweight deletes and updates, `ReplacingMergeTree`, `FINAL`
- [09 · Partitions, TTL and storage](modules/09-partitioning-ttl-and-storage/overview.en.md) — partition management, TTL, storage tiers, object storage

### Part 3. Expert topics

- [10 · Query performance](modules/10-query-performance/overview.en.md) — `system.query_log`, `EXPLAIN`, data skipping indexes, memory
- [11 · Replication and sharding](modules/11-replication-and-sharding/overview.en.md) — `ReplicatedMergeTree`, ClickHouse Keeper, `Distributed`
- [12 · Operations and security](modules/12-operations-and-security/overview.en.md) — users, roles, quotas, backups, monitoring, upgrades
- [13 · Integrations](modules/13-integrations/overview.en.md) — Kafka, PostgreSQL, S3, table functions

## Libraries and tools

- [clickhouse-connect](libraries/clickhouse-connect/overview.en.md) — the official Python client
- [ClickHouse.Driver](libraries/clickhouse-driver-dotnet/overview.en.md) — the official .NET client
- [clickhouse-client and clickhouse-local](tools/clickhouse-client/overview.en.md) — the console and queries over files without a server

## Recipes

- [Log analytics](recipes/log-analytics/overview.en.md) — schema, TTL, time aggregates
- [Product analytics](recipes/product-analytics/overview.en.md) — events, funnels, retention

## Projects

- [Analytics service](projects/analytics-service/overview.en.md) — event ingestion and reports

## Related tracks

- [PostgreSQL](../postgresql/overview.en.md) — a transactional database and a common data source
- [Kafka](../kafka/overview.en.md) — the incoming event stream
- [OpenSearch](../opensearch/overview.en.md) — when full-text search is needed, not only aggregations
- [Python](../python/overview.en.md) — the client language in the examples
- [Docker](../docker/overview.en.md) — running the server
- [Database internals](../databases-internals/overview.en.md) — pages, WAL, MVCC, replication and sharding from the inside
- [MongoDB](../mongodb/overview.en.md)
- [gRPC and Protocol Buffers](../grpc-and-protobuf/overview.en.md)

## Sources

- [ClickHouse: What is ClickHouse?](https://clickhouse.com/docs/intro)
- [ClickHouse: MergeTree](https://clickhouse.com/docs/engines/table-engines/mergetree-family/mergetree)
- [ClickHouse: Docker Official Image](https://hub.docker.com/_/clickhouse)
