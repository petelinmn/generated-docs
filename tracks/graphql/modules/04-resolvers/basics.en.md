---
title: "Resolvers: basics"
lang: en
track: graphql
kind: module
doc: basics
slug: 04-resolvers
part: 1
tags: [graphql, resolvers, execution, context, partial-errors]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Resolvers: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 03](../03-queries-and-mutations/overview.en.md), `async`/`await` · **Time:** ~4 h

## What this module is about

A Tea Shop product page shows a name, a price in the buyer's currency and reviews from a separate service. The review service sometimes fails, and the whole page must not vanish because of it.

By the end you understand when and in which order server functions are called and what happens on an error.

## The model

Errands down a chain: a manager gets a list of products and hands out tasks per product. The next task is given only once its subject is known, and independent tasks go at the same time.

```mermaid
flowchart TB
  Q["Query.products"] --> P1["Product 1"]
  Q --> P2["Product 2"]
  P1 --> L1["label"]
  P1 --> R1["reviews"]
  P2 --> L2["label"]
  P2 --> R2["reviews"]
  R1 --> T1["Review.text"]
```

## Key concepts

**A resolver** is a function `(parent, args, context, info)`.

**parent** is the value obtained by the resolver one level up.

**context** is an object shared by a request: user, connections, loaders.

**info** is information about the field and query.

**The default resolver** takes `parent[field name]`.

**A partial response** is `data` with `null` at the failed place and an entry in `errors`.

## Setup

Node.js and the `graphql` package are needed:

```bash
npm init -y
npm install graphql@17
```

## A schema in code and the call order

So far the schema was written as text. Here it is assembled from objects, so a resolver sits right next to its field.

```js
import { GraphQLSchema, GraphQLObjectType, GraphQLString, GraphQLList, GraphQLError, graphql } from 'graphql';

const log = [];

const Review = new GraphQLObjectType({
  name: 'Review',
  fields: { text: { type: GraphQLString } },
});

const Product = new GraphQLObjectType({
  name: 'Product',
  fields: {
    name: { type: GraphQLString },
    label: {
      type: GraphQLString,
      resolve: (product, args, context) => {
        log.push(`label(${product.name})`);
        return `${product.name} [${context.currency}]`;
      },
    },
    reviews: {
      type: new GraphQLList(Review),
      resolve: async product => {
        log.push(`reviews(${product.name}) start`);
        await new Promise(done => setImmediate(done));
        log.push(`reviews(${product.name}) end`);
        if (product.name === 'Black tea') {
          throw new GraphQLError('review service is down', { extensions: { code: 'UNAVAILABLE' } });
        }
        return [{ text: 'fresh' }];
      },
    },
  },
});

const schema = new GraphQLSchema({
  query: new GraphQLObjectType({
    name: 'Query',
    fields: {
      products: {
        type: new GraphQLList(Product),
        resolve: () => {
          log.push('products');
          return [{ name: 'Green tea' }, { name: 'Black tea' }];
        },
      },
    },
  }),
});

const result = await graphql({
  schema,
  source: '{ products { label reviews { text } } }',
  contextValue: { currency: 'EUR' },
});

console.log(JSON.stringify(result, null, 2));
console.log(log.join('\n'));
```

```text
{
  "errors": [
    {
      "message": "review service is down",
      "locations": [
        {
          "line": 1,
          "column": 20
        }
      ],
      "path": [
        "products",
        1,
        "reviews"
      ],
      "extensions": {
        "code": "UNAVAILABLE"
      }
    }
  ],
  "data": {
    "products": [
      {
        "label": "Green tea [EUR]",
        "reviews": [
          {
            "text": "fresh"
          }
        ]
      },
      {
        "label": "Black tea [EUR]",
        "reviews": null
      }
    ]
  }
}
products
label(Green tea)
reviews(Green tea) start
label(Black tea)
reviews(Black tea) start
reviews(Green tea) end
reviews(Black tea) end
```

### The response

- `label` took the currency from `context`, not from an argument: it is the same for the whole request.
- The reviews of the black tea did not load. Instead of the whole page one field vanished: `reviews: null`. The name and the green tea reviews are in place.
- `errors` holds a message, the path `["products", 1, "reviews"]` and a custom code in `extensions`. By the path a client knows which screen block to show as failed.

### The call log

1. First `products`: until the list exists there is nothing to call item resolvers on.
2. Then `label` and `reviews` are started for each product in order.
3. Both `start` lines appeared before any `end`: the server did not wait for the first product's reviews before starting the second. Asynchronous siblings run concurrently.

Two concurrent loads are handy here, but with a hundred products it is a hundred concurrent database queries — the subject of the [next module](../05-n-plus-one-and-dataloader/overview.en.md).

### Behind the scenes

`Review.text` and `Product.name` have no resolvers: the library takes the property of the same name. So resolvers are written only where a value must be computed or fetched.

## When to use it

| Where to put logic | What lives there |
|---|---|
| resolver | argument handling, calling a service |
| service | rules and permission checks |
| repository | database access |

Two ways to define a schema: **schema-first** (SDL text, resolvers apart) shows the whole contract; **code-first** (objects or classes) keeps types and code from drifting.

## Try it yourself

<details>
<summary>Do not request <code>reviews</code>.</summary>

The reviews resolver is not called: only what is asked runs.

</details>

<details>
<summary>Declare <code>reviews</code> as non-null.</summary>

The error nulls the list item: the black tea vanishes entirely.

</details>

<details>
<summary>Throw a plain <code>Error</code> instead of <code>GraphQLError</code>.</summary>

The message reaches the response but without <code>extensions.code</code>.

</details>

## Beginner mistakes

- ❌ One context or cache for all requests.
- ❌ Sending database exception texts to clients.
- ❌ Checking rights only in `Query`, not where data is taken.
- ❌ Relying on the order of sibling fields.

## Summary

- Execution walks a tree.
- A context lives one request.
- Nullable fields contain errors.

**Next:** why a hundred products give a hundred queries — [module 05](../05-n-plus-one-and-dataloader/overview.en.md).

## Related materials

- [ASP.NET Core](../../../aspnet-core/overview.en.md)

## Sources

- [Learn: Execution](https://graphql.org/learn/execution/)
- [graphql-js: resolvers](https://www.graphql-js.org/docs/resolver-anatomy/)
