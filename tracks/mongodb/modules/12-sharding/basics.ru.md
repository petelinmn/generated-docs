---
title: "Шардирование: базовая теория"
lang: ru
track: mongodb
kind: module
doc: basics
slug: 12-sharding
part: 3
tags: [mongodb, sharding, shard-key, mongos, balancer]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-24
---

# Шардирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Репликация](../09-replication/overview.ru.md), [Индексы](../05-indexes/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

В [модуле 09](../09-replication/basics.ru.md) все узлы набора хранили одни и те же данные, поэтому объём данных и нагрузка записи ограничены одним сервером. Шардирование делит данные между серверами. К концу модуля читатель умеет:

- назвать компоненты кластера и роль каждого;
- выбрать ключ шардирования и объяснить, чем хешированный ключ отличается от диапазонного;
- отличать целевой запрос от широковещательного и понимать, почему монотонный ключ вреден.

## Модель: библиотека с несколькими залами

Если книги не помещаются в одном зале, библиотека открывает несколько залов и вешает в вестибюле указатель: книги на буквы А–М — в зале 1, Н–Я — в зале 2. **Шардирование** (sharding) делает то же с данными: коллекция делится на части (**чанки**, chunks), и части хранятся на разных **шардах** (shard) — каждый шард сам является набором реплик. Правило деления — **ключ шардирования** (shard key): поле, по значению которого документ получает своё место. Метаданные о том, какой диапазон где лежит, хранит **сервер конфигурации** (config server), а клиенты работают через **маршрутизатор** `mongos`, который отправляет запрос нужному шарду. Ключ решает всё: запрос с ключом идёт на один шард, запрос без ключа приходится рассылать всем и сливать результаты.

```mermaid
flowchart LR
  C["client"] --> M["mongos router"]
  M --> CF["config server: ranges"]
  M --> S1["shard sh1"]
  M --> S2["shard sh2"]
```

## Подготовка

Для шардирования нужен кластер из четырёх компонентов: сервер конфигурации, два шарда (каждый — набор реплик из одного узла) и маршрутизатор `mongos`. Они запускаются в Docker одной сетью; примеры выполняются в `mongosh`, подключённом к `mongos` (последняя команда). Кластер после работы убирают:

```bash
docker network create learn-shnet
docker run -d --name learn-cfg --network learn-shnet mongo:8 mongod --configsvr --replSet cfg --port 27019 --bind_ip_all
docker run -d --name learn-sh1 --network learn-shnet mongo:8 mongod --shardsvr --replSet sh1 --port 27018 --bind_ip_all
docker run -d --name learn-sh2 --network learn-shnet mongo:8 mongod --shardsvr --replSet sh2 --port 27018 --bind_ip_all
docker exec learn-cfg mongosh --port 27019 --eval 'rs.initiate({_id: "cfg", configsvr: true, members: [{_id: 0, host: "learn-cfg:27019"}]})'
docker exec learn-sh1 mongosh --port 27018 --eval 'rs.initiate({_id: "sh1", members: [{_id: 0, host: "learn-sh1:27018"}]})'
docker exec learn-sh2 mongosh --port 27018 --eval 'rs.initiate({_id: "sh2", members: [{_id: 0, host: "learn-sh2:27018"}]})'
docker run -d --name learn-mongos --network learn-shnet mongo:8 mongos --configdb cfg/learn-cfg:27019 --bind_ip_all
docker exec -it learn-mongos mongosh
```

```bash
docker rm -f learn-mongos learn-cfg learn-sh1 learn-sh2
docker network rm learn-shnet
```

## Кластер

```javascript
// a learning cluster: config server, two single-node shards, one mongos (each in its own container)
sh.addShard("sh1/learn-sh1:27018").ok
sh.addShard("sh2/learn-sh2:27018").ok
```

```text
1
1
```

| Компонент | Роль |
|---|---|
| shard | replica set с частью данных |
| config server | метаданные о диапазонах |
| `mongos` | маршрутизатор |

## Шардируем коллекцию

```javascript
sh.enableSharding("shop");
sh.shardCollection("shop.orders", { customerId: "hashed" });
const docs = [];
for (let i = 1; i <= 10000; i++) docs.push({ _id: i, customerId: i % 500, total: i % 90 });
db.orders.insertMany(docs);
db.orders.countDocuments()
```

