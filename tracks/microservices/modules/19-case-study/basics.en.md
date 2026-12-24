---
title: "A whole-system walkthrough: basics"
lang: en
track: microservices
kind: module
doc: basics
slug: 19-case-study
part: 3
tags: [case-study, architecture, saga, outbox, idempotency, modular-monolith]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# A whole-system walkthrough: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

The previous modules examined the patterns one by one. In a real system they work together: a saga without idempotency creates duplicates, events without an outbox get lost, services without observability are unmanageable. The module assembles them in one order model and shows the order of introduction. By the end the reader can:

- trace a request through the system and name the pattern that closes each risk;
- introduce the patterns in a sensible order;
- decide whether microservices are needed in a specific situation.

The module relies on the whole track: boundaries ([02 · Decomposition](../02-decomposition/overview.en.md)), communication ([03 · Service communication](../03-communication/overview.en.md)), data ([04 · Data in microservices](../04-data-management/overview.en.md)), the gateway ([05 · Gateway and service discovery](../05-gateway-and-discovery/overview.en.md)), resilience ([06 · Resilience](../06-resilience/overview.en.md)), sagas ([07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md)), events ([08 · Event-driven architecture](../08-event-driven/overview.en.md)), observability ([09 · Observability](../09-observability/overview.en.md)), security ([10 · Security](../10-security/overview.en.md)), testing ([11 · Testing](../11-testing/overview.en.md)), deployment ([12 · Deployment and releases](../12-deployment/overview.en.md)), migration ([13 · Migration from a monolith](../13-migration/overview.en.md)), the mesh ([14 · Sidecar and service mesh](../14-sidecar-and-service-mesh/overview.en.md)), contracts ([15 · Versioning and contract evolution](../15-versioning-and-evolution/overview.en.md)), organisation ([16 · Organization and ownership](../16-organization/overview.en.md)), anti-patterns ([17 · Anti-patterns](../17-antipatterns/overview.en.md)) and regions ([18 · Multi-region and cost](../18-multi-region-and-cost/overview.en.md)).

## The online shop system

The track's running example is an online shop: orders, stock, payment, shipping ([01 · What microservices are](../01-what-are-microservices/overview.en.md)). Boundaries are drawn by capability ([02 · Decomposition](../02-decomposition/overview.en.md)): "checkout", "stock", "payment". A request goes like this:

```mermaid
flowchart LR
    C[Client] --> GW[Gateway: authentication, idempotency key]
    GW --> O[Orders: saga]
    O --> S[Stock: reservation]
    O --> P[Payment: charge]
    O -->|outbox| B[(Event broker)]
    B --> R[Projection: order reads]
```

Below is the same path in one model.

```python
# End to end: gateway -> orders saga (stock, payment) with idempotency key, outbox events and a read model.
import itertools

stock = {"book": 3}
payments, orders, outbox, seen_keys, logs = {}, {}, [], {}, []
order_ids = itertools.count(1)
CARD_OK = True

def log(cid, msg): logs.append(f"[{cid}] {msg}")

def reserve(sku, cid):
    if stock[sku] <= 0:
        raise RuntimeError("out of stock")
    stock[sku] -= 1; log(cid, "stock reserved")

def release(sku, cid):
    stock[sku] += 1; log(cid, "stock released (compensation)")

def charge(oid, cid):
    if not CARD_OK:
        raise RuntimeError("card declined")
    payments[oid] = "paid"; log(cid, "payment taken")

def place_order(sku, idem_key):
    if idem_key in seen_keys:                          # idempotency: a retry returns the first result
        return seen_keys[idem_key]
    oid = next(order_ids)
    cid = f"req-{oid}"                                  # correlation id, passed to every step
    try:
        reserve(sku, cid)
        try:
            charge(oid, cid)
        except RuntimeError:
            release(sku, cid)                          # saga compensation
            raise
        orders[oid] = "confirmed"
        outbox.append({"event": "OrderConfirmed", "order": oid})   # same unit of work as the state change
        result = f"order {oid} confirmed"
    except RuntimeError as e:
        orders[oid] = "rejected"
        result = f"order {oid} rejected: {e}"
    seen_keys[idem_key] = result
    return result

print(place_order("book", "k1"))
print(place_order("book", "k1"), "(retry, same key)")
CARD_OK = False
print(place_order("book", "k2"))
CARD_OK = True
print(place_order("book", "k3"))
print(place_order("book", "k4"))
print(place_order("book", "k5"))
print("stock:", stock, "| orders:", orders)
read_model = {}                                        # projection built from the outbox events
for e in outbox:
    read_model[e["order"]] = "confirmed"
print("events published:", len(outbox), "| read model:", read_model)
print("log lines for req-2 (the declined one):")
print("\n".join("  " + l for l in logs if l.startswith("[req-2]")))
```

