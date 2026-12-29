---
title: "Testing"
lang: en
track: testing
kind: track
doc: overview
slug: testing
tags: [testing, unit-testing, tdd, mocking, integration-testing]
versions: "xUnit v3, pytest, .NET 11, Python 3.14"
default_level: 4
status: draft
updated: 2026-12-28
---

# Testing

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Tests check that a program does what is expected and protect against breakage when it changes. This general track is not tied to one language: it covers kinds of tests, test design, TDD, test doubles, and integration, contract, property-based and mutation testing, E2E and load. Examples are in C# (xUnit v3) and Python (pytest).

**Prerequisites:** [C#](../csharp/overview.en.md) or [Python](../python/overview.en.md).

## Environment

| What | Tool |
|---|---|
| Example languages | C# (.NET 11, xUnit v3), Python 3.14 (pytest) |
| Integration tests | Testcontainers, `WebApplicationFactory` |
| Module code | levels 1–4 without `code/`; examples inside the documents |

## Roadmap

Modules are generated at detail level **4** by default (theory and self-check), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · Testing basics](modules/01-testing-basics/overview.en.md) — why, kinds of tests, the pyramid, AAA, FIRST
- [02 · Unit tests](modules/02-unit-tests/overview.en.md) — xUnit v3 and pytest, parameterisation, fixtures
- [03 · Test doubles](modules/03-test-doubles/overview.en.md) — stub, mock, fake, spy: when to use which
- [04 · TDD](modules/04-tdd/overview.en.md) — the red-green-refactor cycle, examples, limitations
- [05 · Test design](modules/05-test-design/overview.en.md) — boundary values, equivalence classes, readability, anti-patterns

### Part 2. Advanced topics

- [06 · Integration tests](modules/06-integration-tests/overview.en.md) — `WebApplicationFactory`, Testcontainers, databases
- [07 · Contract and API tests](modules/07-contract-and-api-tests/overview.en.md) — Pact, OpenAPI, consumer-driven contracts
- [08 · Property-based testing](modules/08-property-based-testing/overview.en.md) — FsCheck, Hypothesis, shrinking counterexamples
- [09 · Mutation testing](modules/09-mutation-testing/overview.en.md) — Stryker, mutmut, coverage vs test quality
- [10 · Flaky and deterministic tests](modules/10-flaky-and-deterministic-tests/overview.en.md) — time, randomness, concurrency
- [11 · Test organisation](modules/11-test-organisation/overview.en.md) — structure, builders, test data, speed

### Part 3. Expert topics

- [12 · E2E and UI tests](modules/12-e2e-and-ui-tests/overview.en.md) — Playwright, robust selectors, isolation
- [13 · Load testing](modules/13-load-testing/overview.en.md) — k6, metrics, load profiles
- [14 · Testing in production](modules/14-testing-in-production/overview.en.md) — canary releases, feature flags, chaos engineering, synthetic checks
- [15 · Testing strategy](modules/15-testing-strategy/overview.en.md) — what and how to test, metrics, the place in CI
- [16 · Testing legacy code](modules/16-testing-legacy-code/overview.en.md) — characterization tests, seams, golden master

## Related tracks

- [C#](../csharp/overview.en.md) — xUnit and unit tests in the C# modules
- [WPF: testing](../wpf/modules/18-testing/overview.en.md) — view models, elements in STA, UI Automation
- [Python](../python/overview.en.md) — pytest in the Python modules
- [Software design](../software-design/overview.en.md) — testable design, dependency injection
- [CI/CD](../cicd/overview.en.md) — tests in the pipeline
- [ASP.NET Core](../aspnet-core/overview.en.md) — `WebApplicationFactory`
- [Entity Framework Core](../entity-framework-core/overview.en.md) — tests with a database
- [Distributed systems](../distributed-systems/overview.en.md) — testing failures
- [Testing distributed systems](../distributed-systems/modules/16-testing-distributed-systems/overview.en.md)
- [Glossary](glossary.en.md) — short explanations of the track terms
- [MongoDB](../mongodb/overview.en.md)
- [gRPC and Protocol Buffers](../grpc-and-protobuf/overview.en.md)
- [Unity](../unity/overview.en.md)

## Sources

- [xUnit.net v3: Getting started](https://xunit.net/docs/getting-started/v3/getting-started)
- [pytest documentation: Get started](https://docs.pytest.org/en/stable/getting-started.html)
- Martin Fowler. [The Practical Test Pyramid](https://martinfowler.com/articles/practical-test-pyramid.html)
