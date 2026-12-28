---
title: "JSON, search and vectors"
lang: en
track: redis
kind: module
doc: overview
slug: 12-json-search-and-vectors
part: 3
levels: [1, 2, 3, 4]
tags: [redis, json, redisjson, search, full-text-search, secondary-index, vector-search, vector-set, time-series]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# JSON, search and vectors

🌐 [Русский](overview.ru.md) · **English**

## In brief

Redis 8 has four built-in capabilities that turn it from a key-value store into a database with queries: **JSON** (documents addressed by path), **search** (`FT.*`: secondary indexes, full-text search, aggregations and vector search), **vector sets** (`VADD`/`VSIM`) for nearest-neighbor search, and **time series** (`TS.*`). They are included in the `redis:8` image and need no separate modules.

## Key ideas

- **JSON** stores a document as one key; you can read and change individual parts by path (`$.addr.city`) without rewriting the whole document: `JSON.SET`, `JSON.GET`, `JSON.NUMINCRBY`, `JSON.ARRAPPEND`.
- **Search** builds an index over hashes or JSON documents by key prefix: `FT.CREATE`, then `FT.SEARCH` with conditions on text, numbers and tags, and `FT.AGGREGATE` for groupings. The index follows the data by itself.
- **Vector search** looks for nearest neighbors of a vector (an embedding): either as a field of an `FT.*` index (`KNN`), or with the separate **vector set** type and the `VADD`/`VSIM` commands.
- **Time series** stores "time — value" pairs with compression, can aggregate by windows (`TS.RANGE … AGGREGATION`), keep labels and build downsampled series automatically.
- All of these are secondary structures over Redis memory: indexes take extra memory and work while the data lives in keys.
- They are separate features with their own key types (`ReJSON-RL`, `vectorset`, `TSDB-TYPE`); ordinary key commands (`DEL`, `EXPIRE`, `TYPE`) apply to them.

## Minimal example

```python
import redis
r = redis.Redis(decode_responses=True, protocol=2)
r.json().set("user:1", "$", {"name": "Ann", "age": 30, "addr": {"city": "Paris"}})
print(r.json().get("user:1", "$.addr.city"))
print(r.json().numincrby("user:1", "$.age", 1))
```

```text
['Paris']
[31]
```

## When to use and when not to

- ✅ Documents with nested structure where individual fields change often: JSON.
- ✅ Search over several fields, filters, sorting, aggregations over data already in Redis: `FT.*`.
- ✅ Semantic search and recommendations (embeddings): vector search.
- ✅ Metrics and sensors with aggregation by windows: time series.
- ❌ Complex transactional queries with table joins: you need a relational database ([PostgreSQL](../../../postgresql/overview.en.md)).
- ❌ Huge volumes of text and log analytics: specialized systems ([OpenSearch](../../../opensearch/overview.en.md), [ClickHouse](../../../clickhouse/overview.en.md)).
- ❌ Data that does not fit in memory: indexes increase the cost further.

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basics](basics.en.md) | JSON documents and paths, the first index and `FT.SEARCH` queries |
| [2. Advanced](advanced.en.md) | indexes over JSON, tags and numbers, aggregations, vector search, vector sets, time series |
| [3. Expert](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | [quiz](quiz.en.md) and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet: `/learn redis 12 level 5` |
| 6. Tests | not created yet: `/learn redis 12 level 6` |

## Related materials

- Prerequisites: [03 · Hashes, lists, sets](../03-hashes-lists-and-sets/overview.en.md) (the index is built over hashes); [11 · Probabilistic and special types](../11-probabilistic-and-special-types/overview.en.md).
- Next: [13 · Performance and memory](../13-performance-and-memory/overview.en.md).
- Analogues in other tracks: [OpenSearch](../../../opensearch/overview.en.md), [PostgreSQL](../../../postgresql/overview.en.md).
