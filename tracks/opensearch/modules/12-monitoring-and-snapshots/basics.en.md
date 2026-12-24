---
title: "Monitoring and snapshots: basics"
lang: en
track: opensearch
kind: module
doc: basics
slug: 12-monitoring-and-snapshots
part: 3
tags: [opensearch, monitoring, snapshots, backup, slow-log]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2026-12-24
---

# Monitoring and snapshots: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The three requests to start with, and a first snapshot.

## What this module is about

The cluster works but how to know it is healthy and what to do if data disappears? In [module 07](../07-cluster-and-shards/basics.en.md) the colours `green`, `yellow` and `red` described the state of shards and replicas were not counted as a backup. The module teaches how to look at the state of a cluster and make backups from which one can really restore. By the end of the module the reader can:

- read cluster health and the list of shards (`_cluster/health`, `_cat`);
- find out why a shard is not assigned (`allocation/explain`);
- register a repository and take a snapshot;
- restore an index under another name and understand why a restore over an open index is rejected;
- name the conditions under which a file repository works.

## The model: instruments and insurance

**Monitoring** is regular reading of indicators: the status, the number of nodes, unassigned shards. A **snapshot** is a copy of indexes in a **repository**: a directory on a disk or an object storage. An analogy: the dashboard shows what is happening now and a snapshot is an insurance policy by which data is returned after an accident. A replica does not replace a snapshot: a deleted document is replicated to all copies. Snapshots are incremental: after the first only new segments are saved.

```mermaid
flowchart LR
  IDX[(index orders)] -->|_snapshot| REP[(repository local)]
  REP -->|_restore| NEW[(restored-orders)]
  IDX -.->|replica| R[replica copy: not a backup]
  MON["_cluster/health, _cat/shards, allocation/explain"] -.->|read state| IDX
```

## Cluster health

```console
GET /_cluster/health
```

```json
{
  "status": "yellow",
  "number_of_nodes": 1,
  "active_primary_shards": 4,
  "active_shards": 4,
  "unassigned_shards": 2
}
```

```python
for row in client.cat.indices(index="orders", format="json", h="health,index,pri,rep,docs.count"):
    print(row)
for row in client.cat.shards(index="orders", format="json", h="shard,prirep,state"):
    print(row)
```

```text
{'health': 'yellow', 'index': 'orders', 'pri': '1', 'rep': '1', 'docs.count': '3'}
{'shard': '0', 'prirep': 'p', 'state': 'STARTED'}
{'shard': '0', 'prirep': 'r', 'state': 'UNASSIGNED'}
```

There is one node, so the replica has nowhere to go: the status is `yellow` and the shard is `UNASSIGNED`.

## Why a shard is unassigned

```python
r = client.cluster.allocation_explain(body={"index": "orders", "shard": 0, "primary": False})
print(r["current_state"], "-", r["unassigned_info"]["reason"])
deciders = {d["decider"] for n in r["node_allocation_decisions"] for d in n["deciders"]}
print(sorted(deciders))
client.indices.put_settings(index="orders", body={"index": {"number_of_replicas": 0}})
client.cluster.health(index="orders", params={"wait_for_status": "green"})
print(client.cluster.health(index="orders")["status"])
```

```text
unassigned - INDEX_CREATED
['same_shard']
green
```

The deciding rule is that copies of a shard never share a node. After `number_of_replicas: 0` the index turned green but has no spare copy.

## A repository and a snapshot

```console
PUT /_snapshot/local
{
  "type": "fs",
  "settings": {
    "location": "/tmp/snapshots"
  }
}
```

```json
{
  "acknowledged": true
}
```

```console
PUT /_snapshot/local/snap-1?wait_for_completion=true
{
  "indices": "orders",
  "include_global_state": false
}
```

```json
{
  "snapshot": "snap-1",
  "state": "SUCCESS",
  "indices": [
    "orders"
  ],
  "shards": {
    "total": 1,
    "failed": 0,
    "successful": 1
  }
}
```

A file-system repository directory must be listed in `path.repo` on every node and be shared by them. Production usually uses object storage (S3 and the like).

## Restore

