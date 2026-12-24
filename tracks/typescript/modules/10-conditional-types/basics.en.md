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
updated: 2026-12-24
---

# Conditional types and infer: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked with `tsc --strict` (TypeScript 7.0.2) and run on Node.js 24.15. Types are verified by the `Equal`/`Expect` helper from the first lines of each example: if the computed type did not match the stated one the example would not compile.

## What this module is about

A conditional type picks a result depending on another type: "if `T` is a string then this, otherwise that". It is an `if` at the type level; it is needed where the type of the result depends on the type of the input and an ordinary generic is not enough. The module introduces `T extends U ? X : Y`, distribution over a union and `infer`. The running example is shop events: the needed members are selected from a union of events and the handler types are derived. The foundation is generics ([module 06](../06-generics/basics.en.md)), unions ([module 05](../05-unions-and-narrowing/basics.en.md)) and utility types ([module 09](../09-utility-types/basics.en.md)): `Extract` and `Exclude`, `ReturnType`, `Awaited` are ready-made conditional types.

By the end of the module the reader can:

- read and write types of the form `T extends U ? X : Y`;
- explain the distribution of a conditional type over a union and switch it off;
- extract a part of a type through `infer`;
- check computed types with the `Equal`/`Expect` helper at compile time;
- understand the special case of `never`.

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

## An analogy: a sorting machine at a post office

A conditional type is a sorting machine: a type is fed in, it checks it against a pattern and outputs another type. If a union is fed in, the machine processes each variant one by one (distribution) and dumps the results into a common bin. `infer` is a pair of tongs: when a parcel fits the pattern "a Promise of something" the tongs take out that "something" and allow using it in the answer. An empty bin `never` is processed by the machine without a single trigger — the output is empty too.

```mermaid
flowchart LR
    U["ShopEvent (3 members)"] --> D{distribute}
    D -->|kind = orderPlaced| A[member A kept]
    D -->|kind = orderCancelled| B[never]
    D -->|kind = stockLow| C[never]
    A --> R["EventOf&lt;'orderPlaced'&gt; = A"]
```

## A scenario: event handler types

Three shop events are written as a discriminated union. `EventOf<K>` selects a member by its label, `ByKind` does the same by hand through a conditional type, `Payload` removes the label and the dictionary `Handlers` gets a function type for each kind of event. The type checks are written with the `Equal`/`Expect` helper: if a computed type does not match the declared one the file does not compile. The file `events.ts` passes `tsc --strict`:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;

type ShopEvent =
  | { kind: "orderPlaced"; orderId: number; totalCents: number }
  | { kind: "orderCancelled"; orderId: number; reason: string }
  | { kind: "stockLow"; sku: string; left: number };

// pick one member of the union by its kind
type EventOf<K extends ShopEvent["kind"]> = Extract<ShopEvent, { kind: K }>;
// the same, written as a conditional type
type ByKind<U, K> = U extends { kind: K } ? U : never;

type Placed = EventOf<"orderPlaced">;
type _1 = Expect<Equal<Placed, { kind: "orderPlaced"; orderId: number; totalCents: number }>>;
type _2 = Expect<Equal<ByKind<ShopEvent, "stockLow">, { kind: "stockLow"; sku: string; left: number }>>;

// the payload without the discriminant
type Payload<E> = E extends { kind: string } ? Omit<E, "kind"> : never;
type _3 = Expect<Equal<Payload<EventOf<"orderCancelled">>, { orderId: number; reason: string }>>;

// handlers: one function per kind, argument type derived from the union
type Handlers = { [K in ShopEvent["kind"]]: (event: EventOf<K>) => string };

const handlers: Handlers = {
  orderPlaced: (e) => `order ${e.orderId}: ${(e.totalCents / 100).toFixed(2)}`,
  orderCancelled: (e) => `order ${e.orderId} cancelled: ${e.reason}`,
  stockLow: (e) => `only ${e.left} of ${e.sku} left`,
};

function handle<E extends ShopEvent>(event: E): string {
  const h = handlers[event.kind] as (e: E) => string;
  return h(event);
}

// infer: unwrap what an async handler eventually returns
type Unwrap<T> = T extends Promise<infer U> ? U : T;
type ResultOf<F> = F extends (...args: never[]) => infer R ? Unwrap<R> : never;
async function loadOrder(id: number) {
  return { id, lines: 2 };
}
type _4 = Expect<Equal<ResultOf<typeof loadOrder>, { id: number; lines: number }>>;

type IsNever<T> = [T] extends [never] ? true : false;
type _5 = Expect<Equal<IsNever<EventOf<"nope" & ShopEvent["kind"]>>, true>>;

