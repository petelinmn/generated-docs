---
title: "Type-level programming: advanced"
lang: en
track: typescript
kind: module
doc: advanced
slug: 18-type-level-programming
part: 3
tags: [typescript,type-level-programming,recursive-types,tuple-types,template-literal-types,builder-pattern,branded-types,union-to-intersection]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Type-level programming: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). Version: TypeScript 7.0.2, Node.js 24.15.

## Object paths: Paths and Get

`Paths<T>` collects the union of all paths such as `"db.host"`, and `Get<T, P>` computes the type at a path. The function `get` accepts only existing paths and returns the exact type:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Paths<T> = T extends object
  ? { [K in keyof T & string]: T[K] extends object ? K | `${K}.${Paths<T[K]>}` : K }[keyof T & string]
  : never;
type Get<T, P extends string> = P extends `${infer H}.${infer R}`
  ? H extends keyof T ? Get<T[H], R> : never
  : P extends keyof T ? T[P] : never;

type Cfg = { db: { host: string; port: number }; name: string };
type _1 = Expect<Equal<Paths<Cfg>, "db" | "db.host" | "db.port" | "name">>;
type _2 = Expect<Equal<Get<Cfg, "db.port">, number>>;

function get<T, P extends Paths<T>>(o: T, p: P): Get<T, P & string> {
  return p.split(".").reduce<any>((acc, k) => acc[k], o);
}

const cfg: Cfg = { db: { host: "h", port: 5432 }, name: "n" };
const port = get(cfg, "db.port");
type _3 = Expect<Equal<typeof port, number>>;
console.log(port);
```

```text
5432
```

A typo in the path does not compile, and the message lists the allowed values:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Paths<T> = T extends object
  ? { [K in keyof T & string]: T[K] extends object ? K | `${K}.${Paths<T[K]>}` : K }[keyof T & string]
  : never;
type Get<T, P extends string> = P extends `${infer H}.${infer R}`
  ? H extends keyof T ? Get<T[H], R> : never
  : P extends keyof T ? T[P] : never;

type Cfg = { db: { host: string; port: number }; name: string };
function get<T, P extends Paths<T>>(o: T, p: P): Get<T, P & string> {
  return p.split(".").reduce<any>((acc, k) => acc[k], o);
}
declare const cfg: Cfg;
get(cfg, "db.nope");
```

```text
snippet.ts(15,10): error TS2345: Argument of type '"db.nope"' is not assignable to parameter of type '"db" | "db.host" | "db.port" | "name"'.
```

## A builder that accumulates a type

Each `set` call returns a builder with a more precise type: an intersection with the new key is added to the accumulated type, and `build()` folds it into a plain object:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
class Builder<T extends object = {}> {
  private constructor(private readonly v: T) {}
  static create(): Builder {
    return new Builder({});
  }
  set<K extends string, V>(k: K, value: V): Builder<T & { [P in K]: V }> {
    return new Builder({ ...this.v, [k]: value } as T & { [P in K]: V });
  }
  build(): { [K in keyof T]: T[K] } {
    return this.v;
  }
}

const r = Builder.create().set("host", "h").set("port", 80).build();
type _1 = Expect<Equal<typeof r, { host: string; port: number }>>;
console.log(r);
```

```text
{ host: 'h', port: 80 }
```

## Typed events

A conditional type in a rest parameter removes the argument for events without data and requires it for the others:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Events = { open: { id: number }; close: undefined };

class Emitter<E extends Record<string, unknown>> {
  private h: { [K in keyof E]?: ((p: E[K]) => void)[] } = {};
  on<K extends keyof E>(k: K, f: (p: E[K]) => void): void {
    (this.h[k] ??= []).push(f);
  }
  emit<K extends keyof E>(k: K, ...p: E[K] extends undefined ? [] : [E[K]]): void {
    this.h[k]?.forEach((f) => f(p[0] as E[K]));
  }
}

const e = new Emitter<Events>();
e.on("open", (p) => console.log("open", p.id));
e.on("close", () => console.log("closed"));
e.emit("open", { id: 1 });
e.emit("close");
```

```text
open 1
closed
```

