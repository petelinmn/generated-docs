---
title: "Caching and performance: basics"
lang: en
track: graphql
kind: module
doc: basics
slug: 09-caching-and-performance
part: 3
tags: [graphql, caching, persisted-queries, performance, http-cache]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Caching and performance: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [modules 04–05](../04-resolvers/overview.en.md) · **Time:** ~3 h

## What this module is about

The Tea Shop home page asks the same thing thousands of times a minute. A CDN does not help: all requests are a `POST` to one address.

By the end you know what can be cached and where.

## The model

A regular visitor only names an order number instead of dictating it again.

```mermaid
flowchart LR
  C["client cache"] --> CDN["CDN by GET + hash"] --> P["parsed document cache"] --> D["DataLoader per request"] --> R["data cache"]
```

## Key concepts

**A persisted query** is a query the server knows by hash.

**APQ** (automatic persisted queries): the server remembers a query on first contact.

**A normalised cache**: the client stores objects by `__typename` and `id`.

**Invalidation** declares data outdated.

## Setup

Node.js and the `graphql` package are needed:

```bash
npm init -y
npm install graphql@17
```

## A hash instead of text

```js
import { buildSchema, parse, validate, execute, print, stripIgnoredCharacters } from 'graphql';
import { createHash } from 'node:crypto';

const schema = buildSchema('type Query { products: [String!]! }');
const rootValue = { products: () => ['Sencha', 'Assam'] };

const documents = new Map();
let parsed = 0;

async function handle({ hash, query }) {
  if (query && createHash('sha256').update(query).digest('hex') !== hash) return { error: 'hash mismatch' };
  let document = documents.get(hash);
  if (!document) {
    if (!query) return { error: 'PersistedQueryNotFound' };
    document = parse(query);
    parsed++;
    const errors = validate(schema, document);
    if (errors.length) return { error: errors[0].message };
    documents.set(hash, document);
  }
  return execute({ schema, document, rootValue });
}

const query = '{ products }';
const hash = createHash('sha256').update(query).digest('hex');

console.log(JSON.stringify(await handle({ hash })));
console.log(JSON.stringify(await handle({ hash, query })));
console.log(JSON.stringify(await handle({ hash })));
console.log('parsed:', parsed);
console.log(stripIgnoredCharacters('query Products {\n  products\n}'));
```

```text
{"error":"PersistedQueryNotFound"}
{"data":{"products":["Sencha","Assam"]}}
{"data":{"products":["Sencha","Assam"]}}
parsed: 1
query Products{products}
```

Reading the three calls:

1. The client sent only a hash, the server does not know the query and answers `PersistedQueryNotFound`.
2. The client repeats with the text; the server checks the hash matches, parses, validates and remembers.
3. From then on the hash is enough.

`parsed: 1` — parsing and validation ran once for three calls. The last line shows that spare whitespace can be removed even without a hash.

> ⚠️ Check: the exact APQ exchange format is Apollo's convention, not part of the specification; the example shows the idea.

Automatic registration saves traffic but does not protect: anyone can register their own query. To execute only your own, the list of hashes is collected when the client is built ([trusted documents](../07-auth-and-security/overview.en.md)).

## When to use it

| Level | Saves | Invalidation |
|---|---|---|
| client cache | requests | by `id` after a mutation |
| CDN (`GET` + hash) | everything for public data | by time |
| document cache | parsing and validation | on schema change |
| DataLoader | repeats within a request | not needed |
| data cache (Redis) | database access | hardest |

## Try it yourself

<details>
<summary>Send a text with a wrong hash.</summary>

<code>hash mismatch</code>: a query cannot be planted under another key.

</details>

<details>
<summary>Change whitespace in the query text.</summary>

The hash differs: client and server must hash the very same string.

</details>

<details>
<summary>Send an invalid query with a correct hash.</summary>

A validation error, and it is not remembered.

</details>

## Beginner mistakes

- ❌ Caching responses with personal data as public.
- ❌ A cache key without user and variables.
- ❌ An unbounded `Map` of documents.
- ❌ Treating APQ as protection.

## Summary

- Caching is layered.
- A hash instead of text cuts traffic and allows `GET`.
- Personal data does not go into a shared cache.

**Next:** how one schema is assembled from several services — [module 10](../10-federation-and-evolution/overview.en.md).

## Related materials

- [Redis](../../../redis/overview.en.md)

## Sources

- [Learn: Caching](https://graphql.org/learn/caching/)
- [Apollo: Automatic persisted queries](https://www.apollographql.com/docs/apollo-server/performance/apq)
- [Apollo Client: caching](https://www.apollographql.com/docs/react/caching/overview)
