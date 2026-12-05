---
title: "Type-level programming"
lang: en
track: typescript
kind: module
doc: overview
slug: 18-type-level-programming
part: 3
levels: [1, 2, 3, 4]
tags: [typescript,type-level-programming,recursive-types,tuple-types,template-literal-types,builder-pattern,branded-types,union-to-intersection]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Type-level programming

🌐 [Русский](overview.ru.md) · **English**

> Type-level programming in TypeScript: recursive types, tuple and string manipulation, type-safe APIs, brand types and recursion limits.

## In short

The TypeScript type system is a small functional language: conditional types (`extends ? :`) are `if`, `infer` is pattern matching, recursion is a loop, tuples are lists, unions are sets. They are used to build types that parse strings (`Split`, `CamelCase`), compute object paths (`Paths<T>`), set function arguments from data (`emit("open", payload)`) or accumulate knowledge step by step (a builder). The power has a price: complex types slow compilation, read badly in error messages and hit the recursion limit (about 1000 steps for tail recursion). The foundation is modules [10](../10-conditional-types/overview.en.md) and [11](../11-mapped-and-template-literal-types/overview.en.md). The previous module is [17 · Type system internals](../17-type-system-internals/overview.en.md), the next is [19 · Decorators](../19-decorators/overview.en.md).

## Key ideas

- A conditional type is `if`, `infer` is matching, a recursive type is a loop; tuples serve as lists.
- Arithmetic is built on the length of tuples (`BuildTuple<N>["length"]`).
- Strings are parsed with template types and `infer`: `Split`, `Join`, `CamelCase`.
- `Paths<T>` and `Get<T, P>` make access by path type-safe.
- A builder accumulates the type with an intersection at each step.
- A conditional type in a rest parameter changes the signature depending on the data.
- Brands (`T & { [brand]: B }`) tell same-shaped values apart.
- Recursion is limited: tail recursion around 1000, other kinds less (error TS2589).

## Minimal example

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Paths<T> = T extends object
  ? { [K in keyof T & string]: T[K] extends object ? K | `${K}.${Paths<T[K]>}` : K }[keyof T & string]
  : never;
type Get<T, P extends string> = P extends `${infer H}.${infer R}`
  ? H extends keyof T ? Get<T[H], R> : never
  : P extends keyof T ? T[P] : never;

type Cfg = { db: { host: string; port: number }; name: string };
type _1 = Expect<Equal<Paths<Cfg>, "db" | "db.host" | "db.port" | "name">>;
type _2 = Expect<Equal<Get<Cfg, "db.port">, number>>;

function get<T, P extends Paths<T>>(o: T, p: P): Get<T, P & string> {
  return p.split(".").reduce<any>((acc, k) => acc[k], o);
}

const cfg: Cfg = { db: { host: "h", port: 5432 }, name: "n" };
const port = get(cfg, "db.port");
type _3 = Expect<Equal<typeof port, number>>;
console.log(port);
```

```text
5432
```

## When to use and when not

| Task | Choice |
|---|---|
| Type-safe access by a string path | `Paths<T>` and `Get<T, P>` |
| Events with different payloads | an event map + a conditional rest parameter |
| Step-by-step accumulation of a type | a builder with an intersection |
| Not mixing up units of measure | a brand |
| Parsing a string (a route, a name) | template types with `infer` |

- ❌ Do not replace with types what is simpler to check at run time.
- ❌ Do not build deep recursive types without need: they slow compilation (see module 20).

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | tuples as lists, arithmetic, parsing strings, recursive mappings |
| [2. Advanced theory](advanced.en.md) | `Paths`/`Get`, builder, typed events, `UnionToIntersection`, brands, recursion limits |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn typescript 18-type-level-programming level 5` |
| 6. Tests | not created yet — `/learn typescript 18-type-level-programming level 6` |

## Related materials

- [10 · Conditional types and `infer`](../10-conditional-types/overview.en.md)
- [11 · Mapped and template literal types](../11-mapped-and-template-literal-types/overview.en.md)
- [17 · Type system internals](../17-type-system-internals/overview.en.md)
- [20 · Compiler performance](../20-compiler-performance/overview.en.md)
- [19 · Decorators](../19-decorators/overview.en.md)
- [Compiler performance](../20-compiler-performance/overview.en.md) — measurements, incremental, isolatedDeclarations
- [type-fest (library)](../../libraries/type-fest/overview.en.md) — ready-made utility types
