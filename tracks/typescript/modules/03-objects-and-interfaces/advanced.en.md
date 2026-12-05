---
title: "Objects and interfaces: advanced"
lang: en
track: typescript
kind: module
doc: advanced
slug: 03-objects-and-interfaces
part: 1
tags: [typescript,interface,type-alias,structural-typing,index-signature,declaration-merging,readonly]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Objects and interfaces: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). The examples were checked with `tsc --strict` and run on Node.js 24.15.

## Declaration merging and redeclaration

```ts
interface Config { host: string }
interface Config { port: number }       // declarations of the same name are merged

const cfg: Config = { host: "localhost", port: 8080 };
console.log(cfg);
```

```text
{ host: 'localhost', port: 8080 }
```

Interfaces with the same name merge, which is why libraries let you extend their types (see module 15). `type` aliases cannot merge:

```ts
type Config = { host: string };
type Config = { port: number };
```

```text
snippet.ts(1,6): error TS2300: Duplicate identifier 'Config'.
snippet.ts(2,6): error TS2300: Duplicate identifier 'Config'.
```

## Compatibility: subtype and supertype

```ts
interface Wide { a: number; b: string }
interface Narrow { a: number }

declare const wide: Wide;
declare const narrow: Narrow;

const n: Narrow = wide;       // ok: a subtype is assignable to a supertype
const w: Wide = narrow;       // error: b is missing
```

```text
snippet.ts(8,7): error TS2741: Property 'b' is missing in type 'Narrow' but required in type 'Wide'.
```

A type with more properties is a subtype of a type with fewer: it can be passed where the smaller one is expected.

## readonly is shallow

```ts
interface Box { readonly items: string[] }
const b: Box = { items: ["a"] };
b.items.push("b");                  // readonly is shallow: the array itself is mutable
console.log(b.items);
```

```text
[ 'a', 'b' ]
```

```ts
interface Box { readonly items: string[] }
const b: Box = { items: ["a"] };
b.items = [];
```

```text
snippet.ts(3,3): error TS2540: Cannot assign to 'items' because it is a read-only property.
```

`readonly` protects the property assignment but not the content of the array or object it points to. Deep protection is given by `ReadonlyArray`, `as const` or `Readonly` in utility types (module 09).

## An optional property and `undefined`

```ts
interface Opts { retries?: number }
const o: Opts = {};
const withUndef: Opts = { retries: undefined };
console.log("retries" in o, "retries" in withUndef, Object.keys(withUndef));
```

```text
false true [ 'retries' ]
```

An optional property allows `undefined` but by default does not distinguish "no property" from "the property is `undefined`". The `exactOptionalPropertyTypes` option makes them differ:

```ts
interface Opts { retries?: number }
const o: Opts = { retries: undefined };
```

```text
snippet.ts(2,7): error TS2375: Type '{ retries: undefined; }' is not assignable to type 'Opts' with 'exactOptionalPropertyTypes: true'. Consider adding 'undefined' to the types of the target's properties.
  Types of property 'retries' are incompatible.
    Type 'undefined' is not assignable to type 'number'.
```

## Index signatures and noUncheckedIndexedAccess

```ts
interface Dict { [key: string]: number }
const d: Dict = { ann: 10 };
const n: number = d.missing;            // typed as number, but it is undefined at runtime
console.log(n);
```

```text
undefined
```

By default index access is typed as `number` although at runtime the value may be absent. The `noUncheckedIndexedAccess` option adds `undefined`:

```ts
interface Dict { [key: string]: number }
const d: Dict = { ann: 10 };
const n: number = d.missing;
```

```text
snippet.ts(3,7): error TS2322: Type 'number | undefined' is not assignable to type 'number'.
  Type 'undefined' is not assignable to type 'number'.
```

## keyof and generic access

```ts
interface User { id: number; name: string }
type Key = keyof User;                       // "id" | "name"

function get<K extends keyof User>(u: User, k: K): User[K] {
  return u[k];
}
const u: User = { id: 1, name: "Ann" };
const name: string = get(u, "name");
console.log(name, get(u, "id"));
```

```text
Ann 1
```

## Narrowing with in

```ts
interface Cat { meow(): void }
interface Dog { bark(): void }

function speak(pet: Cat | Dog) {
  if ("meow" in pet) pet.meow();       // the in operator narrows the union
  else pet.bark();
}
speak({ meow: () => console.log("meow") });
speak({ bark: () => console.log("woof") });
```

```text
meow
woof
```

## Classes and interfaces

```ts
interface Shape { area(): number }

class Square implements Shape {
  constructor(private side: number) {}
  area() { return this.side ** 2; }
}
console.log(new Square(3).area());
```

```text
9
```

`implements` only checks conformance; it adds neither inheritance nor code.

## Related materials

- [Basics](basics.en.md) · [Expert theory](expert.en.md)
- [07 · Classes](../07-classes/overview.en.md)
- [15 · Declaration files](../15-declaration-files/overview.en.md)

## Sources

- [TypeScript Handbook: Declaration Merging](https://www.typescriptlang.org/docs/handbook/declaration-merging.html)
- [TypeScript: exactOptionalPropertyTypes](https://www.typescriptlang.org/tsconfig/#exactOptionalPropertyTypes)
- [TypeScript: noUncheckedIndexedAccess](https://www.typescriptlang.org/tsconfig/#noUncheckedIndexedAccess)
