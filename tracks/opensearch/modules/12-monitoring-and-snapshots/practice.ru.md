---
title: "Практикум: Мониторинг и резервные копии"
lang: ru
track: opensearch
kind: module
doc: practice
slug: 12-monitoring-and-snapshots
part: 3
tags: [opensearch, monitoring, snapshots, backup, slow-log]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2027-01-02
---

# Практикум: Мониторинг и резервные копии

🌐 **Русский** · [English](practice.en.md)

Жёлтое состояние кластера разбирается до причины и исправляется. Затем индекс портится и восстанавливается из снимка.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужен Docker и около 1,5 ГБ свободной памяти. Параметр `path.repo` разрешает узлу писать снимки в эту папку.

```bash
docker run -d --name os-practice -e discovery.type=single-node -e path.repo=/tmp/snapshots -e DISABLE_SECURITY_PLUGIN=true -e DISABLE_INSTALL_DEMO_CONFIG=true -e "OPENSEARCH_JAVA_OPTS=-Xms512m -Xmx512m" opensearchproject/opensearch:3.10.1 >/dev/null
os() { docker exec -i os-practice curl -s -X "$1" "localhost:9200$2" -H 'Content-Type: application/json' ${3:+-d "$3"}; echo; }
why() { grep -oE '"reason":"[^"]*' | head -1 | cut -d'"' -f4 | cut -c1-140; }
until os GET '/_cluster/health?filter_path=status' | grep -qE 'green|yellow'; do sleep 2; done
for i in 1 2 3; do os PUT "/orders/_doc/$i?refresh=true&filter_path=result" "{\"n\":$i}"; done
```

```text
{"result":"created"}
{"result":"created"}
{"result":"created"}
```

## Часть 1. Почему yellow

```bash
os GET '/_cluster/health/orders?filter_path=status,active_shards,unassigned_shards'
os GET '/_cat/shards/orders?h=shard,prirep,state,unassigned.reason'
os GET /_cluster/allocation/explain '{"index":"orders","shard":0,"primary":false}' | grep -oE '"(current_state|decider|explanation)":"[^"]*"'| cut -c1-150
```

```text
{"status":"yellow","active_shards":1,"unassigned_shards":1}
0 p STARTED
0 r UNASSIGNED INDEX_CREATED
"current_state":"unassigned"
"decider":"same_shard"
"explanation":"a copy of this shard is already allocated to this node [[orders][0], node[cMsW-55pSuy6SkP7kieA0g], [P], s[STARTED], a[id=iarRxAsIQRuiMw
```

**Проверка:** реплика не размещена: копию нельзя положить на узел, где уже есть этот шард, а узел один.

```bash
os PUT /orders/_settings '{"index":{"number_of_replicas":0}}'
os GET '/_cluster/health/orders?wait_for_status=green&timeout=10s&filter_path=status'
```

```text
{"acknowledged":true}
{"status":"green"}
```

На одном узле реплики не нужны. В рабочем кластере вместо этого добавляют узел.

## Часть 2. Что измерять

```bash
os GET '/_cat/nodes?v&h=heap.percent,ram.percent,cpu,disk.used_percent'
os GET '/_cat/indices?v&h=index,health,docs.count,store.size&s=index' | grep -E 'index|orders'
os GET '/_cat/thread_pool/write,search?v&h=name,active,queue,rejected'
```

```text
heap.percent ram.percent cpu disk.used_percent
          24          60  65             11.68
index  health docs.count store.size
orders green           3     11.7kb
name   active queue rejected
search      0     0        0
write       0     0        0
```

Растущее число `rejected` значит, что узел не успевает и отклоняет запросы.

## Часть 3. Медленные запросы

```bash
os PUT /orders/_settings '{"index":{"search":{"slowlog":{"threshold":{"query":{"warn":"0ms"}}}}}}'
os GET '/orders/_search?filter_path=hits.total.value' '{"query":{"term":{"n":2}}}'
sleep 1; docker logs os-practice 2>&1 | grep -oE 'took\[[^]]*\]|source\[.*"n".*\}\}\}\]' | tail -2 | cut -c1-100
```

```text
{"acknowledged":true}
{"hits":{"total":{"value":1}}}
took[28.3ms]
source[{"query":{"term":{"n":{"value":2,"boost":1.0}}}}]
```

## Часть 4. Снимок

```bash
os PUT /_snapshot/local '{"type":"fs","settings":{"location":"/tmp/snapshots"}}'
os PUT '/_snapshot/local/snap-1?wait_for_completion=true&filter_path=snapshot.state,snapshot.indices,snapshot.shards' '{"indices":"orders","include_global_state":false}'
os PUT '/orders/_doc/4?refresh=true&filter_path=result' '{"n":4}'
os PUT '/_snapshot/local/snap-2?wait_for_completion=true&filter_path=snapshot.state' '{"indices":"orders","include_global_state":false}'
os GET '/_cat/snapshots/local?h=id,status,total_shards'
```

```text
{"acknowledged":true}
{"snapshot":{"indices":["orders"],"state":"SUCCESS","shards":{"total":1,"failed":0,"successful":1}}}
{"result":"created"}
{"snapshot":{"state":"SUCCESS"}}
snap-1 SUCCESS 1
snap-2 SUCCESS 1
```

## Часть 5. Авария и восстановление

```bash
os POST '/orders/_delete_by_query?refresh=true&filter_path=deleted' '{"query":{"range":{"n":{"lte":2}}}}'      # DANGER: data is lost
os POST /_snapshot/local/snap-1/_restore '{"indices":"orders"}' | why
os POST '/_snapshot/local/snap-1/_restore?wait_for_completion=true&filter_path=snapshot.shards.failed' '{"indices":"orders","rename_pattern":"(.+)","rename_replacement":"restored-$1"}'
os GET '/restored-orders/_count?filter_path=count'
os POST '/_reindex?refresh=true&filter_path=created,version_conflicts' '{"conflicts":"proceed","source":{"index":"restored-orders"},"dest":{"index":"orders","op_type":"create"}}'
os GET '/orders/_count?filter_path=count'
```

```text
{"deleted":2}
[local:snap-1/X9JKZaw8TZ6pqZRkQ_LF0A] cannot restore index [orders] because an open index with same name already exists in the cluster. Eith
{"snapshot":{"shards":{"failed":0}}}
{"count":3}
{"created":2,"version_conflicts":1}
{"count":4}
```

**Проверка:** поверх открытого индекса восстановить нельзя, поэтому снимок развёрнут рядом, а недостающие документы перенесены. Документ 4, созданный позже снимка, уцелел.

## Убрать за собой

```bash
docker rm -f -v os-practice
```

```text
os-practice
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)