```python
client.delete(index="orders", id=client.search(index="orders")["hits"]["hits"][0]["_id"], refresh=True)
print("now:", client.count(index="orders")["count"])
client.snapshot.restore(repository="local", snapshot="snap-1", params={"wait_for_completion": "true"},
                        body={"indices": "orders", "rename_pattern": "(.+)", "rename_replacement": "restored-$1"})
print("restored:", client.count(index="restored-orders")["count"])
```

```text
now: 2
restored: 3
```

Restoring under another name lets you compare and copy what you need without touching the live index.

```python
from opensearchpy.exceptions import TransportError

try:
    client.snapshot.restore(repository="local", snapshot="snap-1", body={"indices": "orders"})
except TransportError as e:
    print(e.status_code, e.info["error"]["root_cause"][0]["reason"][:80])
```

```text
500 [local:snap-1/9CFc77cMSE2ytePOqel1Nw] cannot restore index [orders] because an o
```

## A scenario: a yellow index, a snapshot and a restore

The script starts a disposable node (port 19203) with the setting `path.repo`, creates an index with a replica (on one node — `yellow`), finds out the reason, registers a repository, takes a snapshot, deletes a document and restores the index under another name. The container is removed on exit. The results were obtained on OpenSearch 3.10.1:

`mon.sh`:

```bash
#!/usr/bin/env bash
# Health, allocation explain and a snapshot round trip on a disposable single node.
set -u
exec 2>&1
export MSYS_NO_PATHCONV=1
OSURL=http://localhost:19203
J='Content-Type: application/json'
trap 'docker rm -f learn-osr >/dev/null 2>&1' EXIT
docker rm -f learn-osr >/dev/null 2>&1
docker run -d --name learn-osr -p 127.0.0.1:19203:9200 -e discovery.type=single-node \
  -e DISABLE_SECURITY_PLUGIN=true -e DISABLE_INSTALL_DEMO_CONFIG=true \
  -e path.repo=/tmp/snapshots -e "OPENSEARCH_JAVA_OPTS=-Xms512m -Xmx512m" opensearchproject/opensearch:3.10.1 >/dev/null
until curl -s "$OSURL/_cluster/health" 2>/dev/null | grep -q status; do sleep 3; done
docker exec -u 0 learn-osr sh -c 'mkdir -p /tmp/snapshots && chown opensearch:opensearch /tmp/snapshots'
call() { curl -s -X "$1" "$OSURL$2" -H "$J" ${3:+-d "$3"}; echo; }

echo "--- an index with a replica on one node"
call PUT /orders '{"settings":{"number_of_shards":1,"number_of_replicas":1}}' >/dev/null
for i in 1 2 3; do curl -s -X PUT "$OSURL/orders/_doc/$i?refresh=true" -H "$J" -d "{\"n\":$i}" -o /dev/null; done
sleep 2
call GET '/_cluster/health/orders?filter_path=status,number_of_nodes,active_shards,unassigned_shards'
curl -s "$OSURL/_cat/shards/orders?h=shard,prirep,state&s=prirep"

echo "--- why the replica is not placed"
call GET '/_cluster/allocation/explain?filter_path=current_state,unassigned_info.reason,node_allocation_decisions.deciders.decider' '{"index":"orders","shard":0,"primary":false}'

echo "--- the fix on one node: no replica (and no spare copy)"
call PUT /orders/_settings '{"number_of_replicas":0}' >/dev/null
call GET '/_cluster/health/orders?wait_for_status=green&filter_path=status'

echo "--- a repository and a snapshot"
call PUT /_snapshot/local '{"type":"fs","settings":{"location":"/tmp/snapshots"}}'
call PUT '/_snapshot/local/snap-1?wait_for_completion=true&filter_path=snapshot.snapshot,snapshot.state,snapshot.indices,snapshot.shards' '{"indices":"orders","include_global_state":false}'

echo "--- a mistake, then a restore under another name"
call DELETE /orders/_doc/1 >/dev/null
call POST /orders/_refresh >/dev/null
echo -n "now:      "; call GET '/orders/_count?filter_path=count'
call POST '/_snapshot/local/snap-1/_restore?wait_for_completion=true&filter_path=snapshot.shards' '{"indices":"orders","rename_pattern":"(.+)","rename_replacement":"restored-$1"}'
echo -n "restored: "; call GET '/restored-orders/_count?filter_path=count'
echo "--- restoring over an open index is refused"
curl -s -X POST "$OSURL/_snapshot/local/snap-1/_restore" -H "$J" -d '{"indices":"orders"}' | grep -o 'cannot restore index \[orders\] because an open index[^"]*' | head -1
```

