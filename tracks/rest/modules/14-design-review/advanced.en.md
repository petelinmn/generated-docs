---
title: "14 · Design review and alternatives: advanced"
lang: en
track: rest
kind: module
doc: advanced
slug: 14-design-review
part: 3
tags: [rest, api-design, code-review, grpc, graphql]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 14 · Design review and alternatives: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

## Process

1. The author sends an OpenAPI description and two or three client scenarios before implementation.
2. A [linter](../11-openapi-and-contracts/basics.en.md) checks what can be automated.
3. The reviewer walks through the scenarios: what the client does on an error, a retry, data growth.
4. Decisions are recorded with reasons.

A person should not check what a machine can: naming style, presence of error descriptions, breaking changes.

## Team rules

One document: names, format of dates and money, pagination, errors, versions, headers. Without it every review argues about the same things. A departure is allowed with a justification.

## Scenario questions

| Situation | Question |
|---|---|
| timeout | may it be retried? |
| two editors | who loses, and will they learn of it? |
| a million records | what does the list return? |
| another's `id` | what does the client see? |
| a new field a year later | will anyone break? |
| a client in a loop | what stops it? |

## A more detailed comparison

- **gRPC:** a binary format, HTTP/2, deadlines and cancellation built in; harder to debug without tools; load balancing has to understand requests inside a connection.
- **GraphQL:** one address, errors often arrive in the body with `200`; query complexity limits and protection from `N+1` are needed.
- **RPC over HTTP** (`POST /cancelOrder`): more honest than forced REST when the domain is actions.
- **Events:** when the responder need not answer at once.

## Best practices

- Design from the client's tasks, not from database tables.
- Check a request and response example for every scenario.
- Revisit decisions using usage metrics.

## Common mistakes

- ❌ Addresses mirror tables → ✅ domain resources.
- ❌ A style chosen by fashion → ✅ by clients and operations.
- ❌ One address reviewed without its neighbours → ✅ check consistency.

## Related materials

- [The design process](../../../system-design/modules/01-design-process/overview.en.md)

## Sources

- [gRPC: Core concepts](https://grpc.io/docs/what-is-grpc/core-concepts/)
- [GraphQL: Best Practices](https://graphql.org/learn/best-practices/)
