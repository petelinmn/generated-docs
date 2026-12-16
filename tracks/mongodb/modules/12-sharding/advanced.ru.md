---
title: "Шардирование: продвинутая теория"
lang: ru
track: mongodb
kind: module
doc: advanced
slug: 12-sharding
part: 3
tags: [mongodb, sharding, shard-key, mongos, balancer]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Шардирование: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Адресный и широковещательный запрос

```javascript
const p = q => db.orders.find(q).explain().queryPlanner.winningPlan;
print(p({ customerId: 7 }).stage, p({ customerId: 7 }).shards.length);
print(p({ total: 5 }).stage, p({ total: 5 }).shards.length)
```

```text
SINGLE_SHARD 1
SHARD_MERGE 2
```

Запрос с ключом идёт на один шард, без ключа — на все (scatter-gather).

## Монотонный ключ

```javascript
sh.shardCollection("shop.events", { ts: 1 });        // a monotonic key
db.events.insertMany(Array.from({ length: 2000 }, (_, i) => ({ ts: i })));
db.events.getShardDistribution()
```

```text
Totals
{ data: '58KiB', docs: 2000, chunks: 1,
  'Shard sh1': [ '100 % data', '100 % docs in cluster', '30B avg obj size on shard' ] }
```

Возрастающий ключ (время, ObjectId) отправляет все новые записи в один диапазон — «горячий» шард.

## Уникальность

```javascript
try { db.orders.createIndex({ orderNo: 1 }, { unique: true }) } catch (e) { print(e.codeName) }
```

```text
CannotCreateIndex
```

Уникальный индекс на шардированной коллекции должен начинаться с ключа шардирования.

## Хороший ключ

| Свойство | Зачем |
|---|---|
| высокая кардинальность | есть на что делить |
| равномерная частота | нет «тяжёлых» значений |
| не монотонный | записи расходятся |
| присутствует в запросах | адресность |

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: Sharding](https://www.mongodb.com/docs/manual/sharding/)
- [MongoDB Manual: Shard keys](https://www.mongodb.com/docs/manual/core/sharding-shard-key/)
- [MongoDB Manual: Choose a shard key](https://www.mongodb.com/docs/manual/core/sharding-choose-a-shard-key/)
- [MongoDB Manual: Balancer](https://www.mongodb.com/docs/manual/core/sharding-balancer-administration/)
- [MongoDB Manual: Resharding](https://www.mongodb.com/docs/manual/core/sharding-reshard-a-collection/)
