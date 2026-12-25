---
title: "Поиск и временные ряды: базовая теория"
lang: ru
track: mongodb
kind: module
doc: basics
slug: 15-search-and-time-series
part: 3
tags: [mongodb, time-series, full-text-search, vector-search]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-24
---

# Поиск и временные ряды: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Индексы](../05-indexes/overview.ru.md), [Aggregation pipeline](../06-aggregation/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

В [модуле 05](../05-indexes/basics.ru.md) индексы ускоряли поиск по значению, а в [модуле 06](../06-aggregation/basics.ru.md) данные считались конвейерами. Теперь два особых случая: измерения во времени и поиск по тексту. К концу модуля читатель умеет:

- создавать коллекцию временных рядов и агрегировать измерения по времени;
- создавать текстовый индекс и искать слова, фразы и исключения;
- понимать границы встроенного текстового поиска.

## Модель: два специализированных хранилища

**Временной ряд** (time series) — поток измерений с отметкой времени: температура датчика, цена акции, метрика сервера. Обычная коллекция хранит каждое измерение отдельным документом и тратит много места. Коллекция временных рядов упаковывает близкие по времени измерения одного источника в **корзину** (bucket) — внутренний документ, — поэтому занимает меньше места и быстрее агрегируется. Нужны два поля: **`timeField`** (время) и **`metaField`** (источник, например датчик). **Текстовый индекс** (text index) решает другую задачу: он разбирает строки на слова, приводит их к основе (стемминг) и позволяет искать документы по словам и ранжировать по релевантности. Аналогия — предметный указатель книги, где слова ведут на страницы, а не оглавление.

```mermaid
flowchart LR
  subgraph TS["Time series"]
    M["measurements"] --> B["buckets by source and time"]
  end
  subgraph TX["Text index"]
    D["documents"] --> W["words (stems)"] --> Q["$text query, score"]
  end
```

## Подготовка

Примеры выполняются в `mongosh` на подключённой к MongoDB 8.3 базе, как в [модуле 01](../01-document-model/basics.ru.md). Разделы используют коллекцию `temps`, сценарий — `articles` и `readings`; чтобы выполнить примеры заново, коллекции сбрасывают через `db.<имя>.drop()`.

```javascript
use shop
```

## Временной ряд

```javascript
db.createCollection("temps", { timeseries: { timeField: "at", metaField: "sensor", granularity: "minutes" } });
const docs = [];
for (let i = 0; i < 240; i++) docs.push({ at: new Date(Date.UTC(2026, 0, 1, 0, i)), sensor: { id: i % 2 }, value: 20 + (i % 10) });
db.temps.insertMany(docs);
printjson(db.temps.countDocuments());
db.getCollectionInfos({ name: "temps" })[0].type
```

```text
240
timeseries
```

Снаружи это обычная коллекция, внутри — корзины:

```javascript
db.getCollection("system.buckets.temps").countDocuments()
```

```text
2
```

240 измерений двух датчиков лежат в нескольких внутренних документах.

## Агрегация по часам

```javascript
db.temps.aggregate([
  { $match: { "sensor.id": 0 } },
  { $group: { _id: { $dateTrunc: { date: "$at", unit: "hour" } }, avg: { $avg: "$value" }, n: { $sum: 1 } } },
  { $sort: { _id: 1 } }, { $limit: 2 }
]).toArray()
```

```text
[
  { _id: ISODate('2026-01-01T00:00:00.000Z'), avg: 24, n: 30 },
  { _id: ISODate('2026-01-01T01:00:00.000Z'), avg: 24, n: 30 }
]
```

## Сценарий: текстовый индекс и временной ряд со сроком хранения

Четыре статьи с текстовым индексом по `title` и `body` (вес заголовка 5): поиск со стеммингом, фраза, исключение слова, подстрока, ограничение одного текстового индекса. Затем временной ряд `readings` со сроком хранения и агрегация по датчикам.

