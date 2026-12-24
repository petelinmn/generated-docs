---
title: "Testing microservices: basics"
lang: en
track: microservices
kind: module
doc: basics
slug: 11-testing
part: 2
tags: [testing, contract-testing, test-pyramid, component-test, test-double, consumer-driven-contract]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Testing microservices: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

In a monolith one run checks the integration. In microservices services ship independently ([01 · What microservices are](../01-what-are-microservices/overview.en.md)), and breakage more often occurs at a seam: the provider renamed a field and the consumer did not notice. The module explains how to test such a system quickly and reliably. By the end the reader can:

- distribute tests along a pyramid;
- explain why hand-written stubs "age";
- write a consumer contract test and verify the provider.

The module relies on service boundaries ([02 · Decomposition](../02-decomposition/overview.en.md)), calls between them ([03 · Service communication](../03-communication/overview.en.md)) and the need for independent releases ([01 · What microservices are](../01-what-are-microservices/overview.en.md)).

## The test pyramid

An analogy: quality control at a factory. Every part is checked quickly and cheaply on a machine (unit tests), assemblies on a bench (integration), the finished car on a track (end-to-end). Few go on the track: it is long and expensive.

```mermaid
flowchart TB
    E[End-to-end: few, slow]
    I[Integration and component: medium]
    U[Unit: many, fast]
    E --- I --- U
```

```python
# Test pyramid: many fast unit tests, fewer integration tests, a few end-to-end ones.
tests = [("unit", 0.002)] * 200 + [("integration", 0.3)] * 30 + [("e2e", 12.0)] * 6
total = {}
count = {}
for kind, t in tests:
    total[kind] = total.get(kind, 0) + t
    count[kind] = count.get(kind, 0) + 1
for kind in ("unit", "integration", "e2e"):
    print(f"{kind:12} count={count[kind]:3}  time={total[kind]:6.1f}s")
print(f"total time = {sum(total.values()):.1f}s")
inverted = [("unit", 0.002)] * 6 + [("e2e", 12.0)] * 200
print(f"inverted pyramid time = {sum(t for _, t in inverted):.1f}s")
```

Output:

```text
unit         count=200  time=   0.4s
integration  count= 30  time=   9.0s
e2e          count=  6  time=  72.0s
total time = 81.4s
inverted pyramid time = 2400.0s
```

### Walkthrough

- 200 unit tests take 0.4 s, 30 integration tests 9 s, 6 end-to-end tests 72 s: 81.4 s in total.
- End-to-end tests are 3 % by count but almost 90 % of the time. Hence there are few of them.
- An "inverted pyramid" (200 end-to-end and 6 unit tests) takes 2400 s, 40 minutes per commit: feedback is lost.
- Unit tests check service logic; integration tests check work with a database and a broker; end-to-end tests check a few main scenarios through the whole system.

## Stubs age

To test the orders service without the customers service a **test double** is used: a stub replacing the dependency. The danger: the stub is written by the consumer from memory and does not change along with the provider.

```python
# Why mocks drift: a hand-written fake keeps passing after the real provider changes.
class RealCustomers:                      # provider v2: field renamed to full_name
    def get(self, cid):
        return {"id": cid, "full_name": "Ada Lovelace"}

class FakeCustomers:                      # consumer's stale assumption
    def get(self, cid):
        return {"id": cid, "name": "Ada Lovelace"}

def greeting(customers, cid):
    return "Hello, " + customers.get(cid)["name"]

print("with fake:", greeting(FakeCustomers(), 1))
try:
    print("with real:", greeting(RealCustomers(), 1))
except KeyError as e:
    print("with real: KeyError", e)
```

Output:

```text
with fake: Hello, Ada Lovelace
with real: KeyError 'name'
```

### Walkthrough

- The provider renamed the field `name` to `full_name`. The consumer's stub does not know and keeps returning `name`.
- The test with the stub passes (`with fake: Hello, Ada Lovelace`), while the real integration fails (`KeyError 'name'`). The tests are green, the system is broken: a false sense of safety.
- The cure is to verify the stub against the real provider. This is what contract tests do.

## Contract tests

A **contract test** records expectations: the consumer describes what it needs (which fields and types); the contract is stored next to the code; the provider is verified in its own build against the contracts of all consumers. The approach is called **consumer-driven contracts**.

