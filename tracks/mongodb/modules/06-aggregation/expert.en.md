---
title: "Aggregation pipeline: expert theory"
lang: en
track: mongodb
kind: module
doc: expert
slug: 06-aggregation
part: 2
tags: [mongodb, aggregation, pipeline, lookup, window-functions]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Aggregation pipeline: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## The pipeline optimizer

The server reorders stages: `$match` moves before `$sort` and `$project`, `$sort` + `$limit` merge into a top-N. An index is used only by the initial stages while documents are unchanged.

```javascript
db.sales.createIndex({ day: 1 });
const e = db.sales.explain().aggregate([{ $sort: { day: 1 } }, { $match: { day: { $gte: ISODate("2026-02-01") } } }]);
const s = JSON.stringify(e);
print("uses index:", s.includes("IXSCAN"), "| SORT stage:", s.includes('"stage":"SORT"'))
```

```text
uses index: true | SORT stage: false
```

## Memory

A stage that accumulates data (`$group`, `$sort`) is limited to 100 MiB and spills to disk beyond it (`allowDiskUse` is on by default since 6.0). A result document is at most 16 MiB — that includes the result of `$facet`.

## Reference

| Stage | Action |
|---|---|
| `$match`, `$sort`, `$skip`, `$limit` | selection and order |
| `$project`, `$set`, `$unset` | fields |
| `$group`, `$bucket`, `$count`, `$sortByCount` | aggregates |
| `$unwind`, `$lookup`, `$graphLookup`, `$unionWith` | unfolding and joining |
| `$facet`, `$setWindowFields`, `$densify`, `$fill` | analytics |
| `$merge`, `$out` | writing |

| Accumulator | Meaning |
|---|---|
| `$sum`, `$avg`, `$min`, `$max` | numbers |
| `$push`, `$addToSet` | arrays |
| `$first`, `$last`, `$topN` | positions |

## Gotchas

### Gotcha 1. `$match` after `$unwind`

A filter on a source field must come earlier, otherwise the index does not work.

### Gotcha 2. `$first` without `$sort`

The value is taken in an arbitrary order.

### Gotcha 3. `$lookup` over a large volume

Without an index on `foreignField` there is a scan per document.

## Code review checklist

- [ ] `$match` as early as possible
- [ ] An index for the first stages and `$lookup`
- [ ] Empty arrays are considered
- [ ] There is a `$sort` before `$first`
- [ ] The result does not exceed 16 MiB
- [ ] Heavy reports are materialised

## Interview questions

**1. What is a pipeline?**

<details><summary>Answer</summary>

A sequence of transformation stages.

</details>

**2. How does `$project` differ from `$set`?**

<details><summary>Answer</summary>

`$set` adds fields keeping the rest.

</details>

**3. When is an index used?**

<details><summary>Answer</summary>

In the initial `$match` and `$sort`.

</details>

**4. What does `$unwind` do?**

<details><summary>Answer</summary>

A document per array element.

</details>

**5. Trick: what about an empty array?**

<details><summary>Answer</summary>

The document disappears without `preserveNullAndEmptyArrays`.

</details>

**6. `$merge` against `$out`?**

<details><summary>Answer</summary>

Adds to or replaces a collection.

</details>

**7. The memory limit of a stage?**

<details><summary>Answer</summary>

100 MiB, then disk.

</details>

**8. The analogue of `HAVING`?**

<details><summary>Answer</summary>

`$match` after `$group`.

</details>

**9. Can `$lookup` match an array?**

<details><summary>Answer</summary>

Yes, matching goes by elements.

</details>

**10. When is no pipeline needed?**

<details><summary>Answer</summary>

A simple selection is `find`.

</details>

## Cheat sheet

```text
$match -> $unwind -> $group -> $sort -> $project
$lookup = left outer join, index foreignField
$facet, $setWindowFields, $merge/$out
explain() shows whether the first stages use an index
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [MongoDB Manual: Aggregation pipeline](https://www.mongodb.com/docs/manual/core/aggregation-pipeline/)
- [MongoDB Manual: Pipeline stages](https://www.mongodb.com/docs/manual/reference/operator/aggregation-pipeline/)
- [MongoDB Manual: Pipeline optimization](https://www.mongodb.com/docs/manual/core/aggregation-pipeline-optimization/)
- [MongoDB Manual: Pipeline limits](https://www.mongodb.com/docs/manual/core/aggregation-pipeline-limits/)
