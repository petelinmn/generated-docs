---
title: "Querying: expert theory"
lang: en
track: mongodb
kind: module
doc: expert
slug: 03-querying
part: 1
tags: [mongodb, querying, elemmatch, pagination, projection]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Querying: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## How a cursor works

`find` returns a cursor; the server hands out documents in batches (the first is 101 documents, later up to 16 MiB per batch, `batchSize` sets the size). An idle cursor is closed by the server after 10 minutes. Reading is not a snapshot: with concurrent writes a document may appear twice or not at all unless a transaction or `snapshot` read concern is used.

## Where the filter runs

Without a suitable index the server scans the whole collection (`COLLSCAN`), see [query plans](../07-query-plans/overview.en.md). Negations `$ne`, `$nin` and regular expressions without the `^` anchor use an index badly.

## Reference

| Operators | Purpose |
|---|---|
| `$eq $ne $gt $gte $lt $lte $in $nin` | comparison |
| `$and $or $nor $not` | logic |
| `$exists $type` | presence and type |
| `$regex $expr $mod` | patterns and expressions |
| `$all $elemMatch $size` | arrays |

| Projection | Action |
|---|---|
| `{a: 1}` | only `a` and `_id` |
| `{a: 0}` | all but `a` |
| `{arr: {$slice: 2}}` | the first elements |
| `{arr: {$elemMatch: …}}` | the first matching element |

## Gotchas

### Gotcha 1. Array conditions without `$elemMatch`

Different elements may satisfy different conditions, as above.

### Gotcha 2. `$size` takes only an exact number

For "more than N" check `"arr.N": {$exists: true}`.

### Gotcha 3. Order without a sort

Without `sort` the order is undefined; on today data it may match by chance.

## Code review checklist

- [ ] Related element conditions use `$elemMatch`
- [ ] Sorting is unambiguous
- [ ] Keyset pagination for large sets
- [ ] The projection limits fields
- [ ] Operators from user input are not substituted
- [ ] There is an index for the query

## Interview questions

**1. What does `$elemMatch` do?**

<details><summary>Answer</summary>

Requires one element to satisfy all conditions.

</details>

**2. Why is a big `skip` bad?**

<details><summary>Answer</summary>

It reads and discards what is skipped.

</details>

**3. How does keyset pagination work?**

<details><summary>Answer</summary>

A filter on the values of the last element.

</details>

**4. What is a projection?**

<details><summary>Answer</summary>

Choosing the returned fields.

</details>

**5. Can inclusion and exclusion be mixed?**

<details><summary>Answer</summary>

No, except for `_id`.

</details>

**6. Trick: what does `{tags: "a"}` find?**

<details><summary>Answer</summary>

Documents where `tags` equals `"a"` or the array contains `"a"`.

</details>

**7. What is operator injection?**

<details><summary>Answer</summary>

Substituting an object like `{$ne: null}` for a string.

</details>

**8. How many documents in the first batch?**

<details><summary>Answer</summary>

101 by default.

</details>

**9. When is there a `COLLSCAN`?**

<details><summary>Answer</summary>

No suitable index.

</details>

**10. How to search case-insensitively?**

<details><summary>Answer</summary>

A regex with `i` or a collation with an index.

</details>

## Cheat sheet

```text
{field: {$gt: 5}}   {$or: [...]}   {tags: "x"} matches array element
$elemMatch: one element satisfies all
sort + tie-breaker; keyset pagination instead of skip
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [MongoDB Manual: Query documents](https://www.mongodb.com/docs/manual/tutorial/query-documents/)
- [MongoDB Manual: Query an array](https://www.mongodb.com/docs/manual/tutorial/query-arrays/)
- [MongoDB Manual: $elemMatch](https://www.mongodb.com/docs/manual/reference/operator/query/elemMatch/)
- [MongoDB Manual: cursor.sort](https://www.mongodb.com/docs/manual/reference/method/cursor.sort/)
