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
versions: "Python 3.13"
status: draft
updated: 2026-12-23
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

```python
import itertools

class Registry:
    """Service registry: instances register with a time-to-live and must renew it."""
    def __init__(self, ttl=10): self.ttl = ttl; self.now = 0; self.items = {}
    def register(self, service, address): self.items[(service, address)] = self.now + self.ttl
    def renew(self, service, address): self.register(service, address)
    def lookup(self, service):
        return sorted(a for (s, a), exp in self.items.items() if s == service and exp > self.now)

reg = Registry(ttl=10)
for addr in ("10.0.0.1", "10.0.0.2", "10.0.0.3"):
    reg.register("orders", addr)
print("t=0  instances:", reg.lookup("orders"))

reg.now = 8
reg.renew("orders", "10.0.0.1"); reg.renew("orders", "10.0.0.3")   # .2 stopped renewing (crashed)
reg.now = 12
print("t=12 instances:", reg.lookup("orders"))

# Client-side load balancing: rotate over what the registry returns.
rr = itertools.cycle(reg.lookup("orders"))
print("requests go to:", [next(rr) for _ in range(5)])
```

Output:

```text
t=0  instances: ['10.0.0.1', '10.0.0.2', '10.0.0.3']
t=12 instances: ['10.0.0.1', '10.0.0.3']
requests go to: ['10.0.0.1', '10.0.0.3', '10.0.0.1', '10.0.0.3', '10.0.0.1']
```

## When to use and when not

- ✅ Several clients need one entry and shared checks (authentication, limits).
- ✅ Service instances change (scaling, restarts): a registry or an orchestrator with discovery is needed.
- ❌ A gateway with business rules: it becomes a bottleneck and a point of disputes between teams.

## Levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | a gateway, BFF, registry and balancing on models |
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
