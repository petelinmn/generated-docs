---
title: "Unions and narrowing"
lang: en
track: typescript
kind: module
doc: overview
slug: 05-unions-and-narrowing
part: 1
levels: [1, 2, 3, 4]
tags: [typescript,union-types,intersection-types,narrowing,discriminated-union,type-guard,never]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Unions and narrowing

🌐 [Русский](overview.ru.md) · **English**

> Unions, intersections and type narrowing in TypeScript: how a value "of one of several types" becomes a concrete type through checks.

## In short

A union `A | B` says: the value is of one of the types. Until the type is refined only what is common to all variants is available. **Narrowing** refines the type inside a code branch by a check: `typeof`, `instanceof`, `in`, equality, truthiness or your own predicate function. **Discriminated unions** are especially handy — variants with a common literal field (`kind`) on which `switch` narrows the type, and a `default` branch of type `never` guarantees all cases are covered. An intersection `A & B` is a value fitting both types at once. The previous module is [04 · Functions](../04-functions/overview.en.md); the next on the topic is [06 · Generics](../06-generics/overview.en.md).

## Key ideas

- `A | B` is one of; only the common part is available until narrowed.
- Narrowing works through `typeof`, `instanceof`, `in`, `===`, truthiness and assignment.
- A discriminated union: a common literal field, `switch` on it narrows the variant.
- Exhaustiveness check: in `default` the value has type `never`.
- A custom predicate `x is T` extends the set of checks.
- `A & B` combines the requirements of both types; incompatible primitives give `never`.
- Conditional types distribute over unions.

## Minimal example

```ts
function pad(x: string | number): string {
  if (typeof x === "number") {
    return x.toFixed(1).padStart(6);     // x is number here
  }
  return x.padEnd(6);                    // x is string here
}
console.log(JSON.stringify([pad(3), pad("ab")]));
```

```text
["   3.0","ab    "]
```

## When to use and when not

| Task | Choice |
|---|---|
| A value of one of several types | a union |
| Variants with different fields | a discriminated union |
| A "success or error" result | `Result<T>` of two variants |
| Combining several shapes | an intersection |
| A finite set of strings | a union of literals |

- ❌ Do not use `as` assertions where narrowing is enough.
- ❌ Do not leave a union without an exhaustiveness check if variants will be added.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | unions, `typeof`/`instanceof`/`in`, discriminated unions, intersections |
| [2. Advanced theory](advanced.en.md) | exhaustiveness check, predicates, `Result<T>`, `unknown`, closures |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn typescript 05-unions-and-narrowing level 5` |
| 6. Tests | not created yet — `/learn typescript 05-unions-and-narrowing level 6` |

## Related materials

- [02 · Basic types](../02-basic-types/overview.en.md)
- [04 · Functions](../04-functions/overview.en.md)
- [06 · Generics](../06-generics/overview.en.md)
- [10 · Conditional types and infer](../10-conditional-types/overview.en.md)
- Analogue: [C#: modern C# — pattern matching](../../../csharp/modules/11-modern-csharp/overview.en.md)
- [13 · Errors and data validation](../13-errors-and-validation/overview.en.md)
- [17 · Type system internals](../17-type-system-internals/overview.en.md)
- [ts-pattern (library)](../../libraries/ts-pattern/overview.en.md) — pattern matching and exhaustiveness
