---
title: "Query plans"
lang: en
track: mongodb
kind: module
doc: overview
slug: 07-query-plans
part: 2
levels: [1, 2, 3, 4]
tags: [mongodb, explain, query-optimizer, profiler]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Query plans

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

`explain` shows how the server will run a query. The main signs are the plan stages and the ratio of **keys and documents examined to returned**. Slow operations are caught with the profiler and the log.

## Key ideas

- Watch the ratios
- One compound beats two
- A regex prefix
- Profile briefly
- Check on real volumes

## Minimal example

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

## When you need this

- **Needed:** a slow query or a new index.
- **Not needed:** tuning without measurements.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | explain and a compound index |
| [2. Advanced](advanced.en.md) | regex, profiler, statistics |
| [3. Expert](expert.en.md) | plan choice and cache |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [Aggregation pipeline](../06-aggregation/overview.en.md)
- [Next module: transactions](../08-transactions-and-consistency/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)
- [Observability](../../../observability/overview.en.md)
- [Track glossary](../../glossary.en.md)