```text
10000
```

```javascript
db.orders.getShardDistribution()
```

```text
Shard sh2 at sh2/learn-sh2:27018
{ data: '192KiB', docs: 4800, chunks: 1, ... }
---
Shard sh1 at sh1/learn-sh1:27018
{ data: '208KiB', docs: 5200, chunks: 1, ... }
---
Totals
{ data: '400KiB', docs: 10000, chunks: 2,
  'Shard sh2': [ '48 % data', '48 % docs in cluster', '41B avg obj size on shard' ],
  'Shard sh1': [ '52 % data', '52 % docs in cluster', '41B avg obj size on shard' ] }
```

Хэшированный ключ распределил 10000 документов почти поровну.

## Сценарий: хеш-ключ, целевой и широковещательный запрос, монотонный ключ

Две коллекции в одном кластере: `orders` с хешированным ключом `customerId` и `events` с ключом по возрастанию `ts`. Эксперимент показывает, как распределяются документы, как `mongos` выбирает шарды для запроса с ключом и без него и чем плох монотонный ключ. Количество документов на шарде читает `$collStats`.

```javascript
sh.enableSharding("shop").ok

sh.shardCollection("shop.orders", { customerId: "hashed" }).ok

db.orders.insertMany(Array.from({ length: 10000 }, (_, i) => ({ _id: i + 1, customerId: (i + 1) % 500, total: (i + 1) % 90 }))).acknowledged

db.orders.aggregate([{ $collStats: { storageStats: {} } }, { $project: { _id: 0, shard: 1, docs: "$storageStats.count" } }, { $sort: { shard: 1 } }])

db.orders.find({ customerId: 7 }).explain().queryPlanner.winningPlan.stage

db.orders.find({ customerId: 7 }).explain().queryPlanner.winningPlan.shards.map(s => s.shardName)

db.orders.find({ total: 7 }).explain().queryPlanner.winningPlan.stage

db.orders.find({ total: 7 }).explain().queryPlanner.winningPlan.shards.map(s => s.shardName)

sh.shardCollection("shop.events", { ts: 1 }).ok

db.events.insertMany(Array.from({ length: 5000 }, (_, i) => ({ ts: i + 1, kind: "click" }))).acknowledged

db.events.aggregate([{ $collStats: { storageStats: {} } }, { $project: { _id: 0, shard: 1, docs: "$storageStats.count" } }, { $sort: { shard: 1 } }])
```

```text
sh.enableSharding("shop").ok
1
sh.shardCollection("shop.orders", { customerId: "hashed" }).ok
1
db.orders.insertMany(Array.from({ length: 10000 }, (_, i) => ({ _id: i + 1, customerId: (i + 1) % 500, total: (i + 1) % 90 }))).acknowledged
true
db.orders.aggregate([{ $collStats: { storageStats: {} } }, { $project: { _id: 0, shard: 1, docs: "$storageStats.count" } }, { $sort: { shard: 1 } }])
[ { shard: 'sh1', docs: 5200 }, { shard: 'sh2', docs: 4800 } ]
db.orders.find({ customerId: 7 }).explain().queryPlanner.winningPlan.stage
SINGLE_SHARD
db.orders.find({ customerId: 7 }).explain().queryPlanner.winningPlan.shards.map(s => s.shardName)
[ 'sh1' ]
db.orders.find({ total: 7 }).explain().queryPlanner.winningPlan.stage
SHARD_MERGE
db.orders.find({ total: 7 }).explain().queryPlanner.winningPlan.shards.map(s => s.shardName)
[ 'sh1', 'sh2' ]
sh.shardCollection("shop.events", { ts: 1 }).ok
1
db.events.insertMany(Array.from({ length: 5000 }, (_, i) => ({ ts: i + 1, kind: "click" }))).acknowledged
true
db.events.aggregate([{ $collStats: { storageStats: {} } }, { $project: { _id: 0, shard: 1, docs: "$storageStats.count" } }, { $sort: { shard: 1 } }])
[ { shard: 'sh1', docs: 5000 } ]
```

### Разбор

