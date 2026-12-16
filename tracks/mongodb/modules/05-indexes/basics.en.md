---
title: "Indexes: basics"
lang: en
track: mongodb
kind: module
doc: basics
slug: 05-indexes
part: 1
tags: [mongodb, indexes, compound-index, esr-rule, ttl-index]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Indexes: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Querying](../03-querying/overview.en.md) · **Time:** ~3 h

The module is about kinds of indexes and how to read whether an index was used. The output is copied from a run in `mongosh` on MongoDB 8.3 (Docker, a single-node replica set); your identifiers and times will differ.

## Data and a helper

```javascript
const docs = [];
for (let i = 1; i <= 10000; i++)
  docs.push({ _id: i, status: i % 4 ? "done" : "new", user: i % 100, total: (i * 37) % 1000, tags: ["t" + (i % 3), "all"] });
db.orders.insertMany(docs);
db.orders.countDocuments()
```

```text
10000
```

The `plan` function prints the stages of the winning plan and counters from `explain`:

```javascript
const stages = p => p.stage + (p.indexName ? "(" + p.indexName + ")" : "") + (p.inputStage ? " <- " + stages(p.inputStage) : "");
const plan = c => { const e = c.explain("executionStats"); const s = e.executionStats;
  print(stages(e.queryPlanner.winningPlan), "| returned", s.nReturned, "keys", s.totalKeysExamined, "docs", s.totalDocsExamined); };
```

## A scan and an index

```javascript
plan(db.orders.find({ user: 7 }));
db.orders.createIndex({ user: 1 });
plan(db.orders.find({ user: 7 }))
```

```text
COLLSCAN | returned 100 keys 0 docs 10000
FETCH <- IXSCAN(user_1) | returned 100 keys 100 docs 100
```

Before it read 10000 documents for 100 results, after it 100.

## What to remember

- An index for a query
- ESR
- The prefix matters
- Check explain
- Indexes are not free

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: Indexes](https://www.mongodb.com/docs/manual/indexes/)
- [MongoDB Manual: ESR guideline](https://www.mongodb.com/docs/manual/tutorial/equality-sort-range-guideline/)
- [MongoDB Manual: TTL indexes](https://www.mongodb.com/docs/manual/core/index-ttl/)
- [MongoDB Manual: Partial indexes](https://www.mongodb.com/docs/manual/core/index-partial/)
