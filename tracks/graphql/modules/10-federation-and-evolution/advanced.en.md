---
title: "Federation and evolution: advanced"
lang: en
track: graphql
kind: module
doc: advanced
slug: 10-federation-and-evolution
part: 3
tags: [graphql, federation, schema-evolution, deprecation, breaking-changes]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Federation and evolution: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Federation entities

```graphql
# catalogue subgraph
type Product @key(fields: "id") { id: ID! name: String! }

# reviews subgraph
type Product @key(fields: "id") { id: ID! reviews: [Review!]! }
```

The router takes `id` and `name` from the catalogue, then asks the second service for `reviews` by key.

> ⚠️ Check: federation was not run here; directive syntax follows the Apollo Federation 2 documentation.

## Checks in CI

Compare the branch schema with the published one and with operations actually used.

## Common mistakes

- ❌ Chains of calls between subgraphs forming N+1 at network level.

## Related materials

- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [Federation directives](https://www.apollographql.com/docs/graphos/schema-design/federated-schemas/reference/directives)
- [GraphQL composite schemas working group](https://github.com/graphql/composite-schemas-spec)
