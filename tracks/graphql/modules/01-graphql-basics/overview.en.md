---
title: "GraphQL basics"
lang: en
track: graphql
kind: module
doc: overview
slug: 01-graphql-basics
part: 1
levels: [1, 2, 3, 4]
tags: [graphql, api, query, rest, http]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# GraphQL basics

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

GraphQL is an API query language and a typed schema. The client lists the fields it needs and receives a response of the same shape.

## Key ideas

- One endpoint, the client sets the response shape.
- The schema describes everything that can be asked.
- A query is validated against the schema before execution.
- Errors arrive in the `errors` field, often next to data.

## Minimal example

```graphql
{
  product(id: "1") {
    name
    price
  }
}
```

## When you need it

- ✅ Several clients with different needs and linked data.
- ❌ Simple CRUD with one client, file delivery, heavy HTTP caching.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | query, schema, response, errors, HTTP, comparison with REST |
| [2. Advanced](advanced.en.md) | transport, tools, introspection |
| [3. Expert](expert.en.md) | execution, the specification, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn graphql 01-graphql-basics level 5` |
| 6. Tests | not generated yet — `/learn graphql 01-graphql-basics level 6` |

## Related materials

- Next: [02 · Schema and types](../02-schema-and-types/overview.en.md)
- [gRPC](../../../grpc-and-protobuf/overview.en.md), [ASP.NET Core](../../../aspnet-core/overview.en.md)
