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

1. С
2. х
3. е
4. м
5. а
6.  
7. `
8. B
9. o
10. o
11. k
12. `
13.  
14. и
15.  
16. п
17. р
18. о
19. и
20. з
21. в
22. о
23. д
24. н
25. ы
26. е
27.  
28. т
29. и
30. п
31. ы
32. .

## Definition of done

- Н
- е
- в
- а
- л
- и
- д
- н
- ы
- й
-  
- з
- а
- п
- р
- о
- с
-  
- д
- а
- ё
- т
-  
- о
- т
- в
- е
- т
-  
- 4
- 0
- 0
-  
- с
-  
- о
- п
- и
- с
- а
- н
- и
- е
- м
-  
- п
- о
- л
- е
- й
- .

## Hints

<details><summary>Stuck on derived types</summary>

Describe the schema once and infer the type from it; for the create and update variants use `Omit` and `Partial` over that type.

</details>

## Solution

Your code goes to [src/](src/).
