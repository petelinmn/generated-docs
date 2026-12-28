---
title: "Gateway and service discovery: basics"
lang: en
track: microservices
kind: module
doc: basics
slug: 05-gateway-and-discovery
part: 1
tags: [api-gateway, bff, service-discovery, load-balancing, health-checks]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Gateway and service discovery: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

When there are dozens of services, two questions appear that did not exist in a monolith. First: how can a client, say a mobile app, talk to the system without knowing every service? Second: how do services find each other if instances start, stop and get new addresses several times a day?

From earlier modules service boundaries ([02 · Decomposition](../02-decomposition/overview.en.md)), ways of communication ([03 · Service communication](../03-communication/overview.en.md)) and request composition ([04 · Data in microservices](../04-data-management/overview.en.md)) are needed. By the end of the module the reader can:

- explain why an API gateway is needed and how a BFF differs from a general gateway;
- describe service discovery and show how a registry removes dead instances;
- compare balancing strategies and choose a suitable one.

## API gateway: a single entry point

An analogy: a reception desk in an office building. A visitor does not walk the floors looking for the right company: at the entrance they are checked, told where to go and sometimes the employee is called. An **API gateway** is a single entry point into the system: the client addresses one URL, and the gateway routes the request to the right service, checks authentication, limits the request rate and, if needed, assembles an answer from several services ([04 · Data in microservices](../04-data-management/overview.en.md)).

```mermaid
flowchart LR
    W[web] --> G[API gateway]
    M[mobile app] --> G
    P[partners] --> G
    G --> O[orders]
    G --> C[catalog]
    G --> D[delivery]
```

What a gateway gives:

| Capability | Why |
|---|---|
| routing | the client does not know the internal structure and addresses |
| authentication and authorization | a check in one place, not in every service (10 · Security) |
| rate limiting | protects services from overload |
| assembling answers | one client call instead of several |
| protocol translation | REST outside, gRPC inside |
| cache, compression, metrics | shared functions outside services |

A gateway is infrastructure, not a place for business logic. As soon as rules like "if the customer is premium, then…" appear in it, it turns into a new monolith that every team changes.

## BFF: a gateway per client

Different clients need different data. A web order page needs the full set: contents, customer, history. A mobile app on a slow network needs only the status, the total and the delivery date. A **BFF** (backend for frontend) is a separate gateway for each client type that assembles data for its screens.

```mermaid
sequenceDiagram
    participant W as Web
    participant WB as Web BFF
    participant MB as Mobile BFF
    participant O as Orders
    participant D as Delivery
    W->>WB: order 7
    WB->>O: order data
    WB->>D: delivery date
    WB-->>W: id, status, lines, customer, eta
    Note over MB,D: for the mobile app
    MB->>O: order data
    MB->>D: delivery date
    Note over MB: computes the total, drops the rest
```

| BFF | Calls to services | Response fields |
|---|---|---|
| web | 2 | `id`, `status`, `lines`, `customer`, `eta` |
| mobile | 2 | `id`, `status`, `total`, `eta` |


### Walk-through

- Both BFFs call two services: orders and delivery. Assembling the answer is the BFF's job, not the client's.
- The web variant returns the customer profile and the order lines.
- The mobile variant returns a computed total instead of order lines: the response is several times smaller, which matters on a slow network.
- A single gateway for all clients has to return the maximum or grow "which fields" parameters. A BFF is simpler: each belongs to the client's team, which changes it together with the UI.
- The risk of BFFs is duplicated logic between them; common parts are pushed into services below, not into a library shared by gateways.


## Service discovery

Service instances keep changing: scaling adds new ones, restarts change addresses, failures remove old ones. An address hard-coded in configuration goes stale quickly. **Service discovery** answers "where is service X now": instances register in a **service registry** at startup, and clients ask it for the addresses of live instances.

| Time | Event | Registry records (expire at) | What a lookup of `orders` returns |
|---|---|---|---|
| 0 | three instances registered, TTL 10 | .1 (10), .2 (10), .3 (10) | .1, .2, .3 |
| 5 | .2 crashed and stopped renewing | unchanged | .1, .2, .3 |
| 8 | .1 and .3 renewed | .1 (18), .2 (10), .3 (18) | .1, .2, .3 |
| 12 | .2 expired | .1 (18), .3 (18) | .1, .3 |

The client alternates requests between the returned addresses: .1, .3, .1, .3, .1.


### Walk-through

- Every record has a **time to live** (TTL): the instance has to renew it periodically (heartbeat). A crashed instance does not.
- Between the crash and the expiry (from 5 to 10) the registry still returns the dead address: this is the window where retries help.
- The dead instance disappeared from the results without human action.
- Having the list, the client **balances** requests between live instances. This is called client-side load balancing.
- The registry is a critical component: its unavailability must not stop work. Clients cache the last list, and the registry runs as a cluster.