```text
--- an index with a replica on one node
{"status":"yellow","number_of_nodes":1,"active_shards":1,"unassigned_shards":1}
0 p STARTED
0 r UNASSIGNED
--- why the replica is not placed
{"current_state":"unassigned","unassigned_info":{"reason":"INDEX_CREATED"},"node_allocation_decisions":[{"deciders":[{"decider":"same_shard"}]}]}
--- the fix on one node: no replica (and no spare copy)
{"status":"green"}
--- a repository and a snapshot
{"acknowledged":true}
{"snapshot":{"snapshot":"snap-1","indices":["orders"],"state":"SUCCESS","shards":{"total":1,"failed":0,"successful":1}}}
--- a mistake, then a restore under another name
now:      {"count":2}
{"snapshot":{"shards":{"total":1,"failed":0,"successful":1}}}
restored: {"count":3}
--- restoring over an open index is refused
cannot restore index [orders] because an open index with same name already exists in the cluster. Either close or delete the existing index or restore the index under a different name by providing a rename pattern and replacement name
```

### Walkthrough

- An index with one replica on one node is `yellow`: 1 shard is active and 1 is unassigned; `_cat/shards` shows the replica (`r`) in the state `UNASSIGNED`. The data is available meanwhile.
- `allocation/explain` names the reason: `INDEX_CREATED` and the rule `same_shard` — copies of one shard are not placed on one node and there is no second node. After `number_of_replicas: 0` the status is `green` but there is no spare copy.
- The repository `local` of the type `fs` is registered because its directory is in the node's `path.repo`. The snapshot `snap-1` ended with `SUCCESS`: 1 shard of 1.
- After deleting a document the index has 2 documents while the one restored under the name `restored-orders` has 3: the snapshot kept the former state.
- A restore over the open index `orders` was rejected: the index must be closed or deleted or restored under another name (`rename_pattern`, `rename_replacement`).

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| understand why `yellow` or `red` | `_cluster/health`, `_cat/shards`, `allocation/explain` | guessing from logs |
| protection from deletion and corruption of data | snapshots on a schedule into a repository | replicas |
| protection from a node failure | replicas (see [module 07](../07-cluster-and-shards/basics.en.md)) | snapshots: a restore takes time |
| a cluster of several nodes | shared storage: S3 or similar | `fs` without a shared directory on all nodes |
| compare data before and after a mistake | restoring under another name | restoring over a working index |
| regular maintenance | snapshot policies (SM, [advanced theory](advanced.en.md)) | manual snapshots |

Comparison with analogues: [PostgreSQL](../../../postgresql/modules/12-backups-and-recovery/basics.en.md) has logical dumps and physical copies while OpenSearch has snapshots of shards in a repository; cluster indicators are usually collected by an [observability](../../../observability/overview.en.md) system (an exporter reads the same APIs).

## Try it yourself

1. Register an `fs` repository with the directory `/tmp/x` on a node without `path.repo`. What does the server answer?
2. After `number_of_replicas: 0` what does `_cat/shards` show?
3. Why does a replica not save from an accidental deletion of a document?

<details>
<summary>Answers</summary>

1. An error: `location [/tmp/x] doesn't match any of the locations specified by path.repo because this setting is empty` (checked by running): the repository directory must be listed in the node's `path.repo`.
2. Only the primary shard (`p`, `STARTED`): there is no replica anymore so the index is `green` but without a spare copy.
3. A deletion is replicated to all copies of the shard like a write; a document can be returned only from a snapshot.

</details>

## Summary

- `_cluster/health`, `_cat/indices` and `_cat/shards` show the state; `allocation/explain` names the reason of an unassigned shard.
- On one node there is nowhere to place a replica (`same_shard`): an index with a replica is `yellow`.
- A snapshot is kept in a repository; for `fs` the directory must be in `path.repo` and shared by all nodes.
- Restoring under another name allows comparing data and does not touch the working index; over an open index it is rejected.
- Replicas protect from a node failure and snapshots from mistakes and data loss.

**Next:** data must not only be stored but also prepared before writing to an index: parsing logs and adding fields. Ingest pipelines do this — [module 13](../13-ingest-pipelines/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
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
