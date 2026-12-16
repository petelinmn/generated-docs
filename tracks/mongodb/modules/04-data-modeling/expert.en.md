---
title: "Data modeling: expert theory"
lang: en
track: mongodb
kind: module
doc: expert
slug: 04-data-modeling
part: 1
tags: [mongodb, data-modeling, embedding, referencing, schema-patterns]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Data modeling: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## The price of duplication

A copy of a name in thousands of documents needs `updateMany` on a rename, and it is not atomic. Decide which copies are historical (must not change) and which are a cache (updated asynchronously, for example through [change streams](../11-change-streams/overview.en.md)).

## Referential integrity

There are no foreign keys: a reference to a deleted document is possible. The application, transactions or a background check are responsible.

## Many relations

For many to many keep an array of identifiers on the side where it is small, or a separate link collection with indexes on both fields.

## Reference

| Pattern | When |
|---|---|
| embed | part of the aggregate |
| reference | an independent entity |
| extended reference | a copy of a few fields for reading |
| subset | only fresh elements are needed |
| bucket | a stream of small records |
| computed | an expensive aggregate on read |
| outlier | a few documents with huge arrays |
| schema versioning | a change of document shape |
| polymorphic | different kinds in one collection |

## Gotchas

### Gotcha 1. Carrying over the relational model

A collection per table and `$lookup` everywhere is the worst of both worlds.

### Gotcha 2. Everything in one document

Growing arrays, write conflicts and 16 MiB.

### Gotcha 3. A snapshot against a reference

If the price in an order points to the current product, old invoices change.

## Code review checklist

- [ ] The schema follows the queries
- [ ] Arrays have a bound
- [ ] Duplicates are marked as history or cache
- [ ] There is a way to update copies
- [ ] Document size is far from 16 MiB
- [ ] References are checked by the application

## Interview questions

**1. When to embed?**

<details><summary>Answer</summary>

Read together, few and not growing.

</details>

**2. When to reference?**

<details><summary>Answer</summary>

Grows without bound or lives separately.

</details>

**3. What is the subset pattern?**

<details><summary>Answer</summary>

Keeping only the needed part in the document.

</details>

**4. What is bucket?**

<details><summary>Answer</summary>

Grouping small records into documents.

</details>

**5. Are there foreign keys?**

<details><summary>Answer</summary>

No.

</details>

**6. Trick: are duplicates always bad?**

<details><summary>Answer</summary>

No, historical copies and a read cache are normal.

</details>

**7. What is an extended reference?**

<details><summary>Answer</summary>

A reference plus a copy of fields.

</details>

**8. Why is a big array bad?**

<details><summary>Answer</summary>

Rewriting the document, a multikey index, the size limit.

</details>

**9. How to model many to many?**

<details><summary>Answer</summary>

An array of ids or a link collection.

</details>

**10. What decides the schema?**

<details><summary>Answer</summary>

Access patterns and volumes.

</details>

## Cheat sheet

```text
model for the queries; together on read -> together on disk
embed: owned, bounded; reference: independent, unbounded
patterns: subset, bucket, computed, extended reference, outlier
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [MongoDB Manual: Data Modeling](https://www.mongodb.com/docs/manual/data-modeling/)
- [MongoDB Manual: Schema design patterns](https://www.mongodb.com/docs/manual/data-modeling/design-patterns/)
- [MongoDB Manual: $lookup](https://www.mongodb.com/docs/manual/reference/operator/aggregation/lookup/)
