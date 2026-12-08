---
title: "OpenSearch on Kubernetes: advanced"
lang: en
track: opensearch
kind: module
doc: advanced
slug: 14-kubernetes
part: 3
tags: [opensearch, kubernetes, statefulset, operator, persistent-volume]
versions: "OpenSearch 3.10.1; opensearch-k8s-operator 3.0.0"
status: draft
updated: 2026-12-08
---

# OpenSearch on Kubernetes: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Node pools, memory, disks and restarts.

## Separate node pools

```yaml
nodePools:
  - component: managers
    replicas: 3
    diskSize: "10Gi"
    resources:
      requests: {cpu: "500m", memory: "2Gi"}
      limits: {memory: "2Gi"}
    roles: ["cluster_manager"]
    pdb: {enable: true, minAvailable: 2}
  - component: data
    replicas: 3
    diskSize: "200Gi"
    jvm: -Xms8g -Xmx8g
    resources:
      requests: {cpu: "4", memory: "16Gi"}
      limits: {memory: "16Gi"}
    roles: ["data", "ingest"]
    pdb: {enable: true, maxUnavailable: 1}
    persistence:
      pvc:
        storageClass: fast-ssd
        accessModes: ["ReadWriteOnce"]
```

Dedicated cluster managers do not suffer from heavy queries and GC pauses on data nodes. Pools scale and are tuned independently.

> ⚠️ Check: the fragment was only checked to be valid YAML.

## Memory and quorum

```python
def heap_gb(memory_gb):
    # half of the container memory, kept below the compressed-pointers boundary
    return min(memory_gb // 2, 31)


for memory in (4, 16, 64, 128):
    print(f"{memory:>3} GiB container -> -Xms{heap_gb(memory)}g -Xmx{heap_gb(memory)}g")
```

```text
  4 GiB container -> -Xms2g -Xmx2g
 16 GiB container -> -Xms8g -Xmx8g
 64 GiB container -> -Xms31g -Xmx31g
128 GiB container -> -Xms31g -Xmx31g
```

The other half is for the OS file cache, without which Lucene reads from disk. When the `jvm` field is absent the operator takes half of `resources.requests.memory`.

```python
for n in (1, 2, 3, 4, 5):
    majority = n // 2 + 1
    print(f"{n} cluster managers: majority {majority}, may lose {n - majority}")
```

```text
1 cluster managers: majority 1, may lose 0
2 cluster managers: majority 2, may lose 0
3 cluster managers: majority 2, may lose 1
4 cluster managers: majority 3, may lose 1
5 cluster managers: majority 3, may lose 2
```

An even number adds no fault tolerance: use 3 or 5.

## Restarting a node

```python
client.indices.create(index="orders", body={"settings": {"number_of_shards": 2, "number_of_replicas": 1}})
h = client.cluster.health(index="orders", params={"local": "true"})
print(h["status"], "nodes:", h["number_of_nodes"], "unassigned:", h["unassigned_shards"])
```

```text
yellow nodes: 1 unassigned: 2
```

With a single node there is nowhere to put replicas — hence `yellow`. Before a planned stop, replica allocation is temporarily disabled and the translog flushed:

```python
def allocation(value):
    client.cluster.put_settings(body={"persistent": {"cluster.routing.allocation.enable": value}})
    settings = client.cluster.get_settings()["persistent"]
    print(settings.get("cluster", {}).get("routing", {}).get("allocation", {}).get("enable", "default"))


allocation("primaries")   # before restarting a node
print(client.indices.flush()["_shards"]["failed"], "flush failures")
allocation(None)          # after the node has rejoined
```

```text
primaries
0 flush failures
default
```

Without this the cluster would start copying shards as soon as the node disappeared. The delay after an unexpected node loss is an index setting:

```python
client.indices.put_settings(index="orders", body={"index.unassigned.node_left.delayed_timeout": "5m"})
settings = client.indices.get_settings(index="orders")["orders"]["settings"]["index"]
print(settings["unassigned"]["node_left"]["delayed_timeout"])
```

```text
5m
```

## Draining a node

```python
name = client.cat.nodes(params={"format": "json", "h": "name"})[0]["name"]
client.cluster.put_settings(body={"transient": {"cluster.routing.allocation.exclude._name": name}})
shards = client.cat.shards(index="orders", params={"format": "json", "h": "shard,prirep,state"})
for s in sorted(shards, key=lambda s: (s["shard"], s["prirep"])):
    print(s["shard"], s["prirep"], s["state"])
client.cluster.put_settings(body={"transient": {"cluster.routing.allocation.exclude._name": None}})
```

```text
0 p STARTED
0 r UNASSIGNED
1 p STARTED
1 r UNASSIGNED
```

The node is excluded from allocation, yet the shards stayed on it: there is nowhere to move. Draining finishes only when other nodes have room and copies do not collide. Before scaling the StatefulSet down, make sure the excluded node is really empty.

## Disks

- Use block SSD volumes; network file systems are unsuitable for Lucene data.
- Growing `diskSize` needs a StorageClass with `allowVolumeExpansion: true`; a volume cannot shrink.
- Do not combine disk expansion with other changes.
- Watch the watermarks: a full disk turns indices read-only.

## Related materials

- [Expert theory](expert.en.md)
- [07 · Cluster and shards](../../modules/07-cluster-and-shards/overview.en.md)
- [12 · Monitoring and snapshots](../../modules/12-monitoring-and-snapshots/overview.en.md)
- [11 · Security](../../modules/11-security/overview.en.md)
- [Kubernetes: storage](../../../kubernetes/modules/08-storage/overview.en.md)
- [Kubernetes: workloads](../../../kubernetes/modules/12-workloads/overview.en.md)
- [Kubernetes: CRDs and operators](../../../kubernetes/modules/19-crd-and-operators/overview.en.md)

## Sources

- [OpenSearch operator user guide 3.0.0](https://github.com/opensearch-project/opensearch-k8s-operator/blob/v3.0.0/docs/userguide/main.md)
- [OpenSearch Kubernetes Operator 3.0 GA](https://opensearch.org/blog/opensearch-kubernetes-operator-3-0-is-now-generally-available/)
- [Cluster formation: voting and quorums](https://docs.opensearch.org/latest/tuning-your-cluster/index/)
- [Rolling upgrade](https://docs.opensearch.org/latest/install-and-configure/upgrade-opensearch/rolling-upgrade/)
