---
title: "GraphQL basics: basics"
lang: en
track: graphql
kind: module
doc: basics
slug: 01-graphql-basics
part: 1
tags: [graphql, api, query, rest, http]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# GraphQL basics: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** JavaScript, HTTP and JSON · **Time:** ~3 h

## What this module is about

The Tea Shop mobile app needs a name and a price on a product card, while the website also needs a description, stock and reviews. With an ordinary REST API one has to choose: give everyone everything, create a separate address per screen or make several requests in a row.

GraphQL solves it differently: the server describes once what it has and the client says in every request what it needs. By the end you can write a simple schema, run a query locally and over HTTP and read a response with errors.

## The model

A menu and an order. The schema is the menu: what exists at all and what it consists of. A query is the order: the chosen items. The kitchen (the server) brings exactly what was ordered, and a dish not on the menu is rejected at once, before the kitchen.

```mermaid
sequenceDiagram
  participant C as client
  participant S as GraphQL server
  participant D as data
  C->>S: query: the fields it wants
  S->>S: parse and validate against the schema
  S->>D: resolve the fields
  S-->>C: data with the same shape, plus errors
```

## Key concepts

**A schema** describes the types and what can be asked and changed.

**A type** is a named set of fields, for example `Product`.

**A field** is what a query selects: `name`, `price`.

**A query** is a read operation; **a mutation** is a change operation.

**A resolver** is a server function that obtains a field value.

**The reference implementation** is the graphql-js library that follows the specification.

A `!` after a type means "never `null`", and `[Product!]!` is a field that is never null holding a list without nulls.

## Setup

Node.js and the `graphql` package, the reference implementation in JavaScript, are needed:

```bash
npm init -y
npm install graphql@17
```

The schema and data shared by the module's examples are the file `shop.mjs`:

```js
import { buildSchema } from 'graphql';

export const schema = buildSchema(`
  type Query {
    product(id: ID!): Product
    products: [Product!]!
  }

  type Product {
    id: ID!
    name: String!
    price: Float!
    stock: Int
  }
`);

const products = [
  { id: '1', name: 'Green tea', price: 4.5, stock: 12 },
  { id: '2', name: 'Black tea', price: 3.9, stock: 0 },
];

export const root = {
  product: ({ id }) => products.find(p => p.id === id),
  products: () => products,
};
```

The schema is written in SDL (Schema Definition Language). The `root` object holds top-level functions, one per field of the `Query` type. The fields `name` and `price` need no resolvers: by default the object property of the same name is taken.

## The first queries

The file `first.mjs`, run with `node first.mjs`:

```js
import { graphql } from 'graphql';
import { schema, root } from './shop.mjs';

async function run(source) {
  const result = await graphql({ schema, source, rootValue: root });
  console.log(JSON.stringify(result, null, 2));
}

await run('{ product(id: "1") { name price } }');
await run('{ products { name } }');
await run('{ product(id: "1") { title } }');
await run('{ product(id: "9") { name } }');
```

Output:

```text
{
  "data": {
    "product": {
      "name": "Green tea",
      "price": 4.5
    }
  }
}
{
  "data": {
    "products": [
      {
        "name": "Green tea"
      },
      {
        "name": "Black tea"
      }
    ]
  }
}
{
  "errors": [
    {
      "message": "Cannot query field \"title\" on type \"Product\".",
      "locations": [
        {
          "line": 1,
          "column": 22
        }
      ]
    }
  ]
}
{
  "data": {
    "product": null
  }
}
```

Reading it:

1. The response repeats the shape of the query: `name` and `price` were asked and exactly they came, without `stock`.
2. The `products` list returned objects with one field because one was asked.
3. There is no field `title` in the schema. The query is rejected **before execution**: the response has `errors` and no `data` key at all. No resolver was called.
4. There is no product with `id: "9"` — not an error: the field `product` is declared without `!`, so `null` is a lawful answer.

