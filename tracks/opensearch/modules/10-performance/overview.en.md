---
title: "Performance"
lang: en
track: opensearch
kind: module
doc: overview
slug: 10-performance
part: 3
levels: [1, 2, 3, 4]
tags: [opensearch, performance, query-profiling, caching, pagination]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2027-01-02
---

# Performance

🌐 [Русский](overview.ru.md) · **English**

> How to find out why a query or indexing is slow, and what to do about it.

## In short

OpenSearch speed depends on the data model, the shape of queries, the response size and node resources. Filters are cheaper than relevance scoring and cacheable, deep pagination is expensive, and a slow query is investigated with the profiler and slow log rather than guesses. The examples ran on a single OpenSearch 3.10.1 node with 20,000 documents: everything is fast at that size, so they show mechanisms and response structure, not timings.

## Key ideas

- Everything that does not affect scoring goes into `filter`.
- Return only the fields you need.
- Page deep with `search_after`.
- Measure first: profile and the slow log.
- The mapping matters more than tuning.
- Frequent refresh is costly while loading.

## Minimal example

```console
GET /events/_search
{"query": {"bool": {"filter": [{"term": {"status": "error"}}]}}, "_source": ["user"]}
```

## When to use and when not

| Symptom | Where to look |
|---|---|
| One query is slow | profile, query shape |
| Everything is slow | heap, disk, thread pools, shard count |
| Loading is slow | bulk, refresh, replicas |
| 429 rejections | pool queues, load |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | filters, response size, pagination |
| [2. Advanced theory](advanced.en.md) | profiling, caches, indexing settings, node diagnostics |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn opensearch 10-performance level 5` |
| 6. Tests | not created yet — `/learn opensearch 10-performance level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [05 · Indexing at scale](../../modules/05-indexing-at-scale/overview.en.md)
- [07 · Cluster and shards](../../modules/07-cluster-and-shards/overview.en.md)
- module 12 of the roadmap (Monitoring and snapshots)
- [PostgreSQL: performance and EXPLAIN](../../../postgresql/modules/09-performance-explain/overview.en.md)
