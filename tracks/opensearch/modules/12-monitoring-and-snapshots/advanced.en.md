---
title: "Monitoring and snapshots: advanced"
lang: en
track: opensearch
kind: module
doc: advanced
slug: 12-monitoring-and-snapshots
part: 3
tags: [opensearch, monitoring, snapshots, backup, slow-log]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2026-12-07
---

# Monitoring and snapshots: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Metrics and logs.

## Node statistics

```python
node = next(iter(client.nodes.stats(metric="jvm,fs,breaker,thread_pool")["nodes"].values()))
print("heap used %:", 0 < node["jvm"]["mem"]["heap_used_percent"] < 100)
print("disk free < total:", node["fs"]["total"]["available_in_bytes"] < node["fs"]["total"]["total_in_bytes"])
print("breakers:", sorted(node["breakers"]))
print("search rejected:", node["thread_pool"]["search"]["rejected"])
```

```text
heap used %: True
disk free < total: True
breakers: ['fielddata', 'in_flight_requests', 'neural_search', 'parent', 'request']
search rejected: 0
```

| Metric | Warning sign |
|---|---|
| heap after garbage collection | constantly high |
| free disk | approaching a watermark |
| pool `rejected` | growing |
| breaker trips | any |
| GC time | long pauses |
| pending task lag and queues | growing |

## Index statistics

```python
client.search(index="orders", body={"query": {"match_all": {}}})
s = client.indices.stats(index="orders")["_all"]["primaries"]
print("docs:", s["docs"]["count"], "deleted:", s["docs"]["deleted"])
print("indexed:", s["indexing"]["index_total"] > 0, "queries:", s["search"]["query_total"] > 0)
print("segments:", s["segments"]["count"] >= 1)
```

```text
docs: 3 deleted: 2
indexed: True queries: True
segments: True
```

These are cumulative counters: for rates take the difference between samples.

## The slow log

```python
client.indices.put_settings(index="orders", body={"index.search.slowlog.threshold.query.warn": "0ms"})
client.search(index="orders", body={"query": {"match_all": {}}})
got = client.indices.get_settings(index="orders", name="index.search.slowlog.*")
print(got["orders"]["settings"]["index"]["search"]["slowlog"]["threshold"])
```

```text
{'query': {'warn': '0ms'}}
```

With a `0ms` threshold every query is logged:

```text
[<time>][WARN ][i.s.s.query              ] [node-1] [orders][0] took[365.7micros], took_millis[0], total_hits[3 hits], stats[], search_type[QUERY_THEN_FETCH], total_shards[1], source[{"query":{"match_all":{"boost":1.0}}}], id[], r...
```

In a real system set meaningful thresholds per level (`warn`, `info`) and remember that the query text is logged, possibly with personal data.

## Related materials

- [Expert theory](expert.en.md)
- [07 · Cluster and shards](../../modules/07-cluster-and-shards/overview.en.md)
- [10 · Performance](../../modules/10-performance/overview.en.md)
- [08 · Index lifecycle](../../modules/08-index-lifecycle/overview.en.md)
- [PostgreSQL: backups](../../../postgresql/modules/12-backups-and-recovery/overview.en.md)

## Sources

- [Cluster health](https://docs.opensearch.org/latest/api-reference/cluster-api/cluster-health/)
- [Allocation explain](https://docs.opensearch.org/latest/api-reference/cluster-api/cluster-allocation/)
- [Take and restore snapshots](https://docs.opensearch.org/latest/tuning-your-cluster/availability-and-recovery/snapshots/snapshot-restore/)
- [Snapshot management](https://docs.opensearch.org/latest/tuning-your-cluster/availability-and-recovery/snapshots/snapshot-management/)
- [Logs](https://docs.opensearch.org/latest/install-and-configure/configuring-opensearch/logs/)
- [Nodes stats](https://docs.opensearch.org/latest/api-reference/nodes-apis/nodes-stats/)
