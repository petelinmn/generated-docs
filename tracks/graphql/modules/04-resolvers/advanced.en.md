---
title: "Resolvers: advanced"
lang: en
track: graphql
kind: module
doc: advanced
slug: 04-resolvers
part: 1
tags: [graphql, resolvers, execution, context, partial-errors]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Resolvers: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Masking errors

The library puts an exception message into the response as is. In production unexpected errors are replaced with a generic text and an identifier while details go to the log.

```js
const safe = result.errors?.map(e =>
  e.originalError instanceof GraphQLError || !e.originalError ? e : new GraphQLError('Internal error', { path: e.path }));
```

## Testing

A schema is checked by calling `graphql()` without HTTP, resolvers as ordinary functions with a fake context.

## Cancellation

When a client disconnects, work should stop: pass an abort signal through the context.

## Common mistakes

- ❌ Opening a database connection in every resolver.

## Related materials

- [Observability](../../../observability/overview.en.md)

## Sources

- [graphql-js: errors](https://www.graphql-js.org/docs/graphql-errors/)
- [Spec: Errors](https://spec.graphql.org/September2025/#sec-Errors)
