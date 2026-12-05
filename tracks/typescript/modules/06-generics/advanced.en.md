---
title: "Generics: advanced"
lang: en
track: typescript
kind: module
doc: advanced
slug: 06-generics
part: 1
tags: [typescript,generics,type-parameters,constraints,keyof,inference,variance]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Generics: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). The examples were checked with `tsc --strict` and run on Node.js 24.15.

## How type parameters are inferred

```ts
function first<T>(xs: readonly T[]): T | undefined { return xs[0]; }
const a = first([1, 2, 3]);                  // number | undefined
const b = first(["a", 1]);                   // string | number | undefined
const c = first([]);                         // undefined (T is never)
console.log(a, b, c);
```

```text
1 a undefined
```

An empty array gives `T = never` (and the result `undefined`); a mixed one gives a union of elements. If one parameter appears in several arguments, candidates are combined only when possible; otherwise `T` is determined by the first argument (for the literal `1` that is the type `1`) and the other arguments are checked against it:

```ts
function pick<T>(a: T, b: T): T { return a; }
const ok = pick("a", "b");                   // T = string
const lit = pick<"a" | "b">("a", "b");
console.log(ok, lit);
```

```text
a a
```

```ts
function pick<T>(a: T, b: T): T { return a; }
pick(1, "x");
```

```text
snippet.ts(2,9): error TS2345: Argument of type '"x"' is not assignable to parameter of type '1'.
```

The choice of candidates is described in the [expert theory](expert.en.md).

## const type parameters

```ts
function tuple<const T extends readonly unknown[]>(...xs: T): T { return xs; }
const t = tuple("a", 1);                     // readonly ["a", 1]
const check: readonly ["a", 1] = t;
console.log(t);

function plain<T extends readonly unknown[]>(...xs: T): T { return xs; }
const u = plain("a", 1);                     // [string, number]: widened elements
const wide: [string, number] = u;
console.log(u);
```

```text
[ 'a', 1 ]
[ 'a', 1 ]
```

The `const` modifier on a type parameter (TS 5.0+) keeps literals and makes the tuple `readonly`, like `as const` at the call.

## Generics and callbacks

```ts
function apply<T>(x: T, f: (v: T) => void) { f(x); }
apply(5, (v) => v.toUpperCase());
```

```text
snippet.ts(2,19): error TS2339: Property 'toUpperCase' does not exist on type 'number'.
```

The callback parameter type comes from `T` inferred from the first argument.

```ts
async function fetchAll<T>(loaders: Array<() => Promise<T>>): Promise<T[]> {
  return Promise.all(loaders.map((l) => l()));
}
const r = await fetchAll([async () => 1, async () => 2]);
console.log(r);
```

```text
[ 1, 2 ]
```

## Constructors and factories

```ts
function make<T>(ctor: new () => T): T {
  return new ctor();
}
class Cat { name = "tom"; }
console.log(make(Cat).name);
```

```text
tom
```

## Generic function types

```ts
type Mapper<T, U> = (x: T) => U;
const toLen: Mapper<string, number> = (s) => s.length;

type Identity = <T>(x: T) => T;
const id: Identity = (x) => x;
console.log(toLen("four"), id(1), id("a"));
```

```text
4 1 a
```

## Conditional types inside generics

```ts
type ElementOf<T> = T extends readonly (infer E)[] ? E : never;
type A = ElementOf<string[]>;
type B = ElementOf<[number, boolean]>;
const a: A = "x";
const b: B = true;
console.log(a, b);
```

```text
x true
```

In detail — in module 10.

## Variance: in and out

```ts
interface Producer<out T> { get(): T }
interface Consumer<in T> { set(v: T): void }

declare const pStr: Producer<string>;
declare const cStr: Consumer<string>;
const p: Producer<string | number> = pStr;     // ok: out (covariant)
const c: Consumer<"a"> = cStr;                 // ok: in (contravariant)
const bad: Consumer<string | number> = cStr;   // error
```

```text
snippet.ts(8,7): error TS2322: Type 'Consumer<string>' is not assignable to type 'Consumer<string | number>'.
  Type 'string | number' is not assignable to type 'string'.
    Type 'number' is not assignable to type 'string'.
```

`out T` is a covariant parameter (a producer), `in T` is contravariant (a consumer). The annotations are checked by the compiler and speed up type comparison.

## Explicit type arguments and empty containers

```ts
const empty = [];                         // evolving array type
empty.push(1);
const m = new Map();                      // Map<any, any>
const typed = new Map<string, number>();
typed.set("a", 1);
console.log(empty, m.size, typed);
```

```text
[ 1 ] 0 Map(1) { 'a' => 1 }
```

`new Map()` without arguments is `Map<any, any>`: specify the types explicitly.

## Related materials

- [Basics](basics.en.md) · [Expert theory](expert.en.md)
- [09 · Utility types](../09-utility-types/overview.en.md)
- [10 · Conditional types and infer](../10-conditional-types/overview.en.md)
- [18 · Type-level programming](../18-type-level-programming/overview.en.md)

## Sources

- [TypeScript Handbook: Generics — Generic Constraints](https://www.typescriptlang.org/docs/handbook/2/generics.html#generic-constraints)
- [TypeScript 5.0: const Type Parameters](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-5-0.html#const-type-parameters)
- [TypeScript 4.7: Variance Annotations](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-7.html#optional-variance-annotations-for-type-parameters)
