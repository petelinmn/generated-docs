---
title: "Type system internals"
lang: en
track: typescript
kind: module
doc: overview
slug: 17-type-system-internals
part: 3
levels: [1, 2, 3, 4]
tags: [typescript,type-system,structural-typing,variance,assignability,satisfies,branded-types,soundness]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Type system internals

🌐 [Русский](overview.ru.md) · **English**

> The TypeScript type system's internals: structural compatibility, subtypes, variance, `satisfies`, literal widening and the places where the type system is "imprecise".

## In short

TypeScript checks types **structurally**: a value fits if it has the required members, and the name of the type does not matter. The "assignable" relation is built on subtypes: the literal `"x"` is a subtype of `string`, `never` is a subtype of everything, everything is a subtype of `unknown`. For generic types **variance** matters: a parameter can be covariant (`out`), contravariant (`in`) or invariant. The system is deliberately not fully sound: arrays are covariant, method parameters are bivariant, `any` and `!` switch checking off. The `satisfies` operator checks that a value matches a type without widening its own type. The previous module is [16 · Build and monorepos](../16-build-and-monorepos/overview.en.md), the next is [18 · Type-level programming](../18-type-level-programming/overview.en.md).

## Key ideas

- Compatibility is structural: extra members are allowed, except in fresh object literals (the excess property check).
- `never` ⊂ literals ⊂ primitives ⊂ `unknown`; `any` is compatible with everything and switches checking off.
- Function parameters are contravariant (`strictFunctionTypes`), while methods are bivariant.
- The `in`/`out` annotations set the variance of type parameters explicitly.
- `satisfies` checks but keeps the exact type of the expression; an annotation widens it to the declared one.
- `let` widens literals (`string`), `const` keeps them (`"x"`).
- "Branded" types (`string & { __brand }`) imitate nominal typing.

## Minimal example

```ts
type Colors = Record<string, string | number[]>;

const palette = { red: [255, 0, 0], green: "#00ff00" } satisfies Colors;
console.log(palette.red.map((n) => n / 255), palette.green.toUpperCase());

const widened: Colors = { red: [255, 0, 0], green: "#00ff00" };
console.log(widened.red.map);
```

```text
snippet.ts(7,25): error TS2339: Property 'map' does not exist on type 'string | number[]'.
  Property 'map' does not exist on type 'string'.
```

## When to use and when not

| Task | Choice |
|---|---|
| Check a value while keeping exact types | `satisfies` |
| Forbid substituting one `string` for another | a branded type |
| Set variance explicitly | `in` / `out` on a type parameter |
| A type that cannot be assigned by accident | `unique symbol`, a brand |
| Bypass checking for a while | `unknown` and narrowing, not `any` |

- ❌ Do not use `!` and `as` as a habit: they switch checking off.
- ❌ Do not rely on the absence of extra properties: they are allowed outside fresh literals.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | structural compatibility, literal widening, subtypes, `satisfies` |
| [2. Advanced theory](advanced.en.md) | variance, bivariant methods, imprecision of the type system, brands, `const` parameters |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn typescript 17-type-system-internals level 5` |
| 6. Tests | not created yet — `/learn typescript 17-type-system-internals level 6` |

## Related materials

- [03 · Objects and interfaces](../03-objects-and-interfaces/overview.en.md)
- [05 · Unions and narrowing](../05-unions-and-narrowing/overview.en.md)
- [06 · Generics](../06-generics/overview.en.md)
- [16 · Build and monorepos](../16-build-and-monorepos/overview.en.md)
- [18 · Type-level programming](../18-type-level-programming/overview.en.md)
- [18 · Type-level programming](../18-type-level-programming/overview.en.md)
