---
title: "Utility types: advanced"
lang: en
track: typescript
kind: module
doc: advanced
slug: 09-utility-types
part: 2
tags: [typescript,utility-types,partial,pick,omit,record,returntype,awaited,noinfer]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Utility types: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). The examples were checked with `tsc --strict` and run on Node.js 24.15.

## Combining: PartialBy and RequiredBy

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type PartialBy<T, K extends keyof T> = Omit<T, K> & Partial<Pick<T, K>>;
interface User { id: number; name: string; email: string }
type NewUser = PartialBy<User, "id">;
const u: NewUser = { name: "A", email: "a@x" };
console.log(u);
```

```text
{ name: 'A', email: 'a@x' }
```

Types are assembled from simple ones: `Omit<T, K> & Partial<Pick<T, K>>` makes only the chosen keys optional.

## Deep versions

```ts
interface Cfg { db: { host: string }; tags: string[] }
const c: Readonly<Cfg> = { db: { host: "h" }, tags: ["a"] };
c.db.host = "other";           // Readonly is shallow
c.tags.push("b");
console.log(c);
```

```text
{ db: { host: 'other' }, tags: [ 'a', 'b' ] }
```

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type DeepReadonly<T> = T extends (infer U)[]
  ? ReadonlyArray<DeepReadonly<U>>
  : T extends object
    ? { readonly [K in keyof T]: DeepReadonly<T[K]> }
    : T;

interface Cfg { db: { host: string }; tags: string[] }
type D = DeepReadonly<Cfg>;
type _1 = Expect<Equal<D["db"]["host"], string>>;
const c: D = { db: { host: "h" }, tags: ["a"] };
console.log(c);
```

```text
{ db: { host: 'h' }, tags: [ 'a' ] }
```

```ts
type DeepReadonly<T> = T extends (infer U)[]
  ? ReadonlyArray<DeepReadonly<U>>
  : T extends object
    ? { readonly [K in keyof T]: DeepReadonly<T[K]> }
    : T;
interface Cfg { db: { host: string }; tags: string[] }
const c: DeepReadonly<Cfg> = { db: { host: "h" }, tags: ["a"] };
c.db.host = "x";
c.tags.push("b");
```

```text
snippet.ts(8,6): error TS2540: Cannot assign to 'host' because it is a read-only property.
snippet.ts(9,8): error TS2339: Property 'push' does not exist on type 'readonly string[]'.
```

`Readonly` is shallow. A deep version is written with a recursive conditional type (or taken ready-made from type-fest).

## NoInfer

```ts
function pick<T>(items: T[], fallback: NoInfer<T>): T {
  return items[0] ?? fallback;
}
console.log(pick(["a", "b"], "c"));
```

```text
a
```

```ts
function pick<T>(items: T[], fallback: NoInfer<T>): T { return items[0] ?? fallback; }
pick(["a", "b"], 5);
```

```text
snippet.ts(2,18): error TS2345: Argument of type 'number' is not assignable to parameter of type 'string'.
```

`NoInfer<T>` (TS 5.4+) forbids a position from taking part in inference of `T`: `T` is taken from `items` and `fallback` is checked against it.

## Omit and unions

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type A = { kind: "a"; a: number; shared: string };
type B = { kind: "b"; b: number; shared: string };
type U = A | B;
type O1 = Omit<U, "shared">;                      // Omit does not distribute: keys of the union
type DistOmit<T, K extends PropertyKey> = T extends unknown ? Omit<T, K> : never;   // T is a naked parameter: distributes
type O2 = DistOmit<U, "shared">;
type _1 = Expect<Equal<keyof O1, "kind">>;
type _2 = Expect<Equal<O2, { kind: "a"; a: number } | { kind: "b"; b: number }>>;
console.log("checked");
```

```text
checked
```

`Omit` does not distribute over a union: for `A | B` it works with the common keys. To remove a key from every variant a distributive version is written with a conditional type.

## Modifiers and homomorphic mappings

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
interface U { id: number; name?: string; readonly tag: string }
type Copy = { [K in keyof U]: U[K] };      // homomorphic: keeps ? and readonly
type _1 = Expect<Equal<Copy, U>>;
console.log("ok");
```

```text
ok
```

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Req<T> = { [K in keyof T as {} extends Pick<T, K> ? never : K]: T[K] };
interface U { id: number; name?: string }
type _1 = Expect<Equal<Req<U>, { id: number }>>;
console.log("ok");
```

```text
ok
```

A mapping `{ [K in keyof T]: ... }` over `keyof T` keeps `?` and `readonly` — such types are called homomorphic. More in module 11.

## ThisParameterType and OmitThisParameter

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
function f(this: { n: number }, x: string) { return this.n + x.length; }
type T = ThisParameterType<typeof f>;
type O = OmitThisParameter<typeof f>;
type _1 = Expect<Equal<T, { n: number }>>;
type _2 = Expect<Equal<O, (x: string) => number>>;
console.log("ok");
```

```text
ok
```

## Related materials

- [Basics](basics.en.md) · [Expert theory](expert.en.md)
- [10 · Conditional types and infer](../10-conditional-types/overview.en.md)
- [11 · Mapped and template literal types](../11-mapped-and-template-literal-types/overview.en.md)
- [type-fest](../../libraries/type-fest/overview.en.md)

## Sources

- [TypeScript Handbook: Utility Types — NoInfer](https://www.typescriptlang.org/docs/handbook/utility-types.html#noinfertype)
- [TypeScript Handbook: Mapped Types — Mapping Modifiers](https://www.typescriptlang.org/docs/handbook/2/mapped-types.html#mapping-modifiers)
- [TypeScript Handbook: Conditional Types — Distributive](https://www.typescriptlang.org/docs/handbook/2/conditional-types.html#distributive-conditional-types)
