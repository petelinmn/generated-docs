---
title: "OpenAPI and versioning"
lang: en
track: aspnet-core
kind: module
doc: overview
slug: 11-openapi-and-versioning
part: 2
levels: [1, 2, 3, 4]
tags: [aspnet-core, openapi, api-versioning, rest]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# OpenAPI and versioning

🌐 [Русский](overview.ru.md) · **English**

## In short

OpenAPI is a standard description of an HTTP API: paths, parameters, responses, schemas. ASP.NET Core builds it from the code with the `Microsoft.AspNetCore.OpenApi` package. Versioning lets you change the contract without breaking existing clients.

## Key ideas

- The document is built from endpoints and their metadata.
- The more precise the types in the code (`TypedResults`), the more precise the description.
- A UI for viewing the document is added separately.
- Fields can be added without a new version, removing and renaming cannot.
- The version is set by the path, the query string or a header.

## Minimal example

```csharp
builder.Services.AddOpenApi();
app.MapOpenApi(); // /openapi/v1.json
```

## When to use it and when not

- ✅ Any API that has consumers besides its author.
- ❌ Do not publish the description of an internal API outside without need.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | document generation, basic metadata |
| [2. Advanced theory](advanced.en.md) | describing responses, transformers, API versions |
| [3. Expert theory](expert.en.md) | what changes in .NET 11, compatibility, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn aspnet-core 11-openapi-and-versioning level 5` |
| 6. Tests | not created yet — `/learn aspnet-core 11-openapi-and-versioning level 6` |

## Related materials

- Prerequisites: [04 · Minimal APIs](../04-minimal-apis/overview.en.md)
- Contract-based clients: [Refit](../../../csharp/libraries/refit/overview.en.md)
- Next step: [12 · Caching](../12-caching/overview.en.md)
- [07 · OpenAPI (Rust web)](../../../rust-web/modules/07-openapi/overview.en.md)
- Platform-independent: [REST API · OpenAPI and the contract](../../../rest/modules/11-openapi-and-contracts/overview.en.md)
