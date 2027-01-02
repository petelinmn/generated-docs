---
title: "The document model"
lang: en
track: mongodb
kind: module
doc: overview
slug: 01-document-model
part: 1
levels: [1, 2, 3, 4]
tags: [mongodb, document-model, bson, nosql]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# The document model

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

MongoDB stores **documents** — nested structures in the **BSON** format — in **collections**. A schema is not required: documents of one collection may differ. What would take several tables in the relational model is often kept as one document.

## Key ideas

- A document is an aggregate
- The schema is flexible but not absent
- Types matter
- `_id` is always unique
- At most 16 MiB

## Minimal example

```javascript
db.products.insertOne({
  _id: 1,
  name: "Laptop",
  price: NumberDecimal("999.90"),
  tags: ["computer", "office"],
  spec: { ramGb: 16, ssdGb: 512 },
  added: ISODate("2026-01-15")
});
db.products.findOne({ _id: 1 })
```

```text
{
  _id: 1,
  name: 'Laptop',
  price: Decimal128('999.90'),
  tags: [ 'computer', 'office' ],
  spec: { ramGb: 16, ssdGb: 512 },
  added: ISODate('2026-01-15T00:00:00.000Z')
}
```

## When you need this

- **Fits:** nested aggregates, flexible attributes.
- **Does not fit:** many relations and ad hoc reports with joins.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | documents and the correspondence of notions |
| [2. Advanced](advanced.en.md) | types, ObjectId, limits |
| [3. Expert](expert.en.md) | BSON and schema |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [Next module: CRUD](../02-crud/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)
- [OpenSearch](../../../opensearch/overview.en.md)
- [Track glossary](../../glossary.en.md)
