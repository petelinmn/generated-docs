---
title: "Кластер и шарды: базовая теория"
lang: ru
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

# Кластер и шарды: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Один узел из [модуля 01](../01-opensearch-basics/basics.ru.md) — это одна точка отказа и предел по памяти. Когда данных много или сервис не должен останавливаться, индекс распределяют по нескольким узлам. К концу модуля читатель умеет:

- объяснять, что такое кластер, управляющий узел, шард и реплика;
- запустить кластер из трёх узлов и посмотреть, где лежат копии шардов;
- читать цвета кластера `green`, `yellow`, `red`;
- описать, что происходит, когда узел пропадает и возвращается;
- знать, что число реплик меняется в любой момент, а число первичных шардов — только при создании индекса.

## Модель: библиотека с филиалами

**Кластер (cluster)** — несколько узлов с одним именем, работающих как единое целое. **Шард (shard)** — часть индекса: индекс разрезают на части, чтобы они поместились на разных узлах и обрабатывались параллельно. **Реплика (replica)** — копия шарда на другом узле: она отвечает на поиск и заменяет шард при отказе. Один из узлов — **управляющий (cluster manager)**: он ведёт карту, какой шард где лежит. Аналогия: книги сети библиотек разложены по филиалам (шарды), у каждой части есть дубликат в другом филиале (реплика), а координатор знает, где что.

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

## Слова, без которых не обойтись

| Термин | Что это |
|---|---|
| узел (node) | один процесс OpenSearch |
| кластер (cluster) | узлы с общим `cluster.name` |
| управляющий узел (cluster manager) | выбранный узел, который хранит и меняет состояние кластера |
| первичный шард (primary) | часть индекса, принимающая запись первой |
| реплика (replica) | копия первичного шарда на другом узле; тоже отвечает на поиск |

## Кластер из трёх узлов

Нужны Docker и примерно 3 ГБ свободной памяти.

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

3 первичных шарда и по одной реплике — всего 6 копий.

## Где лежат шарды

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

Две копии одного шарда никогда не оказываются на одном узле. Документ попадает в шард по хешу значения маршрутизации (по умолчанию `_id`), поэтому поровну не всегда: здесь 6, 13 и 11 документов.

## Цвет кластера

| Статус | Значит |
|---|---|
| green | все копии назначены |
| yellow | все первичные есть, часть реплик нет: данные доступны, запас прочности меньше |
| red | хотя бы одного первичного нет: часть данных недоступна |

## Что будет, если узел пропал

```text
$ docker stop os-node3

status yellow, 2 nodes, active_shards 4, unassigned_shards 2, delayed_unassigned_shards 2
... 75 seconds later
status green, active_shards 6, unassigned_shards 0      the missing replicas were rebuilt on the two remaining nodes
```

Сначала кластер ждёт: узел может вернуться после перезапуска. По умолчанию задержка `index.unassigned.node_left.delayed_timeout` равна `1m`, затем реплики строятся заново. Верните узел: `docker start os-node3`.

## Число шардов и реплик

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

## Сценарий: отказ узла в кластере из трёх узлов

Скрипт поднимает в Docker три узла с общим именем кластера, создаёт индекс `orders` из 3 первичных шардов и по 1 реплике, записывает 30 документов, останавливает один узел, дожидается восстановления и возвращает его. Для скорости в индексе задана задержка `index.unassigned.node_left.delayed_timeout` в 5 секунд (по умолчанию 1 минута). Скрипт использует порт 19201 и удаляет контейнеры при выходе; нужно около 2 ГБ свободной памяти. Расположение шардов и выбранный управляющий узел при каждом запуске могут отличаться. Результаты получены на OpenSearch 3.10.1:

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

### Разбор

