---
title: "Мониторинг и резервные копии: продвинутая теория"
lang: ru
track: opensearch
kind: module
doc: advanced
slug: 12-monitoring-and-snapshots
part: 3
tags: [opensearch, monitoring, snapshots, backup, slow-log]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2026-12-07
---

# Мониторинг и резервные копии: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Статистика узлов

```python
node = next(iter(client.nodes.stats(metric="jvm,fs,breaker,thread_pool")["nodes"].values()))
print("heap used %:", 0 < node["jvm"]["mem"]["heap_used_percent"] < 100)
print("disk free < total:", node["fs"]["total"]["available_in_bytes"] < node["fs"]["total"]["total_in_bytes"])
print("breakers:", sorted(node["breakers"]))
print("search rejected:", node["thread_pool"]["search"]["rejected"])
```

```text
heap used %: True
disk free < total: True
breakers: ['fielddata', 'in_flight_requests', 'neural_search', 'parent', 'request']
search rejected: 0
```

| Метрика | Тревожный признак |
|---|---|
| heap после сборки мусора | постоянно высокий |
| свободный диск | приближение к watermark |
| `rejected` в пулах | растёт |
| срабатывания breakers | есть |
| время GC | длинные паузы |
| лаг и очереди pending tasks | растут |

## Статистика индекса

```python
client.search(index="orders", body={"query": {"match_all": {}}})
s = client.indices.stats(index="orders")["_all"]["primaries"]
print("docs:", s["docs"]["count"], "deleted:", s["docs"]["deleted"])
print("indexed:", s["indexing"]["index_total"] > 0, "queries:", s["search"]["query_total"] > 0)
print("segments:", s["segments"]["count"] >= 1)
```

```text
docs: 3 deleted: 2
indexed: True queries: True
segments: True
```

Это накопительные счётчики: для скоростей берите разницу между замерами.

## Slow log

```python
client.indices.put_settings(index="orders", body={"index.search.slowlog.threshold.query.warn": "0ms"})
client.search(index="orders", body={"query": {"match_all": {}}})
got = client.indices.get_settings(index="orders", name="index.search.slowlog.*")
print(got["orders"]["settings"]["index"]["search"]["slowlog"]["threshold"])
```

```text
{'query': {'warn': '0ms'}}
```

С порогом `0ms` в журнал попадает любой запрос:

```text
[<time>][WARN ][i.s.s.query              ] [node-1] [orders][0] took[365.7micros], took_millis[0], total_hits[3 hits], stats[], search_type[QUERY_THEN_FETCH], total_shards[1], source[{"query":{"match_all":{"boost":1.0}}}], id[], r...
```

В рабочей системе ставьте реальные пороги по уровням (`warn`, `info`) и помните: в журнал попадает текст запроса, а значит, возможно, и персональные данные.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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
