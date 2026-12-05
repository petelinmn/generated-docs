---
title: "Conditional types and infer: advanced"
lang: en
track: typescript
kind: module
doc: advanced
slug: 10-conditional-types
part: 2
tags: [typescript,conditional-types,infer,distribution,never,template-literal-types]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Conditional types and infer: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). The examples were checked with `tsc --strict` and run on Node.js 24.15.

## Conditional types in function signatures

```ts
type Result<T> = T extends Error ? { ok: false; error: T } : { ok: true; value: T };

function wrap<T>(x: T): Result<T> {
  return (x instanceof Error ? { ok: false, error: x } : { ok: true, value: x }) as Result<T>;
}
const a = wrap(5);
const b = wrap(new Error("boom"));
console.log(a, b.ok);
```

```text
{ ok: true, value: 5 } false
```

```ts
type Result<T> = T extends Error ? { ok: false; error: T } : { ok: true; value: T };
function wrap<T>(x: T): Result<T> {
  return x instanceof Error ? { ok: false, error: x } : { ok: true, value: x };
}
```

```text
snippet.ts(3,31): error TS2322: Type '{ ok: false; error: T & Error; }' is not assignable to type 'Result<T>'.
snippet.ts(3,57): error TS2322: Type '{ ok: true; value: T; }' is not assignable to type 'Result<T>'.
```

Inside a generic function body `Result<T>` stays unresolved: the compiler does not know which branch was chosen and does not narrow it by `instanceof`. So the cast `as Result<T>` is needed (or overloads).

```ts
function f<T>(x: T): T extends string ? number : boolean {
  return typeof x === "string" ? 1 : false;
}
```

```text
snippet.ts(2,34): error TS2322: Type '1' is not assignable to type 'T extends string ? number : boolean'.
snippet.ts(2,38): error TS2322: Type 'false' is not assignable to type 'T extends string ? number : boolean'.
```

```ts
function f<T>(x: T): T extends string ? number : boolean {
  return (typeof x === "string" ? 1 : false) as T extends string ? number : boolean;
}
const a: number = f("s");
const b: boolean = f(1);
console.log(a, b);
```

```text
1 false
```

For the calling code the type is already resolved: `f("s")` is `number`, `f(1)` is `boolean`.

## Filtering keys

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type NonFunctionKeys<T> = { [K in keyof T]: T[K] extends (...a: any[]) => any ? never : K }[keyof T];
type OnlyData<T> = Pick<T, NonFunctionKeys<T>>;

interface Account { id: number; owner: string; deposit(n: number): void }
type Data = OnlyData<Account>;
type _1 = Expect<Equal<Data, { id: number; owner: string }>>;
const d: Data = { id: 1, owner: "Ann" };
console.log(d);
```

```text
{ id: 1, owner: 'Ann' }
```

A conditional type inside a mapped type turns unneeded keys into `never`, and the indexing `[keyof T]` collects the rest.

## infer with a constraint and in templates

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type FirstNum<T> = T extends [infer H extends number, ...unknown[]] ? H : never;
type _1 = Expect<Equal<FirstNum<[1, "a"]>, 1>>;
type _2 = Expect<Equal<FirstNum<["a", 1]>, never>>;

type ParseInt<S> = S extends `${infer N extends number}` ? N : never;
type _3 = Expect<Equal<ParseInt<"42">, 42>>;
type _4 = Expect<Equal<ParseInt<"x">, never>>;
console.log("ok");
```

```text
ok
```

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Split<S extends string> = S extends `${infer H},${infer T}` ? [H, ...Split<T>] : [S];
type _1 = Expect<Equal<Split<"a,b,c">, ["a", "b", "c"]>>;

type Trim<S extends string> = S extends ` ${infer R}` | `${infer R} ` ? Trim<R> : S;
type _2 = Expect<Equal<Trim<"  hi ">, "hi">>;
console.log("ok");
```

```text
ok
```

`infer X extends number` (TS 4.7+) constrains the inference, and in template literal types `infer` parses strings — the basis of types for routes and paths (module 11).

## Several infers of one variable

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Pair<T> = T extends { a: infer X; b: infer X } ? X : never;   // the same infer in two covariant positions: union
type _1 = Expect<Equal<Pair<{ a: string; b: number }>, string | number>>;

type Fn<T> = T extends { f: (x: infer X) => void; g: (x: infer X) => void } ? X : never;   // contravariant positions: intersection
type _2 = Expect<Equal<Fn<{ f: (x: string) => void; g: (x: number) => void }>, string & number>>;
console.log("ok");
```

```text
ok
```

The same variable in covariant positions gives a union, in contravariant ones an intersection.

## Utility types built on conditionals

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type MyExclude<T, U> = T extends U ? never : T;
type MyExtract<T, U> = T extends U ? T : never;
type _1 = Expect<Equal<MyExclude<"a" | "b" | "c", "a">, "b" | "c">>;
type _2 = Expect<Equal<MyExtract<"a" | 1, string>, "a">>;
console.log("ok");
```

```text
ok
```

## Overloads and ReturnType

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
declare function f(x: string): number;
declare function f(x: number): string;
type R = ReturnType<typeof f>;
type _1 = Expect<Equal<R, string>>;          // the last overload wins
console.log("ok");
```

```text
ok
```

## Related materials

- [Basics](basics.en.md) · [Expert theory](expert.en.md)
- [11 · Mapped and template literal types](../11-mapped-and-template-literal-types/overview.en.md)
- [18 · Type-level programming](../18-type-level-programming/overview.en.md)

## Sources

- [TypeScript Handbook: Distributive Conditional Types](https://www.typescriptlang.org/docs/handbook/2/conditional-types.html#distributive-conditional-types)
- [TypeScript 4.7: extends Constraints on infer](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-7.html#extends-constraints-on-infer-type-variables)
