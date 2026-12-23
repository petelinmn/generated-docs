---
title: "A whole-system walkthrough"
lang: en
track: microservices
kind: module
doc: overview
slug: 19-case-study
part: 3
levels: [1, 2, 3, 4]
tags: [case-study, architecture, saga, outbox, idempotency, modular-monolith]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# A whole-system walkthrough

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The final module assembles the track's patterns into one online shop system: boundaries by capability, a gateway, a saga with compensations, idempotency, an outbox, a read projection, an end-to-end request id. Then it shows the order of introducing the patterns and a decision heuristic: when a modular monolith is enough, when a platform is needed, and when microservices are justified.

## Key ideas

- Patterns work together: each closes a risk created by another.
- Start with boundaries by business capability, not with technology.
- An operation across several services is a saga with compensations and idempotent steps.
- Events are published through an outbox; reads are built by projections.
- An end-to-end request id and metrics make the system understandable.
- Patterns are introduced as needed, not all at once.
- A selection heuristic: first a monolith with modules, a platform, then extracting services.

## Minimal example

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

## When to use and when not

- ✅ Assess a whole system by risks and the patterns that close them.
- ✅ Introduce patterns in order of team and platform maturity.
- ❌ Do not copy the architecture of a large company: its problems are not yours.
- ❌ Do not introduce patterns without the risk they close.

## Levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | an end-to-end order model, the order of introducing patterns, a selection heuristic |
| [2. Advanced](advanced.en.md) | a "risk → pattern → module" map, maturity stages |
| [3. Expert](expert.en.md) | whole-system decisions and trade-offs, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: multiple regions and cost](../18-multi-region-and-cost/overview.en.md)
- [Track overview](../../../microservices/overview.en.md)
- [System design: architecture styles](../../../system-design/modules/11-architecture-styles/overview.en.md)
- [Distributed systems](../../../distributed-systems/overview.en.md)
- [Track glossary](../../glossary.en.md)
