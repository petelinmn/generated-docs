---
title: "Conditional types and infer: basics"
lang: en
track: typescript
kind: module
doc: basics
slug: 10-conditional-types
part: 2
tags: [typescript,conditional-types,infer,distribution,never,template-literal-types]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Conditional types and infer: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked with `tsc --strict` (TypeScript 7.0.2) and run on Node.js 24.15. Types are verified by the `Equal`/`Expect` helper from the first lines of each example: if the computed type did not match the stated one the example would not compile.

## A conditional type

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

The condition `T extends U` is an assignability check: the literal `"literal"` is assignable to `string`, so the result is `"yes"`.

## Distribution over a union

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type ToArray<T> = T extends unknown ? T[] : never;
type D = ToArray<string | number>;               // distributes: string[] | number[]
type _1 = Expect<Equal<D, string[] | number[]>>;

type ToArrayNo<T> = [T] extends [unknown] ? T[] : never;
type N = ToArrayNo<string | number>;             // no distribution: (string | number)[]
type _2 = Expect<Equal<N, (string | number)[]>>;

const d: D = [1];
const n: N = [1, "a"];
console.log(d, n);
```

```text
[ 1 ] [ 1, 'a' ]
```

When the checked type is a "naked" parameter (`T extends ...`) the conditional type is applied to each member of the union separately and the results are united. The wrapper `[T] extends [U]` checks the union as a whole.

## Type inference: infer

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type ElementOf<T> = T extends readonly (infer E)[] ? E : never;
type Unwrap<T> = T extends Promise<infer U> ? U : T;
type Ret<F> = F extends (...args: any[]) => infer R ? R : never;
type First<T> = T extends [infer H, ...unknown[]] ? H : never;

type _1 = Expect<Equal<ElementOf<string[]>, string>>;
type _2 = Expect<Equal<Unwrap<Promise<number>>, number>>;
type _3 = Expect<Equal<Ret<() => boolean>, boolean>>;
type _4 = Expect<Equal<First<[1, "a"]>, 1>>;
type _5 = Expect<Equal<ElementOf<number>, never>>;
console.log("all checked at compile time");
```

```text
all checked at compile time
```

`infer E` introduces a type variable inside the condition; if the pattern does not match the result is `never`. This is how `ReturnType`, `Parameters`, `Awaited` work.

## Chains of conditions

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type TypeName<T> =
  T extends string ? "string" :
  T extends number ? "number" :
  T extends boolean ? "boolean" :
  T extends undefined ? "undefined" :
  T extends (...a: any[]) => any ? "function" :
  "object";

type _1 = Expect<Equal<TypeName<"a">, "string">>;
type _2 = Expect<Equal<TypeName<() => void>, "function">>;
type _3 = Expect<Equal<TypeName<string | number>, "string" | "number">>;
type _4 = Expect<Equal<TypeName<{ a: 1 }>, "object">>;
console.log("ok");
```

```text
ok
```

## The values `never` and `boolean`

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type IsNever<T> = T extends never ? true : false;
type R = IsNever<never>;                    // never: distribution over an empty union
type _1 = Expect<Equal<R, never>>;

type IsNever2<T> = [T] extends [never] ? true : false;
type _2 = Expect<Equal<IsNever2<never>, true>>;
type _3 = Expect<Equal<IsNever2<string>, false>>;
console.log("ok");
```

```text
ok
```

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Y<T> = T extends true ? "t" : "f";
type _1 = Expect<Equal<Y<boolean>, "t" | "f">>;      // boolean is true | false: distributes
console.log("ok");
```

```text
ok
```

The empty union `never` gives `never` on distribution (not `true`/`false`), so to check for `never` use `[T] extends [never]`. The type `boolean` is `true | false` and distributes too.

## Related materials

- [Advanced theory](advanced.en.md)
- [Overview](overview.en.md)
- [09 · Utility types](../09-utility-types/overview.en.md)

## Sources

- [TypeScript Handbook: Conditional Types](https://www.typescriptlang.org/docs/handbook/2/conditional-types.html)
- [TypeScript Handbook: Inferring Within Conditional Types](https://www.typescriptlang.org/docs/handbook/2/conditional-types.html#inferring-within-conditional-types)
