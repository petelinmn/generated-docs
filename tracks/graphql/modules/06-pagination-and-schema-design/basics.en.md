---
title: "Pagination and schema design: basics"
lang: en
track: graphql
kind: module
doc: basics
slug: 06-pagination-and-schema-design
part: 2
tags: [graphql, pagination, cursor, connections, schema-design]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Pagination and schema design: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 04](../04-resolvers/overview.en.md) · **Time:** ~3 h

## What this module is about

The Tea Shop catalogue has thousands of items. Returning all is impossible, and while a buyer scrolls, products are added and withdrawn.

By the end you can implement cursor pagination and understand why it beats page numbers.

## The model

A bookmark against a page number: if a leaf is torn out, "page 3" shifts while the bookmark stays.

```mermaid
flowchart LR
  A["Tea 1, Tea 2"] -- "after: Tea 2" --> B["Tea 3, Tea 4"] -- "after: Tea 4" --> C["Tea 5"]
```

## Key concepts

**Pagination** is returning a list in parts.

**Offset** means "skip N rows".

**A cursor** is an opaque position mark; `after` takes what follows it.

**A connection** is a shape convention: `edges { node cursor }` and `pageInfo`.

## Setup

Node.js and the `graphql` package are needed:

```bash
npm init -y
npm install graphql@17
```

## Cursor pagination and a deletion while scrolling

After the first page the first row of the "table" is deleted:

```js
import { buildSchema, graphql } from 'graphql';

const schema = buildSchema(`
  type Product { id: ID! name: String! }
  type ProductEdge { cursor: String! node: Product! }
  type PageInfo { hasNextPage: Boolean! endCursor: String }
  type ProductConnection { edges: [ProductEdge!]! pageInfo: PageInfo! }
  type Query { products(first: Int!, after: String): ProductConnection! }
`);

const table = [1, 2, 3, 4, 5].map(id => ({ id, name: `Tea ${id}` }));
const encode = id => Buffer.from(`product:${id}`).toString('base64');
const decode = cursor => Number(Buffer.from(cursor, 'base64').toString().split(':')[1]);

const rootValue = {
  products: ({ first, after }) => {
    const from = after ? decode(after) : 0;
    const rows = table.filter(p => p.id > from).slice(0, first + 1);
    const page = rows.slice(0, first);
    return {
      edges: page.map(node => ({ node, cursor: encode(node.id) })),
      pageInfo: { hasNextPage: rows.length > first, endCursor: page.length ? encode(page.at(-1).id) : null },
    };
  },
};

async function page(after) {
  const result = await graphql({
    schema, rootValue, variableValues: { after },
    source: 'query ($after: String) { products(first: 2, after: $after) { edges { node { name } } pageInfo { hasNextPage endCursor } } }',
  });
  const c = result.data.products;
  console.log(c.edges.map(e => e.node.name).join(', '), JSON.stringify(c.pageInfo));
  return c.pageInfo;
}

let info = await page(null);
table.splice(0, 1); // the first row is deleted between requests
while (info.hasNextPage) info = await page(info.endCursor);
```

```text
Tea 1, Tea 2 {"hasNextPage":true,"endCursor":"cHJvZHVjdDoy"}
Tea 3, Tea 4 {"hasNextPage":true,"endCursor":"cHJvZHVjdDo0"}
Tea 5 {"hasNextPage":false,"endCursor":"cHJvZHVjdDo1"}
```

Reading it:

- The cursor is base64 of `product:2`. A client does not parse it, only returns it to the server.
- The selection condition is `id > from`, so deleting an already shown row shifted nothing: the second page starts with Tea 3.
- The server takes `first + 1` rows: the extra one tells whether there is more, without a separate count.

With offset, after the deletion the second page would skip two rows of the already shifted list and start with Tea 4: the buyer would never see Tea 3.

## Why such an elaborate shape

`edges` gives room for data about the relation (say when an item was added to a cart) and `pageInfo` a single way to scroll any list. If that is not needed, `nodes` and `pageInfo` suffice.

## When to use it

| | Offset | Cursor |
|---|---|---|
| jump to page 17 | yes | no |
| stability under changes | no | yes |
| speed on far pages | degrades | stable with an index |
| simplicity | higher | lower |

Offset fits admin tables with page numbers and rare changes.

## Try it yourself

<details>
<summary>Ask for <code>first: 10</code>.</summary>

All five products and <code>hasNextPage: false</code>.

</details>

<details>
<summary>Delete the row the cursor points at (Tea 2).</summary>

Nothing breaks: the condition <code>id > 2</code> does not need the row itself.

</details>

<details>
<summary>Pass <code>first: 1000000</code>.</summary>

The example server returns everything: the limit must be checked in the resolver.

</details>

## Beginner mistakes

- ❌ A list without pagination "while data is small".
- ❌ A cursor the client builds itself.
- ❌ No upper bound on `first`.
- ❌ Sorting by a non-unique field without a second key.

## Summary

- A cursor survives changes.
- The server limits the page.
- Design pagination early: adding it later breaks clients.

**Next:** who may see what and how much may be asked — [module 07](../07-auth-and-security/overview.en.md).

## Related materials

- [PostgreSQL](../../../postgresql/overview.en.md)

## Sources

- [Learn: Pagination](https://graphql.org/learn/pagination/)
- [Relay Cursor Connections Specification](https://relay.dev/graphql/connections.htm)
