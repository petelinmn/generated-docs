---
title: "Schema and types: basics"
lang: en
track: graphql
kind: module
doc: basics
slug: 02-schema-and-types
part: 1
tags: [graphql, schema, types, nullability, union, interface]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Schema and types: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-graphql-basics/overview.en.md) · **Time:** ~3 h

## What this module is about

The Tea Shop sells not only tea but cups too. Tea has weight and origin, a cup has volume, and search must find both.

By the end you can describe such data with types and understand what happens if a promised value is missing.

## The model

A form with required and optional boxes. An empty optional box is fine; an empty required one spoils the whole form, and if the form was a required attachment, the whole folder.

```mermaid
flowchart TB
  I["interface Item: id, name"] --> T["type Tea: grams, origin"]
  I --> C["type Cup: volumeMl"]
  U["union SearchResult"] -.-> T
  U -.-> C
```

## Key concepts

**A scalar** is an indivisible value: `Int`, `Float`, `String`, `Boolean`, `ID`.

**An enum** is a value from a list.

**An object type** is a set of fields.

**An interface** is a set of fields that implementing types must have.

**A union** is "one of the types", with no shared fields.

**A type fragment** `... on Tea` selects fields only for that type.

**Nullability** is whether a value may be `null`.

## Setup

Node.js and the `graphql` package, the reference implementation in JavaScript, are needed:

```bash
npm init -y
npm install graphql@17
```

## All kinds of types in one schema

```js
import { buildSchema, graphql, printSchema } from 'graphql';

const schema = buildSchema(`
  enum Unit { GRAM PIECE }

  interface Item { id: ID! name: String! }

  type Tea implements Item { id: ID! name: String! origin: String grams: Int! unit: Unit! }
  type Cup implements Item { id: ID! name: String! volumeMl: Int! }

  union SearchResult = Tea | Cup

  type Query {
    items: [Item!]!
    search(text: String!): [SearchResult!]!
    broken: [String!]!
    partly: [String]!
  }
`);

const data = [
  { __typename: 'Tea', id: '1', name: 'Sencha', grams: 100, unit: 'GRAM' },
  { __typename: 'Cup', id: '2', name: 'Sencha cup', volumeMl: 200 },
];

const rootValue = {
  items: () => data,
  search: ({ text }) => data.filter(d => d.name.includes(text)),
  broken: () => ['a', null],
  partly: () => ['a', null],
};

async function run(source) {
  console.log(JSON.stringify(await graphql({ schema, source, rootValue }), null, 2));
}

await run(`{
  items { __typename name ... on Tea { grams unit origin } ... on Cup { volumeMl } }
}`);
await run(`{ search(text: "cup") { ... on Cup { name } ... on Tea { name } } }`);
await run(`{ partly }`);
await run(`{ broken }`);
```

```text
{
  "data": {
    "items": [
      {
        "__typename": "Tea",
        "name": "Sencha",
        "grams": 100,
        "unit": "GRAM",
        "origin": null
      },
      {
        "__typename": "Cup",
        "name": "Sencha cup",
        "volumeMl": 200
      }
    ]
  }
}
{
  "data": {
    "search": [
      {
        "name": "Sencha cup"
      }
    ]
  }
}
{
  "data": {
    "partly": [
      "a",
      null
    ]
  }
}
{
  "errors": [
    {
      "message": "Cannot return null for non-nullable field Query.broken.",
      "locations": [
        {
          "line": 1,
          "column": 3
        }
      ],
      "path": [
        "broken",
        1
      ]
    }
  ],
  "data": null
}
```

### Interface and union

`items` returns `Item`, so `name` can be selected at once and type-specific fields only inside `... on`. `__typename` tells the client which object arrived. The server learns the type from the `__typename` property in the data.

A `union` has no shared fields, so even `name` in the second query is selected in every branch.

### Lists and null

The exclamation mark stands in two places and means different things:

| Notation | The list may be `null` | An item may be `null` |
|---|---|---|
| `[String]` | yes | yes |
| `[String]!` | no | yes |
| `[String!]` | yes | no |
| `[String!]!` | no | no |

The field `partly: [String]!` returned `["a", null]` without errors. The field `broken: [String!]!` got the same data and answered with an error, and instead of the list there is `"data": null`.

### Why everything vanished

A `null` where forbidden cannot stay in place. GraphQL replaces with `null` the nearest ancestor that allows it: item → list → field. In the example all are required, so the `null` reached the root. The error path `["broken", 1]` names the guilty item.

Hence a design rule: `!` is a promise, and breaking it costs the client the neighbouring data too. Fields depending on another service or on access rights are usually left nullable.

## When to use it

| Task | Means |
|---|---|
| a fixed set of values | `enum` |
| different types with shared fields | `interface` |
| different types with nothing shared | `union` |
| a value of a special format (date, money) | a custom scalar |
| arbitrary JSON | avoid: validation and field selection are lost |

## Try it yourself

<details>
<summary>Remove <code>... on Cup</code> from the first query.</summary>

The cup arrives with only <code>__typename</code> and <code>name</code>.

</details>

<details>
<summary>Select <code>name</code> directly in <code>search</code>, without <code>... on</code>.</summary>

A validation error: a union has no fields except <code>__typename</code>.

</details>

<details>
<summary>Change the type of <code>broken</code> to <code>[String!]</code>.</summary>

The <code>null</code> stops at the list: <code>data.broken</code> becomes <code>null</code>, other fields survive.

</details>

## Beginner mistakes

- ❌ `!` on everything.
- ❌ A string instead of an `enum`.
- ❌ One type with a pile of optional fields "for all cases".
- ❌ The same type for input and output: input types are separate (`input`).

## Summary

- Types are a contract.
- `!` governs errors too.
- Interface or union depends on shared fields.

**Next:** how to pass arguments and change data — [module 03](../03-queries-and-mutations/overview.en.md).

## Related materials

- [TypeScript](../../../typescript/overview.en.md), [gRPC and Protobuf](../../../grpc-and-protobuf/overview.en.md)

## Sources

- [Learn: Schema and types](https://graphql.org/learn/schema/)
- [Spec: Handling Execution Errors](https://spec.graphql.org/September2025/#sec-Handling-Execution-Errors)
