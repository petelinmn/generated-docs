---
title: "Queries and mutations: advanced"
lang: en
track: graphql
kind: module
doc: advanced
slug: 03-queries-and-mutations
part: 1
tags: [graphql, mutation, variables, fragments, errors]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Queries and mutations: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Mutation order

Top-level fields of one mutation execute in turn, but it is no transaction: a failure of the second does not undo the first.

## Idempotency

For retries after a lost connection the client passes a key: `placeOrder(input: { …, idempotencyKey: "…" })`, the server remembers the result.

## Query directives

`@include(if: $full)`, `@skip(if: $short)`.

## Error codes

A machine-readable code goes into `extensions.code`.

## Common mistakes

- ❌ Changing data in a `query` resolver: clients and tools may repeat and cache queries.

## Related materials

- [SQL](../../../sql/overview.en.md), [microservices](../../../microservices/overview.en.md)

## Sources

- [Spec: Normal and Serial Execution](https://spec.graphql.org/September2025/#sec-Normal-and-Serial-Execution)
- [graphql-js: mutations](https://www.graphql-js.org/docs/mutations-and-input-types/)
