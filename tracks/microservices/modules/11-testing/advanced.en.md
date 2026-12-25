---
title: "Testing microservices: advanced"
lang: en
track: microservices
kind: module
doc: advanced
slug: 11-testing
part: 2
tags: [testing, contract-testing, test-pyramid, component-test, test-double, consumer-driven-contract]
versions: "Python 3.13"
status: draft
updated: 2026-12-25
---

# Testing microservices: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md): pyramid, stubs, contract tests.

## Component tests

A **component test** runs one service as a whole (HTTP layer, logic, storage access) and replaces external dependencies: the database with a real container or an embedded one, neighbours with stubs. The service's behaviour is checked through its public interface. They are faster than end-to-end and more reliable than unit tests at the boundaries.

## Kinds of test doubles

| Double | What it does |
|---|---|
| dummy | fills a parameter, is not used |
| stub | returns predefined answers |
| fake | a working simplified implementation (an in-memory database) |
| mock | verifies that a call happened |
| spy | records calls for later checking |

The closer a double is to reality (a fake verified by a contract), the lower the risk of drift.

## Contracts: HTTP and messages

Contracts exist for synchronous calls (request and response) and for messages (the shape of an event). An event consumer records the fields it needs; the provider publishes an event verified against the contract. For event schemas, schema registries with compatibility checks are used ([15 · Versioning and contract evolution](../15-versioning-and-evolution/overview.en.md)).

## Test data

Every test creates the data it needs and cleans up. A shared environment with "live" data makes tests depend on each other. Data generators and builders make assembly easier.

## Testing in production

Pre-release tests do not cover everything. Complement them with: **synthetic checks** (periodic scenarios on the live system), a **canary release** (the new version on a small share of traffic, [12 · Deployment and releases](../12-deployment/overview.en.md)), **feature flags** and monitoring ([09 · Observability](../09-observability/overview.en.md)). The goal is to notice and roll back quickly.

## A consumer-driven contract as a model

Each consumer writes down only what it reads, and the provider checks its response against all of these records in its own pipeline.

```python
# Consumer-driven contract: each consumer states only the fields it reads.
contracts = {
    "billing": {"id": str, "total": int},
    "shipping": {"id": str, "address": str},
}

def check(response):
    problems = []
    for consumer, fields in contracts.items():
        for name, kind in fields.items():
            if name not in response:
                problems.append(f"{consumer}: missing {name}")
            elif not isinstance(response[name], kind):
                problems.append(f"{consumer}: {name} is {type(response[name]).__name__}")
    return problems

current = {"id": "o-1", "total": 500, "address": "Main st. 1"}
print("current        :", check(current))
print("new field      :", check({**current, "note": "gift"}))
print("total as string:", check({**current, "total": "5.00"}))
print("address renamed:", check({"id": "o-1", "total": 500, "shipTo": "Main st. 1"}))
```

Output:

```text
current        : []
new field      : []
total as string: ['billing: total is str']
address renamed: ['shipping: missing address']
```

A new field breaks nobody, while a type change and a rename say whose expected format is violated. A field present in no contract may be changed freely — but only if every consumer has recorded one.

The model checks presence and type. It does not see meaning: if `total` starts arriving in cents instead of dollars, the check passes. Real tools (such as Pact) also record example requests and provider states and keep track of which version was verified against which.

## When to use

| Situation | Approach |
|---|---|
| a service with a database and an API | a component test with a database container |
| an event between services | a message contract and a schema registry |
| a call must be verified | mock/spy, but do not overuse |
| flaky tests | independent data, no shared state |
| not suitable: one shared environment "for everyone" | tests interfere with each other |

## Try it yourself

1. What is the difference between a stub and a mock?
2. How does a component test differ from an end-to-end one?
3. Why synthetic checks if there are pre-release tests?

<details><summary>Answers</summary>

1. A stub returns prepared answers, a mock verifies that a call happened with the right arguments.
2. A component test runs one service with its neighbours replaced, an end-to-end test runs the whole system.
3. Pre-release tests do not cover real data and load; synthetic checks reveal problems on the live system.

</details>

## Common mistakes

- ❌ Testing the mock implementation instead of behaviour.
- ❌ Shared data between tests.
- ❌ Message contracts without compatibility checks.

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
