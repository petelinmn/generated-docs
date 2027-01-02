---
title: "Practicum: Cluster and shards"
lang: en
track: opensearch
kind: module
doc: practice
slug: 07-cluster-and-shards
part: 2
tags: [cluster, shard, replica, shard-allocation, high-availability]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2027-01-02
---

# Practicum: Cluster and shards

🌐 [Русский](practice.ru.md) · **English**

A cluster of three nodes loses a node, restores the copies by itself and takes the node back. Then it shows what happens when the majority is lost.

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments: do not type them. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Docker and about 4 GB of free memory are needed. The nodes `os-a`, `os-b` and `os-c` share a separate network.

```bash
docker network create os-net >/dev/null
for n in os-a os-b os-c; do docker run -d --name $n --hostname $n --network os-net -e cluster.name=learn -e node.name=$n -e discovery.seed_hosts=os-a,os-b,os-c -e cluster.initial_cluster_manager_nodes=os-a,os-b,os-c -e cluster.routing.allocation.disk.threshold_enabled=false -e DISABLE_SECURITY_PLUGIN=true -e DISABLE_INSTALL_DEMO_CONFIG=true -e "OPENSEARCH_JAVA_OPTS=-Xms512m -Xmx512m" opensearchproject/opensearch:3.10.1 >/dev/null; done
os() { docker exec -i os-a curl -s -m 40 -X "$1" "localhost:9200$2" -H 'Content-Type: application/json' ${3:+-d "$3"}; echo; }
until os GET '/_cluster/health?filter_path=number_of_nodes' | grep -q 3; do sleep 2; done
os GET '/_cluster/health?filter_path=status,number_of_nodes'
os GET '/_cat/nodes?h=name,node.role&s=name'
```

```text
{"status":"yellow","number_of_nodes":3}
os-a dimr
os-b dimr
os-c dimr
```

## Part 1. Shards and replicas

```bash
os PUT '/orders?wait_for_active_shards=all' '{"settings":{"number_of_shards":3,"number_of_replicas":1,"index.unassigned.node_left.delayed_timeout":"5s"}}'
for i in $(seq 1 30); do os PUT "/orders/_doc/$i?filter_path=x" "{\"n\":$i}" >/dev/null; done
os POST '/orders/_refresh?filter_path=_shards.failed'
shards() { os GET '/_cat/shards/orders?h=shard,prirep,state,docs,node&s=shard,prirep'; }
shards
```

```text
{"acknowledged":true,"shards_acknowledged":true,"index":"orders"}
{"_shards":{"failed":0}}
0 p STARTED  6 os-a
0 r STARTED  6 os-b
1 p STARTED 13 os-b
1 r STARTED 13 os-c
2 p STARTED 11 os-c
2 r STARTED 11 os-a
```

**Check:** every shard has two copies, and they are always on different nodes.

## Part 2. A node is gone

```bash
docker stop os-c >/dev/null
until os GET '/_cluster/health?filter_path=number_of_nodes' | grep -q 2; do sleep 1; done
os GET '/orders/_count?filter_path=count,_shards'
os GET '/_cluster/health/orders?wait_for_status=green&wait_for_no_relocating_shards=true&timeout=40s&filter_path=status,number_of_nodes'
shards
```

```text
{"count":30,"_shards":{"total":3,"successful":3,"skipped":0,"failed":0}}
{"status":"green","number_of_nodes":2}
0 p STARTED  6 os-a
0 r STARTED  6 os-b
1 p STARTED 13 os-b
1 r STARTED 13 os-a
2 p STARTED 11 os-a
2 r STARTED 11 os-b
```

**Check:** all 30 documents are available. A few seconds later the missing copies are created on the remaining nodes, and the status is `green` again.

## Part 3. The node is back

```bash
docker start os-c >/dev/null
os GET '/_cluster/health?wait_for_nodes=3&timeout=40s&filter_path=number_of_nodes'
sleep 8; os GET '/_cluster/health?wait_for_no_relocating_shards=true&timeout=30s&filter_path=status'
shards | awk '{print $5}' | sort | uniq -c
```

```text
{"number_of_nodes":3}
{"status":"green"}
      1
      2 os-a
      2 os-b
      2 os-c
```

**Check:** the shards are spread evenly over three nodes again.

## Part 4. More replicas than nodes

```bash
os PUT /orders/_settings '{"index":{"number_of_replicas":3}}'
sleep 5; os GET '/_cluster/health/orders?filter_path=status,unassigned_shards'
os GET '/_cluster/allocation/explain?filter_path=node_allocation_decisions.deciders.decider' | grep -oE '"decider":"[^"]*"' | sort | uniq -c
os PUT /orders/_settings '{"index":{"number_of_replicas":1}}'
```

```text
{"acknowledged":true}
{"status":"yellow","unassigned_shards":3}
      3 "decider":"same_shard"
{"acknowledged":true}
```

**Check:** the status is `yellow`: there is nowhere to put the fourth copy, as the `same_shard` rule says. The data is still available.

## Part 5. Losing the majority

```bash
sleep 5; docker stop os-b os-c >/dev/null
sleep 12
os GET '/_cat/nodes?h=name&cluster_manager_timeout=3s' | grep -oE 'cluster_manager_not_discovered_exception|master_not_discovered_exception' | head -1
os PUT '/orders/_doc/31?timeout=3s' '{"n":31}' | grep -oE '"reason":"[^"]*' | head -1 | cut -d'"' -f4 | cut -c1-120
docker start os-b >/dev/null
until os GET '/_cluster/health?filter_path=number_of_nodes' | grep -q 2; do sleep 1; done
docker start os-c >/dev/null
until os GET '/_cluster/health?filter_path=number_of_nodes' | grep 3; do sleep 1; done
os GET '/_cluster/health/orders?wait_for_status=yellow&timeout=30s&filter_path=timed_out'
os GET '/orders/_count?filter_path=count'
```

```text
cluster_manager_not_discovered_exception
[os-c][172.22.0.4:9300] Node not connected
{"number_of_nodes":3}
{"timed_out":false}
{"count":30}
```

**Check:** one node out of three has no majority: it elects no cluster manager and refuses writes. That way the cluster does not split into two independent parts. Once the nodes are back, all 30 documents are available again, and the missing copies are restored in the background.

## Cleaning up

```bash
docker rm -f -v os-a os-b os-c
docker network rm os-net
```

```text
os-a
os-b
os-c
os-net
```

## Related materials

- [Overview](overview.en.md)
- [Basic theory](basics.en.md)
- [Advanced theory](advanced.en.md)
- [Expert theory](expert.en.md)
- [Exercises](exercises.en.md)
