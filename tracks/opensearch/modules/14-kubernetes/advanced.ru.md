---
title: "OpenSearch в Kubernetes: продвинутая теория"
lang: ru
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

# OpenSearch в Kubernetes: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Раздельные пулы узлов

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

Выделенные cluster manager не страдают от тяжёлых запросов и пауз GC на узлах данных. Пулы можно масштабировать и настраивать независимо.

> ⚠️ Проверить: 

## Память и кворум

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

Вторая половина памяти нужна файловому кэшу ОС, без него Lucene читает с диска. Если поле `jvm` не задано, оператор берёт половину `resources.requests.memory`.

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

Чётное число не добавляет отказоустойчивости: берите 3 или 5.

## Перезапуск узла

```python
client.indices.create(index="orders", body={"settings": {"number_of_shards": 2, "number_of_replicas": 1}})
h = client.cluster.health(index="orders", params={"local": "true"})
print(h["status"], "nodes:", h["number_of_nodes"], "unassigned:", h["unassigned_shards"])
```

```text
yellow nodes: 1 unassigned: 2
```

На одном узле реплики разместить негде — отсюда `yellow`. Перед плановой остановкой временно запрещают перераспределение реплик и сбрасывают translog:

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

Без этого кластер начал бы копировать шарды, как только узел исчез. Отсрочку после неожиданного ухода узла задаёт настройка индекса:

```python
client.indices.put_settings(index="orders", body={"index.unassigned.node_left.delayed_timeout": "5m"})
settings = client.indices.get_settings(index="orders")["orders"]["settings"]["index"]
print(settings["unassigned"]["node_left"]["delayed_timeout"])
```

```text
5m
```

## Вывод узла из кластера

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

Узел исключён из размещения, но шарды остались на нём: переехать некуда. Drain завершается только когда на остальных узлах есть место и копии не конфликтуют. Перед уменьшением числа реплик StatefulSet убедитесь, что исключённый узел действительно опустел.

## Диски

- Используйте блочные SSD-тома; сетевые файловые системы для данных Lucene не подходят.
- Увеличение `diskSize` требует StorageClass с `allowVolumeExpansion: true`; уменьшить том нельзя.
- Не совмещайте расширение дисков с другими изменениями.
- Следите за watermark: при заполнении диска индексы становятся доступны только для чтения.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [07 · Кластер и шарды](../../modules/07-cluster-and-shards/overview.ru.md)
- [12 · Мониторинг и снимки](../../modules/12-monitoring-and-snapshots/overview.ru.md)
- [11 · Безопасность](../../modules/11-security/overview.ru.md)
- [Kubernetes: хранилище](../../../kubernetes/modules/08-storage/overview.ru.md)
- [Kubernetes: нагрузки](../../../kubernetes/modules/12-workloads/overview.ru.md)
- [Kubernetes: CRD и операторы](../../../kubernetes/modules/19-crd-and-operators/overview.ru.md)

## Источники

- [OpenSearch operator user guide 3.0.0](https://github.com/opensearch-project/opensearch-k8s-operator/blob/v3.0.0/docs/userguide/main.md)
- [OpenSearch Kubernetes Operator 3.0 GA](https://opensearch.org/blog/opensearch-kubernetes-operator-3-0-is-now-generally-available/)
- [Cluster formation: voting and quorums](https://docs.opensearch.org/latest/tuning-your-cluster/index/)
- [Rolling upgrade](https://docs.opensearch.org/latest/install-and-configure/upgrade-opensearch/rolling-upgrade/)
