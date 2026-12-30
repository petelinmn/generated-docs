---
title: "Federation and evolution"
lang: en
track: graphql
kind: module
doc: overview
slug: 10-federation-and-evolution
part: 3
levels: [1, 2, 3, 4]
tags: [graphql, federation, schema-evolution, deprecation, breaking-changes]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Federation and evolution

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A schema evolves by addition and deprecation rather than versions. Federation assembles one schema from several services.

## Key ideas

- Adding is safe, removing and changing types is not.
- `@deprecated` warns in advance.
- Change checking goes into CI.
- A router splits a query between services.

## Minimal example

```js
findBreakingChanges(oldSchema, newSchema);
```

## When you need it

- ✅ A schema with several clients or teams.
- ❌ Federation for one team and one service.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | breaking changes, deprecation, schema checks |
| [2. Advanced](advanced.en.md) | federation, entities, the router |
| [3. Expert](expert.en.md) | schema ownership, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn graphql 10-federation-and-evolution level 5` |
| 6. Tests | not generated yet — `/learn graphql 10-federation-and-evolution level 6` |

## Related materials

- Before: [06](../06-pagination-and-schema-design/overview.en.md)
- [Microservices](../../../microservices/overview.en.md), [gRPC](../../../grpc-and-protobuf/overview.en.md), [CI/CD](../../../cicd/overview.en.md)
