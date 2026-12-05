---
title: "Conditional types and infer"
lang: en
track: typescript
kind: module
doc: overview
slug: 10-conditional-types
part: 2
levels: [1, 2, 3, 4]
tags: [typescript,conditional-types,infer,distribution,never,template-literal-types]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Conditional types and infer

🌐 [Русский](overview.ru.md) · **English**

> TypeScript conditional types: `T extends U ? X : Y`, distribution over unions and type inference with `infer`.

## In short

A conditional type is an "if-then-else" at the type level: `T extends U ? X : Y` selects `X` if `T` fits `U`, otherwise `Y`. Together with `infer` it lets you "pull out" a part of a type — an array element, a function result, a promise value. If the parameter `T` is naked, a conditional type *distributes* over a union: `ToArray<string | number>` gives `string[] | number[]`. `Exclude`, `Extract`, `ReturnType`, `Awaited` and other utility types are built on conditional types ([module 09](../09-utility-types/overview.en.md)). The previous module is [09 · Utility types](../09-utility-types/overview.en.md).

## Key ideas

- `T extends U ? X : Y` checks compatibility and chooses a branch.
- For a "naked" type parameter a conditional type distributes over the members of a union.
- `infer R` declares a type variable that the compiler computes.
- `never` is the empty union: distribution over it gives `never`.
- To turn distribution off, wrap in a tuple: `[T] extends [U]`.
- Inside a generic function a conditional type stays "deferred", and a value cannot be returned without a cast.
- `infer X extends Y` (TS 4.7+) adds a constraint to the inferred type.

## Minimal example

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type IsString<T> = T extends string ? "yes" : "no";

type A = IsString<string>;          // "yes"
type B = IsString<number>;          // "no"
type C = IsString<"literal">;       // "yes": a literal extends string
type _1 = Expect<Equal<A, "yes">>;
type _2 = Expect<Equal<B, "no">>;
type _3 = Expect<Equal<C, "yes">>;

const a: A = "yes";
console.log(a);
```

```text
yes
```

## When to use and when not

| Task | Choice |
|---|---|
| The result type depends on the argument type | a conditional type |
| Extract a part of a type | `infer` |
| Filter a union | `Exclude`/`Extract` or your own conditional type |
| A simple transformation of fields | a mapped type (module 11) |
| The implementation depends on the type | overloads (a conditional type does not narrow inside the body) |

- ❌ Do not write deeply nested conditional types without need: they are costly for the compiler.
- ❌ Do not expect a conditional type in a return value to narrow inside the function.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | `T extends U ? X : Y`, distribution, `infer`, `never` and `boolean` |
| [2. Advanced theory](advanced.en.md) | conditional types in functions, key filtering, `infer extends`, several `infer`s |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn typescript 10-conditional-types level 5` |
| 6. Tests | not created yet — `/learn typescript 10-conditional-types level 6` |

## Related materials

- [05 · Unions and narrowing](../05-unions-and-narrowing/overview.en.md)
- [06 · Generics](../06-generics/overview.en.md)
- [09 · Utility types](../09-utility-types/overview.en.md)
- [11 · Mapped and template literal types](../11-mapped-and-template-literal-types/overview.en.md)
- [18 · Type-level programming](../18-type-level-programming/overview.en.md)
- [18 · Type-level programming](../18-type-level-programming/overview.en.md)
