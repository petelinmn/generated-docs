---
title: "11 · OpenAPI and the contract: advanced"
lang: en
track: rest
kind: module
doc: advanced
slug: 11-openapi-and-contracts
part: 3
tags: [rest, openapi, contract, json-schema]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 11 · OpenAPI and the contract: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

## Request and response schemas

Input and output models usually differ: `id` is assigned by the server. Options: two schemas (`NewProduct`, `Product`) or the `readOnly` and `writeOnly` marks. `additionalProperties: false` on input rejects typos; on a response it gets in the way of adding fields.

| Construct | Meaning |
|---|---|
| `required` | the field is present |
| `type: [string, "null"]` | the value may be `null` (3.1) |
| `enum` | a closed set of values |
| `allOf` | all schemas at once |
| `oneOf` | exactly one, preferably with a `discriminator` |

"Optional" and "may be `null`" are different things.

## Code generation

Clients and server stubs are generated from the description. Quality depends on the description: names come from `operationId` and schema names, anonymous nested objects give awkward types. Generated code is not edited by hand.

## Checks in CI

1. A linter with the team's rules.
2. A comparison with the description from the main branch: are there breaking changes.
3. Contract tests against a running server.
4. Publishing the documentation.

## Examples and documentation

`example` and `examples` show real data, `description` explains what types do not show: units, rules, order of actions. A description does not replace a getting-started guide.

## Best practices

- One naming style and one error format for the whole API.
- Errors `401`, `404`, `422`, `429` are described through shared `responses`.
- Secrets and real data do not get into examples.
- A large document is split into files and assembled by a tool.

## Common mistakes

- ❌ `type: object` without properties → ✅ describe the fields.
- ❌ Internal addresses in a public document → ✅ separate descriptions.
- ❌ `200` with different schemas "depending" → ✅ different codes or a `discriminator`.

## Related materials

- [Contract testing of microservices](../../../microservices/modules/11-testing/overview.en.md)

## Sources

- [OpenAPI Specification 3.1.1: Schema Object](https://spec.openapis.org/oas/v3.1.1.html#schema-object)
- [JSON Schema 2020-12](https://json-schema.org/draft/2020-12)
