---
title: "12 · Versioning and evolution"
lang: en
track: rest
kind: module
doc: overview
slug: 12-versioning-and-evolution
part: 3
levels: [1, 2, 3, 4]
tags: [rest, api-versioning, backward-compatibility, deprecation]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 12 · Versioning and evolution

🌐 [Русский](overview.ru.md) · **English**

## In short

An API changes, and clients do not update at the same time. **Compatible changes** (a new optional field, a new address) go in without a new version. **Breaking** ones go into a new version, while the old one keeps working for a while and announces its departure with the `Deprecation` and `Sunset` headers.

## Key ideas

- The best version is the one you did not have to release.
- A client has to ignore unknown fields.
- Renaming, removing and changing a type break.
- The version is stated in the path, a header or a parameter — in one way.
- Retirement is a date, an announcement and measuring traffic.

## Minimal example

```text
Deprecation: @1798761600
Sunset: Thu, 01 Jul 2027 00:00:00 GMT
Link: </v2/products/1>; rel="successor-version"
```

## When to use it and when not

- ✅ A new version — when a compatible change is impossible.
- ❌ A new version for an added field is not needed.

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | what breaks, versions, `Deprecation`, `Sunset` |
| [2. Advanced](advanced.en.md) | ways to version, expand and contract |
| [3. Expert](expert.en.md) | non-obvious breakage, questions |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | self-check |

## Related materials

- Prerequisites: [05 · Representations](../05-representations/overview.en.md), [11 · OpenAPI and the contract](../11-openapi-and-contracts/overview.en.md)
- In microservices: [Versioning and evolution](../../../microservices/modules/15-versioning-and-evolution/overview.en.md)