```javascript
db.articles.insertMany([
  { _id: 1, title: "Running shoes", body: "Light shoes for road running and marathons" },
  { _id: 2, title: "Trail shoes", body: "Grip and protection for trail runs" },
  { _id: 3, title: "Coffee machines", body: "How to choose a machine for espresso" },
  { _id: 4, title: "Marathon training", body: "A weekly plan for running a marathon" }
]).acknowledged

db.articles.createIndex({ title: "text", body: "text" }, { weights: { title: 5 } })

db.articles.find({ $text: { $search: "running" } }, { title: 1, score: { $meta: "textScore" } }).sort({ score: { $meta: "textScore" } }).toArray().map(d => d._id + " " + d.title + " " + d.score.toFixed(2))

db.articles.find({ $text: { $search: "run" } }, { _id: 1 }).toArray().map(d => d._id)

db.articles.find({ $text: { $search: "shoes -trail" } }, { _id: 1 }).toArray().map(d => d._id)

db.articles.find({ $text: { $search: '"running shoes"' } }, { _id: 1 }).toArray().map(d => d._id)

db.articles.find({ $text: { $search: "unning" } }, { _id: 1 }).toArray().map(d => d._id)

db.articles.find({ title: /unning/i }, { _id: 1 }).toArray().map(d => d._id)

db.articles.createIndex({ other: "text" })

db.createCollection("readings", { timeseries: { timeField: "at", metaField: "sensor", granularity: "minutes" }, expireAfterSeconds: 86400 }).ok

db.getCollectionInfos({ name: "readings" })[0].options

db.readings.insertMany(Array.from({ length: 120 }, (_, i) => ({ at: new Date(Date.UTC(2026, 0, 1, 0, i)), sensor: { id: i % 2 }, value: 20 + (i % 10) }))).acknowledged

db.readings.aggregate([{ $group: { _id: "$sensor.id", avg: { $avg: "$value" }, max: { $max: "$value" }, n: { $sum: 1 } } }, { $sort: { _id: 1 } }])
```

```text
db.articles.insertMany([
  { _id: 1, title: "Running shoes", body: "Light shoes for road running and marathons" },
  { _id: 2, title: "Trail shoes", body: "Grip and protection for trail runs" },
  { _id: 3, title: "Coffee machines", body: "How to choose a machine for espresso" },
  { _id: 4, title: "Marathon training", body: "A weekly plan for running a marathon" }
]).acknowledged
true
db.articles.createIndex({ title: "text", body: "text" }, { weights: { title: 5 } })
title_text_body_text
db.articles.find({ $text: { $search: "running" } }, { title: 1, score: { $meta: "textScore" } }).sort({ score: { $meta: "textScore" } }).toArray().map(d => d._id + " " + d.title + " " + d.score.toFixed(2))
[
  '1 Running shoes 4.35',
  '4 Marathon training 0.63',
  '2 Trail shoes 0.63'
]
db.articles.find({ $text: { $search: "run" } }, { _id: 1 }).toArray().map(d => d._id)
[ 1, 4, 2 ]
db.articles.find({ $text: { $search: "shoes -trail" } }, { _id: 1 }).toArray().map(d => d._id)
[ 1 ]
db.articles.find({ $text: { $search: '"running shoes"' } }, { _id: 1 }).toArray().map(d => d._id)
[ 1 ]
db.articles.find({ $text: { $search: "unning" } }, { _id: 1 }).toArray().map(d => d._id)
[]
db.articles.find({ title: /unning/i }, { _id: 1 }).toArray().map(d => d._id)
[ 1 ]
db.articles.createIndex({ other: "text" })
Uncaught MongoServerError: An equivalent index already exists with a different name and options. Requested index: { v: 2, key: { _fts: "text", _ftsx: 1 }, name: "other_text", weights: { other: 1 }, default_language: "english", language_override: "language", textIndexVersion: 3 }, existing index: { v: 2, key: { _fts: "text", _ftsx: 1 }, name: "title_text_body_text", weights: { body: 1, title: 5 }, default_language: "english", language_override: "language", textIndexVersion: 3 }
db.createCollection("readings", { timeseries: { timeField: "at", metaField: "sensor", granularity: "minutes" }, expireAfterSeconds: 86400 }).ok
1
db.getCollectionInfos({ name: "readings" })[0].options
{
  expireAfterSeconds: Long('86400'),
  timeseries: {
    timeField: 'at',
    metaField: 'sensor',
    granularity: 'minutes',
    bucketMaxSpanSeconds: 86400
  }
}
db.readings.insertMany(Array.from({ length: 120 }, (_, i) => ({ at: new Date(Date.UTC(2026, 0, 1, 0, i)), sensor: { id: i % 2 }, value: 20 + (i % 10) }))).acknowledged
true
db.readings.aggregate([{ $group: { _id: "$sensor.id", avg: { $avg: "$value" }, max: { $max: "$value" }, n: { $sum: 1 } } }, { $sort: { _id: 1 } }])
[
  { _id: 0, avg: 24, max: 28, n: 60 },
  { _id: 1, avg: 25, max: 29, n: 60 }
]
```

### Разбор

