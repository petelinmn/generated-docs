---
title: "Type-level programming: expert"
lang: en
track: typescript
kind: module
doc: expert
slug: 18-type-level-programming
part: 3
tags: [typescript,type-level-programming,recursive-types,tuple-types,template-literal-types,builder-pattern,branded-types,union-to-intersection]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Type-level programming: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Version: TypeScript 7.0.2, Node.js 24.15.

## Reference

| Technique | Idea | Verified in |
|---|---|---|
| `Head`, `Tail`, `Last` | `infer` in tuple positions (`[infer H, ...unknown[]]`) | basic theory |
| `Reverse` | recursion over the tail, concatenation `[...Reverse<R>, H]` | basic theory |
| `BuildTuple`, `Add` | a number = the length of a tuple | basic theory |
| `Split`, `Join`, `CamelCase` | a template type with `infer` and recursion | basic theory |
| `DeepReadonly` | a recursive mapping, functions skipped | basic theory |
| `Paths`, `Get` | a union of paths and computing the type at a path | advanced theory |
| Builder | accumulation by the intersection `T & { [P in K]: V }` | advanced theory |
| A conditional rest parameter | `...p: E[K] extends undefined ? [] : [E[K]]` | advanced theory |
| `UnionToIntersection`, `IsUnion` | contravariance of a function parameter | advanced theory |
| A brand with `unique symbol` | a unique key for the marker | advanced theory |
| The recursion limit | tail recursion — hundreds of steps, TS2589 beyond | advanced theory |

> ⚠️ Check: the exact recursion limits (instantiation depth, tuple element count, union size) in TypeScript 7.0.2 — the examples verify only the values 900 (passes) and 1000 (error TS2589) for tail recursion.

## Internals

A conditional type with an unresolved parameter is deferred and evaluated on substitution. Recursive aliases are expanded lazily, and conditional types in tail position are evaluated by the compiler iteratively (without stack growth), so such types withstand hundreds of steps; other recursive forms reach the limit sooner and give "Type instantiation is excessively deep and possibly infinite" (TS2589). Type evaluation results are cached by arguments, so reusing the same types is cheap while a multitude of different ones is expensive. Distribution over a union is performed for a "naked" type parameter in a conditional type: each member is evaluated separately.

> ⚠️ Check: the details of iterative evaluation of tail recursion and the concrete limits in TypeScript 7 (the Go-based implementation) — taken from source and documentation; only the behaviour on the examples above was verified by running.

## Gotchas

- **`IsUnion` and `UnionToIntersection` rely on distribution and contravariance** — their result is sensitive to the order and shape of types; do not use them in public APIs without type tests.
- **Recursion is limited:** the tail form withstands 900 steps, 1000 no longer (see the advanced theory).
- **Error messages** for complex types are long and hard to read; it helps to introduce intermediate aliases with clear names.
- **`Paths` for recursive types** (a tree with a field `children: Node[]`) may not terminate.
- **Types do not replace data validation** (see [module 13](../13-errors-and-validation/overview.en.md)).
- **Type tests:** compare results with the `Equal`/`Expect` helper or `expectTypeOf` (see [module 14](../14-testing-vitest/overview.en.md)).

## Trade-offs and alternatives

- **A complex type or function overloads:** several overloads read more simply but do not scale to arbitrary data.
- **A ready-made library:** type-fest contains proven `Paths`, `Get`, `Simplify` and others; write your own types for project specifics.
- **Generating types from a schema:** if the structure is described by data (Zod, OpenAPI), it is better to infer the type from the schema than to write it by hand (see [Zod](../../libraries/zod/overview.en.md)).
- **Compile time:** complex types slow checking; diagnostics are in module 20.

## Interview questions

<details><summary>1. How are `if`, a loop and a list expressed in types?</summary>

`if` is a conditional type `extends ? :`, a loop is recursion, a list is a tuple, matching is `infer`.

→ [basics](basics.en.md#tuples-as-lists)

</details>

<details><summary>2. How do you add numbers at the type level?</summary>

Build tuples of the needed length (`BuildTuple<N>`), concatenate them and take `["length"]`.

→ [basics](basics.en.md#arithmetic-on-tuple-length)

</details>

<details><summary>3. How do you parse a string with a type?</summary>

With a template type with `infer`: ``S extends `${infer H}${D}${infer R}` `` and recursion over the rest.

→ [basics](basics.en.md#parsing-strings)

</details>

<details><summary>4. Why are functions skipped in `DeepReadonly`?</summary>

Otherwise a function would turn into a mapped object and lose its call signature.

→ [basics](basics.en.md#recursive-mappings)

</details>

<details><summary>5. What do `Paths<T>` and `Get<T, P>` do?</summary>

`Paths` builds a union of paths `"a.b"`, `Get` computes the type at a path; together they make `get(obj, "a.b")` type-safe.

→ [advanced theory](advanced.en.md#object-paths-paths-and-get)

</details>

<details><summary>6. How does a type-safe builder work?</summary>

Each step returns a builder of type `T & { [P in K]: V }`, and `build()` folds the intersection.

→ [advanced theory](advanced.en.md#a-builder-that-accumulates-a-type)

</details>

<details><summary>7. How to make the `emit` argument optional for events without data?</summary>

With a conditional type in a rest parameter: `...p: E[K] extends undefined ? [] : [E[K]]`.

→ [advanced theory](advanced.en.md#typed-events)

</details>

<details><summary>8. How does `UnionToIntersection` work?</summary>

It distributes the union into functions with each member as a parameter, then infers a single parameter with `infer` in a contravariant position — giving an intersection.

→ [advanced theory](advanced.en.md#unions-and-intersections)

</details>

<details><summary>9. Why a brand type and how is it built?</summary>

To avoid mixing same-shaped values (metres and seconds): an intersection with a marker type under a `unique symbol` key.

→ [advanced theory](advanced.en.md#brand-types-for-units-of-measure)

</details>

<details><summary>10. What is the recursion limit for types?</summary>

Tail recursion of conditional types withstands hundreds of steps (verified: 900 works, 1000 is error TS2589); other forms hit the limit earlier.

→ [advanced theory](advanced.en.md#recursion-limits)

</details>

<details><summary>11. Why are complex types dangerous?</summary>

They slow compilation, give long error messages and may not terminate (TS2589).

→ [expert theory](expert.en.md#gotchas)

</details>

<details><summary>12. When is a ready-made type library better?</summary>

For typical tasks (`Paths`, `Get`, `Simplify`): type-fest is proven and tested.

→ [expert theory](expert.en.md#trade-offs-and-alternatives)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [20 · Compiler performance](../20-compiler-performance/overview.en.md)
- [type-fest](../../libraries/type-fest/overview.en.md)

## Sources

- [TypeScript Handbook: Conditional Types](https://www.typescriptlang.org/docs/handbook/2/conditional-types.html)
- [TypeScript 4.5: Tail-Recursion Elimination on Conditional Types](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-5.html)
- [TypeScript 4.1: Template Literal Types and Recursive Conditional Types](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-1.html)
