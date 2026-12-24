---
title: "Type-level programming: basics"
lang: en
track: typescript
kind: module
doc: basics
slug: 18-type-level-programming
part: 3
tags: [typescript,type-level-programming,recursive-types,tuple-types,template-literal-types,builder-pattern,branded-types,union-to-intersection]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-24
---

# Type-level programming: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked with `tsc --strict` (TypeScript 7.0.2) and run on Node.js 24.15. Types are compared with the `Equal`/`Expect` helper — on a mismatch the example does not compile, and only a success message is printed.

## What this module is about

Conditional types, `infer`, mapped and template types together form a small language executed by the compiler: it has branching, recursion, lists (tuples) and strings. The module shows how it solves tasks where types are derived from strings and structures: parameter names from a route template, renaming fields from `snake_case` to `camelCase`, recursive immutability. The running example is routes and rows of the orders table. It uses conditional types and `infer` ([module 10](../10-conditional-types/basics.en.md)), mapped and template types ([module 11](../11-mapped-and-template-literal-types/basics.en.md)) and the compatibility rules ([module 17](../17-type-system-internals/basics.en.md)).

By the end of the module the reader can:

- take tuples apart recursively: head, tail, last element;
- compute strings at the type level through template types and `infer`;
- derive the type of function parameters from a template string;
- write recursive mappings, for example `DeepReadonly`;
- know the limits: recursion depth, readability and checking time.

## Tuples as lists

A recursive conditional type takes a tuple apart just as a functional language takes a list apart: head, tail, last element, reverse:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Head<T extends readonly unknown[]> = T extends readonly [infer H, ...unknown[]] ? H : never;
type Tail<T extends readonly unknown[]> = T extends readonly [unknown, ...infer R] ? R : [];
type Last<T extends readonly unknown[]> = T extends readonly [...unknown[], infer L] ? L : never;
type Reverse<T extends readonly unknown[]> = T extends readonly [infer H, ...infer R] ? [...Reverse<R>, H] : [];

type _1 = Expect<Equal<Head<[1, 2, 3]>, 1>>;
type _2 = Expect<Equal<Tail<[1, 2, 3]>, [2, 3]>>;
type _3 = Expect<Equal<Last<[1, 2, 3]>, 3>>;
type _4 = Expect<Equal<Reverse<[1, 2, 3]>, [3, 2, 1]>>;
type _5 = Expect<Equal<[1, 2, 3]["length"], 3>>;
console.log("all type checks passed");
```

```text
all type checks passed
```

## Arithmetic on tuple length

Numbers at the type level are represented by the length of a tuple: `BuildTuple<N>` builds a tuple of `N` elements, and addition is the concatenation of two tuples:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type BuildTuple<N extends number, T extends unknown[] = []> =
  T["length"] extends N ? T : BuildTuple<N, [...T, unknown]>;
type Add<A extends number, B extends number> = [...BuildTuple<A>, ...BuildTuple<B>]["length"];

type _1 = Expect<Equal<Add<2, 3>, 5>>;
type _2 = Expect<Equal<Add<10, 15>, 25>>;
console.log("all type checks passed");
```

```text
all type checks passed
```

## Parsing strings

Template types with `infer` cut a string at a delimiter; recursion assembles the result:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Split<S extends string, D extends string> =
  S extends `${infer H}${D}${infer R}` ? [H, ...Split<R, D>] : S extends "" ? [] : [S];
type Join<T extends readonly string[], D extends string> =
  T extends readonly [infer H extends string] ? H
  : T extends readonly [infer H extends string, ...infer R extends string[]] ? `${H}${D}${Join<R, D>}`
  : "";
type CamelCase<S extends string> =
  S extends `${infer H}_${infer R}` ? `${H}${Capitalize<CamelCase<R>>}` : S;

type _1 = Expect<Equal<Split<"a.b.c", ".">, ["a", "b", "c"]>>;
type _2 = Expect<Equal<Join<["a", "b", "c"], "-">, "a-b-c">>;
type _3 = Expect<Equal<CamelCase<"user_first_name">, "userFirstName">>;
console.log("all type checks passed");
```

```text
all type checks passed
```

## Recursive mappings

A recursive mapped type applies a transformation at all levels of an object; functions are skipped so as not to turn them into objects:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type DeepReadonly<T> = T extends (...args: never[]) => unknown ? T
  : T extends object ? { readonly [K in keyof T]: DeepReadonly<T[K]> }
  : T;

type Cfg = { db: { host: string; ports: number[] }; name: string };
const c: DeepReadonly<Cfg> = { db: { host: "h", ports: [1] }, name: "n" };
c.db.host = "x";
```

