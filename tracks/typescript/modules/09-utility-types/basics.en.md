---
title: "Utility types: basics"
lang: en
track: typescript
kind: module
doc: basics
slug: 09-utility-types
part: 2
tags: [typescript,utility-types,partial,pick,omit,record,returntype,awaited,noinfer]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-24
---

# Utility types: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked with `tsc --strict` (TypeScript 7.0.2) and run on Node.js 24.15. In snippets with type checks the helper `Equal`/`Expect` is used (it is defined in the first two lines of each example): if a type did not match the stated one, the example would not compile.

## What this module is about

In application code the same object appears in several forms: a full product from the database, data for creation (without `id`), a patch for update (all fields optional), a public card (without the cost price). Describing each form by hand means sooner or later getting a discrepancy. Utility types derive the derived types from a single source. The running example is the shop catalog: a product and operations on it. They rely on object description ([module 03](../03-objects-and-interfaces/basics.en.md)) and generics ([module 06](../06-generics/basics.en.md)): a utility type is a generic alias with a built-in name.

By the end of the module the reader can:

- derive types of an object: `Partial`, `Required`, `Readonly`, `Pick`, `Omit`;
- set dictionaries with a fixed set of keys through `Record`;
- filter unions: `Exclude`, `Extract`, `NonNullable`;
- extract types from functions: `Parameters`, `ReturnType`, `Awaited`;
- know the limitations: `Partial` is shallow, `Omit` does not check keys.

## Partial, Required, Readonly

```ts
interface User { id: number; name: string; email?: string }

type Patch = Partial<User>;           // every property optional
function update(u: User, patch: Patch): User {
  return { ...u, ...patch };
}
console.log(update({ id: 1, name: "Ann" }, { name: "Anna" }));

type Full = Required<User>;           // every property required (also removes ?)
const f: Full = { id: 1, name: "A", email: "a@x" };
const ro: Readonly<User> = { id: 1, name: "A" };
console.log(f, ro);
```

```text
{ id: 1, name: 'Anna' }
{ id: 1, name: 'A', email: 'a@x' } { id: 1, name: 'A' }
```

```ts
interface User { id: number; name: string; email?: string }
const f: Required<User> = { id: 1, name: "A" };
const ro: Readonly<User> = { id: 1, name: "A" };
ro.name = "B";
```

```text
snippet.ts(2,7): error TS2741: Property 'email' is missing in type '{ id: number; name: string; }' but required in type 'Required<User>'.
snippet.ts(4,4): error TS2540: Cannot assign to 'name' because it is a read-only property.
```

`Partial` makes properties optional, `Required` makes them required (and removes `?`), `Readonly` forbids assignment. All three act only at the top level.

## Pick and Omit

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
interface User { id: number; name: string; email: string; password: string }

type Public = Omit<User, "password">;
type Brief = Pick<User, "id" | "name">;
type _1 = Expect<Equal<Public, { id: number; name: string; email: string }>>;
type _2 = Expect<Equal<Brief, { id: number; name: string }>>;

const pub: Public = { id: 1, name: "Ann", email: "a@x" };
const brief: Brief = { id: 1, name: "Ann" };
console.log(pub, brief);
```

```text
{ id: 1, name: 'Ann', email: 'a@x' } { id: 1, name: 'Ann' }
```

```ts
interface User { id: number; name: string }
type Wrong = Omit<User, "idd">;       // Omit does not check keys: no error
const w: Wrong = { id: 1, name: "x" };
type Right = Pick<User, "idd">;
```

```text
snippet.ts(4,25): error TS2344: Type '"idd"' does not satisfy the constraint 'keyof User'.
```

`Pick` checks that the keys exist while `Omit` does not: the typo `"idd"` in `Omit` simply excludes nothing.

## Record

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Role = "admin" | "user" | "guest";
const perms: Record<Role, string[]> = {
  admin: ["read", "write"],
  user: ["read"],
  guest: [],
};
type _1 = Expect<Equal<keyof typeof perms, Role>>;
console.log(perms.admin);

const counts: Record<string, number> = {};
counts["a"] = (counts["a"] ?? 0) + 1;
console.log(counts);
```

```text
[ 'read', 'write' ]
{ a: 1 }
```

```ts
type Role = "admin" | "user";
const perms: Record<Role, number> = { admin: 1 };
```

```text
snippet.ts(2,7): error TS2741: Property 'user' is missing in type '{ admin: number; }' but required in type 'Record<Role, number>'.
```