Output:

```text
order 1 confirmed
order 1 confirmed (retry, same key)
order 2 rejected: card declined
order 3 confirmed
order 4 confirmed
order 5 rejected: out of stock
stock: {'book': 0} | orders: {1: 'confirmed', 2: 'rejected', 3: 'confirmed', 4: 'confirmed', 5: 'rejected'}
events published: 3 | read model: {1: 'confirmed', 3: 'confirmed', 4: 'confirmed'}
log lines for req-2 (the declined one):
  [req-2] stock reserved
  [req-2] stock released (compensation)
```

### Walkthrough

- **Order 1** went through: reservation, payment, confirmation. **A repeated request with the same key** returned the earlier result (`order 1 confirmed`) and did not create a second order: this is idempotency ([03 · Service communication](../03-communication/overview.en.md)).
- **Order 2**: the card was declined. Stock was reserved, payment failed, the compensation `stock released` runs ([07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md)); the order is rejected, the stock is returned.
- **Orders 3 and 4** were confirmed, the stock ran out (`book: 0`). **Order 5** was rejected: no goods. The reservation is made before payment, so payment is not charged for goods that do not exist.
- The confirmed orders wrote events to the `outbox` in the same action as the state (3 events). The projection built a read model from the events (`read model`): reads lag behind writes, but can be rebuilt ([08 · Event-driven architecture](../08-event-driven/overview.en.md)).
- The log lines for `req-2` show the whole history of one request by the end-to-end identifier ([09 · Observability](../09-observability/overview.en.md)). For the broker and services the same value is passed in headers.

## Which pattern closes which risk

| Risk | Pattern | Module |
|---|---|---|
| services are coupled, cannot change independently | boundaries by capability, database per service | [02 · Decomposition](../02-decomposition/overview.en.md), [04 · Data in microservices](../04-data-management/overview.en.md) |
| a service is slow or unavailable | timeouts, retries with backoff, circuit breaker | [06 · Resilience](../06-resilience/overview.en.md) |
| an operation across several services | a saga with compensations | [07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md) |
| an event lost between the write and publication | outbox | [07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md) |
| duplicate messages and retries | idempotent consumers and keys | [03 · Service communication](../03-communication/overview.en.md) |
| cannot tell where it failed | logs, metrics, tracing | [09 · Observability](../09-observability/overview.en.md) |
| an untrusted network | authentication at the entry, authorisation in services, mTLS | [10 · Security](../10-security/overview.en.md) |
| breakage at seams | contract tests | [11 · Testing](../11-testing/overview.en.md) |
| a risky release | canary, feature flags | [12 · Deployment and releases](../12-deployment/overview.en.md) |
| interfaces change | compatible contract evolution | [15 · Versioning and contract evolution](../15-versioning-and-evolution/overview.en.md) |
| teams wait for each other | team boundaries = service boundaries | [16 · Organization and ownership](../16-organization/overview.en.md) |

## The order of introduction

Everything need not be introduced at once. A realistic path:

1. A **modular monolith** with clear module boundaries.
2. A **platform**: automated release, logs, metrics, on-call ([09 · Observability](../09-observability/overview.en.md), [12 · Deployment and releases](../12-deployment/overview.en.md)).
3. **Extracting the first services** gradually (strangler fig, [13 · Migration from a monolith](../13-migration/overview.en.md)).
4. As it grows: sagas and outbox, contract tests, a gateway, resilience.
5. At large scale: a mesh, regions, FinOps ([14 · Sidecar and service mesh](../14-sidecar-and-service-mesh/overview.en.md), [18 · Multi-region and cost](../18-multi-region-and-cost/overview.en.md)).

