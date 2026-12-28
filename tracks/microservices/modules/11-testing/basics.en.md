---
title: "Testing microservices: basics"
lang: en
track: microservices
kind: module
doc: basics
slug: 11-testing
part: 2
tags: [testing, contract-testing, test-pyramid, component-test, test-double, consumer-driven-contract]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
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

An analogy: quality control at a factory. Each part is checked quickly and cheaply at the machine (unit tests), assemblies on a test bench (integration), the finished car on a track (end-to-end). Few things go to the track: it is slow and expensive.

```mermaid
flowchart TB
    E[End-to-end: few, slow]
    I[Integration and component: some]
    U[Unit: many, fast]
    E --- I --- U
```

A sample calculation: a unit test takes 0.002 s, an integration test 0.3 s, an end-to-end test 12 s.

| Suite | Unit | Integration | End-to-end | Total |
|---|---|---|---|---|
| pyramid: 200 + 30 + 6 | 0.4 s | 9 s | 72 s | 81.4 s |
| "inverted": 6 + 0 + 200 | 0.012 s | 0 s | 2400 s | about 2400 s |


### Walkthrough

- 200 unit tests take 0.4 s, 30 integration tests 9 s, 6 end-to-end tests 72 s: 81.4 s in total.
- End-to-end tests are 3% by count but almost 90% of the time. So there are few of them.
- The "inverted pyramid" (200 end-to-end and 6 unit) gives 2400 s, 40 minutes on every commit: the feedback is lost.
- Unit tests check a service's logic; integration tests its work with the database and broker; end-to-end tests a few main scenarios through the whole system.


## Stubs age

To test the order service without the customer service you use a **test double**: a fake that stands in for the dependency. The danger: the consumer writes the fake from memory and it does not change with the provider.

```mermaid
sequenceDiagram
    participant T as Orders test
    participant F as Customers fake
    participant R as Real customers service v2
    T->>F: get customer 1
    F-->>T: name: Ada Lovelace
    Note over T: the test is green
    Note over R: the field was renamed to full_name
    T->>R: the same request in the real system
    R-->>T: full_name: Ada Lovelace
    Note over T: no name field, the greeting cannot be built
```


### Walkthrough

- The provider renamed the field `name` to `full_name`. The consumer's fake does not know and keeps returning `name`.
- The test with the fake passes while the real integration breaks. Tests green, system broken: a false sense of safety.
- The cure is to check the fake against the real provider. That is what contract tests do.


## Contract tests

A **contract test** records expectations: the consumer describes what it needs (which fields and types); the contract lives next to the code; the provider is verified in its own build against the contracts of all consumers. The approach is called **consumer-driven contracts**.

```mermaid
flowchart LR
    C[Consumer: orders] -->|publishes| K["contract get_customer<br/>id: integer, name: string"]
    K --> B[Provider build]
    P[Provider response] --> B
    B -->|matches| OK[release allowed]
    B -->|does not match| X[build fails]
```

| Provider response | Verification result |
|---|---|
| v1: `id`, `name`, `vip` | satisfied |
| v2: `id`, `full_name` | violated: field `name` is missing |


### Walkthrough

- The contract says: the consumer needs `id` (integer) and `name` (string).
- Provider v1 also returns a `vip` field: an extra field does not violate the contract.
- Provider v2 renamed `name`: verification finds the violation in the provider's build, before release. The breakage is caught without running the whole system.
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

1. Add a `vip` field (boolean) to the contract. What will verification show for v1 and v2?
2. In the pyramid calculation raise the number of end-to-end tests from 6 to 10. What is the total time?
3. In the drift example the fake was fixed to `full_name` but the order code was not touched. Will the consumer's test pass?

<details><summary>Answers</summary>

1. No violations for v1 (the field is there), two for v2: `name` and `vip` are missing.
2. 10 × 12 s = 120 s; 0.4 + 9 + 120 = 129.4 s in total.
3. No: the consumer still reads `name`. The test shows that the consumer has to be updated: that is the benefit of testing against the real shape.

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
