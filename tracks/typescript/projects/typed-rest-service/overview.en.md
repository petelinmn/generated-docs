---
title: "Project: a typed REST service"
lang: en
track: typescript
kind: project
doc: overview
slug: typed-rest-service
part: 2
tags: [typescript, rest-api, zod, testing, nodejs]
status: draft
updated: 2026-12-04
---

# Project: a typed REST service

🌐 [Русский](overview.ru.md) · **English**

> We build a REST service in TypeScript where request and response schemas serve both as validation and as types. It reinforces types, generics, utility types and testing.

**Time:** ~6–8 h

## Requirements

### Mandatory

- The resource `books`: `POST`, `GET` (with filters), `GET /:id`, `PATCH /:id`, `DELETE /:id`.
- Request and response schemas are described once; handlers receive already validated and typed data.
- The types `CreateBook` and `UpdateBook` are built from the main schema with utility types (`Omit`, `Partial`) rather than copied.
- Storage is an interface with a generic in-memory implementation; the service knows nothing about HTTP.
- `strict` is on; `npx tsc --noEmit` has no errors; vitest tests call the app without a real network.

### Extra

- Generating an OpenAPI description from the schemas.
- A single API error type.
- A Dockerfile with a multi-stage build.

## Architecture

```mermaid
flowchart LR
    R[Request] --> V[Schema validation]
    V --> H[Typed handler]
    H --> S[Service]
    S --> ST[(Generic storage)]
    H --> O[Response schema]
```

The system boundary is the only place where data arrives "as is"; after the schema check, only typed values are inside.

## Stages

1. The skeleton and a strict `tsconfig`.
2. A `Book` schema and derived types.
3. Storage with generics.
4. Handlers with validation at the boundary.
5. A single error format.
6. vitest tests.
7. Extra: OpenAPI, Docker.
8. A README.

## Definition of done

- `npx tsc --noEmit` and `npm test` pass.
- An invalid request gives a 400 response describing the fields.
- A data type is not declared twice anywhere.
- `node_modules/` and `dist/` are not in the repository.

## Hints

<details><summary>Stuck on derived types</summary>

Describe the schema once and infer the type from it; for the create and update variants use `Omit` and `Partial` over that type.

</details>

## Solution

Your code goes to [src/](src/).
