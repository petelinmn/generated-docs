---
title: "Cluster and shards: fundamentals"
lang: en
track: opensearch
kind: module
doc: basics
slug: 07-cluster-and-shards
part: 2
tags: [cluster, shard, replica, shard-allocation, high-availability]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-11-25
---

# Cluster and shards: fundamentals

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

A single node from [module 01](../01-opensearch-basics/basics.en.md) is one point of failure and a limit of memory. When there is a lot of data or the service must not stop an index is distributed over several nodes. By the end of the module the reader can:

- explain what a cluster, a cluster manager, a shard and a replica are;
- start a cluster of three nodes and see where the copies of shards lie;
- read the cluster colours `green`, `yellow`, `red`;
- describe what happens when a node disappears and returns;
- know that the number of replicas changes at any time while the number of primary shards only at index creation.

## The model: a library with branches

A **cluster** is several nodes with one name working as a whole. A **shard** is a part of an index: an index is cut into parts so that they fit on different nodes and are processed in parallel. A **replica** is a copy of a shard on another node: it answers searches and replaces the shard at a failure. One of the nodes is the **cluster manager**: it keeps the map of which shard lies where. An analogy: books of a library network are arranged over branches (shards), each part has a duplicate in another branch (a replica) and a coordinator knows what is where.

```mermaid
flowchart LR
  subgraph N1[node 1]
    P0["shard 0 (primary)"]
    R2["shard 2 (replica)"]
  end
  subgraph N2[node 2]
    P1["shard 1 (primary)"]
    R0["shard 0 (replica)"]
  end
  subgraph N3[node 3]
    P2["shard 2 (primary)"]
    R1["shard 1 (replica)"]
  end
  P0 -.copy.-> R0
  P1 -.copy.-> R1
  P2 -.copy.-> R2
```

## The words you need

| Term | What it is |
|---|---|
| node | one OpenSearch process |
| cluster | nodes sharing a `cluster.name` |
| cluster manager | the elected node that owns and changes the cluster state |
| primary shard | a part of an index that takes writes first |
| replica | a copy of a primary on another node; it serves searches too |

## A three-node cluster

You need Docker and about 3 GB of free memory.

```bash
# disposable local cluster, security disabled: never expose it
docker network create osnet
for i in 1 2 3; do
  zone=$(echo "a b c" | cut -d' ' -f$i)
  port=""; [ $i = 1 ] && port="-p 127.0.0.1:9200:9200"
  docker run -d --name os-node$i --network osnet $port \
    -e cluster.name=learn -e node.name=os-node$i -e node.attr.zone=$zone \
    -e discovery.seed_hosts=os-node1,os-node2,os-node3 \
    -e cluster.initial_cluster_manager_nodes=os-node1,os-node2,os-node3 \
    -e DISABLE_SECURITY_PLUGIN=true -e DISABLE_INSTALL_DEMO_CONFIG=true \
    -e "OPENSEARCH_JAVA_OPTS=-Xms512m -Xmx512m" opensearchproject/opensearch:3.10.1
done
# cleanup: docker rm -f os-node1 os-node2 os-node3 && docker network rm osnet
```

```python
from opensearchpy import OpenSearch

client = OpenSearch(hosts=[{"host": "localhost", "port": 9200}])
client.cluster.health(wait_for_nodes="3")

client.indices.create(index="orders", body={"settings": {"number_of_shards": 3, "number_of_replicas": 1}})
for i in range(1, 31):
    client.index(index="orders", id=str(i), body={"n": i})
client.indices.refresh(index="orders")

def health(index="orders"):
    h = client.cluster.health(index=index, wait_for_status="green")
    return h["status"], h["active_shards"], h["unassigned_shards"]

health()                      # ('green', 6, 0)
```

3 primaries with one replica each make 6 copies.

## Where the shards are

```python
print(client.cat.shards(index="orders", h="shard,prirep,docs,node", s="shard,prirep", v=True))
```

```text
shard prirep docs node
0     p         6 os-node2
0     r         6 os-node1
1     p        13 os-node1
1     r        13 os-node3
2     p        11 os-node3
2     r        11 os-node2
```

Two copies of a shard never share a node. A document goes to a shard by a hash of its routing value (`_id` by default), so the split is not always even: here 6, 13 and 11 documents.

## Cluster colour

| Status | Means |
|---|---|
| green | every copy is assigned |
| yellow | all primaries are there, some replicas are not: data is available, less redundancy |
| red | at least one primary is missing: some data is unavailable |

## What happens when a node goes away

```text
$ docker stop os-node3

status yellow, 2 nodes, active_shards 4, unassigned_shards 2, delayed_unassigned_shards 2
... 75 seconds later
status green, active_shards 6, unassigned_shards 0      the missing replicas were rebuilt on the two remaining nodes
```

