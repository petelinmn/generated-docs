---
title: "Gateway and service discovery: expert"
lang: en
track: microservices
kind: module
doc: expert
slug: 05-gateway-and-discovery
part: 1
tags: [api-gateway, bff, service-discovery, load-balancing, health-checks]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Gateway and service discovery: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced](advanced.en.md) levels.

## Under the hood: why round robin breaks with unequal instances

An instance's queue is stable if the arrival rate is below the processing rate. With round robin every instance gets an equal share of the flow regardless of power: the slow one has a processing rate below the arrival rate, and its queue grows without bound (in the model the average wait is about 894 ms against 0.7 ms). A load-based strategy directs requests where they will be freed sooner, and the queue stays short. A side effect: a load-based strategy needs fresh load data, and stale data can send everyone to one instance (a "herd effect").

## Reference

| Concept | Meaning |
|---|---|
| service registry | a store of live instance addresses |
| record TTL | the lifetime of a registration; without renewal the record disappears |
| heartbeat | periodic renewal of the registration |
| liveness / readiness | "alive" and "ready" checks |
| north-south / east-west traffic | client → system and service → service |
| BFF | a gateway per client |
| circuit breaker at the gateway | cutting off a failing service from clients (06 · Resilience) |
| rate limiting | limiting the request rate |

## Gotchas

### A gateway as a "data bus"

A gateway to which transformations, joins and rules are added over time becomes an enterprise bus with its problems: a bottleneck, a shared release cycle, disputes about the owner. Complex scenarios go into a separate aggregator service with an owner.

### A stale address list

A client caches the lookup result, and the instance is already dead. Short TTLs, a retry on another instance and active health checks are needed.

### Mass re-registration

After a registry failure all instances register at once and overload it. Random delays (jitter) and client caches help.

### A readiness check with dependencies

If readiness depends on an external system, its failure takes all instances out of rotation at once and the service is entirely unavailable, although it could have served some functions.

## Trade-offs and alternatives

| Alternative | When it fits |
|---|---|
| direct client calls | one or two services, an internal client |
| a shared gateway | one kind of client or a simple API |
| a BFF per client | different screens and networks, different teams |
| a GraphQL gateway | clients pick fields themselves, caching is hard |
| a service mesh | a uniform policy between services is needed |

The trade-off: **client convenience versus a new component that must be operated and kept thin**.

## Gateway and discovery review checklist

1. The gateway has no business logic: only routing, checks and assembling answers.
2. The gateway scales horizontally and is not a single point of failure.
3. Each kind of client has its own BFF or a justified shared API.
4. Service addresses are not hard-coded in configuration; discovery is used.
5. Registry records have a time to live; dead instances disappear.
6. Balancing takes instance health and load into account.
7. Configuration and secrets are stored outside the code and updated without rebuilding.

## Interview questions

<details><summary>1. Why is an API gateway needed?</summary>

A single entry point for clients: routing, authentication, rate limiting, assembling answers, protocol translation. The client does not know the internal structure of the system.

</details>

<details><summary>2. How does a BFF differ from a general gateway?</summary>

A BFF is built for a specific kind of client (web, mobile app) and assembles data for its screens; it belongs to the client's team. A general gateway has to return a universal answer.

</details>

<details><summary>3. Why must a gateway have no business logic?</summary>

The gateway becomes a new monolith: every team changes it, it is a bottleneck and a point of disputes. Business rules live in services.

</details>

<details><summary>4. How does service discovery work?</summary>

Instances register in a registry with a time to live and renew the record; clients receive the addresses of live instances. If there is no renewal, the record expires.

</details>

<details><summary>5. How do client-side and server-side discovery differ?</summary>

In the first the client queries the registry and picks an instance itself; in the second it calls a balancer that knows the instances. The second is simpler for clients.

</details>

<details><summary>6. How do liveness and readiness differ?</summary>

Liveness is "the process is alive", on failure restart. Readiness is "ready to take requests", on failure take out of rotation without a restart.

</details>

<details><summary>7. Why is round robin bad with unequal instances?</summary>

Each gets an equal share of the flow and the slow one's queue grows without bound. Load-based balancing sends requests where they will be freed sooner.

</details>

<details><summary>8. What are north-south and east-west traffic?</summary>

North-south is between the client and the system (handled by the gateway), east-west is between services (handled by discovery and the service mesh).

</details>

<details><summary>9. Trick: a liveness check queries the database. What is wrong?</summary>

If the database is unavailable all instances fail the check and are restarted at once: a dependency failure becomes a full outage.

</details>

<details><summary>10. Trick: is a gateway always better than direct client calls?</summary>

No. For one or two services and an internal client a gateway adds a component that must be operated. It is justified with many clients and services.

</details>

## Related materials

- [Previous module: data in microservices](../04-data-management/overview.en.md)
- Next module: 06 · Resilience
- Security at the edge: 10 · Security
- [Kubernetes: Service and Ingress](../../../kubernetes/overview.en.md)
- [Scalability and load balancing](../../../system-design/modules/02-scalability-and-load-balancing/overview.en.md)
- [API design](../../../system-design/modules/05-api-design/overview.en.md)

## Sources

- [Microservices.io. API gateway](https://microservices.io/patterns/apigateway.html)
- [Microservices.io. Service registry](https://microservices.io/patterns/service-registry.html)
- [Microsoft. API gateways](https://learn.microsoft.com/azure/architecture/microservices/design/gateway)
- [Newman. Backends for frontends](https://samnewman.io/patterns/architectural/bff/)
