---
title: "Queries and mutations: basics"
lang: en
track: graphql
kind: module
doc: basics
slug: 03-queries-and-mutations
part: 1
tags: [graphql, mutation, variables, fragments, errors]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Queries and mutations: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 02](../02-schema-and-types/overview.en.md) · **Time:** ~3 h

## What this module is about

A Tea Shop customer places an order. The item and quantity must be passed, the created order returned, and with a quantity of 0 the wrong field explained so the app can highlight it.

By the end you can write such operations and tell the two kinds of errors apart.

## The model

An order form. Variables are blank boxes with a stated format; a fragment is a frequently used set of boxes; a mutation response is a receipt: either an order or a list of remarks.

```mermaid
flowchart TB
  M["mutation placeOrder"] --> V{"input valid for the schema?"}
  V -->|no| E["errors, nothing runs"]
  V -->|yes| B{"business rules ok?"}
  B -->|no| U["userErrors in data"]
  B -->|yes| O["order in data"]
```

## Key concepts

**An argument** is a field parameter: `order(id: "1")`.

**A variable** is `$input`, its value passed separately.

**A fragment** is a named set of fields.

**An alias** is another name for a field in the response: `first: order(…)`.

**An input type** is the type of an object argument.

**A payload** is a mutation's response type.

**userErrors** are expected failures described by schema fields.

## Setup

Node.js and the `graphql` package, the reference implementation in JavaScript, are needed:

```bash
npm init -y
npm install graphql@17
```

## An order: success and two refusals

```js
import { buildSchema, graphql } from 'graphql';

const schema = buildSchema(`
  type Order { id: ID! item: String! quantity: Int! }

  input OrderInput { item: String! quantity: Int! = 1 }

  type OrderPayload { order: Order userErrors: [UserError!]! }
  type UserError { field: String! message: String! }

  type Query { order(id: ID!): Order }
  type Mutation { placeOrder(input: OrderInput!): OrderPayload! }
`);

const orders = new Map();
const rootValue = {
  order: ({ id }) => orders.get(id),
  placeOrder: ({ input }) => {
    if (input.quantity < 1) {
      return { order: null, userErrors: [{ field: 'quantity', message: 'must be positive' }] };
    }
    const order = { id: String(orders.size + 1), ...input };
    orders.set(order.id, order);
    return { order, userErrors: [] };
  },
};

async function run(source, variableValues) {
  console.log(JSON.stringify(await graphql({ schema, source, rootValue, variableValues }), null, 2));
}

const place = `
  mutation Place($input: OrderInput!) {
    placeOrder(input: $input) { order { ...OrderFields } userErrors { field message } }
  }
  fragment OrderFields on Order { id item quantity }
`;

await run(place, { input: { item: 'Sencha' } });
await run(place, { input: { item: 'Sencha', quantity: 0 } });
await run(place, { input: { quantity: 2 } });
await run('{ first: order(id: "1") { item } second: order(id: "2") { item } }');
```

```text
{
  "data": {
    "placeOrder": {
      "order": {
        "id": "1",
        "item": "Sencha",
        "quantity": 1
      },
      "userErrors": []
    }
  }
}
{
  "data": {
    "placeOrder": {
      "order": null,
      "userErrors": [
        {
          "field": "quantity",
          "message": "must be positive"
        }
      ]
    }
  }
}
{
  "errors": [
    {
      "message": "Variable \"$input\" has invalid value: Expected value of type \"OrderInput\" to include required field \"item\", found: { quantity: 2 }.",
      "locations": [
        {
          "line": 2,
          "column": 18
        }
      ]
    }
  ]
}
{
  "data": {
    "first": {
      "item": "Sencha"
    },
    "second": null
  }
}
```

Reading the calls in order:

1. Only `item` is passed. `quantity` took its default of 1 from the schema.
2. `quantity: 0` matches the type `Int!`, so the mutation ran and returned the refusal itself: `order: null` and `userErrors`. These are ordinary data: the client selects the fields and gets them.
3. Without `item` the variable does not match the type. The error is in `errors`, the resolver was not called.
4. The aliases `first` and `second` allow asking one field twice. There is no order 2 because the second mutation created nothing.

The fragment `OrderFields` is declared in the same document and substituted where `...OrderFields` stands.

## Which error goes where

| Case | Where | Example |
|---|---|---|
| the query does not match the schema | `errors` | a required field is missing |
| an expected refusal by rules | a payload field | the item is out of stock |
| a server or source failure | `errors` | the database is down |

Expected refusals are part of the interface: they are visible in the schema, types are generated for them and a client parses no message texts.

## When to use it

| Technique | When |
|---|---|
| variables | always when a value comes from outside |
| fragments | one field set needed in several places or a component |
| aliases | one field with different arguments |
| `userErrors` or a result union | refusals the client handles |

An alternative to `userErrors` is `union PlaceOrderResult = Order | OutOfStock`: stricter but wordier.

## Try it yourself

<details>
<summary>Pass <code>quantity: "2"</code> as a string.</summary>

An error: a string is not converted to <code>Int</code>.

</details>

<details>
<summary>Remove the aliases in the last query.</summary>

A validation error: two <code>order</code> fields with different arguments cannot be merged.

</details>

<details>
<summary>Send the first mutation twice.</summary>

Two orders appear: mutations are not idempotent by themselves.

</details>

## Beginner mistakes

- ❌ A mutation named `updateData`.
- ❌ Returning `Boolean` from a mutation.
- ❌ Business refusals only as a string in `errors`.
- ❌ Ten arguments instead of one `input`.

## Summary

- Values go in variables.
- A mutation returns an object and `userErrors`.
- The schema checks types, code checks rules.

**Next:** how the server executes all this — [module 04](../04-resolvers/overview.en.md).

## Related materials

- [ASP.NET Core](../../../aspnet-core/overview.en.md)

## Sources

- [Learn: Mutations](https://graphql.org/learn/mutations/)
- [Spec: Variables](https://spec.graphql.org/September2025/#sec-Language.Variables)
