---
title: "14 · Design review and alternatives"
lang: en
track: rest
kind: module
doc: overview
slug: 14-design-review
part: 3
levels: [1, 2, 3, 4]
tags: [rest, api-design, code-review, grpc, graphql]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 14 · Design review and alternatives

🌐 [Русский](overview.ru.md) · **English**

## In short

A **design review** is a check of an API before it gets clients: addresses, methods, codes, errors, permissions, growth and evolution. The module gathers the decisions of the track into a checklist, takes one bad endpoint apart and compares REST with gRPC and GraphQL.

## Key ideas

- A design error is cheaper to fix in the description than after release.
- Start with the most dangerous: access and data loss.
- A remark names the consequence, not a taste.
- Consistency matters more than a locally best solution.
- REST is not the only style.

## Minimal example

```text
GET /deleteOrder?id=2      →   DELETE /orders/2
```

## When to use it and when not

- ✅ Before releasing a new address and when a contract changes.
- ❌ A throwaway prototype does not need the full checklist.

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a bad API taken apart, order of checking, choosing a style |
| [2. Advanced](advanced.en.md) | the review process, team rules, a detailed comparison |
| [3. Expert](expert.en.md) | the full checklist, disputed points, questions |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | self-check |

## Related materials

- Prerequisites: modules 01–13, especially [10 · Security](../10-security/overview.en.md)
- Alternatives: [gRPC and Protocol Buffers](../../../grpc-and-protobuf/overview.en.md), [GraphQL](../../../graphql/overview.en.md)
