---
title: "Schema and types"
lang: en
track: graphql
kind: module
doc: overview
slug: 02-schema-and-types
part: 1
levels: [1, 2, 3, 4]
tags: [graphql, schema, types, nullability, union, interface]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Schema and types

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Schema types are the contract between server and client. `!`, interfaces and unions matter most.

## Key ideas

- Five built-in scalars plus custom ones.
- By default a field may be `null`.
- `null` in a required field propagates to the parent.
- An interface is shared fields, a union is alternatives.

## Minimal example

```graphql
interface Item { id: ID! name: String! }
type Tea implements Item { id: ID! name: String! grams: Int! }
```

## When you need it

- ✅ Designing any schema.
- ❌ A `JSON` type instead of describing fields.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | scalars, objects, enum, lists, null, interface, union |
| [2. Advanced](advanced.en.md) | input types, custom scalars, directives |
| [3. Expert](expert.en.md) | null propagation, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn graphql 02-schema-and-types level 5` |
| 6. Tests | not generated yet — `/learn graphql 02-schema-and-types level 6` |

## Related materials

- Before: [01](../01-graphql-basics/overview.en.md)
- Next: [03 · Queries and mutations](../03-queries-and-mutations/overview.en.md)
- [TypeScript](../../../typescript/overview.en.md)
