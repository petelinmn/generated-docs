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
updated: 2026-12-04
---

# Objects and interfaces: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked with `tsc --strict` (TypeScript 7.0.2) and run on Node.js 24.15.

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

## Related materials

- [Advanced theory](advanced.en.md)
- [Overview](overview.en.md)
- [02 · Basic types](../02-basic-types/overview.en.md)
- [05 · Objects and prototypes (JavaScript)](../../../javascript/modules/05-objects-and-prototypes/overview.en.md)

## Sources

- [TypeScript Handbook: Object Types](https://www.typescriptlang.org/docs/handbook/2/objects.html)
- [TypeScript Handbook: Everyday Types — Type Aliases and Interfaces](https://www.typescriptlang.org/docs/handbook/2/everyday-types.html#differences-between-type-aliases-and-interfaces)
- [TypeScript Handbook: Type Compatibility](https://www.typescriptlang.org/docs/handbook/type-compatibility.html)
