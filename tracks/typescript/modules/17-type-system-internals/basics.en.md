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
updated: 2026-12-24
---

# Type system internals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked with `tsc --strict` (TypeScript 7.0.2) and run on Node.js 24.15. Types are compared with the `Equal`/`Expect` helper: on a mismatch the example does not compile.

## What this module is about

To read compiler errors confidently one needs to know the rules by which it decides "this type fits here". The module explains them without formalities: compatibility is determined by shape, literal types widen depending on the place, types have a hierarchy of subtypes and the `satisfies` operator checks a value without losing its exact type. The running example is a table of order shipping rates. Structural typing first appeared in [module 03](../03-objects-and-interfaces/basics.en.md), literal types and `never` in [module 02](../02-basic-types/basics.en.md), `as const` and `typeof` in [module 11](../11-mapped-and-template-literal-types/basics.en.md); here they are assembled into a common picture.

By the end of the module the reader can:

- explain why a value fits or does not fit a type (shape, not name);
- predict whether a literal type widens for `let`, `const` and `as const`;
- understand the hierarchy: literal → primitive, `never` → everything → `unknown`;
- choose between a type annotation and `satisfies`;
- check computed types with the `Equal`/`Expect` helper.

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

## An analogy: admission by size and not by name

A type is a template in the form of a groove: any part with the needed projections fits regardless of who made it and what it is called. Extra projections do not matter if the part is already finished; if the part is machined right to the groove (a fresh literal) an extra projection is a defect. A literal type is a part with a serial number, a primitive a part without a number: a part with a number fits wherever "just a part" is suitable but not vice versa.

```mermaid
flowchart BT
    N[never] --> L["literal 'standard'"]
    L --> S[string]
    S --> U[unknown]
    N --> O["object { weightGrams, ... }"]
    O --> H["HasWeight { weightGrams }"]
    H --> U
```

## A scenario: a table of shipping rates

The rates lie in the object `shipping`. The operator `satisfies Record<string, Rate>` checks that each entry is a `Rate` but keeps the exact keys; the same table assigned to a variable with an annotation loses them. Below are the widening of literals (`let` and `const`), a list of allowed methods through `as const` and compatibility of a class and a plain object with the interface `HasWeight`. The `Expect<Equal<...>>` checks run at compile time; the file `rates.ts` passes `tsc --strict`:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;

interface Rate {
  days: number;
  cents: number;
}

// satisfies: checked against Rate, but the exact keys and literal types are kept
const shipping = {
  standard: { days: 5, cents: 499 },
  express: { days: 1, cents: 1299 },
} satisfies Record<string, Rate>;

// annotation: checked, but the type widens to the declared one
const widened: Record<string, Rate> = shipping;

type _1 = Expect<Equal<keyof typeof shipping, "standard" | "express">>;
type _2 = Expect<Equal<keyof typeof widened, string>>;

// widening of literals
let method = "standard";
const fixed = "standard";
type _3 = Expect<Equal<typeof method, string>>;
type _4 = Expect<Equal<typeof fixed, "standard">>;

const allowed = ["standard", "express"] as const;
type Method = (typeof allowed)[number];
type _5 = Expect<Equal<Method, "standard" | "express">>;

function cost(m: Method): number {
  return shipping[m].cents;
}

// structural compatibility: a class instance and a plain object both fit
interface HasWeight {
  weightGrams: number;
}
class Parcel {
  weightGrams: number;
  label: string;
  constructor(weightGrams: number, label: string) {
    this.weightGrams = weightGrams;
    this.label = label;
  }
}
const heavy = (x: HasWeight): boolean => x.weightGrams > 1000;

const loose = { weightGrams: 1500, source: "scale" };
console.log(heavy(new Parcel(500, "mug")), heavy(loose));

