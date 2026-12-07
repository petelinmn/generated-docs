---
title: "Exercises: OpenSearch on Kubernetes"
lang: en
track: opensearch
kind: module
doc: exercises
slug: 14-kubernetes
part: 3
tags: [opensearch, kubernetes, statefulset, operator, persistent-volume]
versions: "OpenSearch 3.10.1; opensearch-k8s-operator 3.0.0"
status: draft
updated: 2026-12-07
---

# Exercises: OpenSearch on Kubernetes

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Quorum

**Task:** compute how many of 7 managers may be lost.

**Expected result:** `3`.

<details><summary>Hint</summary>

a majority is `n // 2 + 1`.

</details>

<details><summary>Solution</summary>

```python
n = 7
print(n - (n // 2 + 1))
```

```text
3
```

</details>

## 2. Restart preparation

**Task:** disable replica allocation, then restore the default and confirm the setting is gone.

**Expected result:** `primaries`, then `{}`.

<details><summary>Hint</summary>

the value `None` removes the setting.

</details>

<details><summary>Solution</summary>

```python
key = "cluster.routing.allocation.enable"
client.cluster.put_settings(body={"transient": {key: "primaries"}})
print(client.cluster.get_settings(params={"flat_settings": "true"})["transient"][key])
client.cluster.put_settings(body={"transient": {key: None}})
print(client.cluster.get_settings(params={"flat_settings": "true"})["transient"])
```

```text
primaries
{}
```

</details>

## 3. Why yellow

**Task:** ask the cluster why a replica is unassigned.

**Expected result:** the `same_shard` decider.

<details><summary>Hint</summary>

`_cluster/allocation/explain`.

</details>

<details><summary>Solution</summary>

```python
client.indices.create(index="demo", body={"settings": {"number_of_shards": 1, "number_of_replicas": 1}})
info = client.cluster.allocation_explain(body={"index": "demo", "shard": 0, "primary": False})
print(info["current_state"])
print(sorted({d["decider"] for node in info["node_allocation_decisions"] for d in node["deciders"]}))
```

```text
unassigned
['same_shard']
```

</details>
