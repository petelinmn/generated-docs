---
title: "Resolvers"
lang: en
track: graphql
kind: module
doc: overview
slug: 04-resolvers
part: 1
levels: [1, 2, 3, 4]
tags: [graphql, resolvers, execution, context, partial-errors]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Resolvers

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The server walks a query as a tree and calls a resolver for every field. A failure of one field does not cancel the others.

## Key ideas

- A resolver receives the parent, arguments, context and field info.
- A field without a resolver takes the property of the same name.
- Asynchronous sibling fields run concurrently.
- A context is created per request.

## Minimal example

```js
resolve: (parent, args, context) => context.db.reviews(parent.id)
```

## When you need it

- ✅ Implementing any GraphQL server.
- ❌ Business logic right inside resolvers: it belongs in a separate layer.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | the execution tree, resolver arguments, context, asynchrony, partial errors |
| [2. Advanced](advanced.en.md) | layers, error masking, tests |
| [3. Expert](expert.en.md) | the execution algorithm, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn graphql 04-resolvers level 5` |
| 6. Tests | not generated yet — `/learn graphql 04-resolvers level 6` |

## Related materials

- Before: [03](../03-queries-and-mutations/overview.en.md)
- Next: [05 · N+1 and DataLoader](../05-n-plus-one-and-dataloader/overview.en.md)
- [JavaScript](../../../javascript/overview.en.md)
