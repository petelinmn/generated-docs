---
title: "Contract and API tests: expert theory"
lang: en
track: testing
kind: module
doc: expert
slug: 07-contract-and-api-tests
part: 2
tags: [contract-testing, api-testing, pact, openapi, consumer-driven-contracts]
versions: "Python 3.15, FastAPI 0.168, jsonschema 4.26"
status: draft
updated: 2026-12-16
---

# Contract and API tests: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## What is compatible

| Change | Provider response | Consumer request |
|---|---|---|
| a new optional field | compatible | compatible |
| a new required field | compatible | **breaks** |
| a field removed | **breaks** if it is read | usually compatible |
| a new enum value | **may break** | compatible |
| a type changed | breaks | breaks |

This is the "tolerate the extra" rule: a consumer ignores unknown fields.

## A contract does not check behaviour

A contract describes the shape and examples of exchange, not business rules and not performance. It complements the provider tests and does not replace them.

## Reference

| Approach | Who defines | When it fits |
|---|---|---|
| schema-first (OpenAPI, protobuf) | the provider | public API, many clients |
| consumer-driven (Pact) | the consumers | internal services with known clients |
| E2E | nobody | few critical scenarios |

| What to check in an API test | Example |
|---|---|
| status and headers | 201, `Location` |
| body against the schema | required fields and types |
| errors | 400, 404, 409; `application/problem+json` format |
| permissions | 401 without a token, 403 for someone else resource |
| idempotency | repeated `PUT` and an idempotency key |
| pagination | boundaries, an empty page |

## Gotchas

### Gotcha 1. `additionalProperties: false` at the consumer

Any new field starts to "break" the contract although it is compatible.

### Gotcha 2. Exact values instead of types

A contract with a concrete id or date fails on other data. Pact uses matchers.

### Gotcha 3. A contract the provider never verifies

A file nobody checks is documentation, not a test.

## Code review checklist

- [ ] The contract holds only what is used
- [ ] The provider verifies contracts in CI
- [ ] There is a compatibility check before release
- [ ] Errors and permissions are described too
- [ ] New fields do not break the consumer
- [ ] Contract versions are kept with releases

## Interview questions

**1. What is a contract test?**

<details><summary>Answer</summary>

A check of the agreement about the exchange format between services.

</details>

**2. What is a consumer-driven contract?**

<details><summary>Answer</summary>

The consumer states the expectations, the provider verifies them.

</details>

**3. How does it differ from E2E?**

<details><summary>Answer</summary>

It does not need the whole system running at once.

</details>

**4. Which change is backward compatible?**

<details><summary>Answer</summary>

Adding an optional field.

</details>

**5. Trick: is a new enum value compatible?**

<details><summary>Answer</summary>

Not necessarily: the consumer may be unable to handle it.

</details>

**6. What does `can-i-deploy` do?**

<details><summary>Answer</summary>

It checks with the broker whether a version is compatible with what is deployed.

</details>

**7. Why OpenAPI?**

<details><summary>Answer</summary>

One description for documentation, generation and checks.

</details>

**8. What to check in an API besides 200?**

<details><summary>Answer</summary>

Errors, authorization, format, idempotency.

</details>

**9. Does a contract replace integration tests?**

<details><summary>Answer</summary>

No, the provider logic is tested separately.

</details>

**10. Where to keep contracts?**

<details><summary>Answer</summary>

In a broker or a repository with versions.

</details>

## Cheat sheet

```text
consumer defines what it reads -> provider verifies in CI
additive optional change = safe; remove/rename/retype = breaking
tools: Pact, OpenAPI, oasdiff, buf breaking, Schemathesis
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Pact: How Pact works](https://docs.pact.io/getting_started/how_pact_works)
- [OpenAPI Specification](https://spec.openapis.org/oas/latest.html)
- [jsonschema](https://python-jsonschema.readthedocs.io/en/stable/)
- [Schemathesis](https://schemathesis.readthedocs.io/)
