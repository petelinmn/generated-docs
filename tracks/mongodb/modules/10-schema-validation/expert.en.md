---
title: "Schema validation and evolution: expert theory"
lang: en
track: mongodb
kind: module
doc: expert
slug: 10-schema-validation
part: 2
tags: [mongodb, schema-validation, json-schema, schema-versioning, migration]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Schema validation and evolution: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## When the check runs

Only on insert and update, not on read. Changing the validator does not check old data — that is done with a query, as above. A client with the `bypassDocumentValidation` right can skip the check.

## Evolution strategies

| Strategy | Essence |
|---|---|
| lazy | convert a document on read or write |
| batch | update everything in batches with pauses |
| dual write | write both fields until all readers move |
| version in the document | a `schemaVersion` field and code per version |

The order for a change that breaks readers: first code reading both shapes, then writing the new shape, then migration, then removing the old.

## Reference

| Parameter | Values |
|---|---|
| `validator` | `$jsonSchema` and/or query expressions |
| `validationLevel` | `strict` (default), `moderate`, `off` |
| `validationAction` | `error` (default), `warn`, `errorAndLog` |
| keywords | `bsonType`, `required`, `properties`, `enum`, `minimum`, `pattern`, `items`, `additionalProperties` |

## Gotchas

### Gotcha 1. `additionalProperties: false` without `_id`

An insert fails: `_id` is a property too, describe it.

### Gotcha 2. `int` against `double`

`age: 30` from `mongosh` is `int`, but another client may send `double` or `long`; list the allowed types.

### Gotcha 3. `warn` forever

Nobody reads warnings in the log; move to `error`.

## Code review checklist

- [ ] Required fields and types are set
- [ ] Level and action are chosen deliberately
- [ ] Old data is checked with a query
- [ ] Changes are compatible with running code
- [ ] Migration goes in batches
- [ ] There is a `schemaVersion` with several shapes

## Interview questions

**1. Does MongoDB check a schema?**

<details><summary>Answer</summary>

Yes, a validator.

</details>

**2. Validation levels?**

<details><summary>Answer</summary>

`strict`, `moderate`, `off`.

</details>

**3. Actions?**

<details><summary>Answer</summary>

`error`, `warn`, `errorAndLog`.

</details>

**4. Are old documents checked when rules are added?**

<details><summary>Answer</summary>

No.

</details>

**5. Trick: what does `moderate` do with a bad old document?**

<details><summary>Answer</summary>

Lets updates through without checking it.

</details>

**6. How to find offenders?**

<details><summary>Answer</summary>

`$nor` with `$jsonSchema`.

</details>

**7. How to rename a field without downtime?**

<details><summary>Answer</summary>

In stages: read both, write the new, migrate, delete.

</details>

**8. Where else to check?**

<details><summary>Answer</summary>

In the application.

</details>

**9. What is schema versioning?**

<details><summary>Answer</summary>

A shape number in the document.

</details>

**10. Does a validator replace unique indexes?**

<details><summary>Answer</summary>

No.

</details>

## Cheat sheet

```text
createCollection(..., { validator: { $jsonSchema } })
collMod to change; strict | moderate; error | warn
audit: find({ $nor: [ {$jsonSchema} ] })
evolve: read both -> write new -> backfill -> drop old
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [MongoDB Manual: Schema validation](https://www.mongodb.com/docs/manual/core/schema-validation/)
- [MongoDB Manual: $jsonSchema](https://www.mongodb.com/docs/manual/reference/operator/query/jsonSchema/)
- [MongoDB Manual: Specify validation level](https://www.mongodb.com/docs/manual/core/schema-validation/specify-validation-level/)
- [MongoDB Manual: Updates with aggregation pipeline](https://www.mongodb.com/docs/manual/tutorial/update-documents-with-aggregation-pipeline/)