Each next step is justified only by a problem that has appeared and that it solves.

## Are microservices needed

```python
# A decision helper: a heuristic, not a law. It encodes the questions from the whole track.
def recommend(teams, independent_releases_needed, boundaries_clear, can_operate):
    if teams <= 1 or not independent_releases_needed:
        return "modular monolith"
    if not boundaries_clear:
        return "modular monolith first; find boundaries, then extract"
    if not can_operate:
        return "build the platform first (CI/CD, observability, on-call), then extract"
    return "microservices, extracted gradually (strangler fig)"

cases = {
    "startup, 1 team":                   (1, False, False, False),
    "5 teams, unclear domain":           (5, True,  False, True),
    "5 teams, clear domain, no platform":(5, True,  True,  False),
    "12 teams, clear domain, platform":  (12, True, True,  True),
}
for name, args in cases.items():
    print(f"{name:36} -> {recommend(*args)}")
```

Output:

```text
startup, 1 team                      -> modular monolith
5 teams, unclear domain              -> modular monolith first; find boundaries, then extract
5 teams, clear domain, no platform   -> build the platform first (CI/CD, observability, on-call), then extract
12 teams, clear domain, platform     -> microservices, extracted gradually (strangler fig)
```

### Walkthrough

- A startup with one team stays on a modular monolith.
- Five teams with an unclear domain: first look for boundaries inside the monolith, then extract.
- Five teams with a clear domain but no platform: first the platform (release, observability, on-call), and only then services.
- Twelve teams with a clear domain and a platform: microservices, extracted gradually.
- This is a heuristic: it encodes the questions of the whole track ([01 · What microservices are](../01-what-are-microservices/overview.en.md), [13 · Migration from a monolith](../13-migration/overview.en.md), [16 · Organization and ownership](../16-organization/overview.en.md), [17 · Anti-patterns](../17-antipatterns/overview.en.md)) and does not replace the analysis of a specific situation.

## A scenario: the first twelve months

To see how patterns are introduced over time, let us follow a fictional but typical path of a shop. This illustrates the order of decisions, not a report on a real company.

### Months 1–3: a monolith with modules

One team releases a modular monolith: orders, stock, payment are separate modules with clear interfaces inside. Transactions are ordinary, observability is logs and a few metrics. There are no distributed-system patterns and they are not needed: operations are atomic, there is one release. The team learns to identify boundaries by capability ([02 · Decomposition](../02-decomposition/overview.en.md)).

### Months 4–6: growth and a platform

There are three teams now and releases get in each other's way. The decision is not microservices at once but a platform: automated release, structured logs, metrics with percentiles, on-call ([09 · Observability](../09-observability/overview.en.md), [12 · Deployment and releases](../12-deployment/overview.en.md)). They measure the share of releases with several teams and the time from commit to production. The monolith's modules confirm the boundaries: changes mostly touch one module.

### Months 7–9: the first services

Reviews and mailings are extracted from the monolith: weakly coupled parts ([13 · Migration from a monolith](../13-migration/overview.en.md)). A gateway, a database per service, timeouts and retries and contract tests at the first seams appear ([05 · Gateway and service discovery](../05-gateway-and-discovery/overview.en.md), [06 · Resilience](../06-resilience/overview.en.md), [11 · Testing](../11-testing/overview.en.md)). The team meets eventual consistency and idempotency for the first time ([03 · Service communication](../03-communication/overview.en.md)).

### Months 10–12: consistency and releases

Checkout touches several services, so a saga with compensations and an outbox are introduced ([07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md)). Releases become canary, risky features are hidden behind flags ([12 · Deployment and releases](../12-deployment/overview.en.md)). Event contracts pass compatibility checks ([15 · Versioning and contract evolution](../15-versioning-and-evolution/overview.en.md)). Team boundaries are fitted to services ([16 · Organization and ownership](../16-organization/overview.en.md)).

### What was not introduced and why

