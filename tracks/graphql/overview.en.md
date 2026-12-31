---
title: "GraphQL"
lang: en
track: graphql
kind: track
doc: overview
slug: graphql
tags: [graphql, api, schema, resolvers]
versions: "graphql-js 17, Node.js 24"
default_level: 4
status: draft
updated: 2026-12-30
---

# GraphQL

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

GraphQL is a query language for APIs and a way to describe them with a typed schema: the client lists the fields it needs. The track covers designing a schema, implementing a server and avoiding an avalanche of database queries.

## How to read the track

Read the modules in order: in each `basics` first, then `advanced`, `expert`, the quiz and exercises as wished. The through example is the Tea Shop online store. Before starting you need Node.js and the `graphql` package (`npm install graphql@17`); module 05 also needs `dataloader`. Unfamiliar terms are explained in the [track glossary](glossary.en.md).

## Environment

| What | Tool |
|---|---|
| Language and runtime | Node.js or the .NET SDK |
| Tools | Apollo Server or GraphQL Yoga; Hot Chocolate for .NET |
| Tests | the language's standard runner (from level 6) |
| Module code | levels 1–4 without `code/`; examples inside the documents |

## Roadmap

The default detail level of modules is **4** (theory and self-check, no `code/`), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · GraphQL basics](modules/01-graphql-basics/overview.en.md) — why, request and response, comparison with REST
- [02 · Schema and types](modules/02-schema-and-types/overview.en.md) — objects, scalars, lists and null, interfaces, unions
- [03 · Queries and mutations](modules/03-queries-and-mutations/overview.en.md) — arguments, variables, fragments, errors
- [04 · Resolvers](modules/04-resolvers/overview.en.md) — query execution, context, data sources

### Part 2. Advanced topics

- [05 · N+1 and DataLoader](modules/05-n-plus-one-and-dataloader/overview.en.md) — batching and per-request caching
- [06 · Pagination and schema design](modules/06-pagination-and-schema-design/overview.en.md) — cursors, connections, mutation payloads
- [07 · Access and security](modules/07-auth-and-security/overview.en.md) — field-level authorization, depth and cost limits
- [08 · Subscriptions](modules/08-subscriptions/overview.en.md) — real-time updates and their cost

### Part 3. Expert topics

- [09 · Caching and performance](modules/09-caching-and-performance/overview.en.md) — persisted queries, client and HTTP caching
- [10 · Federation and evolution](modules/10-federation-and-evolution/overview.en.md) — several services, deprecation, schema change checks

## Related tracks

- [gRPC and Protocol Buffers](../grpc-and-protobuf/overview.en.md) — another contract-based approach
- [ASP.NET Core](../aspnet-core/overview.en.md) — a server on .NET
- [JavaScript](../javascript/overview.en.md) — clients and servers
- [REST API](../rest/overview.en.md)
- Comparing styles: [REST API · Design review and alternatives](../rest/modules/14-design-review/overview.en.md)

## Sources

- [Learn GraphQL](https://graphql.org/learn/)
- [GraphQL specification](https://spec.graphql.org/)
- [Hot Chocolate documentation](https://chillicream.com/docs/hotchocolate)
