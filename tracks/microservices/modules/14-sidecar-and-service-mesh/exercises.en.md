---
title: "Exercises: Sidecar and service mesh"
lang: en
track: microservices
kind: module
doc: exercises
slug: 14-sidecar-and-service-mesh
part: 3
tags: [sidecar, service-mesh, ambassador, control-plane, mtls, istio]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Exercises: Sidecar and service mesh

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A proxy with retries

**Task:** A proxy retries a call up to 3 times on a temporary connection error. The service fails on the first two attempts. Find the client's result and the number of service calls. What changes if the service always fails?

**Expected result:** success after 3 calls; with a permanent failure an error after 4.

<details><summary>Hint</summary>

"Three retries" means attempts on top of the first one.

</details>

<details><summary>Solution</summary>

```mermaid
sequenceDiagram
    participant P as Proxy
    participant S as Service
    P->>S: attempt 1
    S--xP: error
    P->>S: retry 1
    S--xP: error
    P->>S: retry 2
    S-->>P: ok
```

| Service behaviour | Calls | Response to the client |
|---|---|---|
| fails twice, then works | 3 | ok |
| always fails | 4 (the first and three retries) | error |

The service code knows nothing about retries: the proxy does them. Only idempotent operations may be retried like this.

</details>


## 2. 🟡 Routing weights

**Task:** Design a canary split in a mesh: 90% of requests to v1 and 10% to v2. Where are the weights set and what happens to client services when the shares change? How many of 100 requests reach v2?

**Expected result:** 10 of 100 on average; the weights are set by a routing policy, clients do not change.

<details><summary>Hint</summary>

The client calls the service name, and the proxy picks the version.

</details>

<details><summary>Solution</summary>

```mermaid
flowchart LR
    CP[Control plane<br/>weights 90 / 10] -.-> P[client proxy]
    C[Client service] --> P
    P -->|90%| V1[payment v1]
    P -->|10%| V2[payment v2]
```

| Release step | v1 weight | v2 weight | Requests to v2 of 100 |
|---|---|---|---|
| start | 90 | 10 | about 10 |
| metrics are fine | 50 | 50 | about 50 |
| finish | 0 | 100 | 100 |
| rollback from any step | 100 | 0 | 0 |

The weights are set by a routing policy, not by service code; that is how a canary works in a mesh ([12 · Deployment and releases](../12-deployment/overview.en.md)). If one user needs the same version every time, the choice is made by a header or a hash, not at random per request.

</details>


## 3. 🔴 Is a mesh needed

**Task:** A company has 6 services in two languages, one team, and needs mTLS between services. Decide whether a service mesh is needed and justify it.

<details><summary>Hint</summary>

Compare price and benefit.

</details>

<details><summary>Solution</summary>

Most likely **no**: six services and two language ecosystems are supported by libraries; mTLS can be provided by the platform or a library with automatic certificate issuing. A mesh would add latency, memory and operational complexity without enough benefit. Revisit the decision when services and languages become many and policies have to change often for all teams ([10 · Security](../10-security/overview.en.md)).

</details>
