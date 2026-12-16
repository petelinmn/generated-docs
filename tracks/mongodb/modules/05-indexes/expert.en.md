---
title: "Indexes: expert theory"
lang: en
track: mongodb
kind: module
doc: expert
slug: 05-indexes
part: 1
tags: [mongodb, indexes, compound-index, esr-rule, ttl-index]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Indexes: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## A B-tree

An index is a sorted structure "field values → document". So a prefix of a compound index can be searched (`{a, b}` serves `a`), but `b` alone cannot. Directions matter when sorting by several fields: `{a: 1, b: -1}` serves `{a: 1, b: -1}` and `{a: -1, b: 1}`.

## The price of indexes

Every insert and change of an indexed field updates all indexes, and a collection has at most 64 of them. Unused ones are found with `$indexStats`. An index can be hidden with `hideIndex` before dropping it.

## TTL

A background thread deletes expired documents once a minute, so deletion is not instant.

## Reference

| Kind | Example |
|---|---|
| single, compound | `{a: 1}`, `{a: 1, b: -1}` |
| multikey | on an array field (created automatically) |
| unique, sparse, partial | options of `createIndex` |
| TTL | `expireAfterSeconds` |
| hashed | `{a: "hashed"}` |
| text, 2dsphere, wildcard | `"text"`, `"2dsphere"`, `{"$**": 1}` |
| commands | `getIndexes`, `dropIndex`, `hideIndex`, `$indexStats` |

## Gotchas

### Gotcha 1. Two arrays in a compound index

A multikey index cannot include two array fields of one document.

### Gotcha 2. A partial index without the condition in the query

The index is not used even if the fields match.

### Gotcha 3. TTL on a non-date field

The document is not deleted; the field must be a date or an array of dates.

## Code review checklist

- [ ] An index for every frequent query
- [ ] Field order follows ESR
- [ ] No duplicate prefixes
- [ ] Checked with `explain`
- [ ] Unused ones are dropped
- [ ] Uniqueness is set by an index

## Interview questions

**1. What is ESR?**

<details><summary>Answer</summary>

Equality, sort, range.

</details>

**2. What is a covered query?**

<details><summary>Answer</summary>

All data comes from the index.

</details>

**3. What is multikey?**

<details><summary>Answer</summary>

An index on array elements.

</details>

**4. How does partial differ from sparse?**

<details><summary>Answer</summary>

Any condition against "the field exists".

</details>

**5. Trick: does `{a, b}` help a query on `b`?**

<details><summary>Answer</summary>

No, only by prefix.

</details>

**6. How does TTL work?**

<details><summary>Answer</summary>

Background deletion of expired documents once a minute.

</details>

**7. Why `hint`?**

<details><summary>Answer</summary>

To force an index when comparing.

</details>

**8. How many indexes are allowed?**

<details><summary>Answer</summary>

Up to 64 per collection.

</details>

**9. Why are extra indexes bad?**

<details><summary>Answer</summary>

They slow writes and take memory.

</details>

**10. What does a `SORT` stage mean?**

<details><summary>Answer</summary>

Sorting in memory, not from the index.

</details>

## Cheat sheet

```text
ESR: equality, sort, range
explain("executionStats"): keys/docs examined vs returned
prefix rule; covered = no FETCH; TTL runs every 60 s
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [MongoDB Manual: Indexes](https://www.mongodb.com/docs/manual/indexes/)
- [MongoDB Manual: ESR guideline](https://www.mongodb.com/docs/manual/tutorial/equality-sort-range-guideline/)
- [MongoDB Manual: TTL indexes](https://www.mongodb.com/docs/manual/core/index-ttl/)
- [MongoDB Manual: Partial indexes](https://www.mongodb.com/docs/manual/core/index-partial/)