- Хешированный ключ `customerId` разложил 10 000 заказов на два шарда почти поровну: 5 200 на `sh1` и 4 800 на `sh2`. Хеш равномерно распределяет даже соседние значения.
- Запрос с ключом (`customerId: 7`) — `SINGLE_SHARD`: `mongos` вычислил хеш и обратился к одному шарду (`sh1`). Запрос без ключа (`total: 7`) — `SHARD_MERGE`: пришлось опросить оба шарда и слить ответы. Чем больше шардов, тем дороже широковещательный запрос, поэтому частые запросы должны содержать ключ.
- Ключ `ts` по возрастанию: все 5 000 событий оказались на одном шарде (`sh1`). Новые значения всегда больше предыдущих и попадают в последний диапазон, то есть на один шард, который принимает всю запись, пока балансировщик не разнесёт диапазоны. Для монотонных значений используют хеш или составной ключ.

## Когда что использовать

| Ситуация | Подходит | Не подходит, лучше |
|---|---|---|
| данных больше, чем помещается на одном сервере | шардирование | вертикальное масштабирование, пока оно возможно |
| нагрузка записи упирается в один сервер | шардирование с хеш-ключом | набор реплик: писать можно только в первичный |
| равномерное распределение записей | хешированный ключ | монотонный ключ (время, счётчик): вся запись на один шард |
| запросы по диапазону ключа | диапазонный ключ | хеш: диапазон разбросан по всем шардам |
| частые запросы без ключа | другой ключ или вторичный индекс | широковещательные запросы ко всем шардам |
| данные умещаются на одном сервере | набор реплик | шардирование: лишняя сложность |
| аналитика по сотням миллионов строк | колоночная база ([ClickHouse](../../../clickhouse/overview.ru.md)) | шардирование документной базы |

Сравнение с аналогами: В реляционных базах шардирование выносится за пределы СУБД: расширения вроде Citus для [PostgreSQL](../../../postgresql/overview.ru.md) или логика приложения; в MongoDB оно встроено. Принцип «ключ определяет место» тот же, что у партиций Kafka ([Kafka](../../../kafka/overview.ru.md)) и у секционирования таблиц; различие в том, что MongoDB сама переносит чанки между шардами балансировщиком. Вторую задачу решает репликация ([модуль 09](../09-replication/basics.ru.md)): она даёт отказоустойчивость, но не масштабирование записи. Общие идеи — в треке [распределённых систем](../../../distributed-systems/overview.ru.md).

## Попробуйте сами

1. Чем различаются `SINGLE_SHARD` и `SHARD_MERGE` и от чего это зависит?
2. Почему ключ по возрастанию времени вреден для записи?
3. Что хранит сервер конфигурации и что делает `mongos`?

<details>
<summary>Ответы</summary>

1. `SINGLE_SHARD` — запрос с ключом, обращение к одному шарду; `SHARD_MERGE` — запрос без ключа рассылается всем шардам, результаты сливаются (сценарий).
2. Новые значения всегда попадают в последний диапазон, то есть на один шард, и вся запись идёт туда (сценарий).
3. Сервер конфигурации хранит метаданные о диапазонах и шардах, `mongos` направляет запросы нужным шардам и сливает ответы (раздел «Кластер»).

</details>

## Итоги

- Шардирование делит коллекцию на чанки по ключу и хранит их на разных шардах (каждый — набор реплик).
- Кластер: шарды, сервер конфигурации и маршрутизатор `mongos`, единственная точка входа для клиента.
- Запрос с ключом идёт на один шард, без ключа — на все; частые запросы должны содержать ключ.
- Хешированный ключ распределяет запись равномерно, диапазонный даёт эффективные диапазоны; монотонный ключ нагружает один шард.
- Шардируют, когда данные или запись не помещаются на одном сервере; до этого хватает набора реплик.

**Дальше:** кластер работает, но как база хранит данные на диске и почему так? — в [модуле 13](../13-storage-engine/basics.ru.md).

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: Sharding](https://www.mongodb.com/docs/manual/sharding/)
- [MongoDB Manual: Shard keys](https://www.mongodb.com/docs/manual/core/sharding-shard-key/)
- [MongoDB Manual: Choose a shard key](https://www.mongodb.com/docs/manual/core/sharding-choose-a-shard-key/)
- [MongoDB Manual: Balancer](https://www.mongodb.com/docs/manual/core/sharding-balancer-administration/)
- [MongoDB Manual: Resharding](https://www.mongodb.com/docs/manual/core/sharding-reshard-a-collection/)
