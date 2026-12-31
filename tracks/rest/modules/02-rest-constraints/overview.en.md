---
title: "02 · REST constraints"
lang: en
track: rest
kind: module
doc: overview
slug: 02-rest-constraints
part: 1
levels: [1, 2, 3, 4]
tags: [rest, statelessness, http-caching, hateoas, richardson-maturity-model]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 02 · REST constraints

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

REST is neither a protocol nor a format but a set of constraints on how a networked system is built. Roy Fielding formulated them while describing why the Web scales so well. Each constraint forbids something and gives something in return: statelessness allows several servers, a cache avoids doing the same work twice.

## Key ideas

- Six constraints: client–server, statelessness, cache, a uniform interface, layers and the optional code on demand.
- Without session state every request contains everything needed to process it.
- A response itself says whether it may be cached: `Cache-Control`, `ETag`.
- The uniform interface: resources with URIs, work through representations, self-descriptive messages, links.
- The Richardson maturity model describes the way from a single address to links in responses.

## Minimal example

```text
GET /orders/7 HTTP/1.1

HTTP/1.1 200 OK
Cache-Control: private, no-cache
ETag: "ef34a0904b66"

{"id": 7, "status": "new", "total": 900, "_links": {"payment": {"href": "/orders/7/payment"}}}
```

## When to use and when not

- ✅ Many clients that evolve independently of the server.
- ✅ A read load where a cache helps.
- ❌ A two-way stream of events: the request–response model gets in the way.
- ❌ One client and one server released together: some constraints may not pay off.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | the constraints on the example of an order, cache and links |
| [2. Advanced](advanced.en.md) | cache directives, `Vary`, sessions and tokens, maturity |
| [3. Expert](expert.en.md) | reference, gotchas of conditional requests, questions |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | self-check |

## Related materials

- Prerequisites: [01 · HTTP for APIs](../01-http-basics/overview.en.md)
- The theory of the style: [REST architecture](../../../software-design/modules/15-rest-architecture/overview.en.md)
- Next: [03 · Resources and URIs](../03-resource-modeling/overview.en.md)
