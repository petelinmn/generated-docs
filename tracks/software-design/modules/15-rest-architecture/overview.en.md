---
title: "REST as an architectural style"
lang: en
track: software-design
kind: module
doc: overview
slug: 15-rest-architecture
part: 3
levels: [1, 2, 3, 4]
tags: [rest, hateoas, http-caching, etag, conditional-requests, richardson-maturity-model, api-versioning, long-running-operations, resource-modeling]
versions: "Python 3.12+ (examples run on 3.10); HTTP: RFC 9110, RFC 9111"
status: draft
updated: 2026-12-09
---

# REST as an architectural style

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

REST (representational state transfer) is not a protocol or a standard but an **architectural style**: a set of constraints that Roy Fielding described in his 2000 dissertation, drawing on the design of the Web. "REST API" in everyday speech often just means "JSON over HTTP", but the style asks for more: resources with addresses, a uniform interface, no server-side state between requests, cacheability and hypermedia — responses in which the server itself suggests the next steps to the client. This module explains the constraints and what they give an architecture; practical API design techniques (idempotency, pagination, errors) are collected in [API design](../../../system-design/modules/05-api-design/overview.en.md).

## Key ideas

- Six constraints: client-server, statelessness, caching, uniform interface, layered system, code on demand (optional). Each buys a property: scalability, simplicity, independent evolution.
- The uniform interface is the center of the style: identification of resources, manipulation through representations, self-descriptive messages and hypermedia as the engine of application state (HATEOAS).
- The **Richardson maturity model** (levels 0–3) shows the path from "one address and JSON" to resources, HTTP methods and hypermedia.
- A resource is a noun of the domain ("an order"), not a procedure call; actions are modeled through states and sub-resources.
- Caching and conditional requests (`ETag`, `If-None-Match`, `If-Match`) are part of the style, not an optimization "for later"; they also give optimistic concurrency.
- Long-running operations are expressed as resources: `202 Accepted` and a status address.
- Evolution without breakage: compatible changes, content negotiation, the `Deprecation` and `Sunset` headers.

## Minimal example

The same request "give me order 99" in RPC-over-HTTP style and in REST style. In the second case the status code itself says what happened, and caches, proxies and client libraries can rely on it:

```python
orders = {1: {"id": 1, "total": 40}}


def rpc_style(request):
    # one URL, one verb: even "not found" travels as 200 OK
    order = orders.get(request["id"])
    return 200, {"ok": order is not None, "order": order}


def rest_style(method, path):
    # the URL names the resource, the method the action, the status code the outcome
    order = orders.get(int(path.rsplit("/", 1)[1]))
    return (200, order) if order else (404, {"error": "not found"})


print(rpc_style({"action": "getOrder", "id": 99}))
print(rest_style("GET", "/orders/99"))
```

```text
(200, {'ok': False, 'order': None})
(404, {'error': 'not found'})
```

## When to use and when not

- ✅ Public and cross-team APIs with many clients that evolve independently.
- ✅ When you want caching, proxies, load balancers and HTTP tooling "out of the box".
- ❌ For internal calls with a strict schema and streaming, RPC (gRPC) is more convenient, see [real-time communication and RPC](../../../networks/modules/09-realtime-and-rpc/overview.en.md).
- ❌ For flexible client-side selections GraphQL is considered; for commands and events — queues and [events](../../../system-design/modules/08-messaging-and-events/overview.en.md).
- ⚠️ Full HATEOAS (level 3) is not always needed: its cost and benefit are discussed in the [advanced theory](advanced.en.md).

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | Fielding's constraints, the Richardson model, resource modeling, methods and status codes |
| [2. Advanced](advanced.en.md) | hypermedia and HATEOAS, caching and conditional requests, long-running operations, versioning |
| [3. Expert](expert.en.md) | reference of methods, statuses and headers, PATCH, gotchas, interview questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn software-design 15-rest-architecture level 5` |
| 6. Tests | not generated yet — `/learn software-design 15-rest-architecture level 6` |

## Related materials

- Prerequisites: [HTTP](../../../networks/modules/05-http/overview.en.md), [architectural patterns](../10-architectural-patterns/overview.en.md)
- Nearby: [API design](../../../system-design/modules/05-api-design/overview.en.md), [data access patterns](../09-data-access-patterns/overview.en.md) (DTO), [minimal API in ASP.NET Core](../../../csharp/modules/14-aspnet-core-minimal-api/overview.en.md)
- Next: [architecture styles in system design](../../../system-design/modules/11-architecture-styles/overview.en.md)
- In practice: [REST API · REST constraints](../../../rest/modules/02-rest-constraints/overview.en.md)
