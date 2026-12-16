---
title: "Glossary: Testing"
lang: en
track: testing
kind: track
doc: glossary
slug: testing
tags: [glossary]
versions: ""
status: draft
updated: 2026-12-16
---

# Glossary: Testing

🌐 [Русский](glossary.ru.md) · **English**

## AAA

<!-- match: AAA, Arrange — Act — Assert -->

The structure of a test: prepare data, perform the action, check the result. [Read more](modules/01-testing-basics/basics.en.md)

## Test pyramid

<!-- match: test pyramid -->

A distribution model: many fast unit tests, fewer integration tests, few E2E ones. [Read more](modules/01-testing-basics/advanced.en.md)

## Fixture

<!-- match: ~fixture, ~fixtures -->

The prepared environment of a test together with the cleanup after it. [Read more](modules/02-unit-tests/basics.en.md)

## Test double

<!-- match: test double, test doubles -->

A replacement of a real dependency in a test: dummy, stub, spy, mock or fake. [Read more](modules/03-test-doubles/basics.en.md)

## TDD

<!-- match: =TDD -->

Test-driven development: first a failing test, then the code, then refactoring. [Read more](modules/04-tdd/basics.en.md)

## Boundary values

<!-- match: boundary value, boundary values -->

Values at the edges of valid ranges, where comparison bugs are the most common. [Read more](modules/05-test-design/basics.en.md)

## Testcontainers

<!-- match: Testcontainers -->

A library that runs real dependencies in throwaway Docker containers for tests. [Read more](modules/06-integration-tests/advanced.en.md)

## Contract test

<!-- match: contract test, contract tests -->

A check of the agreement about the exchange format between a consumer and a provider. [Read more](modules/07-contract-and-api-tests/basics.en.md)

## Property-based test

<!-- match: property-based test, property-based tests, property-based testing -->

A check of a property on many generated inputs. [Read more](modules/08-property-based-testing/basics.en.md)

## Mutant

<!-- match: ~mutant, ~mutants -->

A deliberate small change of the code that the tests should notice. [Read more](modules/09-mutation-testing/basics.en.md)

## Flaky test

<!-- match: flaky test, flaky tests -->

A test that changes its result without a change of code. [Read more](modules/10-flaky-and-deterministic-tests/basics.en.md)

## Playwright

<!-- match: Playwright -->

A browser automation tool with auto-waiting for elements. [Read more](modules/12-e2e-and-ui-tests/basics.en.md)

## Percentile

<!-- match: ~percentile, ~percentiles -->

The value below which a given percentage of measurements lies, for example p95. [Read more](modules/13-load-testing/basics.en.md)

## Canary release

<!-- match: canary release, ~canary -->

Rolling a new version out to a small share of traffic and comparing it with the current one. [Read more](modules/14-testing-in-production/basics.en.md)

## Characterization test

<!-- match: characterization test, characterization tests -->

A test that pins the current behaviour of code before changes. [Read more](modules/16-testing-legacy-code/basics.en.md)
