---
title: "Performance: expert"
lang: en
track: opensearch
kind: module
doc: expert
slug: 10-performance
part: 3
tags: [opensearch, performance, query-profiling, caching, pagination]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2026-12-07
---

# Performance: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## Indexing

```console
PUT /events/_settings
{
  "index": {
    "refresh_interval": "30s"
  }
}
```

```json
{
  "acknowledged": true
}
```

| Loading setting | Effect |
|---|---|
| bulk batches of a few megabytes | less overhead |
| a larger `refresh_interval` or `-1` | fewer small segments |
| `number_of_replicas: 0` for a one-off load | half the work, but no copies |
| auto-generated `_id` | no existence check |
| several parallel clients | all shards busy |

Find the batch size by measuring; on 429 reduce parallelism and retry with backoff.

## Segments

```python
client.indices.create(index="seg", body={"settings": {"number_of_shards": 1, "number_of_replicas": 0}})
for i in range(5):
    client.index(index="seg", body={"n": i}, refresh=True)


def segments():
    return len(client.cat.segments(index="seg", format="json"))


print("before:", segments())
client.indices.forcemerge(index="seg", max_num_segments=1)
client.indices.refresh(index="seg")
print("after:", segments())
```

```text
before: 5
after: 1
```

`_forcemerge` makes sense only for indexes no longer written to: merging is expensive, and on an active index huge segments accumulate deleted documents.

## The node

```console
PUT /events/_settings
{
  "index": {
    "search": {
      "slowlog": {
        "threshold": {
          "query": {
            "warn": "1s",
            "info": "200ms"
          }
        }
      }
    }
  }
}
```

```json
{
  "acknowledged": true
}
```

```python
for row in client.cat.thread_pool(thread_pool_patterns="search,write", format="json", h="name,type,size,queue_size,rejected"):
    print(row["name"], row["type"], "queue_size", row["queue_size"], "rejected", row["rejected"])
```

```text
search resizable queue_size 1000 rejected 0
write fixed queue_size 10000 rejected 0
```

- The heap is at most half the memory and below the compressed-pointer threshold (about 32 GB); the rest is needed by the page cache.
- Disable swap.
- Too many small shards waste heap.
- `GET /_nodes/hot_threads` shows what the CPU is doing.
- Rejections and circuit breaker trips signal overload.

> ⚠️ Check: the heap and indexing recommendations come from the documentation; their effect was not measured here.

## Interview questions

<details><summary>1. How does `filter` differ from `must`?</summary>

No scoring, and it can be cached.

→ [basics](basics.en.md#filters-instead-of-scoring)

</details>

<details><summary>2. What does `relation: gte` mean?</summary>

At least that many matched.

→ [basics](basics.en.md#how-many-matched)

</details>

<details><summary>3. Why is `from: 10000` rejected?</summary>

The `index.max_result_window` limit.

→ [basics](basics.en.md#pagination)

</details>

<details><summary>4. What does profile show?</summary>

The query tree and node timings.

→ [advanced](advanced.en.md#the-profiler)

</details>

<details><summary>5. When does the request cache work?</summary>

Repeated `size: 0` requests on unchanged data.

→ [advanced](advanced.en.md#caches)

</details>

<details><summary>6. How to aggregate a string field?</summary>

On `keyword`.

→ [advanced](advanced.en.md#aggregating-on-text)

</details>

<details><summary>7. What speeds a one-off load?</summary>

Bulk, rare refresh, zero replicas for the duration.

→ [expert](expert.en.md#indexing)

</details>

<details><summary>8. When to forcemerge?</summary>

Only on read-only indexes.

→ [expert](expert.en.md#segments)

</details>

<details><summary>9. Why not give all memory to the heap?</summary>

The page cache needs it.

→ [expert](expert.en.md#the-node)

</details>

<details><summary>10. What do pool rejections mean?</summary>

The queue is full; the node is overloaded.

→ [expert](expert.en.md#the-node)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [05 · Indexing at scale](../../modules/05-indexing-at-scale/overview.en.md)
- [07 · Cluster and shards](../../modules/07-cluster-and-shards/overview.en.md)
- module 12 of the roadmap (Monitoring and snapshots)
- [PostgreSQL: performance and EXPLAIN](../../../postgresql/modules/09-performance-explain/overview.en.md)

## Sources

- [Query and filter context](https://docs.opensearch.org/latest/query-dsl/query-filter-context/)
- [Paginate results](https://docs.opensearch.org/latest/search-plugins/searching-data/paginate/)
- [Profile API](https://docs.opensearch.org/latest/api-reference/search-apis/profile/)
- [Index request cache](https://docs.opensearch.org/latest/search-plugins/caching/request-cache/)
- [Search shard slow logs](https://docs.opensearch.org/latest/install-and-configure/configuring-opensearch/logs/)
- [Tuning for indexing speed](https://docs.opensearch.org/latest/tuning-your-cluster/performance/)
