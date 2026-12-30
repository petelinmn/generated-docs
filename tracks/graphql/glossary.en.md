---
title: "Glossary: GraphQL"
lang: en
track: graphql
kind: track
doc: glossary
slug: graphql
tags: [graphql, glossary]
versions: "graphql-js 17"
status: draft
updated: 2026-12-30
---

# Glossary: GraphQL

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of concepts. On the site these words are lightly highlighted, a click opens the explanation. The highlighting can be switched off with the "Hints" toggle in the site header.

## GraphQL schema

<!-- match: schema -->

A typed description of what can be asked and changed through an API. [More](modules/01-graphql-basics/basics.en.md)

## Introspection

<!-- match: introspection -->

Querying the schema itself with GraphQL. [More](modules/01-graphql-basics/basics.en.md)

## Interface

<!-- match: ~interface -->

A set of fields that implementing types must have. [More](modules/02-schema-and-types/basics.en.md)

## Union

<!-- match: ~union -->

A "one of the listed" type with no shared fields. [More](modules/02-schema-and-types/basics.en.md)

## Mutation

<!-- match: mutation, mutations -->

A GraphQL operation that changes data. [More](modules/03-queries-and-mutations/basics.en.md)

## Fragment

<!-- match: fragment, fragments -->

A named set of fields substituted into a query. [More](modules/03-queries-and-mutations/basics.en.md)

## Resolver

<!-- match: resolver, resolvers -->

A server function that obtains a field value. [More](modules/04-resolvers/basics.en.md)

## N+1

<!-- match: =N+1 -->

One query for a list and one more for every item. [More](modules/05-n-plus-one-and-dataloader/basics.en.md)

## DataLoader

<!-- match: =DataLoader -->

A library batching loads by key and caching them for one request. [More](modules/05-n-plus-one-and-dataloader/basics.en.md)

## Cursor

<!-- match: cursor, cursors -->

An opaque mark of a position in a list. [More](modules/06-pagination-and-schema-design/basics.en.md)

## Persisted query

<!-- match: persisted query, persisted queries -->

A query the server knows by its hash. [More](modules/09-caching-and-performance/basics.en.md)

## Federation

<!-- match: federation -->

Composing one schema from the schemas of several services. [More](modules/10-federation-and-evolution/basics.en.md)
