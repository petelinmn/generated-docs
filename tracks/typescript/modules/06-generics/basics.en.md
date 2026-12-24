---
title: "Generics: basics"
lang: en
track: typescript
kind: module
doc: basics
slug: 06-generics
part: 1
tags: [typescript,generics,type-parameters,constraints,keyof,inference,variance]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-24
---

# Generics: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked with `tsc --strict` (TypeScript 7.0.2) and run on Node.js 24.15.

## What this module is about

A product store and an order store differ only in the element type while the logic is the same: add, find, return everything. There is no need to write two copies or lose types through `any`: a generic is a type with a "gap" `T` that is filled in on use. The module shows generic functions, interfaces and classes, `extends` constraints and linking a key to an object through `keyof`. It builds on object description ([module 03](../03-objects-and-interfaces/basics.en.md)), function types ([module 04](../04-functions/basics.en.md)) and unions ([module 05](../05-unions-and-narrowing/basics.en.md)): the `Result` below is a discriminated union.

By the end of the module the reader can:

- write functions, interfaces and classes with type parameters;
- restrict a type parameter through `extends`;
- link a key and a value: `K extends keyof T` and `T[K]`;
- set default values of type parameters;
- explain how a generic is better than `any`.

## Why generics

```ts
function identity<T>(x: T): T {
  return x;
}
const a = identity(5);              // T inferred as number
const b = identity("s");            // T inferred as string
const c = identity<boolean>(true);  // T given explicitly
console.log(a, b, c);
```

```text
5 s true
```

The parameter `T` is inferred from the argument: for `5` it is `number`, for `"s"` — `string`. Compare with `any`:

```ts
function idAny(x: any): any { return x; }
function idGen<T>(x: T): T { return x; }

const r1 = idAny("text");
const r2 = idGen("text");
console.log(r1.nonexistent === undefined);   // any: compiles, no check
console.log(r2.toUpperCase());               // string: checked
```

```text
true
TEXT
```

```ts
function idGen<T>(x: T): T { return x; }
const r2 = idGen("text");
r2.nonexistent;
```

```text
snippet.ts(3,4): error TS2339: Property 'nonexistent' does not exist on type '"text"'.
```

A function with `any` does not protect, a generic keeps the result type.

## Constraints

```ts
interface HasLength { length: number }

function longest<T extends HasLength>(a: T, b: T): T {
  return a.length >= b.length ? a : b;
}
console.log(longest("abc", "de"), longest([1, 2, 3], [1]));
```

```text
abc [ 1, 2, 3 ]
```

```ts
interface HasLength { length: number }
function longest<T extends HasLength>(a: T, b: T): T { return a.length >= b.length ? a : b; }
longest(10, 20);
function bad<T>(x: T) { return x.length; }
```

```text
snippet.ts(3,9): error TS2345: Argument of type 'number' is not assignable to parameter of type 'HasLength'.
snippet.ts(4,34): error TS2339: Property 'length' does not exist on type 'T'.
```

Without a constraint `T` can be anything, so `x.length` cannot be accessed.

## Several type parameters

```ts
function pair<A, B>(a: A, b: B): [A, B] {
  return [a, b];
}
const p = pair("x", 1);                  // [string, number]
console.log(p);

function mapObj<T, U>(o: Record<string, T>, f: (v: T) => U): Record<string, U> {
  return Object.fromEntries(Object.entries(o).map(([k, v]) => [k, f(v)]));
}
console.log(mapObj({ a: 1, b: 2 }, (n) => n * 10));
```

```text
[ 'x', 1 ]
{ a: 10, b: 20 }
```

## Generic interfaces

```ts
interface Box<T> {
  value: T;
  map<U>(f: (v: T) => U): Box<U>;
}

function box<T>(value: T): Box<T> {
  return { value, map: (f) => box(f(value)) };
}
console.log(box(2).map((n) => n + 1).map(String).value);
```

```text
3
```

## Generic classes

```ts
class Stack<T> {
  private items: T[] = [];
  push(x: T): void { this.items.push(x); }
  pop(): T | undefined { return this.items.pop(); }
  get size(): number { return this.items.length; }
}

const s = new Stack<number>();
s.push(1); s.push(2);
console.log(s.pop(), s.size);
```

```text
2 1
```

```ts
class Stack<T> {
  private items: T[] = [];
  push(x: T): void { this.items.push(x); }
}
const s = new Stack<number>();
s.push("a");
```

```text
snippet.ts(6,8): error TS2345: Argument of type 'string' is not assignable to parameter of type 'number'.
```

## Default values

