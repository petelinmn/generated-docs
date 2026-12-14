---
title: "Мониторинг и резервные копии: базовая теория"
lang: ru
track: opensearch
kind: module
doc: basics
slug: 12-monitoring-and-snapshots
part: 3
tags: [opensearch, monitoring, snapshots, backup, slow-log]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2026-12-07
---

# Мониторинг и резервные копии: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Три запроса, с которых стоит начать, и первый снапшот.

## Здоровье кластера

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

Узел один, поэтому реплику разместить негде: статус `yellow`, а шард `UNASSIGNED`.

## Почему шард не размещён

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

Решающее правило — копии одного шарда не живут на одном узле. После `number_of_replicas: 0` индекс стал зелёным, но запасной копии у него нет.

## Репозиторий и снимок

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

Каталог файлового репозитория должен быть перечислен в `path.repo` у всех узлов и быть общим для них. В production обычно используют объектное хранилище (S3 и аналоги).

## Восстановление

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

Восстановление под другим именем позволяет сравнить и перенести нужное, не трогая рабочий индекс.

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

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [07 · Кластер и шарды](../../modules/07-cluster-and-shards/overview.ru.md)
- [10 · Производительность](../../modules/10-performance/overview.ru.md)
- [08 · Жизненный цикл индексов](../../modules/08-index-lifecycle/overview.ru.md)
- [PostgreSQL: резервные копии](../../../postgresql/modules/12-backups-and-recovery/overview.ru.md)

## Источники

- [Cluster health](https://docs.opensearch.org/latest/api-reference/cluster-api/cluster-health/)
- [Allocation explain](https://docs.opensearch.org/latest/api-reference/cluster-api/cluster-allocation/)
- [Take and restore snapshots](https://docs.opensearch.org/latest/tuning-your-cluster/availability-and-recovery/snapshots/snapshot-restore/)
- [Snapshot management](https://docs.opensearch.org/latest/tuning-your-cluster/availability-and-recovery/snapshots/snapshot-management/)
- [Logs](https://docs.opensearch.org/latest/install-and-configure/configuring-opensearch/logs/)
- [Nodes stats](https://docs.opensearch.org/latest/api-reference/nodes-apis/nodes-stats/)
