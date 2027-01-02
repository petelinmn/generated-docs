---
title: "Monitoring and snapshots"
lang: en
track: opensearch
kind: module
doc: overview
slug: 12-monitoring-and-snapshots
part: 3
levels: [1, 2, 3, 4]
tags: [opensearch, monitoring, snapshots, backup, slow-log]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2027-01-02
---

# Monitoring and snapshots

🌐 [Русский](overview.ru.md) · **English**

> How to see the state of a cluster and how to get data back when something goes wrong.

## In short

Colours and the cat APIs show cluster health, node and index statistics give detail, the slow log shows slow queries. Replicas are not a backup: a deletion is repeated on every copy. Copies are made with snapshots into a repository, and they are incremental. The examples ran on a single OpenSearch 3.10.1 node with a file-system repository.

## Key ideas

- `yellow` means replicas are missing, `red` means primaries are lost.
- Ask the cluster why a shard is unassigned.
- A replica is not a backup.
- Snapshots are incremental, yet deleting old ones is safe.
- An untested restore is not a backup.

## Minimal example

```console
GET /_cluster/health
GET /_cat/indices?v
PUT /_snapshot/local/snap-1?wait_for_completion=true
```

## When to use and when not

| Question | Tool |
|---|---|
| Is everything fine? | `_cluster/health` |
| Why yellow? | `_cluster/allocation/explain` |
| What loads a node? | `_nodes/stats`, hot threads, tasks |
| Which queries are slow? | the slow log |
| How to get data back? | restore from a snapshot |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | cluster health, the cat APIs, a first snapshot |
| [2. Advanced theory](advanced.en.md) | node metrics, the slow log, restore, snapshot policies |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn opensearch 12-monitoring-and-snapshots level 5` |
| 6. Tests | not created yet — `/learn opensearch 12-monitoring-and-snapshots level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [07 · Cluster and shards](../../modules/07-cluster-and-shards/overview.en.md)
- [10 · Performance](../../modules/10-performance/overview.en.md)
- [08 · Index lifecycle](../../modules/08-index-lifecycle/overview.en.md)
- [PostgreSQL: backups](../../../postgresql/modules/12-backups-and-recovery/overview.en.md)
- [Module 14: OpenSearch on Kubernetes](../../modules/14-kubernetes/overview.en.md)
