---
title: "CRUD: expert theory"
lang: en
track: mongodb
kind: module
doc: expert
slug: 02-crud
part: 1
tags: [mongodb, crud, update-operators, upsert, atomicity]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# CRUD: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Atomicity

An operation on **one** document is atomic, including nested arrays. `updateMany` changes documents one by one: readers may see part of the changes, and an error in the middle does not roll back what is done. For "all or nothing" you need [transactions](../08-transactions-and-consistency/overview.en.md) or a model where the related data is in one document.

## The write result

The answer depends on the [write concern](../08-transactions-and-consistency/overview.en.md): `majority` by default in a replica set. Drivers by default retry single writes after a network failure (retryable writes) — the server does not apply them twice.

## Reference

| Operator | Action |
|---|---|
| `$set`, `$unset` | set or remove a field |
| `$inc`, `$mul`, `$min`, `$max` | arithmetic |
| `$rename` | rename a field |
| `$push`, `$addToSet`, `$pull`, `$pop` | arrays |
| `$each`, `$slice`, `$sort` | modifiers of `$push` |
| `$currentDate` | server time |
| `$setOnInsert` | only on an upsert insert |

| Method | Changes |
|---|---|
| `updateOne` / `updateMany` | one / all |
| `replaceOne` | the whole document except `_id` |
| `findOneAndUpdate` | one and returns it |
| `bulkWrite` | a batch of different operations |

## Gotchas

### Gotcha 1. An update without operators

`updateOne(filter, {age: 1})` is rejected: operators or `replaceOne` are needed.

### Gotcha 2. An empty filter in `deleteMany`

`deleteMany({})` deletes everything. Check a filter built from user input.

### Gotcha 3. Upsert without a unique index

Two concurrent upserts on a non-indexed field may insert two documents.

## Code review checklist

- [ ] Operators instead of overwriting
- [ ] Condition and change in one operation
- [ ] A filter is never accidentally empty
- [ ] Upsert relies on a unique index
- [ ] The result (`matchedCount`) is checked
- [ ] The projection does not pull extra data

## Interview questions

**1. How does `updateOne` differ from `replaceOne`?**

<details><summary>Answer</summary>

Operators change fields, replace swaps the document.

</details>

**2. What is an upsert?**

<details><summary>Answer</summary>

Update or insert.

</details>

**3. Is an update atomic?**

<details><summary>Answer</summary>

Of one document yes.

</details>

**4. Is `updateMany` atomic as a whole?**

<details><summary>Answer</summary>

No.

</details>

**5. How to avoid a race on a decrement?**

<details><summary>Answer</summary>

A condition in the filter and `$inc`.

</details>

**6. What does `$addToSet` do?**

<details><summary>Answer</summary>

Adds an element if absent.

</details>

**7. Trick: what does `updateOne` return if nothing is found?**

<details><summary>Answer</summary>

Success with `matchedCount: 0`, no error.

</details>

**8. What is `ordered: false`?**

<details><summary>Answer</summary>

Continue a batch after an error.

</details>

**9. What are retryable writes?**

<details><summary>Answer</summary>

A safe repeat of a write by the driver.

</details>

**10. How to get the document after a change?**

<details><summary>Answer</summary>

`findOneAndUpdate` with `returnDocument`.

</details>

## Cheat sheet

```text
insertOne/Many  find/findOne  updateOne/Many  replaceOne  deleteOne/Many
$set $inc $push $addToSet $pull $unset $setOnInsert
single document = atomic; condition in the filter prevents races
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [MongoDB Manual: CRUD operations](https://www.mongodb.com/docs/manual/crud/)
- [MongoDB Manual: Update operators](https://www.mongodb.com/docs/manual/reference/operator/update/)
- [MongoDB Manual: Atomicity and transactions](https://www.mongodb.com/docs/manual/core/write-operations-atomicity/)
- [MongoDB Manual: Retryable writes](https://www.mongodb.com/docs/manual/core/retryable-writes/)
