---
title: "Access and security"
lang: en
track: graphql
kind: module
doc: overview
slug: 07-auth-and-security
part: 2
levels: [1, 2, 3, 4]
tags: [graphql, authorization, security, depth-limit, rate-limiting]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Access and security

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

One endpoint and free-form queries require data-level rights and a limit on query cost.

## Key ideas

- Authentication before GraphQL, authorisation where data is taken.
- Rights are checked on every path to an object.
- Depth and cost are limited before execution.
- Hiding introspection is not protection.

## Minimal example

```js
validate(schema, document, [...specifiedRules, depthLimit(10)]);
```

## When you need it

- ✅ Any server reachable by more than your own code.
- ❌ Treating the frontend as protection.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | authentication in context, field rights, depth limit, schema hints |
| [2. Advanced](advanced.en.md) | cost, timeouts, introspection |
| [3. Expert](expert.en.md) | attacks and defence, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn graphql 07-auth-and-security level 5` |
| 6. Tests | not generated yet — `/learn graphql 07-auth-and-security level 6` |

## Related materials

- Before: [04 · Resolvers](../04-resolvers/overview.en.md)
- Next: [08 · Subscriptions](../08-subscriptions/overview.en.md)
- [Application security](../../../application-security/overview.en.md), [Identity](../../../identity/overview.en.md)
