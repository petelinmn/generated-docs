---
title: "Type system internals: basics"
lang: en
track: typescript
kind: module
doc: basics
slug: 17-type-system-internals
part: 3
tags: [typescript,type-system,structural-typing,variance,assignability,satisfies,branded-types,soundness]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Type system internals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked with `tsc --strict` (TypeScript 7.0.2) and run on Node.js 24.15. Types are compared with the `Equal`/`Expect` helper: on a mismatch the example does not compile.

## Structural compatibility

A value fits if it has all the required members. The name of the class or interface does not matter, extra members are allowed:

```ts
interface Point { x: number; y: number }
class P3 { constructor(public x: number, public y: number, public z: number) {} }

const p: Point = new P3(1, 2, 3);            // structural: the extra member z does not matter
console.log(p.x + p.y);
```

```text
3
```

The exception is a "fresh" object literal: the excess property check applies to it. The same object through a variable passes:

```ts
interface Point { x: number; y: number }

const a: Point = { x: 1, y: 2, z: 3 };       // a fresh literal: excess property check
const o = { x: 1, y: 2, z: 3 };
const b: Point = o;                          // a variable: no check
console.log(b);
```

```text
snippet.ts(3,32): error TS2353: Object literal may only specify known properties, and 'z' does not exist in type 'Point'.
```

## Literal widening

`let` widens a literal's type to the primitive, `const` keeps the exact type, and an array of different values gets a union:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
let a = "x";
const b = "x";
let c = [1, "a"];
const d = { n: 1 } as const;
type _1 = Expect<Equal<typeof a, string>>;
type _2 = Expect<Equal<typeof b, "x">>;
type _3 = Expect<Equal<typeof c, (string | number)[]>>;
type _4 = Expect<Equal<typeof d, { readonly n: 1 }>>;
console.log(a, b, c, d);
```

```text
x x [ 1, 'a' ] { n: 1 }
```

## Subtypes and special types

A literal is a subtype of its primitive, but not the other way round:

```ts
let a: "x" = "x";
let b: string = a;                           // a literal is a subtype of string
let c: "x" = b;                              // the other way round is not allowed
```

```text
snippet.ts(3,5): error TS2322: Type 'string' is not assignable to type '"x"'.
```

`unknown` is assignable only to `unknown` and `any`; everything else needs narrowing:

```ts
declare const u: unknown;
const s: string = u;
```

```text
snippet.ts(2,7): error TS2322: Type 'unknown' is not assignable to type 'string'.
```

`never` is assignable to anything, because a value of that type does not exist:

```ts
declare const n: never;
const s: string = n;                         // never is assignable to everything
const x: number = n;
export { s, x };
```

## satisfies

`satisfies` checks an expression against a type but keeps its own type. An annotation, by contrast, widens the type to the declared one (`palette.red.map` at the end is unavailable):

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

`satisfies` also catches typos in keys:

```ts
type Config = { host: string; port: number };
const c = { host: "x", prot: 80 } satisfies Config;
```

```text
snippet.ts(2,24): error TS2353: Object literal may only specify known properties, and 'prot' does not exist in type 'Config'.
```

## Related materials

- [Overview](overview.en.md)
- [Advanced theory](advanced.en.md)
- [03 · Objects and interfaces](../03-objects-and-interfaces/overview.en.md)
- [05 · Unions and narrowing](../05-unions-and-narrowing/overview.en.md)

## Sources

- [TypeScript Handbook: Type Compatibility](https://www.typescriptlang.org/docs/handbook/type-compatibility.html)
- [TypeScript Handbook: Everyday Types](https://www.typescriptlang.org/docs/handbook/2/everyday-types.html)
- [TypeScript 4.9: the satisfies operator](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-9.html)
