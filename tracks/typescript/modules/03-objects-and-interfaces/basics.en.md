---
title: "Objects and interfaces: basics"
lang: en
track: typescript
kind: module
doc: basics
slug: 03-objects-and-interfaces
part: 1
tags: [typescript,interface,type-alias,structural-typing,index-signature,declaration-merging,readonly]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-24
---

# Objects and interfaces: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked with `tsc --strict` (TypeScript 7.0.2) and run on Node.js 24.15.

## What this module is about

Almost everything in application code is objects: a product, an order, a user. The module teaches how to describe their shape with interfaces and type aliases, extend the descriptions, understand why the compiler accepts an object "by shape" and use dictionaries. The running example is the shop catalog: a product, a price with a discount, stock. Primitives, literal types and `unknown` are covered in [module 02](../02-basic-types/basics.en.md); JavaScript objects in the module [Objects and prototypes](../../../javascript/modules/05-objects-and-prototypes/basics.en.md).

By the end of the module the reader can:

- describe an object with an interface with optional and `readonly` fields;
- choose between `interface` and `type` and extend descriptions;
- explain structural typing and excess property checking;
- describe dictionaries with an index signature and `Record`;
- describe functions with fields and constructors in interfaces.

## Interfaces and optional properties

```ts
interface User {
  id: number;
  name: string;
  email?: string;            // optional
  readonly createdAt: Date;  // cannot be reassigned
}

const u: User = { id: 1, name: "Ann", createdAt: new Date(0) };
u.name = "Anna";
console.log(u.name, u.email ?? "no email", u.createdAt.getTime());
```

```text
Anna no email 0
```

Errors the compiler catches:

```ts
interface User { id: number; name: string; readonly createdAt: Date }
const a: User = { id: 1, createdAt: new Date() };
const b: User = { id: 1, name: "Ann", createdAt: new Date(), admin: true };
const c: User = { id: 1, name: "Ann", createdAt: new Date() };
c.createdAt = new Date();
```

```text
snippet.ts(2,7): error TS2741: Property 'name' is missing in type '{ id: number; createdAt: Date; }' but required in type 'User'.
snippet.ts(3,62): error TS2353: Object literal may only specify known properties, and 'admin' does not exist in type 'User'.
snippet.ts(5,3): error TS2540: Cannot assign to 'createdAt' because it is a read-only property.
```

## Type aliases

```ts
type Point = { x: number; y: number };
type Id = string | number;               // an alias can name any type
type Callback = (err: Error | null) => void;

const p: Point = { x: 1, y: 2 };
const id: Id = "a1";
const cb: Callback = (err) => console.log(err?.message ?? "ok");
cb(null);
console.log(p, id);
```

```text
ok
{ x: 1, y: 2 } a1
```

`type` can name any type: a union, a tuple, a function. `interface` describes only an object shape.

## Extension: extends and intersection

```ts
interface Named { name: string }
interface Aged { age: number }
interface Person extends Named, Aged { email?: string }

type Employee = Person & { company: string };    // an intersection of types

const e: Employee = { name: "Ann", age: 30, company: "Acme" };
console.log(e);
```

```text
{ name: 'Ann', age: 30, company: 'Acme' }
```

`extends` is for interfaces, `&` for any types. The differences on a property conflict are described in the [advanced theory](advanced.en.md).

## Structural typing

```ts
interface HasId { id: number }

function show(x: HasId) {
  console.log(x.id);
}

class Order { constructor(public id: number, public total: number) {} }
const order = new Order(7, 100);
const plain = { id: 8, label: "x" };

show(order);          // fits: structure matters, not the declared class
show(plain);          // fits: extra properties are fine for a variable
```

```text
7
8
```

The type `HasId` does not check where the value came from: both a class instance and a plain object fit.

## Excess property checking

```ts
interface HasId { id: number }
const fresh: HasId = { id: 1, extra: true };       // a fresh literal is checked strictly
```

```text
snippet.ts(2,31): error TS2353: Object literal may only specify known properties, and 'extra' does not exist in type 'HasId'.
```

The rule applies only to a "fresh" literal. A variable with additional properties (`plain` above) is accepted.

## Dictionaries and index signatures

```ts
interface Dict { [key: string]: number }
const scores: Dict = { ann: 10, bob: 7 };
scores.cara = 12;
console.log(Object.entries(scores));

const r: Record<"a" | "b", number> = { a: 1, b: 2 };
console.log(r);
```

```text
[ [ 'ann', 10 ], [ 'bob', 7 ], [ 'cara', 12 ] ]
{ a: 1, b: 2 }
```

## Methods, calls and constructors

