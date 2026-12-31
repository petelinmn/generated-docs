---
title: "03 · Resources and URIs"
lang: en
track: rest
kind: module
doc: overview
slug: 03-resource-modeling
part: 1
levels: [1, 2, 3, 4]
tags: [rest, resource-modeling, uri, api-design]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 03 · Resources and URIs

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The design of a REST API starts not with methods but with the question "what is a resource here". Resources get URIs, and clients keep those addresses in code, bookmarks and logs, so changing them is expensive. Good addresses name the things of the domain and follow the same rules.

## Key ideas

- A resource is a thing of the domain, not a table and not a function.
- A collection and an item: `/orders` and `/orders/17`.
- Actions outside CRUD are expressed as a subresource or a change of state.
- The path identifies a resource, the query string refines a selection.
- Nesting shows ownership; deep nesting gets in the way.
- Identifiers in an address are opaque strings for the client.

## Minimal example

```text
GET  /products?category=green     list of green teas
GET  /products/green-sencha       one product
GET  /customers/5/orders          orders of a customer
POST /orders/17/cancellation      cancel an order
```

## When to use and when not

- ✅ The domain consists of objects with a life cycle.
- ✅ Clients need stable addresses.
- ❌ The API is a set of calculations without objects: RPC describes it more honestly.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | resources, collections, nesting, actions |
| [2. Advanced](advanced.en.md) | identifiers, singletons, bulk operations |
| [3. Expert](expert.en.md) | URI syntax, gotchas, questions |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | self-check |

## Related materials

- Prerequisites: [02 · REST constraints](../02-rest-constraints/overview.en.md)
- The same topic in architecture: [API design](../../../system-design/modules/05-api-design/overview.en.md), [REST architecture](../../../software-design/modules/15-rest-architecture/overview.en.md)
