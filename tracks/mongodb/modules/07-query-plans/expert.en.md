---
title: "Query plans: expert theory"
lang: en
track: mongodb
kind: module
doc: expert
slug: 07-query-plans
part: 2
tags: [mongodb, explain, query-optimizer, profiler]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Query plans: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## How a plan is chosen

The optimizer tries suitable indexes, racing them on part of the work, and caches the winner for the query "shape" (the set of filter, sort and projection fields). The cache is dropped on index changes and restart; it can be viewed and cleared with `getPlanCache()`. `hint` forces a plan.

## What the ratio means

`nReturned` ≈ `totalKeysExamined` ≈ `totalDocsExamined` is good. Many keys mean a poor field order; many documents mean a field is not in the index.

## Reference

| Stage | Meaning |
|---|---|
| `COLLSCAN` | the whole collection |
| `IXSCAN` | index walk |
| `FETCH` | reading documents |
| `SORT` | in-memory sort |
| `PROJECTION_COVERED` | index only |
| `AND_SORTED` | index intersection |
| `EXPRESS` | a fast path by `_id` and unique fields |

| `explain` mode | What it gives |
|---|---|
| `queryPlanner` | the chosen plan |
| `executionStats` | and execution counters |
| `allPlansExecution` | and rejected plans |

## Gotchas

### Gotcha 1. A test on an empty collection

A plan on tiny data differs; check on volumes close to real ones.

### Gotcha 2. Profiler level 2 in production

Noticeable load and a fast growing collection.

### Gotcha 3. A `hint` forever

The data will change and the hint will stay.

## Code review checklist

- [ ] There is an `explain` for a new query
- [ ] The ratio of examined to returned is near 1
- [ ] No `SORT` on large sets
- [ ] The profiler is not left at 2
- [ ] Slow queries are monitored
- [ ] Unused indexes are reviewed

## Interview questions

**1. What does `explain` show?**

<details><summary>Answer</summary>

The plan and execution statistics.

</details>

**2. How to tell an index is bad?**

<details><summary>Answer</summary>

Far more is read than returned.

</details>

**3. What is the plan cache?**

<details><summary>Answer</summary>

A remembered plan for a query shape.

</details>

**4. What are `rejectedPlans`?**

<details><summary>Answer</summary>

The losing candidates.

</details>

**5. Trick: is an index used for `/ann/`?**

<details><summary>Answer</summary>

All keys are examined, this is not a range search.

</details>

**6. Where to see slow queries?**

<details><summary>Answer</summary>

The log and `system.profile`.

</details>

**7. The slow operation threshold?**

<details><summary>Answer</summary>

100 ms by default.

</details>

**8. What does `hint` do?**

<details><summary>Answer</summary>

Sets the index.

</details>

**9. What is `FETCH`?**

<details><summary>Answer</summary>

Reading documents by keys.

</details>

**10. How to find unneeded indexes?**

<details><summary>Answer</summary>

`$indexStats`.

</details>

## Cheat sheet

```text
explain("executionStats"): nReturned vs keys vs docs
winningPlan: IXSCAN -> FETCH (-> SORT)
profiler: level 1 + slowms; never leave level 2 on
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [MongoDB Manual: explain results](https://www.mongodb.com/docs/manual/reference/explain-results/)
- [MongoDB Manual: Query plans](https://www.mongodb.com/docs/manual/core/query-plans/)
- [MongoDB Manual: Database profiler](https://www.mongodb.com/docs/manual/tutorial/manage-the-database-profiler/)
- [MongoDB Manual: $indexStats](https://www.mongodb.com/docs/manual/reference/operator/aggregation/indexStats/)
