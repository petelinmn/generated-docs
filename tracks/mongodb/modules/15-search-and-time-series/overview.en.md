---
title: "Search and time series"
lang: en
track: mongodb
kind: module
doc: overview
slug: 15-search-and-time-series
part: 3
levels: [1, 2, 3, 4]
tags: [mongodb, time-series, full-text-search, vector-search]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Search and time series

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

**Time series collections** store measurements grouped into "buckets" and save space. For search there is the built-in **text index** and the more powerful Atlas Search and Vector Search.

## Key ideas

- Series go to time series
- The source goes to metaField
- One text index
- No substrings
- Vectors need Atlas

## Minimal example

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

## When you need this

- **Needed:** telemetry and simple search.
- **Not enough:** complex search with ranking and facets.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | a time series and aggregation |
| [2. Advanced](advanced.en.md) | text search, Atlas Search |
| [3. Expert](expert.en.md) | buckets and limits |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [Next module: MongoDB in applications](../16-mongodb-in-applications/overview.en.md)
- [OpenSearch](../../../opensearch/overview.en.md)
- [ClickHouse](../../../clickhouse/overview.en.md)
- [LLM](../../../llm/overview.en.md)
- [Track glossary](../../glossary.en.md)