First the cluster waits: the node may come back after a restart. The default `index.unassigned.node_left.delayed_timeout` is `1m`, after which replicas are rebuilt. Bring the node back: `docker start os-node3`.

## Shard and replica counts

```python
from opensearchpy.exceptions import RequestError

client.indices.put_settings(index="orders", body={"number_of_replicas": 2})
health()                      # ('green', 9, 0)      replicas can be changed at any time

try:
    client.indices.put_settings(index="orders", body={"number_of_shards": 6})
except RequestError as e:
    print(e.status_code)      # 400                  primaries are fixed at creation

client.indices.put_settings(index="orders", body={"number_of_replicas": 1})
```

## A scenario: a node failure in a three-node cluster

The script starts three nodes with a common cluster name in Docker, creates the index `orders` of 3 primary shards and 1 replica each, writes 30 documents, stops one node, waits for recovery and returns it. For speed the index has the delay `index.unassigned.node_left.delayed_timeout` of 5 seconds (1 minute by default). The script uses port 19201 and removes the containers on exit; about 2 GB of free memory is needed. The placement of shards and the chosen cluster manager may differ on every run. The results were obtained on OpenSearch 3.10.1:

`cluster.sh`:

```bash
#!/usr/bin/env bash
# A disposable three-node OpenSearch cluster (security disabled: never expose it).
set -u
exec 2>&1
export MSYS_NO_PATHCONV=1
OSURL=${OSURL:-http://localhost:19201}
J='Content-Type: application/json'
cleanup() { docker rm -f learn-osn1 learn-osn2 learn-osn3 >/dev/null 2>&1; docker network rm learn-osnet >/dev/null 2>&1; }
trap cleanup EXIT
cleanup
docker network create learn-osnet >/dev/null
for i in 1 2 3; do
  port=""; [ "$i" = 1 ] && port="-p 127.0.0.1:19201:9200"
  docker run -d --name learn-osn$i --network learn-osnet $port \
    -e cluster.name=learn -e node.name=learn-osn$i \
    -e discovery.seed_hosts=learn-osn1,learn-osn2,learn-osn3 \
    -e cluster.initial_cluster_manager_nodes=learn-osn1,learn-osn2,learn-osn3 \
    -e DISABLE_SECURITY_PLUGIN=true -e DISABLE_INSTALL_DEMO_CONFIG=true \
    -e "OPENSEARCH_JAVA_OPTS=-Xms512m -Xmx512m" opensearchproject/opensearch:3.10.1 >/dev/null
done
health() { curl -s "$OSURL/_cluster/health/orders?$1&filter_path=status,number_of_nodes,active_primary_shards,active_shards,unassigned_shards"; echo; }
until curl -s "$OSURL/_cluster/health?wait_for_nodes=3&timeout=5s" 2>/dev/null | grep -q '"number_of_nodes":3'; do sleep 3; done

echo "--- three nodes, one of them is the elected cluster manager"
curl -s "$OSURL/_cat/nodes?h=name,node.role,cluster_manager&s=name"

echo "--- an index with 3 primary shards and 1 replica each"
curl -s -X PUT "$OSURL/orders" -H "$J" -d '{"settings":{"number_of_shards":3,"number_of_replicas":1,"index.unassigned.node_left.delayed_timeout":"5s"}}' -o /dev/null
for i in $(seq 1 30); do curl -s -X PUT "$OSURL/orders/_doc/$i" -H "$J" -d "{\"n\":$i}" -o /dev/null; done
curl -s -X POST "$OSURL/orders/_refresh" -o /dev/null
health "wait_for_status=green&timeout=60s"
echo "--- where the copies live (p = primary, r = replica)"
curl -s "$OSURL/_cat/shards/orders?h=shard,prirep,docs,node&s=shard,prirep"

echo "--- a node is stopped"
docker stop learn-osn3 >/dev/null
sleep 3
health "timeout=1s"
echo "--- the search still answers"
curl -s "$OSURL/orders/_count?filter_path=count"; echo
echo "--- after the delay the lost copies are rebuilt on the other nodes"
health "wait_for_status=green&timeout=90s"
echo "--- the node comes back"
docker start learn-osn3 >/dev/null
until curl -s "$OSURL/_cluster/health?wait_for_nodes=3&timeout=5s" 2>/dev/null | grep -q '"number_of_nodes":3'; do sleep 3; done
health "wait_for_status=green&timeout=90s"

echo "--- replicas can change at any time, primaries cannot"
curl -s -X PUT "$OSURL/orders/_settings" -H "$J" -d '{"number_of_replicas":2}'; echo
health "wait_for_status=green&timeout=60s"
curl -s -X PUT "$OSURL/orders/_settings" -H "$J" -d '{"number_of_shards":6}' | grep -o "Can't update non dynamic settings[^\"]*" | head -1
```

