---
title: "Gateway and service discovery"
lang: en
track: microservices
kind: module
doc: overview
slug: 05-gateway-and-discovery
part: 1
levels: [1, 2, 3, 4]
tags: [api-gateway, bff, service-discovery, load-balancing, health-checks]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Gateway and service discovery

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A client should not have to know dozens of services and their addresses. An API gateway gives a single entry point: it routes requests, checks authentication and assembles answers. A BFF is a separate gateway for each client. Service discovery answers the question "where does the service live now": a registry holds the addresses of live instances, and a balancer spreads the load among them.

## Key ideas

- An API gateway is a single entry point: routing, authentication, rate limiting, assembling answers.
- A BFF (backend for frontend) is a gateway for a specific client: web, mobile app, partners.
- Service instances come and go: addresses must not be hard-coded in configuration.
- A service registry holds live addresses; a record with a time to live disappears if the instance does not renew it.
- Balancing on the client or by the infrastructure; "least loaded" beats "round robin" with unequal instances.
- A gateway is not a place for business logic: otherwise it becomes a new monolith.
- Configuration is stored separately from code and delivered to services at start.

## Minimal example

The registry keeps records with a time to live; a dead instance stops renewing its record and disappears from the results.

| Time | Event | Registry records (expire at) | What a lookup of `orders` returns |
|---|---|---|---|
| 0 | three instances registered, TTL 10 | .1 (10), .2 (10), .3 (10) | .1, .2, .3 |
| 5 | .2 crashed and stopped renewing | unchanged | .1, .2, .3 |
| 8 | .1 and .3 renewed | .1 (18), .2 (10), .3 (18) | .1, .2, .3 |
| 12 | .2 expired | .1 (18), .3 (18) | .1, .3 |

The client alternates requests between the returned addresses: .1, .3, .1, .3, .1.


## When to use and when not

- ✅ Several clients need one entry and shared checks (authentication, limits).
- ✅ Service instances change (scaling, restarts): a registry or an orchestrator with discovery is needed.
- ❌ A gateway with business rules: it becomes a bottleneck and a point of disputes between teams.

## Levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | a gateway, BFF, registry and balancing on diagrams |
| [2. Advanced](advanced.en.md) | gateway patterns, client-side and server-side discovery, configuration |
| [3. Expert](expert.en.md) | gateway and registry failures, gotchas, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: data in microservices](../04-data-management/overview.en.md)
- Next module: 06 · Resilience
- Security at the edge: 10 · Security
- [Kubernetes: Service and Ingress](../../../kubernetes/overview.en.md)
- [Scalability and load balancing](../../../system-design/modules/02-scalability-and-load-balancing/overview.en.md)
- [API design](../../../system-design/modules/05-api-design/overview.en.md)
- [Track glossary](../../glossary.en.md)
