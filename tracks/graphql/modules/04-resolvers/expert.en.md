---
title: "Resolvers: expert"
lang: en
track: graphql
kind: module
doc: expert
slug: 04-resolvers
part: 1
tags: [graphql, resolvers, execution, context, partial-errors]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Resolvers: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## The algorithm

Collect the fields of the chosen type (with fragments and directives) → call a resolver for each → "complete" the value by type: a scalar is serialised, an object walked further, a list item by item, a `null` in non-null propagates up.

## info

`info.fieldNodes`, `info.path`, `info.returnType` allow, for instance, selecting only needed columns from a database.

## Gotchas

- Top-level mutation fields go serially, nested ones in parallel.
- A resolver may be a function property of an object — it is called too.
- After a non-null error sibling asynchronous resolvers may still be running.

## Trade-offs

Optimising by `info` is fast but couples the data layer to the query shape.

## Code review

Bad:

```js
const context = { user: null, cache: new Map() };
server.on('request', req => { context.user = authenticate(req); /* ... */ });
```

Comments: one object for all requests: one request's user is replaced by another's, the cache serves other people's data.

Better: create the context inside the request handler. The fragment was not run.

## Code review checklist

- Is the context created per request?
- Are resolvers thin?
- What does a client see on an exception?
- Where are rights checked?

## Interview questions

**1. Resolver arguments?**

<details><summary>Answer</summary>

parent, args, context, info.

</details>

**2. What does the default resolver do?**

<details><summary>Answer</summary>

Takes the property of the same name.

</details>

**3. Do sibling fields run in parallel?**

<details><summary>Answer</summary>

In a `query`, yes, if asynchronous.

</details>

**4. What is a partial response?**

<details><summary>Answer</summary>

`data` along with `errors`.

</details>

**5. Why `extensions.code`?**

<details><summary>Answer</summary>

Machine handling of errors.

</details>

**6. Schema-first versus code-first?**

<details><summary>Answer</summary>

Text versus code as the source.

</details>

**7. Where to keep the user?**

<details><summary>Answer</summary>

In the context.

</details>

**8. What is in `path`?**

<details><summary>Answer</summary>

The path to the field in the response.

</details>

**9. How to test without HTTP?**

<details><summary>Answer</summary>

Call `graphql()` directly.

</details>

**10. Is a resolver of an unrequested field called?**

<details><summary>Answer</summary>

No.

</details>

## Cheat sheet

- Thin resolver, a context per request, nullable where it can break.

## Related materials

- [Observability](../../../observability/overview.en.md)

## Sources

- [graphql-js: errors](https://www.graphql-js.org/docs/graphql-errors/)
- [Spec: Errors](https://spec.graphql.org/September2025/#sec-Errors)
