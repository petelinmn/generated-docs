---
title: "Exercises: Gateway and service discovery"
lang: en
track: microservices
kind: module
doc: exercises
slug: 05-gateway-and-discovery
part: 1
tags: [api-gateway, bff, service-discovery, load-balancing, health-checks]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Exercises: Gateway and service discovery

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A registry with TTL

**Task:** Implement a registry where a record disappears if it is not renewed within `ttl` time units.

**Expected result:**

['a', 'b']  then  ['b']

<details><summary>Hint</summary>

Store an expiry moment for every record and compare it to the current time.

</details>

<details><summary>Solution</summary>

```python
class Registry:
    def __init__(self, ttl):
        self.ttl, self.now, self.expiry = ttl, 0, {}
    def register(self, addr):
        self.expiry[addr] = self.now + self.ttl
    def alive(self):
        return sorted(a for a, e in self.expiry.items() if e > self.now)

r = Registry(ttl=10)
r.register("a"); r.register("b")
print(r.alive())
r.now = 8
r.register("b")           # only "b" renews
r.now = 12
print(r.alive())
```

```text
['a', 'b']
['b']
```

The record `a` expired at moment 10 and is no longer returned; `b` is renewed until 18.

</details>

## 2. 🟡 A BFF for a partner

**Task:** Add a BFF for a partner who needs only `id` and `status`. How many calls to services does it need?

**Expected result:**

{'id': 7, 'status': 'paid'} calls = 1

<details><summary>Hint</summary>

One call to the orders service is enough, delivery is not needed.

</details>

<details><summary>Solution</summary>

```python
ORDER = {"id": 7, "status": "paid", "lines": [], "customer": {}}
calls = 0

def orders_api(oid):
    global calls
    calls += 1
    return ORDER

def partner_bff(oid):
    order = orders_api(oid)
    return {"id": order["id"], "status": order["status"]}

print(partner_bff(7), "calls =", calls)
```

```text
{'id': 7, 'status': 'paid'} calls = 1
```

A BFF calls only the services whose data its client needs.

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
