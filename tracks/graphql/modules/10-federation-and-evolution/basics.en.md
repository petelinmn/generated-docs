---
title: "Federation and evolution: basics"
lang: en
track: graphql
kind: module
doc: basics
slug: 10-federation-and-evolution
part: 3
tags: [graphql, federation, schema-evolution, deprecation, breaking-changes]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Federation and evolution: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 02](../02-schema-and-types/overview.en.md) · **Time:** ~3 h

## What this module is about

An old Tea Shop mobile app has been on buyers' phones for a year and reads `Product.name`. Someone wants to rename the field. And the catalogue and reviews are built by two teams needing a common API.

By the end you can tell safe changes from breaking ones and understand the idea of federation.

## The model

A road can be widened without stopping traffic; a lane is removed only when nobody drives on it.

```mermaid
flowchart TB
  C["client"] --> R["router: one schema"]
  R --> P["catalogue service: Product.name"]
  R --> V["review service: Product.reviews"]
```

## Key concepts

**A breaking change** makes an existing valid query stop working or change meaning.

**Deprecation** marks a field as about to be removed.

**A subgraph** is one service's schema; **the supergraph** is the composed one.

**An entity** is a type with a key whose fields come from different services.

**A router** plans execution across services.

## Setup

Node.js and the `graphql` package are needed:

```bash
npm init -y
npm install graphql@17
```

## Finding breaking changes

```js
import { buildSchema, findSchemaChanges, findBreakingChanges, findDangerousChanges } from 'graphql';

const before = buildSchema(`
  type Product { id: ID! name: String! price: Float! }
  enum Status { NEW PAID }
  type Query { product(id: ID!): Product status: Status }
`);

const after = buildSchema(`
  type Product { id: ID! title: String! name: String! @deprecated(reason: "Use title") price: Float }
  enum Status { NEW PAID REFUNDED }
  type Query { product(id: ID!, locale: String!): Product status: Status }
`);

for (const c of findBreakingChanges(before, after)) console.log('BREAKING ', c.type, '-', c.description);
for (const c of findDangerousChanges(before, after)) console.log('DANGEROUS', c.type, '-', c.description);
```

```text
BREAKING  FIELD_CHANGED_KIND - Field Product.price changed type from Float! to Float.
BREAKING  REQUIRED_ARG_ADDED - A required argument Query.product(locale:) was added.
DANGEROUS VALUE_ADDED_TO_ENUM - Enum value Status.REFUNDED was added.
```

Reading it:

- `price: Float!` became `Float`: a client counting on a value may get `null`.
- The required argument `locale` broke all old `product(id:)` queries.
- The new value `REFUNDED` is called dangerous: queries work but a client may not know the status.
- The added field `title` and the `@deprecated` mark on `name` are not listed: they are safe.

## Renaming without breaking

1. Add `title`, deprecate `name`.
2. Move your own clients.
3. Wait until metrics show nobody asks for `name`.
4. Remove it.

Step three needs field usage tracking: without it removal is guessing.

## When to use it

| Design | When |
|---|---|
| one schema in one service | one or two teams |
| modules inside a service | a growing schema without network borders |
| federation | several teams with independent releases |
| a BFF with its own schema | one client, special needs |

Federation adds a router, network calls and schema coordination: the price of team independence.

## Try it yourself

<details>
<summary>Make <code>locale</code> optional: <code>locale: String</code>.</summary>

The breaking change disappears and a dangerous one about a new optional argument appears.

</details>

<details>
<summary>Remove the field <code>name</code> from the new schema.</summary>

A breaking change about a removed field appears.

</details>

<details>
<summary>Compare the schemas in reverse order.</summary>

A different list: removing <code>title</code> and the enum value becomes breaking.

</details>

## Beginner mistakes

- ❌ Versions like `/graphql/v2` at the first difficulty.
- ❌ Removing deprecated fields without metrics.
- ❌ Shared types nobody owns.
- ❌ No compatibility check in CI.

## Summary

- A schema grows rather than being versioned.
- A program finds breaking changes.
- Federation is about teams, not speed.

**Next:** this is the last module of the track; federation details are in [advanced theory](advanced.en.md).

## Related materials

- [Microservices](../../../microservices/overview.en.md)

## Sources

- [Learn: Schema design](https://graphql.org/learn/schema-design/)
- [graphql-js: findBreakingChanges](https://www.graphql-js.org/api-v16/utilities/)
- [Apollo Federation](https://www.apollographql.com/docs/graphos/schema-design/federated-schemas/federation)
