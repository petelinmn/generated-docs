---
title: "Репликация: базовая теория"
lang: ru
track: mongodb
kind: module
doc: basics
slug: 09-replication
part: 2
tags: [mongodb, replication, replica-set, elections, oplog, read-preference]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-24
---

# Репликация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Транзакции и согласованность](../08-transactions-and-consistency/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

В [модуле 08](../08-transactions-and-consistency/basics.ru.md) транзакции и гарантия записи опирались на набор реплик. Теперь он разбирается сам. К концу модуля читатель умеет:

- поднять набор реплик из трёх узлов и прочитать его состояние;
- объяснить роль `oplog`, первичного и вторичных узлов;
- предсказать поведение набора при отказе одного и двух узлов (правило большинства).

## Модель: старшая смена и дублёры

**Набор реплик** (replica set) — несколько узлов, хранящих одни и те же данные. Один узел — **первичный** (primary): только он принимает записи. Остальные — **вторичные** (secondary): они копируют изменения. Аналогия — старший смены с дублёрами: распоряжения отдаёт один, остальные записывают то же самое в свои журналы и готовы подменить его. Журнал изменений называется **oplog**: первичный записывает в него каждую операцию, вторичные читают и повторяют. Если первичный пропадает, оставшиеся узлы проводят **выборы** (election) и выбирают нового. Выборы возможны только при **большинстве** (majority): для трёх узлов нужно два. Поэтому набор из двух узлов не устойчив к отказу, а из трёх переживает отказ одного.

```mermaid
flowchart LR
  C["client"] -->|"writes"| P["primary"]
  P -->|"oplog"| S1["secondary 1"]
  P -->|"oplog"| S2["secondary 2"]
  S1 -.->|"election if primary lost"| P
```

## Подготовка

Набору реплик нужны три узла. Раздел «Три узла» поднимает их в Docker: три контейнера `learn-rs1`, `learn-rs2`, `learn-rs3` в одной сети `learn-mongo-net`. Остальные разделы и сценарий выполняются в `mongosh` внутри этих контейнеров (`docker exec -it learn-rs1 mongosh`). Узлы нужно убрать после работы:

```bash
docker rm -f learn-rs1 learn-rs2 learn-rs3
docker network rm learn-mongo-net
```

## Три узла

```bash
docker network create learn-mongo-net
for i in 1 2 3; do docker run -d --name learn-rs$i --network learn-mongo-net mongo:8 --replSet rs1; done
docker exec learn-rs1 mongosh --eval 'rs.initiate({_id:"rs1", members:[
  {_id:0, host:"learn-rs1:27017", priority:2}, {_id:1, host:"learn-rs2:27017"}, {_id:2, host:"learn-rs3:27017"}]})'
docker exec learn-rs1 mongosh --quiet --eval 'rs.status().members.map(m => m.name.split(":")[0] + " " + m.stateStr)'
```

```text
[
  'learn-rs1 PRIMARY',
  'learn-rs2 SECONDARY',
  'learn-rs3 SECONDARY'
]
```

## Oplog

```javascript
db.items.insertOne({ _id: 1, n: 1 });
db.items.updateOne({ _id: 1 }, { $inc: { n: 1 } });
db.getSiblingDB("local").oplog.rs.find({ ns: db.getName() + ".items" }).toArray()
  .map(o => ({ op: o.op, o: EJSON.stringify(o.o) }))
```

```text
[
  { op: 'i', o: '{"_id":1,"n":1}' },
  { op: 'u', o: '{"$v":2,"diff":{"u":{"n":2}}}' }
]
```

Secondary повторяют эти записи. Они идемпотентны: `$inc` записан как итоговое значение `n: 2`.

## Писать можно только в primary

```javascript
// connected to learn-rs2, a secondary
try { db.items.insertOne({ _id: 9 }) } catch (e) { print(e.codeName) }
```

```text
NotWritablePrimary
```

```javascript
db.getMongo().setReadPref("secondary");
db.items.find().toArray()
```

```text
[ { _id: 1, n: 2 } ]
```

Чтение с secondary включается явно и может отставать.

## Сценарий: отказ узла и правило большинства

Набор из трёх узлов: `learn-rs1` с повышенным приоритетом, `learn-rs2` и `learn-rs3`. Приглашение `rs>` означает подключение к набору (строка подключения с тремя узлами или `learn-rs1`), приглашение `rs2>` — прямое подключение к узлу `learn-rs2`; строки `$` — команды оболочки. Эксперимент: запись с подтверждением большинства, чтение с вторичного узла, остановка первичного узла, затем второго узла и возврат узлов.

