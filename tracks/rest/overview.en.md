---
title: "REST API"
lang: en
track: rest
kind: track
doc: overview
slug: rest
tags: [rest, http, api-design, openapi]
versions: "HTTP semantics (RFC 9110), OpenAPI 3.x"
default_level: 4
status: draft
updated: 2026-12-31
---

# REST API

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

REST is an architectural style for network APIs over HTTP: resources with addresses, uniform methods and status codes, caching, no session state on the server. The track covers the design of such an API independently of any language: from the resource model to versioning, protection and operations.

**Prerequisites:** a basic idea of the client–server model; the [Networks](../networks/overview.en.md) track helps.

## How to read the track

Read the modules in order: in each, `basics` first, then `advanced`, `expert`, the quiz and exercises as you wish. The running example is the API of an online shop: products, cart, orders, payment.

Unfamiliar concepts are explained in the [glossary](glossary.en.md).

## Environment

| What | Tool |
|---|---|
| Examples | HTTP requests and responses, OpenAPI descriptions, tables and diagrams |
| Tools | `curl`; the server for experiments is described in the modules |

## Roadmap

The default detail level of modules is **4** (theory and self-check, without `code/`), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · HTTP for APIs](modules/01-http-basics/overview.en.md) — request and response, methods, status codes, headers, `curl`
- [02 · REST constraints](modules/02-rest-constraints/overview.en.md) — client–server, statelessness, cache, uniform interface, maturity levels
- [03 · Resources and URIs](modules/03-resource-modeling/overview.en.md) — collections and items, relationships, actions that do not look like CRUD
- [04 · Methods and status codes](modules/04-methods-and-status-codes/overview.en.md) — safety and idempotency, `PUT` and `PATCH`, choosing a code
- [05 · Representations](modules/05-representations/overview.en.md) — JSON, content negotiation, naming, dates and money

### Part 2. Advanced topics

- [06 · Errors](modules/06-errors/overview.en.md) — Problem Details, validation errors, what not to reveal to a client
- [07 · Collections](modules/07-collections/overview.en.md) — offset and cursor pagination, filtering, sorting, field selection
- [08 · Caching and concurrency](modules/08-caching-and-concurrency/overview.en.md) — `Cache-Control`, `ETag`, conditional requests, lost updates
- [09 · Reliability](modules/09-reliability/overview.en.md) — idempotency keys, retries, rate limits, long-running operations
- [10 · Security](modules/10-security/overview.en.md) — TLS, API keys and OAuth 2.0, access to other users' objects, CORS

### Part 3. Expert topics

- [11 · OpenAPI and contracts](modules/11-openapi-and-contracts/overview.en.md) — specification first or code first, client generation
- [12 · Versioning and evolution](modules/12-versioning-and-evolution/overview.en.md) — compatible changes, ways to version, deprecation
- [13 · Events and webhooks](modules/13-events-and-webhooks/overview.en.md) — subscriptions, signatures, redelivery, SSE
- [14 · Design review and alternatives](modules/14-design-review/overview.en.md) — an API review checklist, comparison with gRPC and GraphQL

## Related tracks

- [ASP.NET Core](../aspnet-core/overview.en.md)
- [Architecture and system design](../system-design/overview.en.md)
- [gRPC and Protocol Buffers](../grpc-and-protobuf/overview.en.md)
- [GraphQL](../graphql/overview.en.md)

## Sources

- [RFC 9110: HTTP Semantics](https://www.rfc-editor.org/rfc/rfc9110.html)
- [R. Fielding, chapter 5: REST](https://roy.gbiv.com/pubs/dissertation/rest_arch_style.htm)
