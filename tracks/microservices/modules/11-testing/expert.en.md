---
title: "Testing microservices: expert"
lang: en
track: microservices
kind: module
doc: expert
slug: 11-testing
part: 2
tags: [testing, contract-testing, test-pyramid, component-test, test-double, consumer-driven-contract]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Testing microservices: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced](advanced.en.md) levels.

## Under the hood

A contract test has two halves. On the consumer side the test runs against a stub that **records** the interactions and saves them as a contract (a file). On the provider side the contract is **replayed** against the real implementation: every recorded request is sent and the response is compared with the expectation. If the provider is built separately, its build fails on a contract violation, and an incompatible version does not ship.

The key: a contract expresses the **needed** subset for the consumer (Postel's law: "be conservative in what you send, liberal in what you accept"), so adding fields is safe, while removing and renaming them is not.

## Reference

| Concept | Meaning |
|---|---|
| consumer-driven contract | a contract that the consumer describes |
| provider verification | checking the provider against contracts |
| can-i-deploy | a check whether a version may be released given the contracts |
| component test | a test of one service as a whole |
| test double | a replacement of a dependency |
| synthetic monitoring | periodic checks on the live system |
| flaky test | an unstable test |
| test data builder | a builder of test data |

## Gotchas

### Flaky tests

End-to-end tests depend on time, order and shared data; they fail randomly. Teams stop trusting them and ignore red. The cure: fewer end-to-end tests, data isolation, reruns only as a temporary measure.

### A contract that describes everything

If the consumer records extra fields, the provider loses the freedom to change. A contract is the minimum of what is needed.

### Mocks that repeat the implementation

A test that checks the order of internal calls breaks on any refactoring although behaviour has not changed. Check the observable result.

### Asynchronous scenarios

Event chains complete with a delay; a test with a fixed pause is unstable. Use waiting for a condition with a timeout.

### An environment "like production"

A full copy of production is expensive and diverges from the original. It is better to release safely in production and roll back fast than to strive for a perfect copy.

## Trade-offs and alternatives

| Approach | Strengths | Weaknesses |
|---|---|---|
| end-to-end tests | maximum realism | slow, brittle |
| contract tests | fast, independent releases | discipline and tooling |
| stubs without contracts | cheap | drift and false confidence |
| tests in production | real conditions | risk to users, needs observability |

The trade-off: **realism versus speed and stability**. The pyramid plus contracts plus a safe release.

## Interview questions

## Microservices testing checklist

1. The bulk of checks are fast unit tests.
2. Every seam between services has a contract test.
3. Neighbour stubs are verified against the real provider (via a contract).
4. There are few end-to-end tests: only the main scenarios.
5. Tests are independent, deterministic and do not depend on order.
6. There are synthetic checks and a safe release in production.
7. Test data is created by the test, not taken from a shared environment.

## Interview questions

<details><summary>1. What is the test pyramid and why is it needed?</summary>

The ratio of tests: many fast unit tests, fewer integration, few end-to-end. It provides fast feedback and stability at an acceptable cost.

</details>

<details><summary>2. Why are stubs without contracts dangerous?</summary>

They are written by the consumer and do not change with the provider: the tests are green while the real integration is broken.

</details>

<details><summary>3. What is a consumer-driven contract?</summary>

A contract in which the consumer describes the fields and behaviour it needs; the provider is verified against the contracts of all consumers in its build.

</details>

<details><summary>4. How does a contract test differ from an end-to-end test?</summary>

It checks only compatibility at a seam and runs without starting the whole system, so it is fast and stable.

</details>

<details><summary>5. What is a component test?</summary>

Running one service as a whole with external dependencies replaced; behaviour is checked through the public interface.

</details>

<details><summary>6. How does a stub differ from a mock?</summary>

A stub returns prepared answers; a mock verifies that a call happened with the expected arguments.

</details>

<details><summary>7. How to avoid flaky tests?</summary>

Fewer end-to-end tests, isolated data created by the test, waiting for conditions instead of pauses, deterministic time.

</details>

<details><summary>8. Why test in production?</summary>

Pre-release tests do not reproduce real data and load; synthetic checks, canaries and monitoring reveal problems quickly.

</details>

<details><summary>9. Gotcha: can fields be added to the provider response without breaking the contract?</summary>

Yes: a contract describes the minimum the consumer needs; extra fields do not violate it. Removing and renaming do.

</details>

<details><summary>10. Gotcha: is a copy of production for tests a good idea?</summary>

Rarely: it is expensive and diverges from the original; a safe release and a fast rollback are more effective.

</details>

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