The difference between the third and fourth case matters to a client: in one the query is wrong and repeating it is useless, in the other all is right and there is just no data.

## Over HTTP

In a real application the query travels over a network. Usually it is a `POST` to one address with JSON of `query` and `variables`. A minimal server on the Node.js standard library:

```js
import { createServer } from 'node:http';
import { graphql } from 'graphql';
import { schema, root } from './shop.mjs';

const server = createServer(async (request, response) => {
  let body = '';
  for await (const chunk of request) body += chunk;
  const { query, variables } = JSON.parse(body);
  const result = await graphql({ schema, source: query, rootValue: root, variableValues: variables });
  response.writeHead(200, { 'content-type': 'application/json' });
  response.end(JSON.stringify(result));
});

await new Promise(done => server.listen(0, '127.0.0.1', done));
const url = `http://127.0.0.1:${server.address().port}/graphql`;

for (const query of ['query ($id: ID!) { product(id: $id) { name stock } }', '{ nope }']) {
  const reply = await fetch(url, {
    method: 'POST',
    headers: { 'content-type': 'application/json' },
    body: JSON.stringify({ query, variables: { id: '2' } }),
  });
  console.log(reply.status, await reply.text());
}

server.close();
```

```text
200 {"data":{"product":{"name":"Black tea","stock":0}}}
200 {"errors":[{"message":"Cannot query field \"nope\" on type \"Query\".","locations":[{"line":1,"column":3}]}]}
```

Both responses came with code 200 although the second query is wrong. A client cannot judge success by the HTTP code — it must look at `errors`. The value of `$id` is passed separately in `variables` rather than glued into the query text.

> ⚠️ Check: the draft GraphQL over HTTP specification and the `application/graphql-response+json` type prescribe 4xx codes in some cases; check a particular server's behaviour in its documentation.

Real projects use a server such as Apollo Server or GraphQL Yoga instead of such code: they add request handling, a web interface for experiments and error handling.

## When to use it

Fits: screens with different field sets; data linked into a graph (product → reviews → authors); several client teams needing one typed agreement.

Does not fit: a simple API of a few operations; transferring files and byte streams; cases resting on HTTP caching by address.

| Criterion | REST | GraphQL | [gRPC](../../../grpc-and-protobuf/overview.en.md) |
|---|---|---|---|
| response shape set by | server | client | server |
| schema | optional (OpenAPI) | required | required (`.proto`) |
| format | usually JSON | JSON | binary |
| HTTP cache by address | natural | needs techniques | none |
| from a browser | directly | directly | through a proxy |
| typical place | public APIs | APIs for applications | between services |

## Try it yourself

<details>
<summary>Add the field <code>stock</code> to the query.</summary>

It appears in the response; the server needs no change: the field is already in the schema.

</details>

<details>
<summary>Ask <code>{ product(id: "1") }</code> without nested fields.</summary>

A validation error: fields of an object type must be selected. There is no asterisk in GraphQL.

</details>

<details>
<summary>Remove the <code>name</code> property of a product.</summary>

The field is declared <code>String!</code>: an error arrives and the whole product becomes <code>null</code>.

</details>

## Beginner mistakes

- ❌ Taking code 200 for success.
- ❌ Gluing values into the query text.
- ❌ Putting `!` everywhere "for strictness".
- ❌ Copying REST one to one: a field per address.

## Summary

- The schema declares, the client chooses.
- A wrong query is rejected before execution.
- `data` and `errors` can come together.
- The transport is usually a `POST` with JSON.

**Next:** which types exist and what `null` does — [module 02](../02-schema-and-types/overview.en.md).

## Related materials

- [ASP.NET Core](../../../aspnet-core/overview.en.md), [JavaScript](../../../javascript/overview.en.md)

## Sources

- [Learn: Queries](https://graphql.org/learn/queries/)
- [Serving over HTTP](https://graphql.org/learn/serving-over-http/)
- [graphql-js](https://www.graphql-js.org/)
