---
title: "The document model: expert theory"
lang: en
track: mongodb
kind: module
doc: expert
slug: 01-document-model
part: 1
tags: [mongodb, document-model, bson, nosql]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# The document model: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## BSON

BSON is a binary format: every field keeps its type, name and value, and strings and nested objects keep their length. This allows skipping what is not needed and storing types JSON does not have: `date`, `decimal128`, `binData`, `ObjectId`. Field names are stored in every document, so very long names take space (WiredTiger compression softens it).

## Field order

BSON keeps order, and comparing a whole embedded document takes it into account: `{a: 1, b: 2}` and `{b: 2, a: 1}` are not equal. Address nested fields by path (`"spec.ramGb"`).

## Where a schema still exists

In the application code. The flexibility of the database does not cancel agreements; they are fixed with [schema validation](../10-schema-validation/overview.en.md).

## Reference

| BSON type | Alias | `mongosh` example |
|---|---|---|
| String | `string` | `"a"` |
| Int32 / Int64 | `int` / `long` | `NumberInt(1)`, `NumberLong(1)` |
| Double | `double` | `1.5` |
| Decimal128 | `decimal` | `NumberDecimal("0.1")` |
| Boolean | `bool` | `true` |
| Date | `date` | `ISODate("2026-01-01")` |
| ObjectId | `objectId` | `ObjectId()` |
| Array / Object | `array` / `object` | `[1]`, `{a: 1}` |
| Null | `null` | `null` |
| Binary | `binData` | `UUID()` |

| Limit | Value |
|---|---|
| document size | 16 MiB |
| nesting levels | 100 |

## Gotchas

### Gotcha 1. A `null` field and a missing one

The query `{x: null}` also finds documents without the field `x`. Distinguish with `$exists`.

### Gotcha 2. Money in `double`

`0.1` is inexact in binary; use `NumberDecimal`.

### Gotcha 3. Numbers from different drivers

One client writes `int`, another `double`: queries by value work, type and schema checks do not.

## Code review checklist

- [ ] `_id` is chosen deliberately
- [ ] A field has the same type in all documents
- [ ] Money is `decimal`, dates are `date`
- [ ] Arrays do not grow without bound
- [ ] What is read together lies together
- [ ] Field names are consistent

## Interview questions

**1. What is a document?**

<details><summary>Answer</summary>

An ordered set of name–value pairs in BSON.

</details>

**2. How does BSON differ from JSON?**

<details><summary>Answer</summary>

Binary, with types and lengths.

</details>

**3. Is there a schema in MongoDB?**

<details><summary>Answer</summary>

Not mandatory; validation can be switched on.

</details>

**4. What is `_id`?**

<details><summary>Answer</summary>

The unique document identifier with an index.

</details>

**5. What does ObjectId consist of?**

<details><summary>Answer</summary>

Time, a random value, a counter.

</details>

**6. Trick: does ObjectId sort strictly by creation time?**

<details><summary>Answer</summary>

Not guaranteed: the precision is a second, clients and counters are independent.

</details>

**7. The document limit?**

<details><summary>Answer</summary>

16 MiB.

</details>

**8. How does a collection differ from a table?**

<details><summary>Answer</summary>

It does not fix a set of columns.

</details>

**9. When does MongoDB fit badly?**

<details><summary>Answer</summary>

Many ad hoc joins and strict referential integrity.

</details>

**10. How to store money?**

<details><summary>Answer</summary>

`Decimal128`.

</details>

## Cheat sheet

```text
database -> collection -> document (BSON)
_id unique, ObjectId by default
16 MiB per document, 100 levels of nesting
types: string int long double decimal bool date objectId array object null
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [MongoDB Manual: Documents](https://www.mongodb.com/docs/manual/core/document/)
- [MongoDB Manual: BSON types](https://www.mongodb.com/docs/manual/reference/bson-types/)
- [MongoDB Manual: Limits and thresholds](https://www.mongodb.com/docs/manual/reference/limits/)
- [MongoDB Manual: ObjectId](https://www.mongodb.com/docs/manual/reference/method/ObjectId/)
