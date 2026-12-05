---
title: "ts-pattern"
lang: en
track: typescript
kind: library
doc: overview
slug: ts-pattern
part: 2
levels: [1, 2, 3, 4]
tags: [ts-pattern,pattern-matching,discriminated-unions,exhaustive,typescript]
versions: "ts-pattern 5.9.2, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# ts-pattern

🌐 [Русский](overview.ru.md) · **English**

> ts-pattern is a pattern-matching library for TypeScript: the expression `match(...).with(...).exhaustive()` narrows types and checks that all variants are handled.

## In short

TypeScript has no `match` operator; it is usually replaced by a chain of `if` or a `switch`. The `ts-pattern` library adds the expression `match(value).with(pattern, handler)...`, where a pattern can be a literal, a part of an object, a predicate or a construct from `P`. The value's type in the handler is narrowed by the pattern, and `.exhaustive()` does not compile if a variant is not handled. It is a natural way to work with the discriminated unions from [module 06](../../modules/05-unions-and-narrowing/overview.en.md).

## Key ideas

- `match(x).with(pattern, (v) => ...)` is an expression that returns a value.
- `.exhaustive()` checks completeness: a missed variant is a compile error (and an exception at run time).
- `.otherwise(...)` is the default branch.
- `P` is a set of patterns: `P.string`, `P.number`, `P.array`, `P.union`, `P.select`, `P.nullish`, `P.when`.
- `isMatching(pattern)` creates a type guard.
- Patterns narrow the value's type in the handler.
- The library works at run time, so it adds a small cost.

## Minimal example

```ts
import { match } from "ts-pattern";

type Shape =
  | { kind: "circle"; r: number }
  | { kind: "square"; side: number }
  | { kind: "rect"; w: number; h: number };

const area = (s: Shape): number =>
  match(s)
    .with({ kind: "circle" }, ({ r }) => Math.PI * r ** 2)
    .with({ kind: "square" }, ({ side }) => side ** 2)
    .with({ kind: "rect" }, ({ w, h }) => w * h)
    .exhaustive();

console.log(area({ kind: "square", side: 3 }));
console.log(area({ kind: "rect", w: 2, h: 5 }));
console.log(area({ kind: "circle", r: 1 }).toFixed(3));
```

```text
9
10
3.142
```

## When to use and when not

| Situation | Choice |
|---|---|
| Discriminated unions with several variants | `match` + `.exhaustive()` |
| Complex conditions with nested objects | `match` with patterns |
| One simple `if` | a plain `if` |
| A hot loop where speed matters | `switch` |

- ❌ Do not leave `.otherwise` where a completeness check is needed: a new variant will pass silently.
- ❌ Do not wrap a single check in `match`: it complicates the code.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | `match`, `.with`, `.exhaustive`, `.otherwise` |
| [2. Advanced theory](advanced.en.md) | `P` patterns, `P.select`, `P.union`, tuples, `isMatching` |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn typescript ts-pattern level 5` |
| 6. Tests | not created yet — `/learn typescript ts-pattern level 6` |

## Related materials

- [05 · Unions and narrowing](../../modules/05-unions-and-narrowing/overview.en.md)
- [13 · Errors and validation](../../modules/13-errors-and-validation/overview.en.md)
- [type-fest](../type-fest/overview.en.md)