```text
snippet.ts(9,6): error TS2540: Cannot assign to 'host' because it is a read-only property.
```

## An analogy: an assembly line building from parts on the fly

An ordinary function turns values into values. A type function turns types into types: the input is a route string `"/orders/:orderId"` and the output is an object type `{ orderId: ... }`. Recursion is a conveyor which at each step bites off a piece of the string (up to the first `/`) until nothing remains. The result is not executed: it exists only in the compiler's mind and is shown as errors or hints. So a "run-time error" here is a compile error.

```mermaid
flowchart TD
    P["'/orders/:orderId/lines/:lineId'"] --> A[ParamNames]
    A -->|orderId| B[Params: orderId, lineId]
    A -->|lineId| B
    B --> F["buildPath(path, params)"]
    F -->|missing or extra key| E[compile error]
    F -->|exact keys| R["'/orders/42/lines/a7'"]
```

## A scenario: typed routes and table rows

`ParamNames<Path>` recursively extracts the parameter names of the form `:name` from a route string, `Params<Path>` builds an object from them and `buildPath` requires exactly such an object. `Camelize<T>` renames `snake_case` keys to `camelCase` and `DeepReadonly<T>` makes the whole object immutable. The `Expect<Equal<...>>` checks are performed by the compiler; the file `routes.ts` passes `tsc --strict`:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;

// "/orders/:orderId/lines/:lineId" -> "orderId" | "lineId"
type ParamNames<Path extends string> =
  Path extends `${string}:${infer Name}/${infer Rest}`
    ? Name | ParamNames<`/${Rest}`>
    : Path extends `${string}:${infer Name}`
      ? Name
      : never;

type Params<Path extends string> = { [K in ParamNames<Path>]: string | number };

function buildPath<const Path extends string>(path: Path, params: Params<Path>): string {
  return path.replace(/:(\w+)/g, (_, name: string) => String((params as Record<string, string | number>)[name]));
}

type _1 = Expect<Equal<ParamNames<"/orders/:orderId/lines/:lineId">, "orderId" | "lineId">>;
type _2 = Expect<Equal<ParamNames<"/health">, never>>;

// snake_case column names -> camelCase fields
type CamelCase<S extends string> = S extends `${infer Head}_${infer Tail}` ? `${Head}${Capitalize<CamelCase<Tail>>}` : S;
type Camelize<T> = { [K in keyof T as K extends string ? CamelCase<K> : K]: T[K] };

interface OrderRow {
  order_id: number;
  created_at: string;
  total_cents: number;
}
type Order = Camelize<OrderRow>;
type _3 = Expect<Equal<keyof Order, "orderId" | "createdAt" | "totalCents">>;

function camelize<T extends Record<string, unknown>>(row: T): Camelize<T> {
  const out: Record<string, unknown> = {};
  for (const [key, value] of Object.entries(row)) {
    out[key.replace(/_([a-z])/g, (_, c: string) => c.toUpperCase())] = value;
  }
  return out as Camelize<T>;
}

// a type that works on every level of an object
type DeepReadonly<T> = T extends (...args: never[]) => unknown
  ? T
  : T extends object
    ? { readonly [K in keyof T]: DeepReadonly<T[K]> }
    : T;

const config: DeepReadonly<{ db: { host: string; ports: number[] } }> = { db: { host: "localhost", ports: [5432] } };