```text
--- three nodes, one of them is the elected cluster manager
learn-osn1 dimr *
learn-osn2 dimr -
learn-osn3 dimr -
--- an index with 3 primary shards and 1 replica each
{"status":"green","number_of_nodes":3,"active_primary_shards":3,"active_shards":6,"unassigned_shards":0}
--- where the copies live (p = primary, r = replica)
0 p  6 learn-osn3
0 r  6 learn-osn2
1 p 13 learn-osn2
1 r 13 learn-osn1
2 p 11 learn-osn1
2 r 11 learn-osn3
--- a node is stopped
{"status":"yellow","number_of_nodes":2,"active_primary_shards":3,"active_shards":4,"unassigned_shards":2}
--- the search still answers
{"count":30}
--- after the delay the lost copies are rebuilt on the other nodes
{"status":"green","number_of_nodes":2,"active_primary_shards":3,"active_shards":6,"unassigned_shards":0}
--- the node comes back
{"status":"green","number_of_nodes":3,"active_primary_shards":3,"active_shards":6,"unassigned_shards":0}
--- replicas can change at any time, primaries cannot
{"acknowledged":true}
{"status":"green","number_of_nodes":3,"active_primary_shards":3,"active_shards":9,"unassigned_shards":0}
Can't update non dynamic settings [[index.number_of_shards]] for open indices [[orders/jOE9bXJATv6KS7Bgt90lww]]
```

### Walkthrough

- `_cat/nodes` shows three nodes with the roles `dimr`; the asterisk marks the elected cluster manager.
- An index of 3 shards with 1 replica is 6 copies (`active_shards: 6`), status `green`. Copies of one shard lie on different nodes: shard 0 on `learn-osn1` and `learn-osn2` and likewise for the others.
- Documents were spread over the shards by the hash of `_id`: 6, 13 and 11, not evenly.
- After a node stop the status is `yellow`: 4 copies are active, 2 are unassigned but all primary shards exist and `_count` is still 30: the data is available.
- After the set delay the missing copies were rebuilt on the two remaining nodes (`green`, 6 copies with `number_of_nodes: 2`). With the return of the third node the cluster is again of three nodes.
- `number_of_replicas: 2` was applied at once (9 copies, `green`) while `number_of_shards` cannot be changed: `Can't update non dynamic settings`.

## When to use what

| Situation | Suits | Does not suit, better |
|---|---|---|
| development and tests | one node, `number_of_replicas: 0` | a cluster of three nodes |
| a production system, data must not be lost | at least 3 nodes and at least 1 replica | one node |
| more data than fits on a node | more shards and nodes | one huge shard |
| more read throughput is needed | more replicas | more primary shards |
| a backup | snapshots | replicas: mistakes and deletions are copied |

Comparison with analogues: [PostgreSQL](../../../postgresql/modules/11-replication/basics.en.md) replicates the whole server while OpenSearch distributes and copies separate shards between equal nodes; [Kafka](../../../kafka/overview.en.md) divides a topic into partitions on the same principle. The general theory of fault tolerance is in [distributed systems](../../../distributed-systems/overview.en.md).

## Try it yourself

1. Raise `number_of_replicas` to 2 on three nodes. How many copies result and what is the status?
2. Why can the number of primary shards not be changed in an existing index?
3. Why at a node loss is the status first `yellow` and not `red`?

<details>
<summary>Answers</summary>

1. 9 copies (3 primaries and 6 replicas), `green`: each node has one copy of each shard (checked by running).
2. A document goes to a shard by the hash of `_id` modulo the number of shards; with a changed number documents would be looked up in the wrong shard. A new index and `_reindex` are needed ([module 05](../05-indexing-at-scale/basics.en.md)).
3. Copies are lost but each shard kept at least one: all primary shards are assigned (if a primary is lost a replica replaces it). `red` means a whole shard is lost.

</details>

## Common beginner mistakes

- Many tiny shards "for growth": each costs memory and takes part in searches.
- Treating replicas as a backup: deletion and corruption are repeated on replicas. Backups are snapshots.
- Panicking over yellow on a single node: a replica simply has nowhere to go.

## Summary

- A cluster is nodes with a common name; the cluster manager keeps the map of shard placement.
- An index is divided into primary shards, each has replicas on other nodes; copies of one shard do not lie on one node.
- `green` — all copies are assigned, `yellow` — all primaries exist but some replicas do not, `red` — a whole shard is lost.
- After a node loss the cluster waits (a minute by default) and rebuilds copies on the remaining nodes.
- Replicas can be changed freely and primary shards only at index creation.

**Next:** data grows and old indexes must be moved to cheaper storage or deleted by rules. How to automate this — in [module 08](../08-index-lifecycle/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [01 · OpenSearch basics](../01-opensearch-basics/basics.en.md)

## Sources

- [Cluster health API](https://docs.opensearch.org/latest/api-reference/cluster-api/cluster-health/)
- [Creating a cluster](https://docs.opensearch.org/latest/tuning-your-cluster/)