```ts
interface Counter {
  count: number;
  inc(): void;                  // method syntax
  reset: () => void;            // property with a function type
}

const c: Counter = {
  count: 0,
  inc() { this.count++; },
  reset() { this.count = 0; },
};
c.inc(); c.inc();
console.log(c.count);
c.reset();
console.log(c.count);
```

```text
2
0
```

```ts
interface Formatter {
  (value: number): string;       // a call signature
  locale: string;
}

const fmt: Formatter = Object.assign((v: number) => v.toFixed(2), { locale: "en" });
console.log(fmt(3.14159), fmt.locale);

interface Ctor { new (name: string): { name: string } }
const make = (C: Ctor) => new C("x");
console.log(make(class { constructor(public name: string) {} }));
```

```text
3.14 en
{ name: 'x' }
```

## An analogy: a socket and a plug

An interface is a socket: it requires certain contacts (fields) and does not care where the plug came from. Any plug with the necessary contacts fits: from a lamp, a charger or a home-made one. This is structural typing: the shape matters, not the origin. Extra contacts on a plug do not matter while the plug is ready-made (a variable); but if the plug is made right at the socket (a fresh literal), an extra contact is considered an error — probably a typo.

```mermaid
classDiagram
    class Priced {
        priceCents: number
        discountPercent?: number
    }
    class Product {
        readonly sku: string
        title: string
    }
    class Stocked {
        stock: number
    }
    Priced <|.. Product : fits by shape
    Product <|-- Stocked : extends
    Priced <.. Gift : fits by shape
```

## A scenario: a discounted price for different sources

The function `finalPrice` accepts anything that has a price: a catalog product, gift wrapping (a class instance) and a partner quote (a plain object with an extra field). Then stock lies in a dictionary and money formatting is described as a function with a field. The file `catalog.ts` passes `tsc --strict`:

```ts
interface Product {
  readonly sku: string;
  title: string;
  priceCents: number;
  discountPercent?: number;
}

interface Stocked extends Product {
  stock: number;
}

type Priced = { priceCents: number; discountPercent?: number };

function finalPrice(item: Priced): number {
  const discount = item.discountPercent ?? 0;
  return Math.round(item.priceCents * (100 - discount) / 100);
}

class Gift {
  priceCents: number;
  wrap: boolean;
  constructor(priceCents: number, wrap: boolean) {
    this.priceCents = priceCents;
    this.wrap = wrap;
  }
}

const mug: Stocked = { sku: "M-1", title: "Mug", priceCents: 1200, discountPercent: 25, stock: 4 };
const gift = new Gift(500, true);
const quote = { priceCents: 999, source: "partner" };

console.log(finalPrice(mug), finalPrice(gift), finalPrice(quote));

const stockBySku: Record<string, number> = { "M-1": 4 };
stockBySku["T-2"] = 0;
const missing = stockBySku["X-9"];
console.log(Object.keys(stockBySku), missing);

interface PriceFormatter {
  (cents: number): string;
  currency: string;
}
const money: PriceFormatter = Object.assign(
  (cents: number) => `${(cents / 100).toFixed(2)} ${money.currency}`,
  { currency: "EUR" },
);
console.log(money(finalPrice(mug)));
```

```text
900 500 999
[ 'M-1', 'T-2' ] undefined
9.00 EUR
```

### Walkthrough

- `Stocked extends Product` gets all the fields of `Product` plus `stock`. The function `finalPrice` is declared on `Priced` — an alias with two fields; `mug` fits although it knows nothing about `Priced`: it has `priceCents` and an optional `discountPercent`. The result `900` is the first output line: 1200 with a 25% discount.
- `Gift` is a class and `quote` a plain object with the field `source` and both are accepted: `500` and `999` in the output. Types do not check the origin of a value. `quote` is a variable and not a fresh literal, so the extra field is not an error. But if a literal is passed directly, `finalPrice({ priceCents: 1, source: "x" })`, the compiler reports `TS2353` — "Object literal may only specify known properties".
- The class is written with explicit fields and not with `constructor(public ...)`: Node.js running `.ts` erases only types and rejects "parameter properties" with the error `ERR_UNSUPPORTED_TYPESCRIPT_SYNTAX`. More in the module [Classes](../07-classes/basics.en.md).
- `Record<string, number>` allows any string key. So `stockBySku["X-9"]` has the type `number` and at run time equals `undefined` (the second output line). The compiler trusts the index signature; the `noUncheckedIndexedAccess` option adds `| undefined` to the result and forces a check (see "Try it yourself").
- `PriceFormatter` is an interface with a call signature and a `currency` field: the value is a function and an object at once. `Object.assign` builds such a value; in the third output line `9.00 EUR` the currency is taken from the field.

