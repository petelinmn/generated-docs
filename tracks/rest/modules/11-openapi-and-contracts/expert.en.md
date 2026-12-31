---
title: "11 · OpenAPI and the contract: expert"
lang: en
track: rest
kind: module
doc: expert
slug: 11-openapi-and-contracts
part: 3
tags: [rest, openapi, contract, json-schema]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 11 · OpenAPI and the contract: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

## Under the hood

Since 3.1 the schema object is JSON Schema 2020-12; 3.0 had a cut-down dialect with `nullable: true`. The latest line of the specification is 3.2 (2025): it added, among other things, the `QUERY` method and the description of streaming responses. Tool support for new versions lags behind, so the example uses 3.1.

## Reference

| Where the parameter is | `in` |
|---|---|
| in the path | `path` |
| in the query string | `query` |
| in a header | `header` |
| in a cookie | `cookie` |

| `securitySchemes.type` | What |
|---|---|
| `http` | `basic`, `bearer` |
| `apiKey` | a key in a header, query or cookie |
| `oauth2` | flows and scopes |
| `openIdConnect` | the metadata address |
| `mutualTLS` | a client certificate (since 3.1) |

## Pitfalls

### An empty security

`security: []` on an operation removes the default protection. It is needed for public addresses and dangerous when copied.

### allOf and additionalProperties

`additionalProperties: false` inside one part of `allOf` knows nothing about the properties of another and rejects them. 3.1 has `unevaluatedProperties` for this.

### format does not check by itself

`format: email` in JSON Schema 2020-12 is by default an annotation: a validator is not obliged to reject a wrong string.

### YAML guesses types

A version `1.0` without quotes becomes a number; response codes are better written as strings: `"200"`.

## Code review checklist

- [ ] Every operation has an `operationId` and described errors.
- [ ] `required` matches what the server really sends.
- [ ] The change does not break clients, or is deliberately released as a new version.
- [ ] Protection is not removed by accident.
- [ ] Examples match the schemas.

## Trade-offs and alternatives

Design-first gives early discussion and needs discipline to stay in sync. Code-first is cheaper and carries accidental code decisions into the contract. Strict schemas catch errors and hinder evolution. For internal systems in one language an IDL such as Protocol Buffers gives a stricter contract.

## Interview questions

**1. What is OpenAPI and how does it differ from Swagger?**

<details><summary>Answer</summary>

OpenAPI is the specification; Swagger is the former name and a set of tools.

</details>

**2. Design-first or code-first?**

<details><summary>Answer</summary>

It depends on whether agreement is needed before code; in both cases the contract is verified.

</details>

**3. What is $ref for?**

<details><summary>Answer</summary>

One definition — one change.

</details>

**4. How to notice a breaking change?**

<details><summary>Answer</summary>

Compare the description versions in CI and run contract tests.

</details>

**5. What does a linter check?**

<details><summary>Answer</summary>

The document and conventions, not the server's behaviour.

</details>

**6. Optional versus nullable field?**

<details><summary>Answer</summary>

The first may be absent, the second is present with the value `null`.

</details>

**7. What is operationId for?**

<details><summary>Answer</summary>

A stable name for generators and links.

</details>

**8. Trick question: is adding a field to required of a response a breaking change?**

<details><summary>Answer</summary>

No: the server promises more. It would break in a request schema.

</details>

**9. What changed in 3.1?**

<details><summary>Answer</summary>

Full compatibility with JSON Schema 2020-12.

</details>

**10. Where to keep the description?**

<details><summary>Answer</summary>

In the repository next to the code or in a shared contracts repository, with changes reviewed.

</details>

## Cheat sheet

```text
openapi, info, servers, security, paths → operation → parameters, requestBody, responses
components → schemas, responses, parameters, securitySchemes   (use $ref)
```

## Related materials

- [API design](../../../system-design/modules/05-api-design/overview.en.md)

## Sources

- [OpenAPI Specification, latest](https://spec.openapis.org/oas/latest.html)
- [JSON Schema: unevaluatedProperties](https://json-schema.org/understanding-json-schema/reference/object#unevaluatedproperties)
