---
title: "GraphQL basics: expert"
lang: en
track: graphql
kind: module
doc: expert
slug: 01-graphql-basics
part: 1
tags: [graphql, api, query, rest, http]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# GraphQL basics: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Processing stages

Parse (text into a tree) → validate (against the schema) → execute (call resolvers) → serialise. The first two touch no data and cache well.

## The specification and libraries

The specification defines the language, types and execution, not transport, authorisation or pagination: those are conventions on top.

## Operations

`query`, `mutation`, `subscription`. Top-level query fields may execute in parallel, mutations one by one.

## Gotchas

- The order of keys in `data` repeats the order of fields in the query.
- An `ID` is always a string on output.
- `Int` is 32 bits; large numbers need a custom scalar.
- One request may cost like a thousand: limits on request count are not enough.

## Trade-offs

Client freedom against predictability of load.

## Code review

Bad:

```js
const query = `{ product(id: "${userInput}") { name } }`;
```

Comments: the value is glued into the text: query injection is possible and every query is unique to a cache.

Better: a constant text with `$id` and `variables: { id: userInput }`.

## Code review checklist

- Do values go through variables?
- Does the client handle `errors` together with `data`?
- Are operations named?
- Is every `!` in the schema justified?

## Interview questions

**1. What is GraphQL?**

<details><summary>Answer</summary>

A query language and type system for APIs.

</details>

**2. How does it differ from REST?**

<details><summary>Answer</summary>

The client sets the response shape, one endpoint.

</details>

**3. What is a resolver?**

<details><summary>Answer</summary>

A function giving a field value.

</details>

**4. When is there no `data` key?**

<details><summary>Answer</summary>

When the error is before execution.

</details>

**5. Why 200 on an error?**

<details><summary>Answer</summary>

The request was processed; errors are in the body.

</details>

**6. What does `!` mean?**

<details><summary>Answer</summary>

Never `null`.

</details>

**7. What is introspection?**

<details><summary>Answer</summary>

Querying the schema itself.

</details>

**8. Is GraphQL tied to HTTP?**

<details><summary>Answer</summary>

No.

</details>

**9. Tied to a database?**

<details><summary>Answer</summary>

No: resolvers take data from anywhere.

</details>

**10. Does GraphQL solve extra database queries?**

<details><summary>Answer</summary>

No, it can make them worse.

</details>

## Cheat sheet

- Schema → query → validation → resolvers → `data` + `errors`.

## Related materials

- [Web platform](../../../web-platform/overview.en.md)

## Sources

- [Introspection](https://graphql.org/learn/introspection/)
- [GraphQL over HTTP (draft)](https://graphql.github.io/graphql-over-http/draft/)
