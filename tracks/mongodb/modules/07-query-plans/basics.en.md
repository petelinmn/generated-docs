---
title: "Query plans: basics"
lang: en
track: mongodb
kind: module
doc: basics
slug: 07-query-plans
part: 2
tags: [mongodb, explain, query-optimizer, profiler]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Query plans: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Indexes](../05-indexes/overview.en.md) · **Time:** ~2 h

The module is about reading a plan, index choice and finding slow queries. The output is copied from a run in `mongosh` on MongoDB 8.3 (Docker, a single-node replica set); your identifiers and times will differ.

## Data and two indexes

```javascript
const docs = [];
for (let i = 1; i <= 20000; i++) docs.push({ _id: i, user: i % 200, city: "c" + (Math.floor(i / 200) % 10), total: (i * 13) % 500 });
db.orders.insertMany(docs);
db.orders.createIndex({ user: 1 });
db.orders.createIndex({ city: 1 });
db.orders.countDocuments()
```

```text
MongoBulkWriteError: E11000 duplicate key error collection: learnmongo07.orders index: _id_ dup key: { _id: 1 }
```

## Reading a plan

The `stages` function writes the plan stages in one line:

```javascript
const stages = p => p.stage + (p.indexName ? "(" + p.indexName + ")" : "") + (p.inputStage ? " <- " + stages(p.inputStage) : "") + (p.inputStages ? " [" + p.inputStages.map(stages).join(", ") + "]" : "");
```

```javascript
const e = db.orders.find({ user: 5, city: "c5" }).explain("executionStats");
print(stages(e.queryPlanner.winningPlan));
print("rejected:", e.queryPlanner.rejectedPlans.length);
const s = e.executionStats;
printjson({ returned: s.nReturned, keys: s.totalKeysExamined, docs: s.totalDocsExamined })
```

```text
FETCH <- IXSCAN(user_1_city_1)
rejected: 2
{
  returned: 10,
  keys: 10,
  docs: 10
}
```

100 documents were read for the result: the index was chosen by one field, the other is checked after reading.

## A compound index

```javascript
db.orders.createIndex({ user: 1, city: 1 });
const e = db.orders.find({ user: 5, city: "c5" }).explain("executionStats");
print(stages(e.queryPlanner.winningPlan));
printjson({ returned: e.executionStats.nReturned, keys: e.executionStats.totalKeysExamined, docs: e.executionStats.totalDocsExamined })
```

```text
FETCH <- IXSCAN(user_1_city_1)
{
  returned: 10,
  keys: 10,
  docs: 10
}
```

## What to remember

- Watch the ratios
- One compound beats two
- A regex prefix
- Profile briefly
- Check on real volumes

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: explain results](https://www.mongodb.com/docs/manual/reference/explain-results/)
- [MongoDB Manual: Query plans](https://www.mongodb.com/docs/manual/core/query-plans/)
- [MongoDB Manual: Database profiler](https://www.mongodb.com/docs/manual/tutorial/manage-the-database-profiler/)
- [MongoDB Manual: $indexStats](https://www.mongodb.com/docs/manual/reference/operator/aggregation/indexStats/)
