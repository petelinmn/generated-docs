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

1. С
2. х
3. е
4. м
5. а
6.  
7. д
8. а
9. н
10. н
11. ы
12. х
13.  
14. и
15.  
16. т
17. и
18. п
19.  
20. и
21. з
22.  
23. н
24. е
25. ё
26. .

## Definition of done

- Д
- о
- б
- а
- в
- л
- е
- н
- и
- е
-  
- н
- о
- в
- о
- й
-  
- к
- о
- м
- а
- н
- д
- ы
-  
- б
- е
- з
-  
- о
- б
- р
- а
- б
- о
- т
- к
- и
-  
- в
- ы
- з
- ы
- в
- а
- е
- т
-  
- о
- ш
- и
- б
- к
- у
-  
- к
- о
- м
- п
- и
- л
- я
- ц
- и
- и
- .

## Hints

<details><summary>Stuck on exhaustiveness</summary>

In the `default` branch assign the value to a variable of type `never`: if an unhandled variant remains in the union, the compiler reports an error.

</details>

## Solution

Your code goes to [src/](src/).