- Запрос `running` нашёл статьи 1, 4 и 2: слова сводятся к основе (`running`, `runs` и `run` — одно слово), поэтому статья 2 со словом `runs` тоже подошла, а результаты упорядочены по релевантности `textScore`. Заголовок с весом 5 дал статье 1 оценку 4,35 против 0,63 у статей, где слово есть только в тексте.
- `run` находит те же статьи: стемминг работает в обе стороны. `shoes -trail` исключает документы со словом `trail`, остаётся статья 1. Фраза в кавычках требует точного сочетания: только статья 1.
- Подстрока `unning` через `$text` ничего не находит: полнотекстовый поиск ищет слова, а не части слов. Регулярное выражение `/unning/i` находит статью 1, но просматривает коллекцию целиком и на больших данных медленно.
- Второй текстовый индекс на коллекции создать нельзя: `An equivalent index already exists`. Чтобы искать по нескольким полям, их перечисляют в одном индексе.
- У временного ряда `readings` срок хранения `expireAfterSeconds: 86400`, а в `options` видны поля ряда и размер корзины (`bucketMaxSpanSeconds`). Старые корзины удаляются автоматически. Агрегация по `sensor.id` работает как по обычной коллекции.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| поток измерений датчиков, метрик | коллекция временных рядов | обычная коллекция: больше места и медленнее |
| данные устаревают через время | `expireAfterSeconds` | ручное удаление по расписанию |
| поиск слов и фраз в тексте на одном языке | текстовый индекс и `$text` | `$regex` по большой коллекции |
| поиск по части слова, опечатки, подсказки | поисковая система (например, [OpenSearch](../../../opensearch/overview.ru.md)) | `$text`: ищет только слова |
| поиск по смыслу (векторы) | специализированный поиск ⚠️ | `$text` |
| сложная аналитика по рядам | колоночная база ([ClickHouse](../../../clickhouse/overview.ru.md)) | один сервер MongoDB на миллиарды точек |
| несколько текстовых полей | один индекс на все поля с весами | второй текстовый индекс: он запрещён |

Сравнение с аналогами: Для рядов существуют специализированные базы (TimescaleDB, InfluxDB, ClickHouse); коллекции временных рядов MongoDB подходят, когда данные уже в MongoDB и объём умеренный. Для текста `$text` — простой встроенный вариант; полноценный поиск с подсказками, исправлением опечаток, подсветкой и морфологией для многих языков даёт поисковый движок ([OpenSearch](../../../opensearch/overview.ru.md)). Индексы по строкам в реляционной базе устроены иначе: в [PostgreSQL](../../../postgresql/overview.ru.md) для текста есть `tsvector` и GIN-индексы. Группировки по времени — те же, что в [агрегации](../06-aggregation/basics.ru.md).

> ⚠️ Проверить: у MongoDB Atlas есть собственные Atlas Search и Vector Search (на отдельном процессе поиска); доступность аналогов в локальной версии Community в этом модуле не проверялась.

## Попробуйте сами

1. Почему поиск `run` находит статью со словом `runs`?
2. Почему `$text` не находит `unning`, а регулярное выражение находит?
3. Что хранится в `metaField` временного ряда?

<details>
<summary>Ответы</summary>

1. Слова сводятся к основе (стемминг): `run`, `runs`, `running` считаются одним словом (сценарий).
2. Текстовый индекс хранит слова целиком; регулярное выражение сканирует строки и ищет подстроку, но просматривает всю коллекцию (сценарий).
3. Источник измерений (например, `{ id: 0 }` датчика): по нему измерения группируются в корзины (раздел «Временной ряд»).

</details>

## Итоги

- Коллекция временных рядов создаётся с `timeField` и `metaField` и хранит измерения в корзинах.
- `expireAfterSeconds` автоматически удаляет устаревшие измерения.
- Текстовый индекс — один на коллекцию, можно с весами полей; `$text` ищет слова с учётом основ и ранжирует по `textScore`.
- Подстроки и опечатки через `$text` не ищутся: для них нужен поисковый движок.
- Агрегации по временным рядам пишутся так же, как по обычным коллекциям.

**Дальше:** остаётся собрать всё в приложении: драйвер, подключение, повторы и обработка ошибок — в [модуле 16](../16-mongodb-in-applications/basics.ru.md).

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: Time series collections](https://www.mongodb.com/docs/manual/core/timeseries-collections/)
- [MongoDB Manual: Text indexes](https://www.mongodb.com/docs/manual/core/indexes/index-types/index-text/)
- [MongoDB Docs: Atlas Search](https://www.mongodb.com/docs/atlas/atlas-search/)
- [MongoDB Docs: Vector Search](https://www.mongodb.com/docs/atlas/atlas-vector-search/vector-search-overview/)