```python
# Consumer-driven contract: the consumer states what it needs; the provider is verified against it.
CONTRACT = {"endpoint": "get_customer", "needs": {"id": int, "name": str}}

def verify(provider, contract):
    response = getattr(provider, contract["endpoint"])(1)
    problems = []
    for field, typ in contract["needs"].items():
        if field not in response:
            problems.append(f"missing field '{field}'")
        elif not isinstance(response[field], typ):
            problems.append(f"field '{field}' is not {typ.__name__}")
    return problems or ["ok"]

class ProviderV1:
    def get_customer(self, cid): return {"id": cid, "name": "Ada", "vip": True}   # extra field is fine

class ProviderV2:
    def get_customer(self, cid): return {"id": cid, "full_name": "Ada"}           # breaking rename

print("v1:", verify(ProviderV1(), CONTRACT))
print("v2:", verify(ProviderV2(), CONTRACT))
```

Output:

```text
v1: ['ok']
v2: ["missing field 'name'"]
```

### Walkthrough

- The contract says: the consumer needs `id` (integer) and `name` (string).
- Provider v1 also returns a `vip` field: an extra field does not violate the contract, the result is `ok`.
- Provider v2 renamed `name`: the check finds the violation (`missing field 'name'`) in the provider's build, before release. The breakage is caught without running the whole system.
- The contract describes only what the consumer actually uses. The provider is free to change everything else.

## Other kinds of tests

| Kind | What it checks | Speed |
|---|---|---|
| unit | the logic of a function or class | ms |
| component | one service as a whole, neighbours replaced | seconds |
| contract | compatibility at a seam | seconds |
| integration | work with a real database, broker | seconds |
| end-to-end | a scenario through the whole system | minutes |

## A scenario: renaming a field in the customers service

The customers team decided to rename the field `name` to `full_name`. Let us see what happens with different testing strategies.

### End-to-end tests only

To notice the breakage the whole environment must be brought up: customers, orders, payment, the gateway. The end-to-end checkout test will fail, but after twenty minutes and with the message "500 error at the gateway". To understand that the renamed field is to blame the developer walks through the logs of several services. Moreover the environment is shared: while someone else rolls out their version, the test fails for a foreign reason. Teams stop trusting red.

### Stubs without contracts

The orders team uses a customer stub written half a year ago. Its tests are green. The customers team releases the change, and their tests are green too. The breakage shows up only in production: orders read `name`, which no longer exists. This is the worst case: the error is found by users.

### Contract tests

The orders team published a contract: "I need `id` and `name`". In the customers service build the contract check fails minutes after the commit with the message "missing field name". The developer immediately sees whom the change affects and chooses the safe path: add `full_name` beside the old field, wait until orders move over, and only then remove `name` ([15 · Versioning and contract evolution](../15-versioning-and-evolution/overview.en.md)). The whole cycle is inside one build, with no shared environment.

### How to distribute effort

| Level | What we check | Approximate share |
|---|---|---|
| unit | calculation logic, rules | the majority |
| component | a service as a whole with neighbours replaced | a noticeable part |
| contract | every seam between services | one set per seam |
| end-to-end | 2–5 main scenarios | very few |

### What to check in a contract

A contract describes what the consumer actually uses: fields, their types, response codes, not the provider's whole schema. The narrower the contract, the more freely the provider changes the rest. If the consumer needs only `name`, adding ten new fields does not violate the contract.

### Tests and data

A test creates the data it needs itself and cleans up after. A shared "test database with data" turns tests into a chain of dependencies: one test changes a record, another fails. For assembling data, helpers are used that create a "default" customer and allow overriding the needed fields.

### Why end-to-end tests are still needed

Contracts check message shapes, but not that the system as a whole performs a business scenario: gateway configuration, permissions, the order of saga steps. A few end-to-end tests of the main paths (place an order, pay, cancel) remain as insurance. They are kept few and stable, and when one fails the first check is whether the test is to blame.

## A scenario: how to build a test suite for a new service

Suppose a team creates a discounts service: it receives a cart and returns the final price. The orders service calls it. Let us see which tests are needed and how many.

### Layer 1. Unit tests inside the service

Discount rules are pure logic without a network or a database. We check boundaries: a discount is not larger than the price, several discounts are applied in a set order, an empty cart. There are many tests, they are fast and run on every change. Most logic errors are caught here.

### Layer 2. Integration tests of the service

