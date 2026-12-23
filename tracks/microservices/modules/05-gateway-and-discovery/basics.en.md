---
title: "Gateway and service discovery: basics"
lang: en
track: microservices
kind: module
doc: basics
slug: 05-gateway-and-discovery
part: 1
tags: [api-gateway, bff, service-discovery, load-balancing, health-checks]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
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

Different clients need different data. A web order page needs the full set: composition, customer, history. A mobile app on a slow network needs only status, total and delivery date. A **BFF** (backend for frontend) is a separate gateway for each kind of client, assembling data exactly for its screens.

```python
# One gateway, two clients: a generic API versus a backend-for-frontend (BFF).
ORDER = {"id": 7, "status": "paid", "lines": [{"sku": "book", "qty": 2, "price": 20.0}], "audit": "x" * 200,
         "customer": {"name": "Ada", "address": "10 Downing St", "history": list(range(50))}}
calls = 0
def orders_api(oid):  global calls; calls += 1; return ORDER
def delivery_api(oid): global calls; calls += 1; return {"eta": "2026-12-30"}

def web_bff(oid):
    order, delivery = orders_api(oid), delivery_api(oid)
    return {"id": order["id"], "status": order["status"], "lines": order["lines"],
            "customer": order["customer"], "eta": delivery["eta"]}

def mobile_bff(oid):
    order, delivery = orders_api(oid), delivery_api(oid)
    total = sum(l["qty"] * l["price"] for l in order["lines"])
    return {"id": order["id"], "status": order["status"], "total": total, "eta": delivery["eta"]}

for name, bff in (("web", web_bff), ("mobile", mobile_bff)):
    calls = 0
    body = bff(7)
    print(f"{name:7} backend calls={calls}, fields={sorted(body)}, size={len(str(body))} chars")
```

Output:

```text
web     backend calls=2, fields=['customer', 'eta', 'id', 'lines', 'status'], size=361 chars
mobile  backend calls=2, fields=['eta', 'id', 'status', 'total'], size=63 chars
```

### Walk-through

- Both BFFs call two services (`backend calls=2`): orders and delivery. Assembling the answer is done by the BFF, not by the client.
- The web variant returns five fields (361 characters), including the customer profile and the order composition.
- The mobile variant returns four fields and an already computed `total` (63 characters): six times less data for a slow network.
- A shared gateway for all clients has to return the maximum or grow complicated with "which fields are needed" parameters. A BFF is simpler: each belongs to the client's team, and it changes it together with the interface.
- The risk of BFFs is duplicated logic between them; shared logic is moved into services below, not into a library between gateways.

## Service discovery

Service instances keep changing: scaling adds new ones, restarts change addresses, failures remove old ones. An address hard-coded in configuration soon becomes stale. **Service discovery** solves "where does service X live now": on start, instances register in a **registry** (service registry), and clients ask the registry for the addresses of live instances.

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

### Walk-through

- At `t=0` three `orders` instances are registered.
- Every record has a **time to live** (TTL, 10 units): the instance must renew it periodically (heartbeat). By moment 8 only `.1` and `.3` renewed: `.2` "crashed" and did not.
- At `t=12` the record of `.2` expired, and the registry does not return it (`['10.0.0.1', '10.0.0.3']`). Without human intervention the dead instance dropped out.
- The client, having the list, **balances** requests among the live ones: round robin (`.1`, `.3`, `.1`, …). This is called client-side balancing.
- The registry is a critical component: its unavailability must not stop work. Clients cache the last list they received, and the registry is run as a cluster.

In Kubernetes this role is played by a Service and DNS: the orchestrator watches instance health and updates the list of addresses, and the client needs only the service name ([Kubernetes](../../../kubernetes/overview.en.md)).

## Load balancing

When there are several instances, one must decide who takes the next request.

| Strategy | How it works | Weak spot |
|---|---|---|
| round robin | instances in turn | ignores different speed and load |
| least loaded | the request goes to whoever frees first | needs load accounting |
| random | a random instance | possible uneven skew |
| by key hash | the same key goes to the same instance | unevenness with unequal keys |

```python
import random

def simulate(policy, requests=3000, seed=2):
    """Three instances, one is 4x slower. Each request takes `cost` ms on its instance."""
    rnd = random.Random(seed)
    speed = {"a": 1.0, "b": 1.0, "c": 4.0}        # c is slow
    free_at = {k: 0.0 for k in speed}             # when the instance becomes free
    names = list(speed); rr = 0; total_wait = 0.0; t = 0.0
    for _ in range(requests):
        t += rnd.expovariate(1 / 2.2)             # arrival
        if policy == "round-robin":
            pick = names[rr % 3]; rr += 1
        else:                                      # least-loaded: the instance that frees first
            pick = min(names, key=lambda k: free_at[k])
        start = max(t, free_at[pick])
        total_wait += start - t
        free_at[pick] = start + 3.0 * speed[pick]
    return total_wait / requests

for p in ("round-robin", "least-loaded"):
    print(f"{p:13} average wait in queue: {simulate(p):8.1f} ms")
```

Output:

```text
round-robin   average wait in queue:    894.2 ms
least-loaded  average wait in queue:      0.7 ms
```

### Walk-through

- One of three instances is four times slower than the others. With round robin it gets a third of the requests that it cannot process: the queue grows, and the average wait is about 894 ms.
- With least loaded the slow instance gets fewer requests, and the wait is under a millisecond (0.7 ms).
- The conclusion: round robin is good for equal instances and short requests; with inequality, load-aware balancing is better. Health checks complement the balancer: an instance that fails a check is taken out of rotation.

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

1. In the registry model stop renewing for `.1` too. Which addresses does `lookup` return at moment 12 and what do clients get?
2. Add a third client (a partner) to `bff` who needs only `id` and `status`. How many calls to services does it make?
3. In `balance` make the slow instance three times slower (`3.0`) instead of four. How does the average wait change with round robin?

<details><summary>Answers</summary>

1. One address `10.0.0.3` remains: all requests go to it, and it may not cope: losing instances increases the load on the remaining ones.
2. It still calls orders, but does not have to call delivery: one call is enough. A BFF calls only what its client needs.
3. The average wait with round robin falls to about 395 ms (instead of 894), but stays huge: the slow instance needs 9 ms per request while about one request arrives for it every 6.6 ms, so it is still overloaded. Least loaded gives 0.6 ms. Inequality of instances makes round robin unstable while the speed of any instance is below its share of the flow.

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
