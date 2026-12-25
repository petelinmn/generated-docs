---
title: "Search and time series: basics"
lang: en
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

# Search and time series: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Indexes](../05-indexes/overview.en.md), [Aggregation pipeline](../06-aggregation/overview.en.md) · **Time:** ~3 h

## What this module is about

In [module 05](../05-indexes/basics.en.md) indexes sped up lookup by value and in [module 06](../06-aggregation/basics.en.md) data was computed with pipelines. Now two special cases: measurements over time and text search. By the end of the module the reader can:

- create a time series collection and aggregate measurements by time;
- create a text index and search words, phrases and exclusions;
- understand the limits of the built-in text search.

## The model: two specialised stores

A **time series** is a stream of measurements with a timestamp: a sensor temperature, a stock price, a server metric. An ordinary collection stores every measurement as a separate document and wastes a lot of space. A time series collection packs measurements of one source that are close in time into a **bucket**, an internal document, so it takes less space and aggregates faster. Two fields are needed: **`timeField`** (the time) and **`metaField`** (the source, for example a sensor). A **text index** solves another task: it splits strings into words, reduces them to a stem (stemming) and lets documents be found by words and ranked by relevance. The analogy is the subject index of a book where words lead to pages and not the table of contents.

```mermaid
flowchart LR
  subgraph TS["Time series"]
    M["measurements"] --> B["buckets by source and time"]
  end
  subgraph TX["Text index"]
    D["documents"] --> W["words (stems)"] --> Q["$text query, score"]
  end
```

## Preparation

The examples run in `mongosh` on a database connected to MongoDB 8.3 as in [module 01](../01-document-model/basics.en.md). The sections use the collection `temps` and the scenario `articles` and `readings`; to run the examples again the collections are reset with `db.<name>.drop()`.

```javascript
use shop
```

## A time series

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

Outside it is an ordinary collection, inside there are buckets:

```javascript
db.getCollection("system.buckets.temps").countDocuments()
```

```text
2
```

240 measurements of two sensors lie in a few internal documents.

## Aggregation by hour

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

## A scenario: a text index and a time series with a retention period

Four articles with a text index on `title` and `body` (the title has weight 5): a search with stemming, a phrase, an excluded word, a substring and the limit of one text index. Then the time series `readings` with a retention period and an aggregation by sensors.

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

### Walkthrough

- The query `running` found articles 1, 4 and 2: words are reduced to a stem (`running`, `runs` and `run` are one word) so article 2 with the word `runs` matched too and the results are ordered by the relevance `textScore`. The title with weight 5 gave article 1 the score 4.35 against 0.63 for articles where the word is only in the body.
- `run` finds the same articles: stemming works both ways. `shoes -trail` excludes documents with the word `trail` and article 1 remains. A phrase in quotes needs the exact combination: only article 1.
- The substring `unning` through `$text` finds nothing: full-text search looks for words and not parts of words. The regular expression `/unning/i` finds article 1 but scans the whole collection and is slow on large data.
- A second text index on a collection cannot be created: `An equivalent index already exists`. To search several fields they are listed in one index.
- The time series `readings` has the retention period `expireAfterSeconds: 86400` and `options` shows the series fields and the bucket size (`bucketMaxSpanSeconds`). Old buckets are removed automatically. An aggregation by `sensor.id` works as on an ordinary collection.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a stream of sensor measurements, metrics | a time series collection | an ordinary collection: more space and slower |
| data gets stale after a time | `expireAfterSeconds` | manual deletion on a schedule |
| searching words and phrases in text in one language | a text index and `$text` | `$regex` over a large collection |
| searching by a part of a word, typos, suggestions | a search engine (for example [OpenSearch](../../../opensearch/overview.en.md)) | `$text`: it finds only words |
| search by meaning (vectors) | specialised search ⚠️ | `$text` |
| complex analytics over series | a columnar database ([ClickHouse](../../../clickhouse/overview.en.md)) | one MongoDB server for billions of points |
| several text fields | one index over all fields with weights | a second text index: it is forbidden |

Comparison with analogues: Specialised databases exist for series (TimescaleDB, InfluxDB, ClickHouse); MongoDB time series collections fit when the data is already in MongoDB and the volume is moderate. For text `$text` is a simple built-in option; full search with suggestions, typo correction, highlighting and morphology for many languages is given by a search engine ([OpenSearch](../../../opensearch/overview.en.md)). Indexes over strings in a relational database are built differently: [PostgreSQL](../../../postgresql/overview.en.md) has `tsvector` and GIN indexes for text. Groupings by time are the same as in [aggregation](../06-aggregation/basics.en.md).

> ⚠️ Verify: MongoDB Atlas has its own Atlas Search and Vector Search (on a separate search process); the availability of analogues in the local Community version was not checked in this module.

## Try it yourself

1. Why does the search `run` find an article with the word `runs`?
2. Why does `$text` not find `unning` while a regular expression does?
3. What is stored in the `metaField` of a time series?

<details>
<summary>Answers</summary>

1. Words are reduced to a stem (stemming): `run`, `runs`, `running` count as one word (scenario).
2. A text index stores whole words; a regular expression scans strings and looks for a substring but scans the whole collection (scenario).
3. The source of the measurements (for example `{ id: 0 }` of a sensor): measurements are grouped into buckets by it (section “A time series”).

</details>

## Summary

- A time series collection is created with `timeField` and `metaField` and stores measurements in buckets.
- `expireAfterSeconds` removes stale measurements automatically.
- A text index is one per collection, with field weights if needed; `$text` searches words taking stems into account and ranks by `textScore`.
- Substrings and typos are not found through `$text`: they need a search engine.
- Aggregations over time series are written the same way as over ordinary collections.

**Next:** what remains is to assemble everything in an application: the driver, connection, retries and error handling are in [module 16](../16-mongodb-in-applications/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: Time series collections](https://www.mongodb.com/docs/manual/core/timeseries-collections/)
- [MongoDB Manual: Text indexes](https://www.mongodb.com/docs/manual/core/indexes/index-types/index-text/)
- [MongoDB Docs: Atlas Search](https://www.mongodb.com/docs/atlas/atlas-search/)
- [MongoDB Docs: Vector Search](https://www.mongodb.com/docs/atlas/atlas-vector-search/vector-search-overview/)
