---
title: "Monitoring and snapshots: expert"
lang: en
track: opensearch
kind: module
doc: expert
slug: 12-monitoring-and-snapshots
part: 3
tags: [opensearch, monitoring, snapshots, backup, slow-log]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2026-12-07
---

# Monitoring and snapshots: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## Incrementality

```python
client.index(index="orders", body={"n": 99}, refresh=True)
client.indices.flush(index="orders")
client.snapshot.create(repository="local", snapshot="snap-2", body={"indices": "orders"},
                       params={"wait_for_completion": "true"})
for name in ("snap-1", "snap-2"):
    s = client.snapshot.status(repository="local", snapshot=name)["snapshots"][0]["stats"]
    print(name, "new files:", s["incremental"]["file_count"], "all files:", s["total"]["file_count"])
client.snapshot.delete(repository="local", snapshot="snap-1")
print([s["snapshot"] for s in client.snapshot.get(repository="local", snapshot="_all")["snapshots"]])
```

```text
snap-1 new files: 10 all files: 10
snap-2 new files: 12 all files: 21
['snap-2']
```

The second snapshot copied only new segment files. Deleting the first does not break the second: the repository tracks which files are still needed. Never delete repository files by hand.

## Snapshot management

```python
r = client.transport.perform_request("POST", "/_plugins/_sm/policies/nightly", body={
    "description": "nightly snapshots",
    "creation": {"schedule": {"cron": {"expression": "0 2 * * *", "timezone": "UTC"}}},
    "deletion": {"schedule": {"cron": {"expression": "0 3 * * *", "timezone": "UTC"}},
                 "condition": {"max_age": "14d", "max_count": 14, "min_count": 7}},
    "snapshot_config": {"repository": "local", "indices": "orders*"}})
print(r["_id"], r["sm_policy"]["enabled"])
client.transport.perform_request("DELETE", "/_plugins/_sm/policies/nightly")
```

```text
nightly-sm-policy True
```

Snapshot Management creates and deletes snapshots on a schedule. Make sure the policy actually runs: alert on failures.

## Tasks and external tools

```python
r = client.tasks.list(params={"detailed": "true"})
actions = {t["action"] for n in r["nodes"].values() for t in n["tasks"].values()}
print("cluster:monitor/tasks/lists" in actions)
```

```text
True
```

- `_tasks` lists long operations, which can be cancelled (`_tasks/<id>/_cancel`).
- Metrics reach Prometheus through an exporter or plugin.
- The Alerting plugin notifies from queries, Query Insights shows the costliest ones.
- Keep cluster monitoring outside the cluster: a dead cluster cannot report on itself.

> ⚠️ Check: the Prometheus exporter, Alerting and Query Insights were not set up here.

## Restore rules

- You cannot restore over an open index of the same name: close, delete or rename.
- A snapshot restores into the same or a newer compatible version, not an older one.
- System indexes and cluster settings need a deliberate `include_global_state`.
- Restore time depends on volume and repository throughput — measure it.
- A repository written by two clusters gets corrupted: make the second `readonly`.

## Interview questions

<details><summary>1. What does `yellow` mean?</summary>

Primaries are fine, some replicas are unassigned.

→ [basics](basics.en.md#cluster-health)

</details>

<details><summary>2. How to find the cause?</summary>

`_cluster/allocation/explain`.

→ [basics](basics.en.md#why-a-shard-is-unassigned)

</details>

<details><summary>3. Why `rename_pattern`?</summary>

To restore alongside without overwriting.

→ [basics](basics.en.md#restore)

</details>

<details><summary>4. What does a growing `rejected` mean?</summary>

The pool cannot keep up.

→ [advanced](advanced.en.md#node-statistics)

</details>

<details><summary>5. How to get a rate from counters?</summary>

The difference between samples over the interval.

→ [advanced](advanced.en.md#index-statistics)

</details>

<details><summary>6. What is risky about the slow log?</summary>

It holds query text, possibly personal data.

→ [advanced](advanced.en.md#the-slow-log)

</details>

<details><summary>7. What is an incremental snapshot?</summary>

Only new files are copied.

→ [expert](expert.en.md#incrementality)

</details>

<details><summary>8. What does Snapshot Management do?</summary>

Creates and deletes snapshots on schedule.

→ [expert](expert.en.md#snapshot-management)

</details>

<details><summary>9. Why monitor from outside?</summary>

A dead cluster cannot report.

→ [expert](expert.en.md#tasks-and-external-tools)

</details>

<details><summary>10. Can you restore into an older version?</summary>

No.

→ [expert](expert.en.md#restore-rules)

</details>


## Related materials

- [Quiz](quiz.en.md)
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
