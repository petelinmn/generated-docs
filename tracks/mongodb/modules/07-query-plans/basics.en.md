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
updated: 2026-12-24
---

# Query plans: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Indexes](../05-indexes/overview.en.md) · **Time:** ~2 h

## What this module is about

In [module 05](../05-indexes/basics.en.md) an index was checked with one query and in [module 06](../06-aggregation/basics.en.md) data was computed with pipelines. Now a query plan is read as a whole: which index the planner chose, how much work it did and what can be improved. By the end of the module the reader can:

- get a plan through `explain` and distinguish the `queryPlanner` and `executionStats` modes;
- read the plan stages and the counters `keys`, `docs`, `returned`;
- compare indexes through `hint` and find queries without an index.

## The model: a route with a trip report

A **query plan** is the way the database chose to find documents: which index to take and in what order to run the stages. The `explain` method is a trip report: how many kilometres were covered (`totalKeysExamined`, `totalDocsExamined`) and how many passengers were delivered (`nReturned`). The main indicator is the **ratio of examined to returned**: if 20,000 documents were read for 10 results the query is inefficient. The MongoDB planner does not compute cost from statistics but **tries** suitable indexes on a small portion of data and keeps the winner; the rejected plans are visible in `rejectedPlans`. The `executionStats` mode runs the query and shows real counters and the `queryPlanner` mode only builds the plan.

```mermaid
flowchart LR
  Q["query"] --> C["candidate plans: user_1, city_1"]
  C --> T["trial on a small batch"]
  T --> W["winning plan"]
  W --> X["execute: keys, docs, returned"]
```

## Preparation

The examples run in `mongosh` on a database connected to MongoDB 8.3 as in [module 01](../01-document-model/basics.en.md). A collection `orders` of 20,000 documents with two indexes and two functions that print a plan in one line are needed. To run the examples again the collection is reset with `db.orders.drop()`.

```javascript
use shop
db.orders.drop()

db.orders.insertMany(Array.from({ length: 20000 }, (_, i) => ({ _id: i + 1, user: (i + 1) % 200, city: "c" + (Math.floor((i + 1) / 200) % 10), total: ((i + 1) * 13) % 500 }))).acknowledged

db.orders.createIndex({ user: 1 })

db.orders.createIndex({ city: 1 })

const stages = p => p.stage + (p.indexName ? "(" + p.indexName + ")" : "") + (p.inputStage ? " <- " + stages(p.inputStage) : "") + (p.inputStages ? " [" + p.inputStages.map(stages).join(", ") + "]" : "")

const info = c => { const e = c.explain("executionStats"); const s = e.executionStats;
  print(stages(e.queryPlanner.winningPlan), "| rejected", e.queryPlanner.rejectedPlans.length, "| returned", s.nReturned, "keys", s.totalKeysExamined, "docs", s.totalDocsExamined); }
```

## A scenario: how the planner chooses an index

A collection of 20,000 orders with indexes on `user` and on `city`. The function `info` prints the winning plan, the number of rejected plans and three counters: `returned` (how many came back), `keys` (how many index keys were examined) and `docs` (how many documents were read). Then a compound index is created and the same queries are compared again.

```javascript
db.orders.countDocuments()

Object.keys(db.orders.find({ user: 5, city: "c5" }).explain("executionStats"))

info(db.orders.find({ user: 5, city: "c5" }))

info(db.orders.find({ city: "c5" }))

info(db.orders.find({ total: 100 }))

info(db.orders.find({ user: 5, city: "c5" }).hint({ user: 1 }))

info(db.orders.find({ user: 5, city: "c5" }).hint({ city: 1 }))

db.orders.createIndex({ user: 1, city: 1 })

info(db.orders.find({ user: 5, city: "c5" }))

info(db.orders.find({ user: 5, city: "c5" }).hint({ city: 1 }))
```

```text
db.orders.countDocuments()
20000
Object.keys(db.orders.find({ user: 5, city: "c5" }).explain("executionStats"))
[
  'explainVersion',
  'queryPlanner',
  'executionStats',
  'queryShapeHash',
  'command',
  'serverInfo',
  'serverParameters',
  'ok',
  '$clusterTime',
  'operationTime'
]
info(db.orders.find({ user: 5, city: "c5" }))
FETCH <- IXSCAN(user_1) | rejected 1 | returned 10 keys 100 docs 100
info(db.orders.find({ city: "c5" }))
FETCH <- IXSCAN(city_1) | rejected 0 | returned 2000 keys 2000 docs 2000
info(db.orders.find({ total: 100 }))
COLLSCAN | rejected 0 | returned 40 keys 0 docs 20000
info(db.orders.find({ user: 5, city: "c5" }).hint({ user: 1 }))
FETCH <- IXSCAN(user_1) | rejected 0 | returned 10 keys 100 docs 100
info(db.orders.find({ user: 5, city: "c5" }).hint({ city: 1 }))
FETCH <- IXSCAN(city_1) | rejected 0 | returned 10 keys 2000 docs 2000
db.orders.createIndex({ user: 1, city: 1 })
user_1_city_1
info(db.orders.find({ user: 5, city: "c5" }))
FETCH <- IXSCAN(user_1_city_1) | rejected 2 | returned 10 keys 10 docs 10
info(db.orders.find({ user: 5, city: "c5" }).hint({ city: 1 }))
FETCH <- IXSCAN(city_1) | rejected 0 | returned 10 keys 2000 docs 2000
```

