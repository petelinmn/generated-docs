---
title: "Sidecar and service mesh: basics"
lang: en
track: microservices
kind: module
doc: basics
slug: 14-sidecar-and-service-mesh
part: 3
tags: [sidecar, service-mesh, ambassador, control-plane, mtls, istio]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Sidecar and service mesh: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

In the modules on resilience ([06 · Resilience](../06-resilience/overview.en.md)), security ([10 · Security](../10-security/overview.en.md)) and observability ([09 · Observability](../09-observability/overview.en.md)) every service must be able to retry calls, encrypt traffic and expose metrics. If all that is implemented in every service, duplication and divergence result. The module explains how to move these tasks out of code. By the end the reader can:

- explain the sidecar pattern and its benefit;
- describe a service mesh: the data plane and the control plane;
- weigh the price of a mesh and decide whether it is needed.

The module relies on retries and timeouts ([06 · Resilience](../06-resilience/overview.en.md)), mTLS ([10 · Security](../10-security/overview.en.md)), metrics and tracing ([09 · Observability](../09-observability/overview.en.md)).

## The problem: the same tasks in every service

An analogy: every department of a company has its own secretary who sends mail, keeps a journal and checks passes. It is expensive and each has its own habits. A shared service, but close to the department, is better.

All services need the same things: retries, timeouts, encryption, metrics, routing. An implementation in a library works while the language is one; with a dozen languages the libraries have to be maintained a dozen times, and updating a policy requires rebuilding all services.

## Sidecar

A **sidecar** (as in a motorcycle sidecar) is a separate process next to a service instance (in the same pod, [Kubernetes](../../../kubernetes/overview.en.md)). It intercepts the service's incoming and outgoing traffic and handles cross-cutting tasks. The service talks only to its local proxy.

```mermaid
flowchart LR
    subgraph Pod A
      A[Order service] --> SA[Sidecar]
    end
    subgraph Pod B
      SB[Sidecar] --> B[Payment service]
    end
    SA -->|mTLS, retries, metrics| SB
```

A call to a payment service that sometimes fails temporarily; the proxy retries up to three times.

```mermaid
sequenceDiagram
    participant C as Client
    participant S as Sidecar
    participant P as Payment
    C->>S: charge 10
    S->>P: attempt 1
    P--xS: temporary failure
    S->>P: attempt 2
    P-->>S: charged 10
    Note over S: metrics: requests 1, retries 1, errors 0
    S-->>C: charged 10
```

| What is visible | To the client | To the payment service | To the proxy metrics |
|---|---|---|---|
| success on the first attempt | 1 response | 1 call | a request |
| one failure, then success | 1 response | 2 calls | a request and a retry |
| all four attempts fail | an error | 4 calls | a request, 3 retries, an error |


### Walkthrough

- The payment service holds business logic only and sometimes fails temporarily.
- The proxy retries the call and counts metrics: the client gets one successful response although the service saw several calls.
- The payment code does not change: retries and metrics live outside it. Changing the retry policy does not require rebuilding payment.
- The flip side: retries multiply the load on the service. With 40% failures and three retries, 20 client requests turn into about 32 calls: the retry storm rules from [06 · Resilience](../06-resilience/overview.en.md) apply to the proxy too.


## Service mesh

One sidecar is a pattern. When every service has such a proxy and a common component manages them, you get a **service mesh**. It has two parts:

- the **data plane**: the proxies next to the services, all traffic goes through them;
- the **control plane**: the component that knows all proxies and hands them policies.

```mermaid
flowchart TB
    CP[Control plane<br/>policy: mTLS, retries]
    CP -.-> P1[orders proxy]
    CP -.-> P2[stock proxy]
    CP -.-> P3[payment proxy]
    CP -.-> P4[shipping proxy]
    P1 -->|traffic| P2
    P1 -->|traffic| P3
    P1 -->|traffic| P4
```

| Moment | mTLS on all four proxies | Retries |
|---|---|---|
| before the change | off | 1 |
| one policy change in the control plane | on | 3 |


### Walkthrough

- At first the proxies have no mTLS and one retry.
- One change in the control plane turns on mTLS and sets three retries on every proxy. The services are not rebuilt or restarted.
- That is the main benefit of a mesh: security and traffic policy changes centrally. Example implementations: Istio, Linkerd.


## The price

A mesh is not free.

Assumptions for the calculation: 20 ms of work in each service, 1.5 ms per proxy (measure these in your own mesh), a chain of sequential calls.

```mermaid
flowchart LR
    A[Service A] --> PA[proxy A<br/>+1.5 ms] --> PB[proxy B<br/>+1.5 ms] --> B[Service B]
```

| Services in the chain | Without mesh | With mesh | Added |
|---|---|---|---|
| 2 | 40 ms | 43 ms | 3 ms |
| 5 | 100 ms | 112 ms | 12 ms |
| 10 | 200 ms | 227 ms | 27 ms |

Memory: 200 pods × 50 MB per proxy is about 9.8 GB extra.


### Walkthrough

- Every call between services passes two extra proxies (client side and server side). Assuming 1.5 ms per proxy, a chain of 10 services gets +27 ms. The latency values are assumptions: measure them in a real mesh.
- Every instance gets its own proxy: 200 pods mean gigabytes of extra memory.
- Complexity adds to that: one more layer to configure, upgrade and debug.


## A scenario: a single policy for twenty services

