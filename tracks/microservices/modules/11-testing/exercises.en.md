---
title: "Exercises: Testing microservices"
lang: en
track: microservices
kind: module
doc: exercises
slug: 11-testing
part: 2
tags: [testing, contract-testing, test-pyramid, component-test, test-double, consumer-driven-contract]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Exercises: Testing microservices

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A contract on fields

**Task:** The consumer needs `id` (integer) and `name` (string). Find the violations for two responses: `id: 1, name: "Ada", extra: 1` and `id: 1, full_name: "Ada"`. State the verification rules.

**Expected result:** the first has no violations, the second is missing the field `name`.

<details><summary>Hint</summary>

Walk over the fields of the contract, not of the response.

</details>

<details><summary>Solution</summary>

```mermaid
flowchart TD
    F[for each field in the contract] --> A{present in the response?}
    A -->|no| M[violation: field missing]
    A -->|yes| B{type matches?}
    B -->|no| W[violation: wrong type]
    B -->|yes| OK[field accepted]
```

| Response | `id` | `name` | Violations |
|---|---|---|---|
| `id, name, extra` | accepted | accepted | none |
| `id, full_name` | accepted | missing | no field `name` |

An extra field does not violate the contract, a missing needed one does.

</details>


## 2. 🟡 A fake instead of a stub

**Task:** A greeting test needs a customer service: a customer is added and then fetched by id. Compare a stub and a fake for this dependency and pick the right one.

**Expected result:** a fake is chosen; after adding the customer `Ada` the greeting is `Hello, Ada`.

<details><summary>Hint</summary>

Think about whether the double must remember what was written into it.

</details>

<details><summary>Solution</summary>

```mermaid
sequenceDiagram
    participant T as Test
    participant F as Fake: customers in memory
    participant G as Greeting
    T->>F: add 1, Ada
    T->>G: greet 1
    G->>F: get 1
    F-->>G: id 1, name Ada
    G-->>T: Hello, Ada
```

| Double | How it answers | Fits here |
|---|---|---|
| stub | always with a canned value | does not link the add and the read |
| fake | with a simplified working implementation that keeps state | yes |

A fake behaves like a real simplified implementation instead of returning a hard-coded value. It too is verified against the same contract as the real service, otherwise it goes stale.

</details>


## 3. 🔴 A testing strategy

**Task:** A team releases 12 services independently and checks everything with end-to-end tests on a shared environment: 40 minutes, unstable. Propose a plan.

<details><summary>Hint</summary>

Pyramid, contracts, safe release.

</details>

<details><summary>Solution</summary>

Shift the weight into the pyramid: unit and component tests on every service. At the seams introduce consumer-driven contract tests with provider verification in its build and a "can I deploy" check. Keep a few end-to-end tests for the main scenarios, creating data inside the test. Add synthetic checks and a canary release with fast rollback ([12 · Deployment and releases](../12-deployment/overview.en.md)) and monitoring ([09 · Observability](../09-observability/overview.en.md)).

</details>
