---
title: "N+1 and DataLoader: expert"
lang: en
track: graphql
kind: module
doc: expert
slug: 05-n-plus-one-and-dataloader
part: 2
tags: [graphql, n-plus-one, dataloader, batching, performance]
versions: "graphql-js 17, DataLoader 2, Node.js 24"
status: draft
updated: 2026-12-30
---

# N+1 and DataLoader: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## How a batch is scheduled

By default DataLoader postpones dispatch with `process.nextTick` after the promise queue, so it merges all `load` calls of one execution step. A custom scheduler is set with `batchScheduleFn`.

## Depth

Each tree level gives its own batch: list → authors → their cities = three queries whatever the item count.

## Gotchas

- Fields of different depth using one loader may give several batches.
- The cache keeps a promise, a rejected one too, until cleared.
- A batch with permission checks must consider the user from the context.

## Trade-offs

Fewer queries against large `IN` lists and memory.

## Code review

Bad:

```js
async ids => db.query('SELECT * FROM authors WHERE id IN (?)', [ids])
```

Comments: row order and gaps do not match the keys: reviews get wrong authors.

Better: arrange rows in a `Map` and return `ids.map(...)`.

## Code review checklist

- Does every relation in lists have a loader?
- Is the result in key order?
- A loader per request?
- Is there a test of the query count?

## Interview questions

**1. What is N+1?**

<details><summary>Answer</summary>

A list query plus one per item.

</details>

**2. Why is GraphQL prone to it?**

<details><summary>Answer</summary>

Resolvers are independent.

</details>

**3. What does a DataLoader do?**

<details><summary>Answer</summary>

Batches and caches.

</details>

**4. The batch function contract?**

<details><summary>Answer</summary>

Same length and order.

</details>

**5. Where to create a loader?**

<details><summary>Answer</summary>

In the request context.

</details>

**6. Is it an application cache?**

<details><summary>Answer</summary>

No.

</details>

**7. One to many?**

<details><summary>Answer</summary>

Return an array of arrays.

</details>

**8. How many queries for three levels?**

<details><summary>Answer</summary>

Three.

</details>

**9. What after a mutation?**

<details><summary>Answer</summary>

`clear` the key.

</details>

**10. Does N+1 exist in REST and ORMs?**

<details><summary>Answer</summary>

Yes, especially in ORMs.

</details>

## Cheat sheet

- A relation in a list → a per-request loader.

## Related materials

- [Observability](../../../observability/overview.en.md)

## Sources

- [DataLoader API](https://github.com/graphql/dataloader#api)
