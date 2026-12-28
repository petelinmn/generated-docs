---
title: "Sidecar and service mesh"
lang: en
track: microservices
kind: module
doc: overview
slug: 14-sidecar-and-service-mesh
part: 3
levels: [1, 2, 3, 4]
tags: [sidecar, service-mesh, ambassador, control-plane, mtls, istio]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Sidecar and service mesh

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Retries, encryption, metrics and routing are needed by every service. Writing them in every service in every language is expensive and leads to divergence. The sidecar pattern moves them into a proxy beside the service, and a service mesh unites such proxies under common control: a policy changes in one place and reaches everyone. The price is extra latency, resources and operational complexity.

## Key ideas

- Cross-cutting concerns (retries, timeouts, mTLS, metrics) are not business logic.
- A sidecar is a separate proxy process beside each service instance.
- The service talks to the proxy and the proxy talks to other proxies; the service code stays simple.
- A service mesh = a data plane (proxies) + a control plane (policies).
- A policy (mTLS, retries, routes) is changed centrally, without rebuilding services.
- The price: latency on every hop, memory for proxies, new complexity.
- A mesh is justified with many services and languages; a small system is fine with a library.

## Minimal example

A proxy next to the service takes over retries and metrics while the service code stays plain.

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


## When to use and when not

- ✅ Dozens of services in different languages: uniform retries, mTLS and metrics without code changes.
- ✅ A centralised security and traffic policy is needed.
- ❌ A small system of a few services: a library is simpler.
- ❌ Strict latency requirements: each hop through a proxy adds time.

## Levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | sidecar and the control plane on diagrams, the price of a proxy |
| [2. Advanced](advanced.en.md) | ambassador, proxies without a sidecar (ambient), comparison with a library, routing |
| [3. Expert](expert.en.md) | mesh gotchas, operation, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: migrating from a monolith](../13-migration/overview.en.md)
- Next module: [15 · Versioning and contract evolution](../15-versioning-and-evolution/overview.en.md)
- [Resilience](../06-resilience/overview.en.md)
- [Security](../10-security/overview.en.md)
- [Kubernetes](../../../kubernetes/overview.en.md)
- [Track glossary](../../glossary.en.md)