Violations are caught at compile time:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Events = { open: { id: number }; close: undefined };
declare class Emitter<E extends Record<string, unknown>> {
  emit<K extends keyof E>(k: K, ...p: E[K] extends undefined ? [] : [E[K]]): void;
}
declare const e: Emitter<Events>;
e.emit("open");
e.emit("close", 1);
```

```text
snippet.ts(8,3): error TS2554: Expected 2 arguments, but got 1.
snippet.ts(9,17): error TS2554: Expected 1 arguments, but got 2.
```

## Unions and intersections

`UnionToIntersection` turns a union into an intersection (a trick based on the contravariance of function parameters), and `IsUnion` checks whether a type is composite:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type UnionToIntersection<U> =
  (U extends unknown ? (x: U) => void : never) extends (x: infer I) => void ? I : never;
type IsUnion<T, U = T> =
  [T] extends [never] ? false : T extends unknown ? ([U] extends [T] ? false : true) : never;

type _1 = Expect<Equal<UnionToIntersection<{ a: 1 } | { b: 2 }>, { a: 1 } & { b: 2 }>>;
type _2 = Expect<Equal<IsUnion<"a" | "b">, true>>;
type _3 = Expect<Equal<IsUnion<"a">, false>>;
console.log("all type checks passed");
```

```text
all type checks passed
```

## Brand types for units of measure

A brand on a numeric type does not let you pass seconds instead of metres. A unique symbol (`unique symbol`) in the key rules out accidental matches:

```ts
declare const brand: unique symbol;
type Brand<T, B extends string> = T & { readonly [brand]: B };

type Meters = Brand<number, "Meters">;
type Seconds = Brand<number, "Seconds">;
const m = (n: number) => n as Meters;
const s = (n: number) => n as Seconds;

function speed(d: Meters, t: Seconds): number {
  return d / t;
}
console.log(speed(m(100), s(10)));
speed(s(100), m(10));
```

```text
snippet.ts(13,7): error TS2345: Argument of type 'Seconds' is not assignable to parameter of type 'Meters'.
  Type 'Seconds' is not assignable to type '{ readonly [brand]: "Meters"; }'.
    Types of property '[brand]' are incompatible.
      Type '"Seconds"' is not assignable to type '"Meters"'.
```

A correct call passes:

```ts
declare const brand: unique symbol;
type Brand<T, B extends string> = T & { readonly [brand]: B };

type Meters = Brand<number, "Meters">;
type Seconds = Brand<number, "Seconds">;
const m = (n: number) => n as Meters;
const s = (n: number) => n as Seconds;

function speed(d: Meters, t: Seconds): number {
  return d / t;
}
console.log(speed(m(100), s(10)));
```

```text
10
```

## Recursion limits

Tail recursion of a conditional type supports a depth of the order of hundreds of steps — `Count<900>` works:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Count<N extends number, T extends unknown[] = []> =
  T["length"] extends N ? T : Count<N, [...T, 0]>;

type Big = Count<900>["length"];             // a tail-recursive type: depth up to the limit
const x: Big = 900;
console.log(x);
```

```text
900
```

For 1000 the compiler stops with an error:

```ts
type Count<N extends number, T extends unknown[] = []> =
  T["length"] extends N ? T : Count<N, [...T, 0]>;

type Big = Count<1000>["length"];
const x: Big = 1000;
```

```text
snippet.ts(4,12): error TS2589: Type instantiation is excessively deep and possibly infinite.
```

## Common mistakes

- **Recursion that is not in tail form** — hits the depth limit much earlier.
- **Distribution of a conditional type over a union** — wrap the parameter in `[T]` if you need the type as a whole (see [module 10](../10-conditional-types/overview.en.md)).
- **A `Paths` type for an object with nested arrays or recursive types** — may not terminate.
- **Complex types for a small gain** — the readability of errors suffers.

## Related materials

- [Basic theory](basics.en.md)
- [Expert theory](expert.en.md)
- [20 · Compiler performance](../20-compiler-performance/overview.en.md)
- [type-fest](../../libraries/type-fest/overview.en.md)

## Sources

- [TypeScript Handbook: Conditional Types — Distributive](https://www.typescriptlang.org/docs/handbook/2/conditional-types.html#distributive-conditional-types)
- [TypeScript 4.5: tail-recursion elimination on conditional types](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-5.html)
- [TypeScript 4.7: extends constraints on infer](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-7.html)
