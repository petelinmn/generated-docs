---
title: "11 · OpenAPI and the contract: basics"
lang: en
track: rest
kind: module
doc: basics
slug: 11-openapi-and-contracts
part: 3
tags: [rest, openapi, contract, json-schema]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 11 · OpenAPI and the contract: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

**Prerequisites:** [05 · Representations](../05-representations/basics.en.md), [06 · Errors](../06-errors/basics.en.md) · **Time:** ~1 h

## What this module is about

The mobile team of the tea shop asks: is the price a number or a string? What arrives when there is no product? Answers in chat go out of date within a week. By the end the reader can read and write an OpenAPI description and check it with a tool.

## Setup

Node.js is needed. The Redocly CLI linter runs without installation through `npx`; checked with version 2.99.0.

## The model: a blueprint

Builders, electricians and the customer look at one blueprint instead of retelling the house to each other. **OpenAPI** is such a blueprint for an HTTP API.

```mermaid
flowchart LR
  S["openapi.yaml"] --> D["documentation"]
  S --> C["client code"]
  S --> M["mock server"]
  S --> T["contract tests"]
  S --> L["linter"]
```

## Describing one address

Save to `openapi.yaml`:

```yaml
openapi: 3.1.0
info:
  title: Tea shop API
  version: 1.0.0
  license:
    name: MIT
    identifier: MIT
servers:
  - url: https://api.tea.example
security:
  - bearer: []
paths:
  /products/{id}:
    get:
      operationId: getProduct
      summary: Get one product
      parameters:
        - name: id
          in: path
          required: true
          schema:
            type: integer
            minimum: 1
      responses:
        "200":
          description: The product
          content:
            application/json:
              schema:
                $ref: "#/components/schemas/Product"
        "404":
          $ref: "#/components/responses/Problem"
components:
  securitySchemes:
    bearer:
      type: http
      scheme: bearer
  schemas:
    Product:
      type: object
      required: [id, name, price]
      properties:
        id:
          type: integer
        name:
          type: string
        price:
          type: integer
          description: Price in cents
    Problem:
      type: object
      properties:
        type:
          type: string
        title:
          type: string
        status:
          type: integer
  responses:
    Problem:
      description: Error
      content:
        application/problem+json:
          schema:
            $ref: "#/components/schemas/Problem"
```

What is what:

| Section | Contents |
|---|---|
| `openapi` | the version of the specification itself |
| `info` | the name and version of your API |
| `servers` | base addresses |
| `paths` | addresses and operations on them |
| `components` | reusable schemas, responses, security schemes |
| `security` | which protection applies by default |

`{id}` in a path is declared as a parameter with `in: path` and necessarily `required: true`. `schema` describes the shape of data in **JSON Schema**: type, required fields, constraints. `$ref` is a link to a part of the document, so it is not repeated. `operationId` is the name of an operation; generators turn it into method names.

## Checking

```bash
npx @redocly/cli lint openapi.yaml
```

```text
openapi.yaml: validated in 62ms

Woohoo! Your API description is valid. 🎉
```

Now break the file: remove the `operationId` line, add `stock` to `required`, and write `Produkt` instead of `Product` in the link. The linter finds one error and three warnings:

| Rule | Meaning |
|---|---|
| `no-unresolved-refs` (error) | a link leads nowhere |
| `operation-operationId` | an operation has no name |
| `no-required-schema-properties-undefined` | a required field is not described |
| `no-unused-components` | the `Product` schema is no longer used |

A linter checks the description, not the server: a valid document may not match what the server actually answers. That is checked by **contract tests**: they send requests and compare responses with the schema.

## Where to start from

**Design-first:** teams agree on the description, then write code; the client works with a mock without waiting for the server. **Code-first:** the description is built from code and annotations; it does not lag behind the code, but discussing the interface before implementation is harder. In both cases the description lives in the repository and is checked automatically.

## When to use what

| Format | For what |
|---|---|
| OpenAPI | request-response HTTP APIs |
| AsyncAPI | messages and events |
| [Protocol Buffers](../../../grpc-and-protobuf/overview.en.md) | gRPC, code from the description is mandatory |
| [GraphQL schema](../../../graphql/overview.en.md) | GraphQL |
| A wiki page | explanations only, not a contract |

## Try it yourself

<details>
<summary>Remove required: true from the id parameter. What does the linter say?</summary>

Only a warning, and it calls the document valid — although the specification requires `required: true` on a path parameter. Rule severities are configurable, and this one is worth making an error.

</details>

<details>
<summary>Change type: integer of price to type: string. Will the linter notice?</summary>

No: the document stays valid. Only a contract test or a client finds out that the price is really a number.

</details>

<details>
<summary>Add an optional description field to Product. Will it break clients?</summary>

Not clients that ignore unknown fields. More in the [next module](../12-versioning-and-evolution/basics.en.md).

</details>

## Beginner mistakes

- ❌ Only successful responses are described → ✅ errors too.
- ❌ Copies of one schema in several places → ✅ `$ref`.
- ❌ The description is written once and forgotten → ✅ a CI check.
- ❌ "The linter passed, so the API complies" → ✅ tests are needed.

## Summary

- OpenAPI describes addresses, data and security in machine-readable form.
- `components` and `$ref` remove repetition.
- A linter checks the document, contract tests check the server.
- One may start from the description or from code, but checking is always needed.

**Next:** there is a contract, and requirements change: the price needs a currency. How to change an API without breaking clients is in module [12 · Versioning and evolution](../12-versioning-and-evolution/basics.en.md).

## Related materials

- [OpenAPI and versioning in ASP.NET Core](../../../aspnet-core/modules/11-openapi-and-versioning/basics.en.md)

## Sources

- [OpenAPI Specification 3.1.1](https://spec.openapis.org/oas/v3.1.1.html)
- [Redocly CLI: lint](https://redocly.com/docs/cli/commands/lint)
