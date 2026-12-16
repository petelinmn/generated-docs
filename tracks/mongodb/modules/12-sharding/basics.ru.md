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
updated: 2026-12-16
---

# Шардирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Репликация](../09-replication/overview.ru.md), [Индексы](../05-indexes/overview.ru.md) · **Время:** ~3 ч

Модуль о ключе шардирования, адресных и широковещательных запросах и балансировке. Вывод получен на учебном кластере MongoDB 8.3 из контейнеров: config server, два шарда из одного узла и `mongos`. Длинные поля вывода сокращены (`...`).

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

## Что запомнить

- Ключ решает всё
- Запросы с ключом адресны
- Ключ не монотонный
- `mongos` — единственная точка входа
- Шардируйте по необходимости

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: Sharding](https://www.mongodb.com/docs/manual/sharding/)
- [MongoDB Manual: Shard keys](https://www.mongodb.com/docs/manual/core/sharding-shard-key/)
- [MongoDB Manual: Choose a shard key](https://www.mongodb.com/docs/manual/core/sharding-choose-a-shard-key/)
- [MongoDB Manual: Balancer](https://www.mongodb.com/docs/manual/core/sharding-balancer-administration/)
- [MongoDB Manual: Resharding](https://www.mongodb.com/docs/manual/core/sharding-reshard-a-collection/)