- `_cat/nodes` показывает три узла с ролями `dimr`; звёздочка отмечает выбранный управляющий узел.
- Индекс из 3 шардов с 1 репликой — 6 копий (`active_shards: 6`), статус `green`. Копии одного шарда лежат на разных узлах: шард 0 на `learn-osn1` и `learn-osn2`, и так же для остальных.
- Документы распределились по шардам по хешу `_id`: 6, 13 и 11, не поровну.
- После остановки узла статус `yellow`: активны 4 копии, 2 не назначены, но все первичные шарды есть, и `_count` по-прежнему 30: данные доступны.
- Через заданную задержку отсутствующие копии построены заново на двух оставшихся узлах (`green`, 6 копий при `number_of_nodes: 2`). С возвращением третьего узла кластер снова из трёх узлов.
- `number_of_replicas: 2` применилось сразу (9 копий, `green`), а `number_of_shards` изменить нельзя: `Can't update non dynamic settings`.

## Когда что использовать

| Ситуация | Подходит | Не подходит, лучше |
|---|---|---|
| разработка и тесты | один узел, `number_of_replicas: 0` | кластер из трёх узлов |
| рабочая система, данные не должны пропасть | не менее 3 узлов и хотя бы 1 реплика | один узел |
| больше данных, чем помещается на узле | больше шардов и узлов | один огромный шард |
| нужно больше пропускной способности чтения | больше реплик | больше первичных шардов |
| резервная копия | снимки (snapshots) | реплики: ошибки и удаления копируются |

Сравнение с аналогами: [PostgreSQL](../../../postgresql/modules/11-replication/basics.ru.md) реплицирует весь сервер, а OpenSearch распределяет и копирует отдельные шарды между равноправными узлами; [Kafka](../../../kafka/overview.ru.md) делит тему на разделы по тому же принципу. Общая теория отказоустойчивости — в [распределённых системах](../../../distributed-systems/overview.ru.md).

## Попробуйте сами

1. Поднимите `number_of_replicas` до 2 на трёх узлах. Сколько копий получится и какой статус?
2. Почему число первичных шардов нельзя поменять у существующего индекса?
3. Почему при потере узла статус сначала `yellow`, а не `red`?

<details>
<summary>Ответы</summary>

1. 9 копий (3 первичных и 6 реплик), `green`: на каждом узле по одной копии каждого шарда (проверено запуском).
2. Документ попадает в шард по хешу `_id` по модулю числа шардов; при смене числа документы искались бы не в том шарде. Нужен новый индекс и `_reindex` ([модуль 05](../05-indexing-at-scale/basics.ru.md)).
3. Потеряны копии, но у каждого шарда осталась хотя бы одна: все первичные шарды назначены (если пропал первичный, его заменяет реплика). `red` означает, что потерян шард целиком.

</details>

## Частые ошибки новичков

- Много мелких шардов «на вырост»: каждый стоит памяти и участвует в поиске.
- Считать реплики резервной копией: удаление и порча данных повторяются на репликах. Копии делают снимками (snapshots).
- Паниковать из-за yellow на одном узле: реплике там просто негде разместиться.

## Итоги

- Кластер — узлы с общим именем; управляющий узел хранит карту размещения шардов.
- Индекс делится на первичные шарды, у каждого есть реплики на других узлах; копии одного шарда не лежат на одном узле.
- `green` — все копии назначены, `yellow` — есть все первичные, но часть реплик нет, `red` — потерян шард целиком.
- После потери узла кластер выжидает (по умолчанию минуту) и перестраивает копии на оставшихся узлах.
- Реплик можно менять сколько угодно, первичных шардов — только при создании индекса.

**Дальше:** данные растут, и старые индексы нужно переносить на дешёвое хранилище или удалять по правилам. Как это автоматизировать, — в [модуле 08](../08-index-lifecycle/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [01 · Основы OpenSearch](../01-opensearch-basics/basics.ru.md)

## Источники

- [Cluster health API](https://docs.opensearch.org/latest/api-reference/cluster-api/cluster-health/)
- [Creating a cluster](https://docs.opensearch.org/latest/tuning-your-cluster/)