const events: ShopEvent[] = [
  { kind: "orderPlaced", orderId: 1, totalCents: 2850 },
  { kind: "orderCancelled", orderId: 1, reason: "changed mind" },
  { kind: "stockLow", sku: "M-1", left: 3 },
];
for (const e of events) console.log(handle(e));
console.log(await loadOrder(7));
```

```text
order 1: 28.50
order 1 cancelled: changed mind
only 3 of M-1 left
{ id: 7, lines: 2 }
```

### Walkthrough

- `ByKind<U, K> = U extends { kind: K } ? U : never` is applied to the union member by member because `U` is a "naked" parameter: for `orderPlaced` the condition holds, for the others it gives `never` and the union `A | never | never` collapses into `A`. The built-in `Extract` is built the same way. The `Expect<Equal<...>>` assertions print nothing: they are compile-time checks.
- The mapped type `{ [K in ShopEvent["kind"]]: (event: EventOf<K>) => string }` sets for each label a function with the right argument. The parameter `e` in `orderPlaced: (e) => ...` is not annotated but has the type `Placed` so `e.totalCents` is checked. If a fourth event is added the dictionary will not compile until a handler exists for it. More on mapped types is in [module 11](../11-mapped-and-template-literal-types/basics.en.md).
- In `handle` the assertion `as (e: E) => string` is unavoidable: the compiler cannot prove that `handlers[event.kind]` fits exactly `E`. This border between types and values is a typical place where conditional types end. The output lines show that at run time ordinary code works: `order 1: 28.50`, `only 3 of M-1 left`.
- `ResultOf<F> = F extends (...args: never[]) => infer R ? Unwrap<R> : never` extracts the result of a function and unwraps the `Promise`: for `loadOrder` this gives `{ id: number; lines: number }` as the last output line shows. `infer R` declares a variable right inside the condition; without it the result cannot be pulled out.
- `IsNever<T> = [T] extends [never]` is written with a tuple wrapper: without it `T extends never ? ...` for `never` would distribute over an empty union and return `never` and not `true`.

## When to use what

| Task | Construct |
|---|---|
| choose a result by type | `T extends U ? X : Y` |
| extract part of a type | `infer` inside a condition |
| filter a union | `T extends U ? T : never` |
| do not distribute over a union | `[T] extends [U]` |
| check for `never` | `[T] extends [never]` |
| check a type at compile time | `Expect<Equal<A, B>>` |
| types by labels | `Extract<Union, { kind: K }>` |
| unwrap a `Promise` | `Awaited<T>` |

Comparison: conditional types are the most "programmatic" part of the type system: in effect a functional language over types with branching, recursion and pattern matching. C# and Java have no analogue, there code templates or overloads are written for such tasks. Application code seldom needs complex conditional types: if the computation of a type does not fit in a few lines it is usually better to simplify the model itself (a discriminated union instead of tricky algebra) or write overloads.

## Try it yourself

1. Declare `type IsString<T> = T extends string ? "yes" : "no"` and assign `"yes"` to a value of type `IsString<string | number>` and then to a value of type `[string | number] extends [string] ? "yes" : "no"`. What happens?
2. What does `IsString<never>` equal?
3. For `type Elem<T> = T extends (infer E)[] ? E : never` assign `1` to a value of `Elem<string[]>` and to a value of `Elem<number>`.

<details>
<summary>Answers</summary>

1. The first assignment passes: the result is distributed and equals `"yes" | "no"`. The second is `error TS2322: Type '"yes"' is not assignable to type '"no"'`: without distribution `string | number` as a whole does not fit `string` and the result is `"no"`.
2. `never`: distribution over an empty union gives an empty result (`Type '"yes"' is not assignable to type 'never'`).
3. For `Elem<string[]>` (`string`) — `error TS2322: Type 'number' is not assignable to type 'string'`; for `Elem<number>` the pattern did not fit, the result is `never`: `Type '1' is not assignable to type 'never'`.

</details>

## Summary

- `T extends U ? X : Y` is a condition over types; assignability of `T` to `U` is checked.
- For a "naked" parameter a conditional type distributes over the members of a union; `[T] extends [U]` switches distribution off.
- `infer` declares a type variable inside a condition; if the pattern does not match the result is `never`.
- `never` distributes into `never` so it is checked through `[T] extends [never]`.
- Computed types are checked with `Expect<Equal<...>>` at compile time.

**Next:** conditional types choose one result while iterating over all keys of an object and transforming every field is done by mapped types and template literals — in the module [Mapped and template literal types](../11-mapped-and-template-literal-types/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [Overview](overview.en.md)
- [09 · Utility types](../09-utility-types/overview.en.md)

## Sources

- [TypeScript Handbook: Conditional Types](https://www.typescriptlang.org/docs/handbook/2/conditional-types.html)
- [TypeScript Handbook: Inferring Within Conditional Types](https://www.typescriptlang.org/docs/handbook/2/conditional-types.html#inferring-within-conditional-types)
