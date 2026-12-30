---
title: "GraphQL basics: advanced"
lang: en
track: graphql
kind: module
doc: advanced
slug: 01-graphql-basics
part: 1
tags: [graphql, api, query, rest, http]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# GraphQL basics: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Introspection

The schema can be queried with GraphQL itself: the fields `__schema`, `__type`, `__typename`. Autocompletion and type generation are built on it.

```graphql
{ __type(name: "Product") { fields { name } } }
```

## The operation name

`query ProductCard { … }` helps in logs and metrics; with several operations in a document the name is given in `operationName`.

## HTTP codes and errors

Parse and validation errors are the client's fault; resolver errors are part of a response with data.

## Best practices

- Values only through variables.
- Name operations.

## Common mistakes

- ❌ Expecting an unknown field to come back as `null`.

## Related materials

- [Web platform](../../../web-platform/overview.en.md)

## Sources

- [Introspection](https://graphql.org/learn/introspection/)
- [GraphQL over HTTP (draft)](https://graphql.github.io/graphql-over-http/draft/)