## When `interface` is better and when `type`

To describe an object shape the two variants are almost equal and the choice is a matter of team convention. The practical differences are: an `interface` can be declared several times — the declarations merge (this is how library types are extended) and errors in extension are reported right at the place of conflict; a `type` does not merge but expresses unions, tuples, conditional and computed types. A common rule: take `interface` for public object contracts and `type` for everything else; the main thing is consistency within a project. Details and merging pitfalls are in the [advanced theory](advanced.en.md).

## An optional field: "absent" and "undefined"

The field `discountPercent?: number` allows two states: the property is absent from the object or it is present and equals `undefined`. For reading they are indistinguishable and for `in` and `Object.keys` they differ:

```ts
interface P { discountPercent?: number }
const a: P = { discountPercent: undefined };
const b: P = {};
console.log("discountPercent" in a, "discountPercent" in b);
```

```text
true false
```

In the ordinary `strict` mode both objects are valid. The `exactOptionalPropertyTypes` option (it is part of the recommended `tsconfig` created by `tsc --init`, see [module 01](../01-environment/basics.en.md)) forbids assigning `undefined` explicitly: `error TS2375: Type '{ discountPercent: undefined; }' is not assignable to type 'P' with 'exactOptionalPropertyTypes: true'`. This is useful when an object is serialized to JSON: a field with `undefined` and an absent field behave differently in an API.

## When to use what

| Task | Choice | Why |
|---|---|---|
| an object shape that is extended | `interface` | `extends`, declaration merging, clear errors |
| a union, tuple, function, computed type | `type` | `interface` cannot do this |
| a combination of several shapes | `A & B` | an intersection of any types |
| a dictionary with unknown keys | `Record<string, T>` | an index signature |
| a limited set of keys | `Record<"a" \| "b", T>` | completeness check |
| an immutable field | `readonly` | forbids assignment |
| a function with fields | a call signature | the value is a function and an object |

Comparison: in C# and Java types are nominal — compatibility is set by the declared name of a class or interface, while in TypeScript it is the shape, so one interface is satisfied by unrelated classes and literals ([C#: interfaces](../../../csharp/overview.en.md)). A close Python analogue is `Protocol` and `TypedDict` ([Python: OOP](../../../python/modules/05-oop/basics.en.md)). `readonly` in TypeScript is a compile-time check: at run time the field changes and an assignment through another type without `readonly` is let through by the compiler.

## Try it yourself

1. Pass a literal to `finalPrice` directly: `finalPrice({ priceCents: 1, source: "x" })`. What does `tsc` report?
2. Add the `--noUncheckedIndexedAccess` option to `tsc` and write `const v: number = stockBySku["X-9"];`. What changes?
3. Assign a `Product` with `readonly sku` to a variable of type `{ sku: string; title: string }` and change `sku` through it. Will the compiler stop this?

<details>
<summary>Answers</summary>

1. `error TS2353: Object literal may only specify known properties, and 'source' does not exist in type 'Priced'.` — excess property checking works on a fresh literal.
2. Without the option there is no error. With it: `error TS2322: Type 'number | undefined' is not assignable to type 'number'`: the result of indexed access may now be `undefined` and it has to be checked.
3. No: the compiler is silent and the original object changes (`B`). `readonly` is not part of type compatibility so it is easy to bypass through an intermediate type.

</details>

## Summary

- An interface or `type` describes an object shape; fields can be optional (`?`) and immutable (`readonly`).
- Typing is structural: any object with the necessary fields fits, regardless of its class.
- A fresh literal is checked for extra fields, a variable is not.
- A dictionary is `Record<string, T>` or an index signature; reading a missing key gives `undefined` and the type does not show it without `noUncheckedIndexedAccess`.
- An interface can describe functions with properties and constructors.

**Next:** in the scenario functions accepted and returned numbers, while how to describe default, optional and rest parameters, overloads and `this` is in the module [Functions](../04-functions/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [Overview](overview.en.md)
- [02 · Basic types](../02-basic-types/overview.en.md)
- [05 · Objects and prototypes (JavaScript)](../../../javascript/modules/05-objects-and-prototypes/overview.en.md)

## Sources

- [TypeScript Handbook: Object Types](https://www.typescriptlang.org/docs/handbook/2/objects.html)
- [TypeScript Handbook: Everyday Types — Type Aliases and Interfaces](https://www.typescriptlang.org/docs/handbook/2/everyday-types.html#differences-between-type-aliases-and-interfaces)
- [TypeScript Handbook: Type Compatibility](https://www.typescriptlang.org/docs/handbook/type-compatibility.html)