## Exclude, Extract, NonNullable

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type T = "a" | "b" | 1 | 2 | null | undefined;
type S = Extract<T, string>;                 // "a" | "b"
type N = Exclude<T, string>;                 // 1 | 2 | null | undefined
type NN = NonNullable<T>;                    // "a" | "b" | 1 | 2
type _1 = Expect<Equal<S, "a" | "b">>;
type _2 = Expect<Equal<N, 1 | 2 | null | undefined>>;
type _3 = Expect<Equal<NN, "a" | "b" | 1 | 2>>;
const x: NN = 1;
console.log(x);
```

```text
1
```

## Types from functions and classes

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
function make(id: number, name: string) {
  return { id, name, tags: [] as string[] };
}
type P = Parameters<typeof make>;            // [id: number, name: string]
type R = ReturnType<typeof make>;
type _1 = Expect<Equal<P, [id: number, name: string]>>;
type _2 = Expect<Equal<R, { id: number; name: string; tags: string[] }>>;

const args: P = [1, "a"];
console.log(make(...args));
```

```text
{ id: 1, name: 'a', tags: [] }
```

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
class Point { constructor(public x: number, public y: number) {} }
type CP = ConstructorParameters<typeof Point>;
type IT = InstanceType<typeof Point>;
type _1 = Expect<Equal<CP, [x: number, y: number]>>;
type _2 = Expect<Equal<IT, Point>>;

const args: CP = [1, 2];
const p: IT = new Point(...args);
console.log(p);
```

```text
Point { x: 1, y: 2 }
```

## Awaited

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
async function load() { return { ok: true }; }
type L = Awaited<ReturnType<typeof load>>;
type _1 = Expect<Equal<L, { ok: boolean }>>;
type _2 = Expect<Equal<Awaited<Promise<Promise<number>>>, number>>;
type _3 = Expect<Equal<Awaited<number | Promise<string>>, number | string>>;
const l: L = { ok: true };
console.log(l);
```

```text
{ ok: true }
```

## String utility types

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type U = Uppercase<"abc">;
type L = Lowercase<"ABC">;
type C = Capitalize<"abc">;
type Un = Uncapitalize<"ABC">;
type _1 = Expect<Equal<U, "ABC">>;
type _2 = Expect<Equal<L, "abc">>;
type _3 = Expect<Equal<C, "Abc">>;
type _4 = Expect<Equal<Un, "aBC">>;
const c: C = "Abc";
console.log(c);
```

```text
Abc
```

## An analogy: a document template and its copies

There is one complete product form. Copies are made from it: for creation a copy without the number (the system issues it), for editing a copy where all fields can be left empty, for publication a copy with the "cost price" field pasted over. A fix to the form automatically reaches the copies because they refer to the original. A field that is not on the form can be pasted over without a warning — this is the `Omit` trap.

```mermaid
flowchart TD
    P[Product] -->|Omit id| C[CreateProduct]
    C -->|Partial| U[UpdateProduct]
    P -->|Omit costCents| PU[PublicProduct]
    P -->|Pick id, title| K[ProductCard]
    F[createProduct] -->|Parameters| A[CreateArgs]
    F -->|Awaited ReturnType| R[Created]
```

## A scenario: the forms of one product

The interface `Product` is the single source; `CreateProduct`, `UpdateProduct`, `PublicProduct` and `ProductCard` are derived from it. The functions `createProduct` and `updateProduct` work with these forms and the argument and result types are taken from the function itself. The file `api.ts` passes `tsc --strict` and runs directly (a top-level `await` is allowed in an ESM module):

```ts
type Category = "mugs" | "tea";

interface Product {
  id: number;
  title: string;
  category: Category;
  priceCents: number;
  costCents: number;
  note?: string;
}

type CreateProduct = Omit<Product, "id">;
type UpdateProduct = Partial<CreateProduct>;
type PublicProduct = Omit<Product, "costCents">;
type ProductCard = Pick<Product, "id" | "title">;

const db = new Map<number, Product>();
let nextId = 1;

async function createProduct(input: CreateProduct): Promise<Product> {
  const product: Product = { id: nextId++, ...input };
  db.set(product.id, product);
  return product;
}

function updateProduct(id: number, patch: UpdateProduct): Product | undefined {
  const current = db.get(id);
  if (!current) return undefined;
  const updated: Product = { ...current, ...patch };
  db.set(id, updated);
  return updated;
}

function toPublic(p: Product): PublicProduct {
  const { costCents, ...rest } = p;
  void costCents;
  return rest;
}

type CreateArgs = Parameters<typeof createProduct>;
type Created = Awaited<ReturnType<typeof createProduct>>;

const args: CreateArgs = [{ title: "Mug", category: "mugs", priceCents: 1200, costCents: 700 }];
const created: Created = await createProduct(...args);
await createProduct({ title: "Green tea", category: "tea", priceCents: 450, costCents: 200 });
updateProduct(created.id, { priceCents: 1100 });

const countByCategory: Record<Category, number> = { mugs: 0, tea: 0 };
for (const p of db.values()) countByCategory[p.category]++;

const cards: ProductCard[] = [...db.values()].map(({ id, title }) => ({ id, title }));

