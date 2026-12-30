---
title: "Caching and performance: expert"
lang: en
track: graphql
kind: module
doc: expert
slug: 09-caching-and-performance
part: 3
tags: [graphql, caching, persisted-queries, performance, http-cache]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Caching and performance: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Invalidation

By time it is simple; by events exact but requires knowing which responses contain an object (tags or surrogate keys).

## Deferred delivery

`@defer` and `@stream` send slow parts later; it is a proposal not yet in the stable specification.

> ⚠️ Check: status and syntax depend on the server version; not run.

## Gotchas

- A client cache merges objects with the same `id` of one type.
- Caching a response with `errors` is risky.
- A long `GET` may hit the URL length limit.

## Trade-offs

Freshness against load.

## Code review

Bad:

```js
const key = query;
if (cache.has(key)) return cache.get(key);
```

Comments: variables and user are ignored: a buyer gets another's order.

Better: a key of hash, variables and access scope; no shared caching of personal responses.

## Code review checklist

- What is in the cache key?
- How is it invalidated?
- Is there a size bound?
- Are there before and after measurements?

## Interview questions

**1. Why is HTTP caching hard?**

<details><summary>Answer</summary>

One address and `POST`.

</details>

**2. What is a persisted query?**

<details><summary>Answer</summary>

A query by hash.

</details>

**3. APQ versus trusted documents?**

<details><summary>Answer</summary>

On-the-fly registration versus a build list.

</details>

**4. A normalised cache?**

<details><summary>Answer</summary>

Objects by type and id.

</details>

**5. What to cache on a server?**

<details><summary>Answer</summary>

Documents and data.

</details>

**6. Is a DataLoader cache an application cache?**

<details><summary>Answer</summary>

No.

</details>

**7. How to update a client after a mutation?**

<details><summary>Answer</summary>

Return the object with id.

</details>

**8. When `GET`?**

<details><summary>Answer</summary>

Reads by hash.

</details>

**9. What to measure?**

<details><summary>Answer</summary>

Field time and database queries.

</details>

**10. The risk of a shared cache?**

<details><summary>Answer</summary>

Other people's data.

</details>

## Cheat sheet

- Hash + `GET` for public data; the key always includes variables.

## Related materials

- [Observability](../../../observability/overview.en.md)

## Sources

- [MDN: Cache-Control](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Headers/Cache-Control)
- [OpenTelemetry semantic conventions: GraphQL](https://opentelemetry.io/docs/specs/semconv/graphql/)
