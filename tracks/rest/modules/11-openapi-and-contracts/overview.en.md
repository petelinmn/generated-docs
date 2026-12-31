---
title: "11 · OpenAPI and the contract"
lang: en
track: rest
kind: module
doc: overview
slug: 11-openapi-and-contracts
part: 3
levels: [1, 2, 3, 4]
tags: [rest, openapi, contract, json-schema]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 11 · OpenAPI and the contract

🌐 [Русский](overview.ru.md) · **English**

## In short

**OpenAPI** is a standard format for describing an HTTP API in YAML or JSON: addresses, methods, parameters, bodies, responses and security. One description yields documentation, clients, mocks and checks. The description is the **contract**: what the server promises its clients.

## Key ideas

- Both people and tools read the description.
- Repetitions go to `components` and are plugged in with `$ref`.
- **Design-first** — the description first; **code-first** — the description from code.
- A linter finds errors in the description, tests find differences from the server.
- Breaking changes show up when two versions of the description are compared.

## Minimal example

```yaml
paths:
  /products/{id}:
    get:
      responses:
        "200":
          description: The product
```

## When to use it and when not

- ✅ An API used by another team or company.
- ❌ A one-off internal address with a single client in the same repository may not repay the description.

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | document structure, `$ref`, linter |
| [2. Advanced](advanced.en.md) | two approaches, generation, CI checks |
| [3. Expert](expert.en.md) | specification versions, pitfalls, questions |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | self-check |

## Related materials

- Prerequisites: [06 · Errors](../06-errors/overview.en.md), [10 · Security](../10-security/overview.en.md)
- In another stack: [OpenAPI in ASP.NET Core](../../../aspnet-core/modules/11-openapi-and-versioning/overview.en.md)
