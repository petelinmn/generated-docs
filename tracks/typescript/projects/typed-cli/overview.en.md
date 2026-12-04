---
title: "Project: a typed CLI utility"
lang: en
track: typescript
kind: project
doc: overview
slug: typed-cli
part: 2
tags: [typescript, cli, zod, testing, nodejs]
status: draft
updated: 2026-12-04
---

# Project: a typed CLI utility

🌐 [Русский](overview.ru.md) · **English**

> We write a `todo` utility in TypeScript with arguments and data checked against a schema. It reinforces types, generics, narrowing, modules and testing.

**Time:** ~5–7 h

## Requirements

### Mandatory

- The commands `todo add`, `todo list [--done]`, `todo done <id>`; arguments are parsed into a strictly typed structure.
- Data from a JSON file is validated by a schema on read: the type is described once and is used both for checking and for TypeScript.
- Commands are a discriminated union with an exhaustiveness check through `never`.
- Errors use a custom result type (`Result<T, E>`) instead of exceptions in the business logic; at the boundary — a clear message and an exit code.
- `strict` and `noUncheckedIndexedAccess` are on; `npx tsc --noEmit` has no errors; vitest tests.

### Extra

- Shell completion of command names.
- An export subcommand with a typed output format.
- Building into a single executable file.

## Architecture

```mermaid
flowchart LR
    A[argv] --> P[Typed parser]
    P --> C[Command union]
    C --> S[Service: Result type]
    F[(JSON file)] --> V[Schema validation]
    V --> S
    S --> O[Output + exit code]
```

Types are inferred from the schema rather than written a second time by hand, so the schema and the type cannot drift apart.

## Stages

1. The project skeleton and a strict `tsconfig`.
2. A data schema and a type derived from it.
3. Parsing arguments into a command union.
4. A service with `Result` and an exhaustive `switch`.
5. Reading and writing the file with validation.
6. vitest tests, `tsc --noEmit`.
7. Extra: completion, export.
8. A README.

## Definition of done

- `npx tsc --noEmit` and `npm test` pass.
- Adding a new command without handling it causes a compile error.
- A corrupt file gives a clear error rather than a crash.
- `node_modules/` and `dist/` are not in the repository.

## Hints

<details><summary>Stuck on exhaustiveness</summary>

In the `default` branch assign the value to a variable of type `never`: if an unhandled variant remains in the union, the compiler reports an error.

</details>

## Solution

Your code goes to [src/](src/).
