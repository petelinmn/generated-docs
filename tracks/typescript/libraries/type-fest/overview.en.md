---
title: "type-fest"
lang: en
track: typescript
kind: library
doc: overview
slug: type-fest
part: 2
levels: [1, 2, 3, 4]
tags: [type-fest,utility-types,typescript,type-level,jsonify,tagged-types]
versions: "type-fest 6.0.3, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# type-fest

🌐 [Русский](overview.ru.md) · **English**

> type-fest is a collection of ready-made utility types for TypeScript (`Simplify`, `SetOptional`, `PartialDeep`, `Tagged`, `Get`, `Jsonify` and many others) that complements the built-in `Partial`, `Pick`, `Omit`.

## In short

The built-in TypeScript utility types (`Partial`, `Pick`, `Omit`) are not always enough: you may need a deep `Partial`, "make only one field optional", "at least one of the fields", or a type of the path to a nested value. The `type-fest` package contains such types. It adds no run-time code: everything is imported with `import type`. Many types are built with the techniques from [modules 10 and 18](../../modules/18-type-level-programming/overview.en.md); reading their sources is useful as a textbook.

## Key ideas

- Types only: `import type { ... } from "type-fest"`, zero run-time cost.
- A type result is checked with `IsEqual` or by assigning a value.
- `Simplify` flattens intersections into a readable object.
- `SetOptional`, `SetRequired`, `Except`, `PartialDeep`, `ReadonlyDeep` — targeted changes to objects.
- `Tagged` — nominal types (identifiers).
- `Paths` and `Get` — safe access by a string path.
- `Jsonify` — the type of data after `JSON.stringify` and `JSON.parse`.

## Minimal example

```ts
import type { Except, SetOptional, SetRequired } from "type-fest";

interface User {
  id: number;
  name: string;
  email?: string;
}

type NewUser = SetOptional<User, "id">;
type ContactUser = SetRequired<User, "email">;
type PublicUser = Except<User, "email">;

const n: NewUser = { name: "Ann" };
const c: ContactUser = { id: 1, name: "Ann", email: "a@example.com" };
const p: PublicUser = { id: 1, name: "Ann" };
console.log(n, c, p);

// @ts-expect-error email is required in ContactUser
const bad: ContactUser = { id: 1, name: "Ann" };
// @ts-expect-error email does not exist in PublicUser
const bad2: PublicUser = { id: 1, name: "Ann", email: "x" };
console.log(bad, bad2);
```

```text
{ name: 'Ann' } { id: 1, name: 'Ann', email: 'a@example.com' } { id: 1, name: 'Ann' }
{ id: 1, name: 'Ann' } { id: 1, name: 'Ann', email: 'x' }
```

## When to use and when not

| Situation | Choice |
|---|---|
| One or two fields of a type must change | `SetOptional`, `SetRequired`, `Except` |
| Types of nested configurations | `PartialDeep`, `ReadonlyDeep` |
| Plain `Partial`, `Pick`, `Omit` | the built-in types |
| Avoiding a dependency | write the type yourself |

- ❌ Do not add the library for one three-line type: write it yourself.
- ❌ Do not build a public API on complex types: checking them is expensive (see [module 20](../../modules/20-compiler-performance/overview.en.md)).

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | targeted object changes, `RequireAtLeastOne`, how to check types |
| [2. Advanced theory](advanced.en.md) | deep types, `LiteralUnion`, `Tagged`, case, `Paths` and `Get`, `Jsonify` |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn typescript type-fest level 5` |
| 6. Tests | not created yet — `/learn typescript type-fest level 6` |

## Related materials

- [10 · Conditional types](../../modules/10-conditional-types/overview.en.md)
- [18 · Type-level programming](../../modules/18-type-level-programming/overview.en.md)
- [21 · TypeScript in production](../../modules/21-typescript-in-production/overview.en.md)
- [ts-pattern](../ts-pattern/overview.en.md) — pattern matching
