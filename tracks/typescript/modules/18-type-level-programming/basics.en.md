---
title: "Type-level programming: basics"
lang: en
track: typescript
kind: module
doc: basics
slug: 18-type-level-programming
part: 3
tags: [typescript,type-level-programming,recursive-types,tuple-types,template-literal-types,builder-pattern,branded-types,union-to-intersection]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Type-level programming: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked with `tsc --strict` (TypeScript 7.0.2) and run on Node.js 24.15. Types are compared with the `Equal`/`Expect` helper — on a mismatch the example does not compile, and only a success message is printed.

## Tuples as lists

A recursive conditional type takes a tuple apart just as a functional language takes a list apart: head, tail, last element, reverse:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Head<T extends readonly unknown[]> = T extends readonly [infer H, ...unknown[]] ? H : never;
type Tail<T extends readonly unknown[]> = T extends readonly [unknown, ...infer R] ? R : [];
type Last<T extends readonly unknown[]> = T extends readonly [...unknown[], infer L] ? L : never;
type Reverse<T extends readonly unknown[]> = T extends readonly [infer H, ...infer R] ? [...Reverse<R>, H] : [];

type _1 = Expect<Equal<Head<[1, 2, 3]>, 1>>;
type _2 = Expect<Equal<Tail<[1, 2, 3]>, [2, 3]>>;
type _3 = Expect<Equal<Last<[1, 2, 3]>, 3>>;
type _4 = Expect<Equal<Reverse<[1, 2, 3]>, [3, 2, 1]>>;
type _5 = Expect<Equal<[1, 2, 3]["length"], 3>>;
console.log("all type checks passed");
```

```text
all type checks passed
```

## Arithmetic on tuple length

Numbers at the type level are represented by the length of a tuple: `BuildTuple<N>` builds a tuple of `N` elements, and addition is the concatenation of two tuples:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type BuildTuple<N extends number, T extends unknown[] = []> =
  T["length"] extends N ? T : BuildTuple<N, [...T, unknown]>;
type Add<A extends number, B extends number> = [...BuildTuple<A>, ...BuildTuple<B>]["length"];

type _1 = Expect<Equal<Add<2, 3>, 5>>;
type _2 = Expect<Equal<Add<10, 15>, 25>>;
console.log("all type checks passed");
```

```text
all type checks passed
```

## Parsing strings

Template types with `infer` cut a string at a delimiter; recursion assembles the result:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Split<S extends string, D extends string> =
  S extends `${infer H}${D}${infer R}` ? [H, ...Split<R, D>] : S extends "" ? [] : [S];
type Join<T extends readonly string[], D extends string> =
  T extends readonly [infer H extends string] ? H
  : T extends readonly [infer H extends string, ...infer R extends string[]] ? `${H}${D}${Join<R, D>}`
  : "";
type CamelCase<S extends string> =
  S extends `${infer H}_${infer R}` ? `${H}${Capitalize<CamelCase<R>>}` : S;

type _1 = Expect<Equal<Split<"a.b.c", ".">, ["a", "b", "c"]>>;
type _2 = Expect<Equal<Join<["a", "b", "c"], "-">, "a-b-c">>;
type _3 = Expect<Equal<CamelCase<"user_first_name">, "userFirstName">>;
console.log("all type checks passed");
```

```text
all type checks passed
```

## Recursive mappings

A recursive mapped type applies a transformation at all levels of an object; functions are skipped so as not to turn them into objects:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type DeepReadonly<T> = T extends (...args: never[]) => unknown ? T
  : T extends object ? { readonly [K in keyof T]: DeepReadonly<T[K]> }
  : T;

type Cfg = { db: { host: string; ports: number[] }; name: string };
const c: DeepReadonly<Cfg> = { db: { host: "h", ports: [1] }, name: "n" };
c.db.host = "x";
```

```text
snippet.ts(9,6): error TS2540: Cannot assign to 'host' because it is a read-only property.
```

## Related materials

- [Overview](overview.en.md)
- [Advanced theory](advanced.en.md)
- [10 · Conditional types and `infer`](../10-conditional-types/overview.en.md)
- [11 · Mapped and template literal types](../11-mapped-and-template-literal-types/overview.en.md)

## Sources

- [TypeScript Handbook: Conditional Types](https://www.typescriptlang.org/docs/handbook/2/conditional-types.html)
- [TypeScript Handbook: Template Literal Types](https://www.typescriptlang.org/docs/handbook/2/template-literal-types.html)
- [TypeScript Handbook: Variadic Tuple Types (4.0)](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-0.html)