In Kubernetes this role is taken by Service and DNS: the orchestrator watches instance health and updates the address list, and the client only needs the service name ([Kubernetes](../../../kubernetes/overview.en.md)).


## Load balancing

With several instances you have to decide who takes the next request.

| Strategy | How it works | Weak spot |
|---|---|---|
| round-robin | instances in turn | ignores different speed and load |
| least-loaded | the one that frees first gets the request | needs load tracking |
| random | a random instance | can become skewed |
| key hashing | the same key goes to the same instance | uneven with uneven keys |

Three instances, a request arrives every 2.2 ms on average. Two need 3 ms per request, the third 12 ms:

```mermaid
flowchart LR
    R["stream: a request every 2.2 ms"] --> LB[round-robin balancer]
    LB -->|"every 6.6 ms"| A["a: 3 ms, idle half the time"]
    LB -->|"every 6.6 ms"| B["b: 3 ms, idle half the time"]
    LB -->|"every 6.6 ms"| C["c: 12 ms, cannot keep up: the queue grows"]
```

| Instance under round-robin | A request arrives every | Processes in | Queue |
|---|---|---|---|
| a, b | 6.6 ms | 3 ms | does not build up |
| c | 6.6 ms | 12 ms | grows without bound |


### Walk-through

- Under round-robin the slow instance gets a third of the requests, which it cannot process in time: its queue grows and the average wait of the whole system reaches hundreds of milliseconds.
- Under least-loaded the slow instance gets fewer requests, as many as it can handle, and the wait stays near zero: the total capacity is more than enough.
- Conclusion: round-robin suits identical instances and short requests; with unequal ones it is better to account for load. Health checks complement the balancer: an instance that fails them is taken out of rotation.


## Configuration

Addresses, limits and flags must not be baked into an image: one image runs in different environments. Configuration is stored separately (environment variables, files, a configuration service) and passed to the service at start; changes without a rebuild are convenient but need care: a shared configuration service becomes a single point of failure. Secrets (passwords, keys) are stored separately with access control (10 · Security).

## When to use

| Situation | Approach |
|---|---|
| several kinds of clients with different screens | a BFF for each kind |
| one kind of client, a simple API | a shared API gateway |
| services scale and restart | a registry or an orchestrator with discovery |
| instances of different power | load-aware balancing |
| not suitable: business rules in the gateway | move them into a service, keep the gateway thin |

Comparison of approaches to the entry:

| Criterion | The client calls services directly | A single API gateway | A BFF per client |
|---|---|---|---|
| addresses for the client | many | one | one per client |
| shared checks | in every service | in one place | in each BFF |
| assembling answers | on the client | in the gateway | in the BFF for screens |
| risk | the client is coupled to the structure | a new monolith | duplication between BFFs |

More on API design is in [system design](../../../system-design/modules/05-api-design/overview.en.md); balancing is in [scalability](../../../system-design/modules/02-scalability-and-load-balancing/overview.en.md).

## Try it yourself

1. In the registry example `.1` stops renewing too. Which addresses does a lookup return at time 12 and what do clients get?
2. A third BFF appears, for a partner who needs only `id` and `status`. How many service calls does it need?
3. The slow instance needs 9 ms per request instead of 12. Does round-robin become stable?

<details><summary>Answers</summary>

1. Only `.3` remains: all requests go to it and it may not cope — losing instances raises the load on the rest.
2. One: the orders service is enough, delivery is not needed. A BFF calls only what its client needs.
3. No: requests reach it every 6.6 ms and it takes 9 ms, so the queue still grows. It becomes stable only when the processing time is below the arrival interval.

</details>


## Common beginner mistakes

- ❌ Business logic in the gateway: it becomes a new monolith.
- ❌ One gateway and one answer format for all clients: the mobile app pulls extra data.
- ❌ Service addresses in configuration: after a restart they are wrong.
- ❌ A registry without a time to live on records: dead instances stay in the answer.
- ❌ A gateway in one instance: a single point of failure.

## Summary

- An API gateway is a single entry point with routing and shared checks, but without business logic.
- A BFF is a gateway for a specific client, assembling data for its screens.
- A registry with a time to live on records removes dead instances by itself.
- Round robin is good for equal instances; with unequal ones, account for load.
- Configuration and secrets are stored outside the image.

**Next:** what to do when a call through the gateway or between services fails (timeouts, retries, circuit breaker) — in module 06 · Resilience; protection at the edge — in module 10 · Security.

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