We check the service with a real database and a real HTTP layer but without other services: a request arrives, data is saved, the response has the required shape. They are slower than unit tests, so there are fewer. They catch configuration, serialisation and database query errors.

### Layer 3. Contract tests at the seam

Orders is the consumer, discounts the provider. The consumer records expectations: "a request of this shape gets a response with these fields". The provider checks that its real response meets these expectations. If discounts rename a field, the provider check fails before release, not in production. No shared environment with both services is needed.

### Layer 4. A few end-to-end tests

Several scenarios through the whole system: place an order and see the total. They are expensive, slow and brittle, so they cover only the most important paths. Their task is to confirm that the system is assembled correctly, not to look for logic errors.

### Layer 5. Checks in production

A canary release, checking metrics after release and synthetic requests confirm that a change works in the real environment. This is not a replacement for tests but an additional line for what cannot be reproduced in a test environment: real load, real data, real failures.

### Proportions and cost

| Layer | Quantity | Speed | What it catches |
|---|---|---|---|
| unit | many | milliseconds | logic |
| integration | medium | seconds | configuration, database |
| contract | by number of seams | seconds | interface incompatibility |
| end-to-end | few | minutes | system assembly errors |
| in production | continuous | real time | what cannot be reproduced |

### Typical mistakes

- Relying only on end-to-end tests: they are slow, unstable, and on failure it is unclear where the cause is.
- Replacing neighbours with stubs that nobody verifies: the stub goes stale, tests are green, the system is broken.
- Not isolating test data: tests affect each other and fail at random.
- Treating coverage as a goal: a high percentage does not say that important cases are checked.

## When to use

| Situation | Approach |
|---|---|
| check logic | unit tests |
| check a service without neighbours | a component test with stubs |
| one service calls another, releases are independent | contract tests |
| check the main business scenario as a whole | a few end-to-end tests |
| not suitable: end-to-end tests for every detail | slow and brittle |

Comparison of approaches:

| Criterion | End-to-end only | Stubs without contracts | Pyramid with contracts |
|---|---|---|---|
| feedback speed | low | high | high |
| catches breakage at seams | yes | no | yes |
| brittleness | high | low | low |
| release independence | no | apparent | yes |

## Try it yourself

1. Add a `vip` field (boolean) to the contract. What will the check show for v1 and v2?
2. In the pyramid model raise the number of end-to-end tests from 6 to 10. What is the total time?
3. Fix the stub in the drift model to `full_name`. Will the consumer test pass?

<details><summary>Answers</summary>

1. For v1 `ok` (the field exists), for v2 two findings: no `name` and no `vip`.
2. 10 × 12 s = 120 s; in total 0.4 + 9 + 120 = 129.4 s.
3. No: the consumer still reads `name` and gets a `KeyError`. The test reveals that the consumer must be updated: that is the value of checking against the real shape.

</details>

## Common beginner mistakes

- ❌ Replacing everything with end-to-end tests.
- ❌ Writing stubs from memory and never checking them against the provider.
- ❌ Making tests depend on order and a shared environment.
- ❌ A contract that describes everything rather than what the consumer needs.
- ❌ Waiting for a "green" environment of a dozen services for every commit.

## Summary

- Pyramid: many fast unit tests, few end-to-end.
- Unverified stubs age and give false comfort.
- Contract tests catch breakage at seams without running the whole system.
- A contract describes what the consumer needs; the provider changes the rest freely.
- Component tests check a service as a whole with neighbours replaced.

**Next:** how to release verified services safely is in module [12 · Deployment and releases](../12-deployment/overview.en.md).

## Related materials

- [Previous module: security](../10-security/overview.en.md)
- Next module: [12 · Deployment and releases](../12-deployment/overview.en.md)
- [Software design: testing](../../../software-design/overview.en.md)
- [Observability](../09-observability/overview.en.md)

## Sources

- [Martin Fowler. Testing Strategies in a Microservice Architecture](https://martinfowler.com/articles/microservice-testing/)
- [Pact. Documentation](https://docs.pact.io/)
- [Martin Fowler. The Practical Test Pyramid](https://martinfowler.com/articles/practical-test-pyramid.html)
- [Microsoft. Testing microservices](https://learn.microsoft.com/dotnet/architecture/microservices/multi-container-microservice-net-applications/implement-resilient-applications/)
