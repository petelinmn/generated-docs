---
title: "Errors and data validation"
lang: en
track: typescript
kind: module
doc: overview
slug: 13-errors-and-validation
part: 2
levels: [1, 2, 3, 4]
tags: [typescript,error-handling,unknown,type-guards,assertion-functions,result-type,validation,zod]
versions: "TypeScript 7.0.2, Node.js 24.15, zod 4.6.7"
status: draft
updated: 2026-12-04
---

# Errors and data validation

🌐 [Русский](overview.ru.md) · **English**

> Error handling and data validation in TypeScript: `unknown` in `catch`, custom error classes, the `Result` type, type guards and validation at the boundaries (Zod).

## In short

In JavaScript you can throw anything, so in strict mode the variable in `catch` has type `unknown`: check it first (`instanceof Error`), then use it. TypeScript types exist only at compile time, so data from the outside world (JSON, environment variables, API responses) must be **validated at run time** at the system boundary: by hand (a type guard `v is T`, an assertion function `asserts v is T`) or with a schema (see [Zod](../../libraries/zod/overview.en.md)). Expected errors can be returned as values — a `Result<T, E>` type — and unexpected ones thrown. The previous module is [12 · Async types](../12-async-types/overview.en.md), the next is [14 · Testing: vitest](../14-testing-vitest/overview.en.md).

## Key ideas

- `catch (e)` gives `e: unknown` (the `useUnknownInCatchVariables` option is part of `strict`); only `unknown` or `any` may be annotated.
- `JSON.parse` returns `any`: assign the result to `unknown` and check it.
- A custom class extends `Error`, sets `name` and accepts `cause`.
- A guard `v is T` narrows the type in a branch; an assertion function `asserts v is T` narrows it after the call.
- A discriminated union `{ ok: true; value } | { ok: false; error }` makes the error part of the type.
- `assertNever(x: never)` turns an unhandled variant into a compile error.
- A Zod schema gives both a run-time check and a type (`z.infer`).

## Minimal example

```ts
import { z } from "zod";

const User = z.object({ id: z.number(), name: z.string().min(1) });
type User = z.infer<typeof User>;

const r = User.safeParse(JSON.parse('{"id":1,"name":""}'));
if (!r.success) console.log(r.error.issues.map((i) => i.path.join(".") + ": " + i.message));

const u: User = User.parse({ id: 1, name: "Ann" });
console.log(u.name);
```

```text
[ 'name: Too small: expected string to have >=1 characters' ]
Ann
```

## When to use and when not

| Task | Choice |
|---|---|
| Data from JSON, network, a file, `process.env` | validation at the boundary: a schema or a type guard |
| An expected error (bad input) | `Result` or an exception with a clear type |
| A programmer error, an impossible state | an exception (`throw`) |
| Releasing a resource on error | `try/finally` or `using` |
| Several parallel operations | `Promise.allSettled` / `Promise.any` |

- ❌ Do not cast external data with `as User`: that performs no check.
- ❌ Do not throw strings and objects that are not `Error`: they have no stack.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | `unknown` in `catch`, custom errors, `finally`, `JSON.parse`, type guards |
| [2. Advanced theory](advanced.en.md) | assertion functions, `Result`, `assertNever`, `allSettled`, `using` |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn typescript 13-errors-and-validation level 5` |
| 6. Tests | not created yet — `/learn typescript 13-errors-and-validation level 6` |

## Related materials

- [05 · Unions and narrowing](../05-unions-and-narrowing/overview.en.md)
- [12 · Async types](../12-async-types/overview.en.md)
- [14 · Testing: vitest](../14-testing-vitest/overview.en.md)
- [Zod](../../libraries/zod/overview.en.md)
- [14 · Testing: vitest](../14-testing-vitest/overview.en.md)
- [21 · TypeScript in production](../21-typescript-in-production/overview.en.md) — migrating from JavaScript, strictness, API design
- [Validated configuration](../../recipes/validated-config/overview.en.md) — environment variables and a schema
- [10 · TypeScript (Vue)](../../../vue/modules/10-typescript/overview.en.md)