console.log(cost("express"), shipping.standard.days, widened["anything"]);
method = "pigeon";
console.log(method, fixed);
```

```text
false true
1299 5 undefined
pigeon standard
```

### Walkthrough

- `shipping` is declared with `satisfies`: `keyof typeof shipping` is `"standard" | "express"` and the function `cost(m: Method)` can index the table without checks. For `widened`, declared with the annotation `Record<string, Rate>`, the key is any string: `widened["anything"]` compiles and gives `undefined` at run time (the third value in the second output line). `satisfies` gave both the shape check and the exact keys.
- For `let method = "standard"` `string` is inferred because the variable can be changed later (the last output line: `pigeon`). For `const fixed = "standard"` the literal `"standard"` is inferred: the value will not change. The message `Argument of type 'string' is not assignable to parameter of type 'Method'` for `f(n)` with `let n` is a direct consequence of widening. An `as const` array fixes the literals and `(typeof allowed)[number]` builds a union from them.
- `heavy(x: HasWeight)` accepts both an instance of `Parcel` (it has the field `weightGrams`, the rest does not matter) and a plain object `loose` with the extra field `source`: the first output line is `false true`. The class name does not take part in the check. If `loose` were a literal right in the call the extra field would give an excess property error (`TS2353`, [module 03](../03-objects-and-interfaces/basics.en.md)).
- The hierarchy: `never` fits anywhere (there are no values), the literal `"standard"` is a subtype of `string` and `unknown` is the top into which everything fits. So `const b: string = a` (where `a: "standard"`) is allowed and the reverse is the error `Type 'string' is not assignable to type '"x"'`; a value of type `unknown` is assignable only to `unknown` and `any`.
- One property of `satisfies`: the check relates to the expression at the moment of declaration. The declaration `const c = { standard: { days: "5", cents: 499 } } satisfies Record<string, Rate>` is rejected: `Type 'string' is not assignable to type 'number'`. So typos in the data (and not only in the types) are found where the data is written.

## When to use what

| Situation | What happens | How to get another |
|---|---|---|
| `let x = "a"` | type `string` | `let x: "a" = "a"` |
| `const x = "a"` | type `"a"` | — |
| `const o = { m: "a" }` | field `m: string` | `as const` or an annotation |
| `const a = ["x", "y"]` | `string[]` | `as const` |
| `: Type` on a declaration | the value is seen as `Type` | `satisfies Type` keeps the exact type |
| `x as Type` | an assertion, no check | `satisfies` checks |
| extra fields on a variable | allowed | a fresh literal disallows |

Comparison: in C# and Java compatibility is nominal — a class must explicitly declare that it implements an interface; in TypeScript a match of shape is enough (duck typing checked at compile time). The closest to such a model is Go: an interface is satisfied implicitly ([Go](../../../golang/overview.en.md)). A side effect of structural typing is accidental compatibility of unrelated types; to tell values such as "an order identifier" and "a user identifier" apart "branded" types are used ([the advanced level](advanced.en.md)).

## Try it yourself

1. Read `b.express.cents` for `b: Record<string, Rate>` and `a.express` for an object with `satisfies`. Which code does not compile?
2. Pass to a function with a parameter `Method` the values `const m = "standard"`, `let n = "standard"` and `o.method` from `const o = { method: "standard" }`.
3. Write `days: "5"` in the rates table with `satisfies Record<string, Rate>`. What does `tsc` say?

<details>
<summary>Answers</summary>

1. `a.express` — `error TS2339: Property 'express' does not exist on type ...`. While `b.express.cents` compiles: for `Record<string, Rate>` the key is any string (without `noUncheckedIndexedAccess`) so the access passes and a `TypeError` fails at run time.
2. Errors only for `n` and `o.method`: `Argument of type 'string' is not assignable to parameter of type 'Method'`. `const m` keeps the literal; `let n` and an object field widen to `string`. The fix for an object is `as const` or `satisfies`.
3. `error TS2322: Type 'string' is not assignable to type 'number'` — on the line with `days: "5"`: `satisfies` checks the values at once on writing.

</details>

## Summary

- Type compatibility is determined by shape: any object with the necessary members fits regardless of its class.
- A fresh literal is checked for extra fields, a variable is not.
- `let` and object fields widen a literal to a primitive, `const` and `as const` keep it.
- The hierarchy: `never` → literal → primitive → `unknown`; assignment downwards is forbidden.
- `satisfies` checks a value and keeps its exact type while an annotation widens it to the declared one.

**Next:** the compatibility rules work at the level of values and simple types while the same operations can be performed over the types themselves: counting, matching, recursive processing. How this works is in the module [Type-level programming](../18-type-level-programming/basics.en.md).

## Related materials

- [Overview](overview.en.md)
- [Advanced theory](advanced.en.md)
- [03 · Objects and interfaces](../03-objects-and-interfaces/overview.en.md)
- [05 · Unions and narrowing](../05-unions-and-narrowing/overview.en.md)

## Sources

- [TypeScript Handbook: Type Compatibility](https://www.typescriptlang.org/docs/handbook/type-compatibility.html)
- [TypeScript Handbook: Everyday Types](https://www.typescriptlang.org/docs/handbook/2/everyday-types.html)
- [TypeScript 4.9: the satisfies operator](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-9.html)
