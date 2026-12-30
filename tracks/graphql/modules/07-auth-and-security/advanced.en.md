---
title: "Access and security: advanced"
lang: en
track: graphql
kind: module
doc: advanced
slug: 07-auth-and-security
part: 2
tags: [graphql, authorization, security, depth-limit, rate-limiting]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Access and security: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Estimating cost

Each field gets a weight, lists a multiplier by `first`: `products(first: 100) { reviews(first: 50) }` costs about 100 × 50. A budget is spent per client per interval.

## CSRF

With cookie authentication do not accept mutations over `GET` and "simple" content types.

## Introspection and suggestions

In a private API they can be disabled to leak less, without counting it as protection.

## Common mistakes

- ❌ Authorisation by operation name: the client sets it.

## Related materials

- [Infrastructure security](../../../infrastructure-security/overview.en.md)

## Sources

- [OWASP API Security Top 10](https://owasp.org/API-Security/)
- [graphql-js: MaxIntrospectionDepthRule](https://www.graphql-js.org/api-v16/validation/)