| What | Why it is not needed at this stage |
|---|---|
| a service mesh | few services and languages, libraries cope ([14 · Sidecar and service mesh](../14-sidecar-and-service-mesh/overview.en.md)) |
| several regions | customers are near, the availability requirement is moderate ([18 · Multi-region and cost](../18-multi-region-and-cost/overview.en.md)) |
| event sourcing | no domain where history is valuable in itself ([08 · Event-driven architecture](../08-event-driven/overview.en.md)) |
| extracting the core (orders and payment) | boundaries are still being refined, the risk is maximal |

### Which questions were asked at each step

1. Which problem are we solving now?
2. What is the simplest technique that solves it?
3. What must be in place beforehand (a platform, monitoring)?
4. How will we know it got better?
5. How to roll back if not?

### Why this path is sustainable

Each step solves a problem already felt, is released in small portions and is accompanied by measurement. The team accumulates experience along with complexity. No patterns appear "for growth" that cost money and give no benefit. And there is no "migration moment": the system evolves continuously ([13 · Migration from a monolith](../13-migration/overview.en.md), [17 · Anti-patterns](../17-antipatterns/overview.en.md)).

### What this path teaches

Microservices are not a goal but a means to remove specific limitations. The path from a monolith to services consists of decisions that can be justified, measured and, if necessary, undone. If at some point the monolith has stopped hindering, further splitting is not required.

## When to use

| Situation | What to do |
|---|---|
| one team, no need for independent releases | a modular monolith |
| several teams hinder each other | look for boundaries, build a platform, extract |
| an operation across several services must be arranged | a saga, outbox, idempotency |
| you need to know where it failed | logs with a shared id, metrics, tracing |
| not suitable: copying the architecture of a large company | its problems and resources are not yours |

Comparison of architecture approaches:

| Criterion | Modular monolith | Microservices | Distributed monolith |
|---|---|---|---|
| independent teams | limited | yes | no |
| operational complexity | low | high | high |
| consistency | transactions | sagas, eventual | mixed |
| when appropriate | small and medium teams | many teams, clear boundaries | almost never |

## Try it yourself

1. In the end-to-end model send a repeated request with a new key (`k1-retry`). What happens to the stock and the events?
2. In the "Are microservices needed" model set 8 teams, a clear domain, a platform exists, but independent releases are not needed. What is the recommendation?
3. What changes in the log of order 2 if payment succeeds?

<details><summary>Answers</summary>

1. A second order is created (`order 2 confirmed`), the stock drops to 1, there are two events: without the same key the system cannot tell a repeat from a new order. So the key must be created by the client and resent unchanged.
2. `modular monolith`: independent releases are not needed, so there is no need to pay for distribution.
3. The compensation line (`stock released`) will not appear: there will be `stock reserved` and `payment taken`.

</details>

## Common beginner mistakes

- ❌ Introducing all the patterns at once.
- ❌ Copying the architecture of a large company.
- ❌ Starting with technology instead of boundaries by capability.
- ❌ Building services without a platform and observability.
- ❌ Not checking that teams and boundaries match.

## Summary

- Patterns work together: each closes a risk arising from another.
- An operation across several services: a saga, idempotency, outbox.
- Observability and security are part of the system, not an add-on.
- Patterns are introduced as needed: monolith, platform, extraction, scale.
- Microservices are justified by many teams, clear boundaries and a mature platform.

**Next:** consolidation — the quiz and exercises of this module; then it is worth returning to the [track overview](../../overview.en.md) and going through the material where there are gaps.

## Related materials

- [Previous module: multiple regions and cost](../18-multi-region-and-cost/overview.en.md)
- [Track overview](../../../microservices/overview.en.md)
- [System design: architecture styles](../../../system-design/modules/11-architecture-styles/overview.en.md)
- [Distributed systems](../../../distributed-systems/overview.en.md)

## Sources

- [Microsoft. Microservices architecture style](https://learn.microsoft.com/azure/architecture/guide/architecture-styles/microservices)
- [Martin Fowler. Microservices](https://martinfowler.com/articles/microservices.html)
- [Microservices.io. Pattern language](https://microservices.io/patterns/index.html)
- [Sam Newman. Building Microservices (2nd ed.), O'Reilly 2021](https://www.oreilly.com/library/view/building-microservices-2nd/9781492034018/)
