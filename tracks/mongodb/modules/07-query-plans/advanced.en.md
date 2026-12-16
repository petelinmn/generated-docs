---
title: "Query plans: advanced theory"
lang: en
track: mongodb
kind: module
doc: advanced
slug: 07-query-plans
part: 2
tags: [mongodb, explain, query-optimizer, profiler]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Query plans: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Regular expressions

```javascript
db.users.insertMany(["anna", "bob", "joanna"].map(n => ({ name: n })));
db.users.createIndex({ name: 1 });
for (const q of [/^ann/, /ann/]) {
  const s = db.users.find({ name: q }).explain("executionStats").executionStats;
  print(String(q), "returned", s.nReturned, "keys", s.totalKeysExamined);
}
```

```text
/^ann/ returned 2 keys 3
/ann/ returned 4 keys 6
```

The `^` anchor lets the server walk an index range; without it all keys are examined.

## The profiler

```javascript
db.setProfilingLevel(2);
db.orders.find({ total: 42 }).toArray();
db.setProfilingLevel(0);
const p = db.system.profile.find({ ns: db.getName() + ".orders", op: "query" }).sort({ ts: -1 }).limit(1).next();
printjson({ plan: p.planSummary, docs: p.docsExamined, returned: p.nreturned })
```

```text
{
  plan: 'COLLSCAN',
  docs: 20000,
  returned: 40
}
```

| Level | What is recorded |
|---|---|
| 0 | only slow ones into the log |
| 1 | slow ones (`slowms`, 100 ms by default) into `system.profile` |
| 2 | all operations — only temporarily |

## Index usage

```javascript
db.orders.find({ user: 1, city: "c1" }).toArray();  // uses one index
db.orders.aggregate([{ $indexStats: {} }]).toArray().map(i => i.name + " used=" + (Number(i.accesses.ops) > 0)).sort()
```

```text
[
  '_id_ used=false',
  'city_1 used=false',
  'user_1 used=false',
  'user_1_city_1 used=true'
]
```

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: explain results](https://www.mongodb.com/docs/manual/reference/explain-results/)
- [MongoDB Manual: Query plans](https://www.mongodb.com/docs/manual/core/query-plans/)
- [MongoDB Manual: Database profiler](https://www.mongodb.com/docs/manual/tutorial/manage-the-database-profiler/)
- [MongoDB Manual: $indexStats](https://www.mongodb.com/docs/manual/reference/operator/aggregation/indexStats/)
