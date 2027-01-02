---
title: "Практикум: Репликация"
lang: ru
track: mongodb
kind: module
doc: practice
slug: 09-replication
part: 2
tags: [mongodb, replication, replica-set, elections, oplog, read-preference]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Практикум: Репликация

🌐 **Русский** · [English](practice.en.md)

Набор из трёх узлов переживает отказ главного: остальные выбирают нового, а вернувшийся узел догоняет их сам.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужны Docker и терминал bash (в Windows — Git Bash). Функция `on` выполняет команды на выбранном узле, `state` показывает роли.

```bash
docker network create mongo-net >/dev/null
for n in rs1 rs2 rs3; do docker run -d --name $n --hostname $n --network mongo-net mongo:8 --replSet demo --bind_ip_all >/dev/null; done
on() { docker exec $1 mongosh --quiet shop --eval "$2"; }
state() { on $1 'rs.status().members.map(m => m.name.split(":")[0] + " " + m.stateStr).join("\n")'; }
for n in rs1 rs2 rs3; do until on $n 1 >/dev/null 2>&1; do sleep 1; done; done
on rs1 'rs.initiate({ _id: "demo", settings: { electionTimeoutMillis: 3000 }, members: [{ _id: 0, host: "rs1", priority: 2 }, { _id: 1, host: "rs2" }, { _id: 2, host: "rs3" }] }).ok'
until state rs1 | grep -c -E 'PRIMARY|SECONDARY' | grep -q 3; do sleep 1; done; until on rs1 'db.hello().isWritablePrimary' | grep -q true; do sleep 1; done
state rs1
```

```text
1
rs1 PRIMARY
rs2 SECONDARY
rs3 SECONDARY
```

## Часть 1. Запись и чтение

```bash
on rs1 'db.orders.insertOne({ _id: 1 }, { writeConcern: { w: 3 } }).acknowledged'
on rs2 'db.getMongo().setReadPref("secondary"); db.orders.find().toArray()'
on rs2 'try { db.orders.insertOne({ _id: 2 }) } catch (e) { e.codeName }'
```

```text
true
[ { _id: 1 } ]
NotWritablePrimary
```

**Проверка:** читать со вторичного узла можно, писать — только в главный.

## Часть 2. Журнал операций

```bash
on rs1 'db.orders.updateOne({ _id: 1 }, { $inc: { n: 5 } }).modifiedCount'
on rs1 'db.getSiblingDB("local").oplog.rs.find({ ns: "shop.orders" }, { _id: 0, op: 1, o: 1 }).sort({ $natural: -1 }).limit(1).toArray()'
```

```text
1
[
  {
    op: 'u',
    o: { '$v': 2, diff: { i: { n: 5 } } }
  }
]
```

**Проверка:** в журнале не `$inc`, а готовое значение `n: 5`: повторное применение записи ничего не испортит.

## Часть 3. Отказ главного

```bash
docker kill rs1 >/dev/null
until state rs2 | grep PRIMARY; do sleep 1; done
P=$(on rs2 'db.hello().primary.split(":")[0]')
[ "$P" = rs2 ] && S=rs3 || S=rs2
on $P 'db.orders.insertOne({ _id: 2 }, { writeConcern: { w: "majority" } }).acknowledged'
state $P
```

```text
rs3 PRIMARY
true
rs1 (not reachable/healthy)
rs2 SECONDARY
rs3 PRIMARY
```

**Проверка:** новый главный выбран за несколько секунд, запись большинством проходит: работают два узла из трёх.

## Часть 4. Без большинства

```bash
docker kill $S >/dev/null
until [ "$(on $P 'db.hello().isWritablePrimary')" = false ]; do sleep 1; done
on $P 'try { db.orders.insertOne({ _id: 3 }) } catch (e) { e.codeName }'
on $P 'db.getMongo().setReadPref("secondaryPreferred"); db.orders.countDocuments()'
```

```text
NotWritablePrimary
2
```

**Проверка:** последний узел сам отказался от роли главного. Читать с него можно, писать нельзя.

## Часть 5. Возвращение

```bash
docker start rs1 $S >/dev/null
until [ "$(on rs1 'db.hello().isWritablePrimary' 2>/dev/null)" = true ]; do sleep 1; done
until [ "$(state rs1 | grep -c SECONDARY)" = 2 ]; do sleep 1; done
state rs1; on rs1 'db.orders.find().toArray()'
on rs1 'rs.status().members.map(m => m.name.split(":")[0] + " lag " + Math.round((rs.status().members.find(x => x.stateStr === "PRIMARY").optimeDate - m.optimeDate) / 1000) + " s").join("\n")'
```

```text
rs1 PRIMARY
rs2 SECONDARY
rs3 SECONDARY
[ { _id: 1, n: 5 }, { _id: 2 } ]
rs1 lag 0 s
rs2 lag 0 s
rs3 lag 0 s
```

**Проверка:** `rs1` догнал пропущенное (документ 2) и снова стал главным: у него приоритет 2.

## Часть 6. Смена главного без аварии

```bash
on rs1 'rs.stepDown(30).ok' | tail -1
until state rs2 | grep PRIMARY; do sleep 1; done
```

```text
1
rs2 PRIMARY
```

Так переключают главный узел перед обслуживанием.

## Убрать за собой

```bash
docker rm -f -v rs1 rs2 rs3
docker network rm mongo-net
```

```text
rs1
rs2
rs3
mongo-net
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)
