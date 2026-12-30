---
title: "Queries and mutations"
lang: en
track: graphql
kind: module
doc: overview
slug: 03-queries-and-mutations
part: 1
levels: [1, 2, 3, 4]
tags: [graphql, mutation, variables, fragments, errors]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Queries and mutations

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Arguments and variables parameterise queries, mutations change data, and expected failures are described in the schema.

## Key ideas

- Variables are declared with types.
- Fragments remove repetition.
- Mutations return a payload.
- User errors are data, failures are `errors`.

## Minimal example

```graphql
mutation Place($input: OrderInput!) {
  placeOrder(input: $input) {
    order { id }
    userErrors { field message }
  }
}
```

## When you need it

- ✅ Any data change through GraphQL.
- ❌ Changing data in a `query`.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | arguments, variables, fragments, aliases, mutations, two kinds of errors |
| [2. Advanced](advanced.en.md) | operations, directives |
| [3. Expert](expert.en.md) | idempotency, mutation order, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn graphql 03-queries-and-mutations level 5` |
| 6. Tests | not generated yet — `/learn graphql 03-queries-and-mutations level 6` |

## Related materials

- Before: [02](../02-schema-and-types/overview.en.md)
- Next: [04 · Resolvers](../04-resolvers/overview.en.md)