console.log(toPublic(db.get(1)!));
console.log(countByCategory, cards);
```

```text
{ id: 1, title: 'Mug', category: 'mugs', priceCents: 1100 }
{ mugs: 1, tea: 1 } [ { id: 1, title: 'Mug' }, { id: 2, title: 'Green tea' } ]
```

### Walkthrough

- `Omit<Product, "id">` removes the field assigned by the system; `Partial<CreateProduct>` makes the other fields optional — this gives a patch. If a new mandatory field appears in `Product` it automatically becomes mandatory in `CreateProduct` and all calling places will show an error: this is the point of a single source.
- `Parameters<typeof createProduct>` gives a tuple of arguments and `Awaited<ReturnType<typeof createProduct>>` the result type after `await` (`Product`, not `Promise<Product>`). The variable `args` of type `CreateArgs` is spread into the call `createProduct(...args)`. Types stay linked with the function: after changing its signature there is no need to look for copies.
- `toPublic` removes `costCents` at run time: the destructuring `{ costCents, ...rest }` creates a new object without the field. The type `Omit` only describes the result: without the destructuring the secret field would stay in the data even if the type does not show it. The first output line does not contain `costCents` exactly for this reason; `priceCents: 1100` is the result of `updateProduct`.
- `Record<Category, number>` requires all keys: a missing `tea` or an extra `books` gives errors `TS2741` and `TS2353` (checked in "Try it yourself"). So adding a category to `Category` forces updating the dictionary `countByCategory` — the output `{ mugs: 1, tea: 1 }`.
- `ProductCard` (`Pick<Product, "id" | "title">`) describes a "card" for a list. Unlike `Omit`, `Pick` checks that the keys exist: `Pick<Product, "titel">` will not compile.

## When to use what

| Task | Type | Note |
|---|---|---|
| all fields optional (a patch) | `Partial<T>` | shallow |
| all fields required | `Required<T>` | removes `?` |
| forbid assignment | `Readonly<T>` | top level only |
| keep part of the fields | `Pick<T, K>` | `K` is checked |
| remove part of the fields | `Omit<T, K>` | `K` is not checked |
| a dictionary with a set of keys | `Record<K, V>` | requires all keys |
| remove variants of a union | `Exclude<T, U>` | |
| keep variants | `Extract<T, U>` | |
| remove `null` and `undefined` | `NonNullable<T>` | |
| arguments, result of a function | `Parameters`, `ReturnType` | |
| the result after `await` | `Awaited<T>` | |

Comparison: utility types are an alternative to hand-written DTO classes and mappers from C# and Java ([ASP.NET Core](../../../aspnet-core/overview.en.md)): instead of a separate class and conversion a derived type is declared and the data transformation, when needed, is written explicitly like `toPublic`. In Python a similar role is played by `TypedDict` with `total=False` and `Required`/`NotRequired` ([Python: types](../../../python/modules/01-environment/basics.en.md)). When a custom transformation that is not among the built-in ones is needed, a mapped type is written ([the module Mapped types](../11-mapped-and-template-literal-types/basics.en.md)).

## Try it yourself

1. Write `Omit<P, "costCent">` with a typo and `Pick<P, "costCent">`. What does `tsc` say?
2. Assign to `Partial<P>` a nested object with a missing field: `{ address: { city: "Berlin" } }` where `address: { city: string; zip: string }`. Will there be an error?
3. For `Record<"mugs" | "tea", number>` write a literal with an extra key `books` and a literal without `tea`. What does `tsc` report?

<details>
<summary>Answers</summary>

1. For `Omit` there is no error: the type just removes nothing. For `Pick`: `error TS2344: Type '"costCent"' does not satisfy the constraint 'keyof P'.`
2. Yes: `error TS2741: Property 'zip' is missing in type '{ city: string; }' but required in type '{ city: string; zip: string; }'.` `Partial` acts only on the top level; nested fields need a custom recursive type.
3. `error TS2353: Object literal may only specify known properties, and 'books' does not exist in type 'Record<Category, number>'` and `error TS2741: Property 'tea' is missing in type '{ mugs: number; }' but required in type 'Record<Category, number>'`.

</details>

## Summary

- Utility types derive derived object forms from one source and a change in the source propagates to all forms.
- `Partial`, `Required`, `Readonly` change properties; `Pick` and `Omit` select them; `Record` builds a dictionary.
- `Exclude`, `Extract`, `NonNullable` filter unions; `Parameters`, `ReturnType`, `Awaited` take types from functions.
- `Omit` does not check keys, `Partial` and `Readonly` are shallow.
- A type describes data but does not change it: a secret field must also be removed in the code.

**Next:** the scenario has no "if the type is so — then so" inference: `Exclude` and `NonNullable` are built as conditional types inside. How they work and how to write your own is in the module [Conditional types](../10-conditional-types/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [Overview](overview.en.md)
- [06 · Generics](../06-generics/overview.en.md)

## Sources

- [TypeScript Handbook: Utility Types](https://www.typescriptlang.org/docs/handbook/utility-types.html)
- [TypeScript Handbook: Template Literal Types — Intrinsic String Manipulation Types](https://www.typescriptlang.org/docs/handbook/2/template-literal-types.html#intrinsic-string-manipulation-types)