```ts
interface Response<T = unknown, E = Error> {
  data?: T;
  error?: E;
}
const a: Response = { data: 1 };                 // T = unknown
const b: Response<string> = { data: "ok" };      // E = Error
const c: Response<number, string> = { error: "bad" };
console.log(a, b, c);
```

```text
{ data: 1 } { data: 'ok' } { error: 'bad' }
```

## Linking a key and an object

```ts
function get<T, K extends keyof T>(obj: T, key: K): T[K] {
  return obj[key];
}
const user = { id: 1, name: "Ann" };
const name: string = get(user, "name");
const id: number = get(user, "id");
console.log(name, id);
```

```text
Ann 1
```

```ts
function get<T, K extends keyof T>(obj: T, key: K): T[K] { return obj[key]; }
get({ id: 1 }, "name");
```

```text
snippet.ts(2,16): error TS2345: Argument of type '"name"' is not assignable to parameter of type '"id"'.
```

## An analogy: a universal crate with a label

A generic is a crate with an empty label: "a crate for ___". When mugs are put in it, "mugs" is written on the label — and the crate accepts only mugs and gives out only mugs. A crate marked `any` is a dump: anything can be put in and what comes out is unknown. A `extends` constraint is a requirement on the label: "only for items with a number". A `keyof` key is a list of shelves that exist in a particular cabinet.

```mermaid
flowchart LR
    G["Repository&lt;T extends Entity&gt;"] --> P["Repository&lt;Product&gt;"]
    G --> O["Repository&lt;Order&gt;"]
    P --> F1["find(id): Product | undefined"]
    O --> F2["find(id): Order | undefined"]
```

## A scenario: one store for products and orders

`Repository<T extends Entity>` stores any entities with a numeric `id`. Next to it are generic helper functions: `pluck` takes a field from all elements, `groupBy` splits a list by a key, `lookup` returns the union result `Result<T, E = Error>` with a default parameter. The file `repo.ts` passes `tsc --strict`:

```ts
interface Entity {
  id: number;
}

interface Product extends Entity {
  title: string;
  priceCents: number;
}

interface Order extends Entity {
  productId: number;
  qty: number;
}

class Repository<T extends Entity> {
  private items = new Map<number, T>();

  add(item: T): void {
    this.items.set(item.id, item);
  }

  find(id: number): T | undefined {
    return this.items.get(id);
  }

  all(): T[] {
    return [...this.items.values()];
  }
}

function pluck<T, K extends keyof T>(items: T[], key: K): T[K][] {
  return items.map((item) => item[key]);
}

function groupBy<T, K extends string>(items: T[], keyOf: (item: T) => K): Record<K, T[]> {
  const result = {} as Record<K, T[]>;
  for (const item of items) {
    (result[keyOf(item)] ??= []).push(item);
  }
  return result;
}

type Result<T, E = Error> = { ok: true; value: T } | { ok: false; error: E };

function lookup<T extends Entity>(repo: Repository<T>, id: number): Result<T, string> {
  const found = repo.find(id);
  return found ? { ok: true, value: found } : { ok: false, error: `no entity ${id}` };
}

const products = new Repository<Product>();
products.add({ id: 1, title: "Mug", priceCents: 1200 });
products.add({ id: 2, title: "Tea", priceCents: 450 });

const orders = new Repository<Order>();
orders.add({ id: 10, productId: 1, qty: 2 });
orders.add({ id: 11, productId: 2, qty: 1 });
orders.add({ id: 12, productId: 1, qty: 5 });

console.log(pluck(products.all(), "title"), pluck(products.all(), "priceCents"));
console.log(groupBy(orders.all(), (o) => (o.qty > 1 ? "bulk" : "single")));

for (const id of [2, 3]) {
  const r = lookup(products, id);
  console.log(r.ok ? r.value.title : r.error);
}
```

```text
[ 'Mug', 'Tea' ] [ 1200, 450 ]
{
  bulk: [
    { id: 10, productId: 1, qty: 2 },
    { id: 12, productId: 1, qty: 5 }
  ],
  single: [ { id: 11, productId: 2, qty: 1 } ]
}
Tea
no entity 3
```

### Walkthrough

