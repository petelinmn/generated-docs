---
title: "Упражнения: OpenSearch в Kubernetes"
lang: ru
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

# Упражнения: OpenSearch в Kubernetes

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Кворум

**Задача:** посчитайте, сколько управляющих узлов можно потерять при 7.

**Ожидаемый результат:** `3`.

<details><summary>Подсказка</summary>

большинство — `n // 2 + 1`.

</details>

<details><summary>Решение</summary>

```python
n = 7
print(n - (n // 2 + 1))
```

```text
3
```

</details>

## 2. Подготовка к перезапуску

**Задача:** запретите размещение реплик, затем верните значение по умолчанию и убедитесь, что настройка исчезла.

**Ожидаемый результат:** `primaries`, затем `{}`.

<details><summary>Подсказка</summary>

значение `None` удаляет настройку.

</details>

<details><summary>Решение</summary>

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

## 3. Почему yellow

**Задача:** попросите у кластера объяснить, почему реплика не размещена.

**Ожидаемый результат:** решение `same_shard`.

<details><summary>Подсказка</summary>

`_cluster/allocation/explain`.

</details>

<details><summary>Решение</summary>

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