```text
rs> rs.status().members.map(m => m.name.split(":")[0] + " " + m.stateStr)
[ 'learn-rs1 PRIMARY', 'learn-rs2 SECONDARY', 'learn-rs3 SECONDARY' ]
rs> db.getSiblingDB("shop").items.insertOne({ _id: 1, n: 1 }, { writeConcern: { w: "majority" } }).acknowledged
true
rs2> db.getSiblingDB("shop").items.find().toArray()
[ { _id: 1, n: 1 } ]
rs2> db.getSiblingDB("local").oplog.rs.find({ ns: "shop.items" }).toArray().map(o => o.op)
[ 'i' ]
rs2> db.getSiblingDB("shop").items.insertOne({ _id: 9 })
MongoServerError: not primary
$ docker stop learn-rs1
learn-rs1
rs2> rs.status().members.map(m => m.name.split(":")[0] + " " + m.stateStr)
[
  'learn-rs1 (not reachable/healthy)',
  'learn-rs2 PRIMARY',
  'learn-rs3 SECONDARY'
]
rs> db.getSiblingDB("shop").items.insertOne({ _id: 2, n: 1 }, { writeConcern: { w: "majority" } }).acknowledged
true
$ docker stop learn-rs3
learn-rs3
rs2> rs.status().members.map(m => m.name.split(":")[0] + " " + m.stateStr)
[
  'learn-rs1 (not reachable/healthy)',
  'learn-rs2 SECONDARY',
  'learn-rs3 (not reachable/healthy)'
]
rs> db.getSiblingDB("shop").items.insertOne({ _id: 3, n: 1 }, { writeConcern: { w: "majority", wtimeout: 3000 } }).acknowledged
MongoServerSelectionError: Server selection timed out after 4000 ms
rs2> db.getSiblingDB("shop").items.countDocuments()
2
$ docker start learn-rs1 learn-rs3
learn-rs1
learn-rs3
rs2> rs.status().members.map(m => m.name.split(":")[0] + " " + m.stateStr)
[ 'learn-rs1 PRIMARY', 'learn-rs2 SECONDARY', 'learn-rs3 SECONDARY' ]
rs2> db.getSiblingDB("shop").items.countDocuments()
2
```

### Разбор

- Вначале `learn-rs1` — `PRIMARY`, два других — `SECONDARY`. Запись `{ _id: 1 }` с `w: "majority"` подтверждена; на `learn-rs2` документ уже есть, а в его oplog лежит одна запись `'i'` (вставка): вторичные узлы повторяют операции первичного.
- Прямая запись на вторичный узел отклонена: `not primary`. Писать можно только в первичный.
- После остановки `learn-rs1` оставшиеся узлы выбрали нового первичного: `learn-rs2` стал `PRIMARY`, а `learn-rs1` показан как `(not reachable/healthy)`. Запись через строку подключения набора прошла: драйвер сам нашёл нового первичного.
- После остановки ещё и `learn-rs3` остался один узел из трёх: большинства нет (нужно 2 из 3), и `learn-rs2` перешёл в `SECONDARY`. Запись теперь не принимается: драйвер за 4 секунды не нашёл первичного (`MongoServerSelectionError`). Чтение с вторичного по-прежнему работает и возвращает 2 документа, записанных до потери большинства.
- Когда `learn-rs1` и `learn-rs3` вернулись, они догнали набор по oplog, и `learn-rs1` с повышенным приоритетом снова стал первичным; на всех узлах по 2 документа. Правило: пока доступно большинство узлов, набор принимает записи и выбирает первичного сам.

## Когда что использовать

| Ситуация | Подходит | Не подходит, лучше |
|---|---|---|
| доступность при отказе узла | набор из трёх узлов | один узел |
| устойчивость к выходу из строя двух узлов из трёх | пять узлов | три узла: большинства не будет |
| запись нельзя потерять | `w: "majority"` | `w: 1` |
| чтение, допускающее небольшое отставание | вторичный узел | первичный, если нужно самое свежее |
| транзакции и потоки изменений | набор реплик, пусть из одного узла | одиночный `mongod` без набора |
| рост данных за пределы одного сервера | шардирование ([модуль 12](../12-sharding/basics.ru.md)) | только реплики: они не делят данные |
| резервная копия | снимок или `mongodump` с вторичного | реплика как единственная копия: удаление реплицируется |

Сравнение с аналогами: Репликация MongoDB по смыслу похожа на потоковую репликацию PostgreSQL ([трек PostgreSQL](../../../postgresql/overview.ru.md)): журнал изменений, ведомые узлы и переключение, но выбор нового первичного встроен и происходит автоматически по большинству (протокол в духе Raft, см. [консенсус](../../../distributed-systems/overview.ru.md)). В Redis ([Redis](../../../redis/overview.ru.md)) отказоустойчивость обеспечивает Sentinel или кластер, в Kafka ([Kafka](../../../kafka/overview.ru.md)) — реплики разделов. Реплика не заменяет резервной копии: случайное удаление тоже реплицируется.

## Попробуйте сами

1. Сколько узлов из трёх должно работать, чтобы набор мог принимать записи, и почему?
2. Что произойдёт при записи напрямую на вторичный узел?
3. Почему после возвращения `learn-rs1` стал первичным снова?

<details>
<summary>Ответы</summary>

1. Два из трёх: выборы и подтверждение `w: "majority"` требуют большинства; при одном узле набор принимает только чтение (сценарий).
2. Запись отклоняется ошибкой `not primary`: писать можно только в первичный (сценарий).
3. У него повышенный приоритет (`priority: 2`): после того как он догнал набор по oplog, он снова выбирается первичным (сценарий).

</details>

## Итоги

- Набор реплик — несколько узлов с одними данными: один первичный принимает записи, вторичные повторяют их по oplog.
- При отказе первичного оставшиеся узлы выбирают нового, но только если остаётся большинство.
- Записи принимает лишь первичный; драйвер сам находит его по строке подключения набора.
- Чтение с вторичного допустимо, но может отставать; `w: "majority"` защищает запись от потери.
- Реплика не заменяет резервную копию: удаление тоже реплицируется.

**Дальше:** структуру документов приходится менять и контролировать. Как задать правила для полей и не допустить мусора — в [модуле 10](../10-schema-validation/basics.ru.md).

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: Replication](https://www.mongodb.com/docs/manual/replication/)
- [MongoDB Manual: Replica set elections](https://www.mongodb.com/docs/manual/core/replica-set-elections/)
- [MongoDB Manual: Replica set oplog](https://www.mongodb.com/docs/manual/core/replica-set-oplog/)
- [MongoDB Manual: Read preference](https://www.mongodb.com/docs/manual/core/read-preference/)
