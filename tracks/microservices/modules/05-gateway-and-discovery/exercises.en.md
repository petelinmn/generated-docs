---
title: "Exercises: Gateway and service discovery"
lang: en
track: microservices
kind: module
doc: exercises
slug: 05-gateway-and-discovery
part: 1
tags: [api-gateway, bff, service-discovery, load-balancing, health-checks]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Exercises: Gateway and service discovery

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A registry with TTL

**Task:** the registry removes a record if it is not renewed within 10 time units. Instances `a` and `b` registered at time 0, at time 8 only `b` renewed. What does a lookup return at times 0, 12 and 20?

<details><summary>Hint</summary>

For each record work out when it expires.

</details>

<details><summary>Solution</summary>

| Instance | Expires after renewals |
|---|---|
| `a` | 10 |
| `b` | 18 |

| Time | Lookup result |
|---|---|
| 0 | a, b |
| 12 | b |
| 20 | empty |

</details>


## 2. 🟡 A BFF for a partner

**Task:** design a BFF response for a partner who needs only the order number and status. Draw the exchange and say how many service calls are needed.

<details><summary>Hint</summary>

Is delivery needed?

</details>

<details><summary>Solution</summary>

```mermaid
sequenceDiagram
    participant P as Partner
    participant B as Partner BFF
    participant O as Orders
    P->>B: order 7
    B->>O: order 7
    O-->>B: full order data
    B-->>P: id = 7, status = paid
```

One call. A BFF calls only the services whose data its client needs and returns only the needed fields: the partner does not see the rest.

</details>


## 3. 🔴 Health checks

**Task:** For the orders service (it depends on a database and the payments service) propose what to put in liveness and what in readiness, and explain the choice.

<details><summary>Hint</summary>

Liveness must not depend on external systems.

</details>

<details><summary>Solution</summary>

- **Liveness:** only the state of the process (does it respond, is the main loop not hung). Do not check external systems: a database failure must not restart all instances.
- **Readiness:** readiness to take requests: is the cache warm, is there a database connection. Payments being unavailable does not take the instance out of rotation: orders can be accepted, and the payment is retried later (call resilience, 06 · Resilience).
- The result: a restart cures a hung process, while unavailable dependencies are handled by call resilience, not by restarts.

</details>