console.log(buildPath("/orders/:orderId/lines/:lineId", { orderId: 42, lineId: "a7" }));
console.log(buildPath("/health", {}));
const order: Order = camelize({ order_id: 1, created_at: "2026-01-05", total_cents: 2850 });
console.log(order.orderId, order.createdAt, order.totalCents);
console.log(config.db.host, config.db.ports);
```

```text
/orders/42/lines/a7
/health
1 2026-01-05 2850
localhost [ 5432 ]
```

### Walkthrough

- `ParamNames` reads as an ordinary recursive function: if the string contains `:name/rest` return `name` and recursively process `/rest`; otherwise if there is a `:name` at the end return it; otherwise `never`. For `"/health"` the result is `never` that is there are no parameters and `buildPath("/health", {})` accepts an empty object (the second output line).
- `buildPath<const Path extends string>` with the `const` modifier keeps the exact literal of the argument `path` otherwise `Path` would widen to `string` and name inference would not work. So the compiler checks the call: a missing `orderId` gives `Property 'orderId' is missing in type '{}' but required in type 'Params<"/orders/:orderId">'`, an extra key — `Object literal may only specify known properties`. The first output line `/orders/42/lines/a7` is ordinary execution: the type does not influence it.
- `CamelCase<S>` cuts off the part before the first `_` and recursively processes the tail capitalizing the first letter through `Capitalize`. `Camelize<T>` applies this to all keys through `as` in a mapped type ([module 11](../11-mapped-and-template-literal-types/basics.en.md)): `order_id` → `orderId`. The function `camelize` actually works by a regular expression and the assertion `as Camelize<T>` links the code with the type: the compiler will not prove their correspondence so such functions must be covered by tests ([module 14](../14-testing-vitest/basics.en.md)); the output of the third line `1 2026-01-05 2850` shows it working on an example.
- `DeepReadonly<T>` recursively applies `readonly` to all levels skipping functions (otherwise they would turn into objects). The assignment `config.db.host = "x"` does not pass while reading (`localhost [ 5432 ]` in the last line) works as usual. For the array `ports` the type becomes `readonly number[]`.
- Recursion at the type level is limited: `BuildTuple<2000>` in the check gives `TS2589: Type instantiation is excessively deep and possibly infinite`. Complex types slow checking and read poorly so they are kept in one module with type tests (`Expect<Equal<...>>`) and applied where they save from errors in a public API.

## When to use what

| Operation on types | Technique |
|---|---|
| first / rest of a list | `T extends [infer H, ...infer R]` |
| the last element | `T extends [...unknown[], infer L]` |
| length | `T["length"]` |
| a number as a tuple | `BuildTuple<N>` + `["length"]` |
| split a string | ``S extends `${infer A}${D}${infer B}` `` |
| change case | `Capitalize`, `Uppercase` |
| rename keys | `[K in keyof T as Rename<K>]` |
| recursion over an object | `{ [K in keyof T]: F<T[K]> }` |
| check the result | `Expect<Equal<A, B>>` |

Comparison: in most languages the analogous is done by code generation or by annotation macros (Rust macros, C# source generators); in TypeScript it is expressed by the type language itself but without a debugger and with a depth limit. Ready solutions (routers like tRPC and Hono, ORMs) use such types inside so the knowledge is needed to read error messages while writing something similar in application code is rare.

## Try it yourself

1. Call `buildPath("/orders/:orderId", {})` and with an extra key `{ orderId: 1, extra: 2 }`. Which errors?
2. Check `Add<2, 3>` with `const x: Add<2, 3> = 6`. What does `tsc` say?
3. Declare `type Big = BuildTuple<2000>`. What happens?

<details>
<summary>Answers</summary>

1. For `{}` — `error TS2741: Property 'orderId' is missing in type '{}' but required in type 'Params<"/orders/:orderId">'`; for the extra key — `error TS2353: Object literal may only specify known properties, and 'extra' does not exist in type 'Params<"/orders/:orderId">'`.
2. `error TS2322: Type '6' is not assignable to type '5'`: the type `Add<2, 3>` was computed as the literal `5`.
3. `error TS2589: Type instantiation is excessively deep and possibly infinite.` — the compiler limits recursion depth.

</details>

## Summary

- Conditional types with `infer` and recursion allow taking apart tuples and strings at the type level.
- The type of function parameters can be derived from a template string; a `const` type parameter keeps the literal of the argument.
- Mapped types with `as` rename keys, recursive mappings traverse all levels of an object.
- Recursion depth is limited (`TS2589`) and complex types slow checking and make reading harder.
- The correspondence of code and type is not proven by the compiler: tests are needed.

**Next:** types help describe data while metadata and the behavior of classes in the ecosystem are often set by decorators — annotations executed together with the code. How they work and how they differ in TypeScript 7 is in the module [Decorators](../19-decorators/basics.en.md).

## Related materials

- [Overview](overview.en.md)
- [Advanced theory](advanced.en.md)
- [10 · Conditional types and `infer`](../10-conditional-types/overview.en.md)
- [11 · Mapped and template literal types](../11-mapped-and-template-literal-types/overview.en.md)

## Sources

- [TypeScript Handbook: Conditional Types](https://www.typescriptlang.org/docs/handbook/2/conditional-types.html)
- [TypeScript Handbook: Template Literal Types](https://www.typescriptlang.org/docs/handbook/2/template-literal-types.html)
- [TypeScript Handbook: Variadic Tuple Types (4.0)](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-0.html)
