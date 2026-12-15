---
title: "Schema design"
lang: en
track: sql
kind: module
doc: overview
slug: 13-schema-design
part: 3
levels: [1, 2, 3, 4]
tags: [schema-design, normalization, denormalization, surrogate-key, many-to-many, soft-delete, temporal-data, jsonb, multi-tenancy, foreign-key]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Schema design

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A good schema stores each fact in one place, expresses domain rules by constraints and allows growth. Normalization removes update anomalies, deliberate denormalization (a price snapshot) keeps history, composite foreign keys protect tenants, and partial indexes, ranges and `jsonb` solve typical tasks — soft deletion, versions over time, sparse attributes.

## Key ideas

- One fact in one place: duplication gives update anomalies.
- M:N is a junction table with a composite primary key.
- Historical facts (a price in an order) are copied, not referenced.
- A surrogate key + `UNIQUE` on the natural attribute.
- Soft deletion needs a partial unique index.
- `jsonb` is for sparse attributes, not the main structure.
- Constraints (composite FK, `EXCLUDE`, `CHECK`) move rules from code into the schema.

## Minimal example

```sql
INSERT INTO enrollments VALUES (1,10,2);
```

```text
ERROR:  duplicate key value violates unique constraint "enrollments_pkey"
DETAIL:  Key (student_id, course_id)=(1, 10) already exists.
```

## When to use and when not to

- ✅ The start of any project: entities, keys, relationships, constraints.
- ✅ Deliberate denormalization: snapshots, aggregates, reporting tables.
- ❌ "Universal" tables (EAV) for flexibility.
- ❌ A schema without foreign keys "for speed".

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | Anomalies, normalization, 1:N and M:N relationships, naming conventions |
| [2. Advanced](advanced.en.md) | keys, soft deletion, versions over time, `jsonb` |
| [3. Expert](expert.en.md) | hierarchies, lookup tables, tenants, antipatterns |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: transactions and isolation](../12-transactions-and-isolation/overview.en.md)
- [Next module: advanced queries](../14-advanced-queries/overview.en.md)
- [DDL and constraints](../06-ddl-and-constraints/overview.en.md)
- [Relational model and normal forms](../01-relational-model/overview.en.md)
- [Software design](../../../software-design/overview.en.md)
- [Entity Framework Core: modeling](../../../entity-framework-core/overview.en.md)
- [Track glossary](../../glossary.en.md)