The shop has grown to twenty services in three languages. The security team requires: all traffic between services is encrypted, failed calls are retried at most three times, and every service exposes metrics in a single format. Let us see how this looks without a mesh and with one.

### Without a mesh

Each team plugs in the library of its language. In three languages there are three different libraries with different settings. The requirement "at most three retries" turns into twenty places with settings, and half of the teams skip the update. Half a year later it turns out that in one service retries are disabled altogether, and in another there are ten attempts, and on a payment failure it causes a storm ([06 · Resilience](../06-resilience/overview.en.md)). To enable encryption, all services must be built and released.

### With a mesh

A proxy runs beside every service, and the control plane stores the policy: "mTLS is mandatory", "at most three retries for idempotent calls", "metrics are on". A policy change is one change in the control plane that reaches all proxies without rebuilding services. Observability is uniform: all proxies expose metrics the same way ([09 · Observability](../09-observability/overview.en.md)).

### What stays with services

A mesh does not know the business. It will not understand whether it is safe to repeat a charge request: the service knows that ([03 · Service communication](../03-communication/overview.en.md)). It will not replace the authorisation "a customer reads only their own orders" ([10 · Security](../10-security/overview.en.md)). It will not pass the trace context from an incoming request to an outgoing one. So idempotency, authorisation and context passing remain in services.

### How to choose between a library and a mesh

| Question | Leans to a library | Leans to a mesh |
|---|---|---|
| number of services | a few | dozens and more |
| number of languages | one or two | many |
| a platform team | none | exists |
| latency requirements | very strict | moderate |
| frequency of policy change | rare | frequent |

### What to consider when adopting

- Measure latency and memory before and after on a real service, not by advertised figures.
- Enable the mesh gradually: first one service or namespace, then the rest.
- Plan for control plane failure: proxies must keep working with the last configuration.
- Prepare a proxy upgrade procedure: it requires restarting pods.
- Prepare diagnostics: the error can be in the application, the proxy, a policy or a certificate.

### A typical sequence

1. Enable metric collection through the proxy (low risk, high value).
2. Enable mTLS in "permissive" mode (accepts both encrypted and plain traffic).
3. Switch to "strict" mode when all services are under the mesh.
4. Add routing, retry and timeout policies.
5. Use weight-based routing for canary releases ([12 · Deployment and releases](../12-deployment/overview.en.md)).

Such a ladder lowers the risk: each step can be stopped and reverted.

## When to use

| Situation | Approach |
|---|---|
| dozens of services in different languages | service mesh |
| one or two languages, few services | a library in code |
| mTLS and a policy for all without code changes | mesh |
| very strict latency | a library or no proxy |
| not suitable: adding a mesh "just in case" | price without benefit |

Comparison of approaches:

| Criterion | A library in code | Sidecar mesh | A gateway at the edge |
|---|---|---|---|
| many languages supported | hard | yes | yes (entry only) |
| centralised policy | no | yes | partly |
| latency and resources | small | higher | on one node |
| operational complexity | low | high | medium |
| service-to-service traffic | yes | yes | no |

The edge gateway is [05 · Gateway and service discovery](../05-gateway-and-discovery/overview.en.md); the platform is [Kubernetes](../../../kubernetes/overview.en.md).

## Try it yourself

1. In the sidecar example retries are turned off. What does the client see when 40% of service calls fail?
2. Why does the latency in the price calculation grow by 3 ms for two services and by 27 ms for ten?
3. A new, fifth proxy appears after the policy was pushed. What should happen?

<details><summary>Answers</summary>

1. Every failure reaches the client: on average 4 requests in 10 fail, but the service receives exactly as many calls as there were requests.
2. There is one hop fewer than there are services (1 and 9), and each adds two proxies of 1.5 ms: 3 and 27 ms.
3. The control plane must give it the current policy when it connects, not only on the next change.

</details>


## Common beginner mistakes

- ❌ Introducing a mesh into a system of three services.
- ❌ Stacking retries in code and in the proxy: the load multiplies.
- ❌ Not measuring the proxy's latency and memory.
- ❌ Assuming a mesh replaces authorisation in the service.
- ❌ Not planning for a control plane failure.

## Summary

- A sidecar moves cross-cutting concerns out of code into a proxy beside the service.
- A service mesh = a data plane (proxies) + a control plane (policies).
- A policy is changed centrally, without rebuilding services.
- The price: latency on hops, memory, operational complexity.
- A mesh is justified with many services and languages.

**Next:** how to evolve APIs and events without breaking consumers is in module [15 · Versioning and contract evolution](../15-versioning-and-evolution/overview.en.md).

## Related materials

- [Previous module: migrating from a monolith](../13-migration/overview.en.md)
- Next module: [15 · Versioning and contract evolution](../15-versioning-and-evolution/overview.en.md)
- [Resilience](../06-resilience/overview.en.md)
- [Security](../10-security/overview.en.md)
- [Kubernetes](../../../kubernetes/overview.en.md)

## Sources

- [Microsoft. Sidecar pattern](https://learn.microsoft.com/azure/architecture/patterns/sidecar)
- [Microsoft. Ambassador pattern](https://learn.microsoft.com/azure/architecture/patterns/ambassador)
- [Istio. What is Istio?](https://istio.io/latest/about/service-mesh/)
- [Linkerd. What is a service mesh?](https://linkerd.io/what-is-a-service-mesh/)