- `Repository<T extends Entity>` is a class with a parameter `T` restricted by the interface `Entity`: inside the class `item.id` can be used safely. `new Repository<Product>()` substitutes `Product` everywhere instead of `T`: `find` returns `Product | undefined` and `add` accepts only products. An attempt of `new Repository<string>()` is rejected with the error `TS2344: Type 'string' does not satisfy the constraint`.
- `pluck<T, K extends keyof T>(items: T[], key: K): T[K][]` links a key to an object: `K` is one of the keys of `T` and the result is an array of the field type. For `"title"` it is `string[]`, for `"priceCents"` it is `number[]`; the first output line shows both results. A nonexistent key (`"b"` for objects `{ a: 1 }`) is rejected by the compiler before running.
- In `groupBy<T, K extends string>` the group key `K` is inferred from the function `keyOf`: the arrow `(o) => (o.qty > 1 ? "bulk" : "single")` returns `"bulk" | "single"` so the result is `Record<"bulk" | "single", Order[]>` and accessing `.bulk` is checked. The construct `{} as Record<K, T[]>` is a conscious assertion: the empty object is filled below and `??=` creates the array on first access. This is an example of a place where an assertion is acceptable and localized inside a function.
- `Result<T, E = Error>` is a discriminated union with a default parameter: `lookup` specifies `string` as `E` while writing `Result<Product>` would substitute `Error`. In the loop `r.ok ? r.value.title : r.error` narrows the result by the field `ok`: that is why the output is `Tea` for the found one and `no entity 3` for the missing one, without `as`.
- Types are inferred from arguments: in no call of `pluck`, `groupBy` and `lookup` are the type parameters written explicitly. They are written explicitly when inference is impossible (`new Repository<Product>()`, an empty array).

## Inference of a type parameter

The compiler substitutes a type parameter from the call arguments, so writing `<Product>` explicitly is seldom needed. The rules are simple: if `T` appears in several parameters it takes the common type (`longest("abc", "de")` gives `string`); if `T` appears nowhere in the arguments (an empty array, a constructor without arguments) inference is impossible and the type is written explicitly; if inference gives a result that is too wide or too narrow, explicit parameters or constraints help. The fewer type parameters a function has, the simpler its signature: a parameter that appears in a signature only once is usually superfluous.

## When to use what

| Task | Solution | Why not `any` |
|---|---|---|
| one code for different types | `<T>` | the result keeps the type |
| properties of `T` are needed | `<T extends X>` | access to fields of `X` |
| a key from an object | `<K extends keyof T>` | a typo in a key is an error |
| the result depends on input | `T[K]`, `Box<U>` | an input–output link |
| frequent parameters | `<T = unknown>` | shorter notation |
| a collection | `Array<T>`, `Map<K, V>` | typed contents |
| a value of any kind on input | `unknown` | if there is no input–output link |

Comparison: in C# and Java generics are stored in the program and at run time (in Java partially erased), in TypeScript they are erased completely so an instance cannot be created from `T` or `instanceof T` checked ([C#: generics](../../../csharp/overview.en.md)). In Python the analogue is `TypeVar` and `Generic` ([Python: types](../../../python/modules/01-environment/basics.en.md)). If there is no link between input and output, `unknown` is enough: a generic for the sake of a generic only complicates the signature.

## Try it yourself

1. Execute `new Repo<string>()` for a class with the constraint `T extends { id: number }`. What does `tsc` say?
2. Assign the result of `pluck([{ a: 1, b: "s" }], "b")` to a variable of type `number[]`. What happens?
3. For `function first<T>(xs: T[]): T | undefined` call `first([])`. What is the result type?

<details>
<summary>Answers</summary>

1. `error TS2344: Type 'string' does not satisfy the constraint '{ id: number; }'.` The constraint is checked at the place of substitution.
2. `error TS2322: Type 'string[]' is not assignable to type 'number[]'`: the result type `T[K][]` was computed as `string[]`.
3. `undefined`: from an empty array `T` is inferred as `never` so `never | undefined` is `undefined`. The explicit `first<number>([])` gives `number | undefined`.

</details>

## Summary

- A type parameter `<T>` is a "gap" that is filled on a call or creation; the type is more often inferred.
- A generic keeps the input–output link while `any` breaks it.
- `T extends X` restricts the substituted types and opens their properties.
- `K extends keyof T` and `T[K]` link a key to the value type.
- Type parameters can have defaults; generics are erased at compilation.

**Next:** in the scenario `T extends Entity` merely requires a field but the module hardly spoke about classes as such: access modifiers, inheritance and abstract classes are in the module [Classes](../07-classes/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [Overview](overview.en.md)
- [04 · Functions](../04-functions/overview.en.md)

## Sources

- [TypeScript Handbook: Generics](https://www.typescriptlang.org/docs/handbook/2/generics.html)
- [TypeScript Handbook: Keyof Type Operator](https://www.typescriptlang.org/docs/handbook/2/keyof-types.html)
