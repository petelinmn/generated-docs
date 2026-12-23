---
title: "Exercises: Migrating from a monolith"
lang: en
track: microservices
kind: module
doc: exercises
slug: 13-migration
part: 3
tags: [migration, strangler-fig, anti-corruption-layer, branch-by-abstraction, shadow-mode, monolith]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Exercises: Migrating from a monolith

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A percentage facade

**Task:** Implement a facade that sends a given percentage of requests to the new service (by a hash of the user identifier) and the rest to the monolith. For 1000 users and 10 % print the number of requests to the new service.

**Expected result:**

new service: 108 of 1000

<details><summary>Hint</summary>

Use md5 of the identifier modulo 100.

</details>

<details><summary>Solution</summary>

```python
import hashlib

def route(user_id, percent):
    bucket = int(hashlib.md5(user_id.encode()).hexdigest(), 16) % 100
    return "new" if bucket < percent else "monolith"

users = [f"user{i}" for i in range(1000)]
n = sum(route(u, 10) == "new" for u in users)
print(f"new service: {n} of {len(users)}")
```

```text
new service: 108 of 1000
```

The same user always lands on the same handler, so behaviour does not "flicker".

</details>

## 2. 🟡 A translation layer

**Task:** Write `from_legacy(row)` for the row `{"ORD_ST": "P", "AMT_C": 2599}`: status `P` is paid, `N` is new; the amount in cents is converted to a number with two decimals.

**Expected result:**

paid 25.99

<details><summary>Hint</summary>

A status mapping dict and division by 100.

</details>

<details><summary>Solution</summary>

```python
STATUS = {"P": "paid", "N": "new"}

def from_legacy(row):
    return STATUS[row["ORD_ST"]], row["AMT_C"] / 100

status, amount = from_legacy({"ORD_ST": "P", "AMT_C": 2599})
print(status, amount)
```

```text
paid 25.99
```

The knowledge of codes and scale is in one place.

</details>

## 3. 🔴 A migration plan

**Task:** An online shop monolith has orders, stock, payment, reviews and mailings. Propose the order of extracting the first two parts and justify it.

<details><summary>Hint</summary>

Boundaries, change frequency, risk.

</details>

<details><summary>Solution</summary>

First **reviews** or **mailings**: clear boundaries, few links to the core, low risk, a good testing ground for the facade, observability and releases ([05 · Gateway and service discovery](../05-gateway-and-discovery/overview.en.md), [09 · Observability](../09-observability/overview.en.md), [12 · Deployment and releases](../12-deployment/overview.en.md)). Then **stock** (separate scaling requirements and its own data), with a shadow computation of stock levels and synchronisation by events ([07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md)). Orders and payment, as the business core, are left for later, when the infrastructure and the team's experience are ready.

</details>