### Walkthrough

- The `explain` answer is a document with the sections `queryPlanner` (the chosen and rejected plans), `executionStats` (real counters) and `serverInfo`. In the `executionStats` mode the query is executed so the counters are real.
- A query on two fields with the indexes `user_1` and `city_1`: `user_1` was chosen and one plan was rejected. To return 10 results 100 keys and 100 documents were read: the index narrowed the selection to the 100 documents of the user and the condition on `city` was checked in the documents. The principle of the choice: the planner tries candidates on a small portion of data and keeps the best one.
- A query on `city` alone: the index `city_1`, 2,000 documents returned and as many read: the index helps but the result itself is large.
- A query on `total` without an index: `COLLSCAN`, all 20,000 documents were read for 40 results. This is a signal for an index.
- `hint` forces the use of a chosen index: with `user_1` it is 100 documents and with `city_1` 2,000 for the same 10 results. The planner chose correctly: the index on `user` is more selective.
- After `{ user: 1, city: 1 }` is created the same query examines 10 keys and reads 10 documents, i.e. exactly as many as it returned. The difference from 100 to 10 grows with the collection. 2 plans were rejected: the old single-field indexes.

## When to use what

| Situation | Suits | Does not suit, better |
|---|---|---|
| a slow query | `explain("executionStats")`, compare `docs` and `returned` | guessing by the time of one run |
| `COLLSCAN` on a large collection | an index on the filter fields | leaving it as is |
| a filter on two fields | one compound index | two single ones: one is taken and the second field is checked in documents |
| the planner chose a bad index | `hint` for checking, then fix the indexes | `hint` in application code forever |
| find slow queries in operation | the profiler with a time threshold | logging all queries |
| unused indexes | `$indexStats` | keep them “just in case” |
| checking on real volumes | the same collection in size and distribution | conclusions from 100 documents |

Comparison with analogues: In a relational database a plan is built from statistics and cost ([SQL: query plans](../../../sql/modules/11-query-plans/basics.en.md)) and `EXPLAIN` shows estimates; in MongoDB the planner chooses the winner empirically and caches the plan while `executionStats` reports real numbers. The principle of reading is the same: compare the examined with the returned. Indexes and field order are in [module 05](../05-indexes/basics.en.md); for analytics over hundreds of millions of rows columnar databases ([ClickHouse](../../../clickhouse/overview.en.md)) are suitable.

## Try it yourself

1. What do `keys 100 docs 100 returned 10` mean in a plan with the index `user_1`?
2. Why is the index `{ user: 1, city: 1 }` better than two single indexes for a query on both fields?
3. How to find out that a query runs by a full scan of the collection?

<details>
<summary>Answers</summary>

1. To return 10 documents 100 keys were examined and 100 documents read: the index on `user` narrowed the selection and the condition on `city` was checked in documents (scenario).
2. A compound index narrows the selection by both fields at once: 10 keys were examined and 10 documents read instead of 100 (scenario).
3. The plan has the `COLLSCAN` stage and `docs` equals the size of the collection (the query on `total`, scenario).

</details>

## Summary

- `explain("executionStats")` runs the query and shows the plan and real counters.
- The main indicator is the ratio of examined keys and documents to returned ones.
- The planner tries candidates on a small portion and keeps the best; rejected plans are visible in `rejectedPlans`.
- `COLLSCAN` on a large collection is a reason to create an index and `hint` helps compare variants.
- A compound index on the query fields reduces the read volume; checking must be done on real volumes.

**Next:** plans showed how the database reads data. How it changes data consistently is in [module 08](../08-transactions-and-consistency/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: explain results](https://www.mongodb.com/docs/manual/reference/explain-results/)
- [MongoDB Manual: Query plans](https://www.mongodb.com/docs/manual/core/query-plans/)
- [MongoDB Manual: Database profiler](https://www.mongodb.com/docs/manual/tutorial/manage-the-database-profiler/)
- [MongoDB Manual: $indexStats](https://www.mongodb.com/docs/manual/reference/operator/aggregation/indexStats/)
