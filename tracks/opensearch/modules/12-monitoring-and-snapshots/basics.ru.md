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
updated: 2026-12-24
---

# Мониторинг и резервные копии: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Кластер работает, но как узнать, что он здоров, и что делать, если данные пропали? В [модуле 07](../07-cluster-and-shards/basics.ru.md) цвета `green`, `yellow` и `red` описывали состояние шардов, а реплики не считались резервной копией. Модуль учит смотреть на состояние кластера и делать резервные копии, из которых действительно можно восстановиться. К концу модуля читатель умеет:

- читать здоровье кластера и список шардов (`_cluster/health`, `_cat`);
- выяснять, почему шард не размещён (`allocation/explain`);
- регистрировать репозиторий и делать снимок (snapshot);
- восстанавливать индекс под другим именем и понимать, почему поверх открытого индекса восстановление отклоняется;
- называть условия, при которых файловый репозиторий работает.

## Модель: приборы и страховка

**Мониторинг** — регулярное чтение показателей: статус, число узлов, нераспределённые шарды. **Снимок (snapshot)** — копия индексов в **репозитории (repository)**: каталоге на диске или объектном хранилище. Аналогия: приборная панель показывает, что происходит сейчас, а снимок — страховой полис, по которому данные возвращают после аварии. Реплика не заменяет снимок: удаление документа реплицируется на все копии. Снимки инкрементальны: после первого сохраняются только новые сегменты.

```mermaid
flowchart LR
  IDX[(index orders)] -->|_snapshot| REP[(repository local)]
  REP -->|_restore| NEW[(restored-orders)]
  IDX -.->|replica| R[replica copy: not a backup]
  MON["_cluster/health, _cat/shards, allocation/explain"] -.->|read state| IDX
```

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

## Сценарий: жёлтый индекс, снимок и восстановление

Скрипт запускает одноразовый узел (порт 19203) с настройкой `path.repo`, создаёт индекс с репликой (на одном узле — `yellow`), выясняет причину, регистрирует репозиторий, делает снимок, удаляет документ и восстанавливает индекс под другим именем. Контейнер удаляется при выходе. Результаты получены на OpenSearch 3.10.1:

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

### Разбор

- Индекс с одной репликой на одном узле — `yellow`: активен 1 шард, 1 не назначен; `_cat/shards` показывает реплику (`r`) в состоянии `UNASSIGNED`. Данные при этом доступны.
- `allocation/explain` называет причину: `INDEX_CREATED` и правило `same_shard` — копии одного шарда не размещаются на одном узле, а второго узла нет. После `number_of_replicas: 0` статус `green`, но запасной копии нет.
- Репозиторий `local` типа `fs` зарегистрирован, потому что его каталог входит в `path.repo` узла. Снимок `snap-1` завершился `SUCCESS`: 1 шард из 1.
- После удаления документа в индексе 2 документа, а восстановленный под именем `restored-orders` содержит 3: снимок сохранил прежнее состояние.
- Восстановление поверх открытого индекса `orders` отклонено: нужно закрыть или удалить индекс либо восстановить под другим именем (`rename_pattern`, `rename_replacement`).

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| понять, почему `yellow` или `red` | `_cluster/health`, `_cat/shards`, `allocation/explain` | гадать по логам |
| защита от удаления и порчи данных | снимки по расписанию в репозиторий | реплики |
| защита от отказа узла | реплики (см. [модуль 07](../07-cluster-and-shards/basics.ru.md)) | снимки: восстановление занимает время |
| кластер из нескольких узлов | общее хранилище: S3 или аналог | `fs` без общего каталога на всех узлах |
| сравнить данные до и после ошибки | восстановление под другим именем | восстановление поверх рабочего индекса |
| регулярное обслуживание | политики снимков (SM, [продвинутая теория](advanced.ru.md)) | ручные снимки |

Сравнение с аналогами: у [PostgreSQL](../../../postgresql/modules/12-backups-and-recovery/basics.ru.md) логические дампы и физические копии, у OpenSearch — снимки шардов в репозитории; показатели кластера обычно собирают системой [наблюдаемости](../../../observability/overview.ru.md) (экспортёр читает те же API).

## Попробуйте сами

1. Зарегистрируйте репозиторий `fs` с каталогом `/tmp/x` на узле без `path.repo`. Что ответит сервер?
2. После `number_of_replicas: 0` что покажет `_cat/shards`?
3. Почему реплика не спасает от случайного удаления документа?

<details>
<summary>Ответы</summary>

1. Ошибку: `location [/tmp/x] doesn't match any of the locations specified by path.repo because this setting is empty` (проверено запуском): каталог репозитория должен быть перечислен в `path.repo` узла.
2. Только первичный шард (`p`, `STARTED`): реплики больше нет, поэтому индекс `green`, но без запасной копии.
3. Удаление реплицируется на все копии шарда так же, как запись; вернуть документ можно только из снимка.

</details>

## Итоги

- `_cluster/health`, `_cat/indices` и `_cat/shards` показывают состояние; `allocation/explain` называет причину нераспределённого шарда.
- На одном узле реплику разместить негде (`same_shard`): индекс с репликой — `yellow`.
- Снимок хранится в репозитории; для `fs` каталог должен входить в `path.repo` и быть общим для всех узлов.
- Восстановление под другим именем позволяет сравнить данные и не трогает рабочий индекс; поверх открытого индекса оно отклоняется.
- Реплики защищают от отказа узла, снимки — от ошибок и потери данных.

**Дальше:** данные нужно не только хранить, но и подготавливать до записи в индекс: разбирать логи, добавлять поля. Это делают конвейеры приёма — [модуль 13](../13-ingest-pipelines/basics.ru.md).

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
