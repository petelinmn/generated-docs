---
title: "N+1 and DataLoader: basics"
lang: en
track: graphql
kind: module
doc: basics
slug: 05-n-plus-one-and-dataloader
part: 2
tags: [graphql, n-plus-one, dataloader, batching, performance]
versions: "graphql-js 17, DataLoader 2, Node.js 24"
status: draft
updated: 2026-12-30
---

# N+1 and DataLoader: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 04](../04-resolvers/overview.en.md), promises · **Time:** ~3 h

## What this module is about

The Tea Shop review page shows five reviews with author names. The database log has six queries, and with five hundred reviews there will be five hundred and one.

By the end you can see this problem in a log and remove it.

## The model

A courier running to the shop for every egg separately, against a shopping list: first gather what everyone needs, then go once.

```mermaid
sequenceDiagram
  participant R as resolvers
  participant L as DataLoader
  participant D as database
  R->>L: load(1)
  R->>L: load(2)
  R->>L: load(1)
  L->>D: SELECT ... WHERE id IN (1, 2)
  D-->>L: two rows
  L-->>R: values by key
```

## Key concepts

**N+1** is one query for a list and one more for each of its N items.

**Batching** merges accesses into one.

**DataLoader** is a small library for batching and caching by key.

**A batch function** takes an array of keys and returns a promise of an array of the same length and order.

**A request cache** means a repeated `load` of the same key does not go to the source.

## Setup

Besides `graphql` the `dataloader` package is needed:

```bash
npm init -y
npm install graphql@17 dataloader
```

## One query, two ways

The `db` object plays a database and records the "executed queries" so they can be counted.

```js
import { buildSchema, graphql } from 'graphql';
import DataLoader from 'dataloader';

const schema = buildSchema(`
  type Author { id: ID! name: String! }
  type Review { text: String! author: Author! }
  type Query { reviews: [Review!]! }
`);

const authors = { 1: 'Ann', 2: 'Bob' };
let queries = [];

const db = {
  author: async id => {
    queries.push(`SELECT * FROM authors WHERE id = ${id}`);
    return { id, name: authors[id] };
  },
  authors: async ids => {
    queries.push(`SELECT * FROM authors WHERE id IN (${ids.join(', ')})`);
    return ids.map(id => ({ id, name: authors[id] }));
  },
};

const reviews = [1, 2, 1, 2, 1].map((authorId, i) => ({ text: `review ${i + 1}`, authorId }));

async function run(title, load) {
  queries = [];
  const rootValue = {
    reviews: () => reviews.map(r => ({ text: r.text, author: (args, context) => load(context, r.authorId) })),
  };
  const contextValue = { authorLoader: new DataLoader(ids => db.authors(ids)) };
  const result = await graphql({ schema, source: '{ reviews { author { name } } }', rootValue, contextValue });
  console.log(`${title}: ${result.data.reviews.length} reviews, ${queries.length} queries`);
  console.log(queries.join('\n'));
}

await run('naive', (context, id) => db.author(id));
await run('dataloader', (context, id) => context.authorLoader.load(id));
```

```text
naive: 5 reviews, 5 queries
SELECT * FROM authors WHERE id = 1
SELECT * FROM authors WHERE id = 2
SELECT * FROM authors WHERE id = 1
SELECT * FROM authors WHERE id = 2
SELECT * FROM authors WHERE id = 1
dataloader: 5 reviews, 1 queries
SELECT * FROM authors WHERE id IN (1, 2)
```

### The naive version

Five reviews give five queries for authors although there are only two authors and the same rows are read repeatedly. A review's `author` resolver knows nothing of its neighbours, so it cannot merge accesses by itself.

### With DataLoader

The resolver calls `load(id)` and gets a promise. The loader does not go to the database at once: it collects keys while the synchronous calls of the current tick run, then calls the batch function once. Repeated keys are removed by the cache, so the query has only `1, 2`.

### Why a loader is created per request

`contextValue` is built anew on every `run`. A loader shared by all requests would serve stale data and, with permission checks, other people's data.

## Result order

A database need not return rows in the order of `IN (…)` and omits missing ones. So a batch function arranges them by key:

```js
async function batchAuthors(ids) {
  const rows = await db.authorsByIds(ids);
  const byId = new Map(rows.map(r => [r.id, r]));
  return ids.map(id => byId.get(id) ?? null);
}
```

## When to use it

| Way | Pros | Cons |
|---|---|---|
| DataLoader | works at any depth and source | batch functions must be written |
| a JOIN in the list resolver | one query | reads extra when the field is not asked |
| selection by `info` | exactly for the query | complex code, coupling to the schema |
| denormalisation | fast reads | harder writes |

## Try it yourself

<details>
<summary>Add a sixth review by author 3.</summary>

The naive version makes 6 queries, with the loader still 1: <code>IN (1, 2, 3)</code>.

</details>

<details>
<summary>Call <code>load</code> after awaits of different duration.</summary>

Keys fall into different batches: more queries.

</details>

<details>
<summary>Create one loader outside <code>run</code> and run the query twice.</summary>

The second time there are no queries: all comes from the cache even if data changed.

</details>

## Beginner mistakes

- ❌ Results not in key order.
- ❌ One loader for the whole application.
- ❌ A `for` with `await` instead of concurrent `load` calls.
- ❌ Not checking the query count.

## Summary

- N+1 shows in a query log.
- A DataLoader batches keys.
- A loader lives one request.

**Next:** how not to return thousands of rows at once — [module 06](../06-pagination-and-schema-design/overview.en.md).

## Related materials

- [Entity Framework Core](../../../entity-framework-core/overview.en.md)

## Sources

- [DataLoader](https://github.com/graphql/dataloader)
- [Learn: Performance](https://graphql.org/learn/performance/)
