---
title: "Utility types: expert"
lang: en
track: typescript
kind: module
doc: expert
slug: 09-utility-types
part: 2
tags: [typescript,utility-types,partial,pick,omit,record,returntype,awaited,noinfer]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Utility types: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Version: TypeScript 7.0.2, Node.js 24.15.

## Reference

| Type | Definition (meaning) | Notes |
|---|---|---|
| `Partial<T>` | `{ [K in keyof T]?: T[K] }` | shallow |
| `Required<T>` | `{ [K in keyof T]-?: T[K] }` | removes `?` |
| `Readonly<T>` | `{ readonly [K in keyof T]: T[K] }` | shallow |
| `Pick<T, K extends keyof T>` | selected keys | checks keys |
| `Omit<T, K extends keyof any>` | without keys | does not check keys, does not distribute |
| `Record<K extends keyof any, V>` | a dictionary by keys | |
| `Exclude<U, X>` | `U extends X ? never : U` | distributes |
| `Extract<U, X>` | `U extends X ? U : never` | distributes |
| `NonNullable<T>` | `T & {}` | removes `null` and `undefined` |
| `ReturnType<F>` | a function's result | |
| `Parameters<F>` | the parameter tuple | |
| `ConstructorParameters<C>` | constructor parameters | |
| `InstanceType<C>` | the instance type | |
| `ThisParameterType<F>` / `OmitThisParameter<F>` | a function's `this` / without it | |
| `ThisType<T>` | a `this` context marker | needs `noImplicitThis` |
| `Awaited<T>` | the result of `await` | recursive |
| `NoInfer<T>` | blocks inference | TS 5.4+ |
| `Uppercase`, `Lowercase`, `Capitalize`, `Uncapitalize` | string literals | built into the compiler |

## Internals

Most utility types are ordinary mapped and conditional types written in `lib.es5.d.ts` (for example `type Partial<T> = { [P in keyof T]?: T[P] }`). The string ones `Uppercase` and others are "intrinsic" types: the compiler itself implements them, they cannot be expressed in the type language. `Awaited` is a recursive conditional type that accounts for thenable objects. Homomorphic mappings (`in keyof T`) keep modifiers and "pass through" unions and arrays, while `Omit` is built on `Pick<T, Exclude<keyof T, K>>` and loses this distributivity.

## Gotchas

- **`Omit` does not check keys:** a typo silently excludes nothing (see the basics).
- **`Omit` and unions:**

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

- **`Partial` and an explicit `undefined`:** with `exactOptionalPropertyTypes` enabled `undefined` is forbidden; without the option it is allowed.
- **`Readonly` is shallow:**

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

- **`ReturnType` of an overloaded function** takes the last signature.
- **`NonNullable<T>` equals `T & {}`:** for `unknown` it gives `{}`.
- **`Record<string, V>` and `noUncheckedIndexedAccess`:** without the option reading by key is typed `V`, not `V | undefined`.

## Trade-offs and alternatives

- **Utility types or separate interfaces:** utility types stay in sync with the source type automatically but worsen the readability of error messages.
- **Your own definition or `type-fest`:** `type-fest` gives `PartialDeep`, `SetOptional`, `Simplify` and hundreds more; your own definition has no dependency.
- **`Record` or `Map`:** `Record` is an object type, `Map` is a real data structure with arbitrary keys.

## Interview questions

<details><summary>1. What does `Partial<T>` do?</summary>

It makes all properties of `T` optional (at the top level); used for patches and partial updates.

→ [basics](basics.en.md#partial-required-readonly)

</details>

<details><summary>2. How does `Pick` differ from `Omit`?</summary>

`Pick<T, K>` selects the listed keys and checks they exist; `Omit<T, K>` excludes keys and does not check that they exist.

→ [basics](basics.en.md#pick-and-omit)

</details>

<details><summary>3. How do you get the result type of an async function?</summary>

`Awaited<ReturnType<typeof f>>`.

→ [basics](basics.en.md#awaited)

</details>

<details><summary>4. What do `Exclude` and `Extract` do?</summary>

They filter a union: `Exclude<U, X>` removes members fitting `X`, `Extract<U, X>` keeps only them.

→ [basics](basics.en.md#exclude-extract-nonnullable)

</details>

<details><summary>5. Is `Readonly` deep?</summary>

No: it acts only on the top level; nested objects and arrays stay mutable. A deep version is written as a recursive type.

→ [advanced theory](advanced.en.md#deep-versions)

</details>

<details><summary>6. Why `NoInfer`?</summary>

It forbids inference of `T` from the given position: `T` is determined by the other arguments and this position is checked against it.

→ [advanced theory](advanced.en.md#noinfer)

</details>

<details><summary>7. Why does `Omit` not distribute over a union?</summary>

It is built on `Pick<T, Exclude<keyof T, K>>` where `keyof (A | B)` is only the common keys; a conditional type is needed to distribute.

→ [advanced theory](advanced.en.md#omit-and-unions)

</details>

<details><summary>8. How to make only some fields optional?</summary>

`Omit<T, K> & Partial<Pick<T, K>>`.

→ [advanced theory](advanced.en.md#combining-partialby-and-requiredby)

</details>

<details><summary>9. What are intrinsic types?</summary>

`Uppercase`, `Lowercase`, `Capitalize`, `Uncapitalize`: the compiler itself implements them, they cannot be expressed in the type language.

→ [expert theory](expert.en.md#internals)

</details>

<details><summary>10. What does `ReturnType` give for an overloaded function?</summary>

The result of the last overload.

→ [expert theory](expert.en.md#gotchas)

</details>

<details><summary>11. What is a homomorphic mapping?</summary>

A mapping over `keyof T`: it keeps the `?` and `readonly` modifiers of the source properties.

→ [advanced theory](advanced.en.md#modifiers-and-homomorphic-mappings)

</details>

<details><summary>12. How does `Record<string, V>` differ from `Map<string, V>`?</summary>

`Record` is the type of a plain object (keys are strings/symbols, inherited properties), `Map` is a structure with arbitrary keys and insertion order.

→ [expert theory](expert.en.md#trade-offs-and-alternatives)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [11 · Mapped and template literal types](../11-mapped-and-template-literal-types/overview.en.md)
- [18 · Type-level programming](../18-type-level-programming/overview.en.md)

## Sources

- [TypeScript: lib.es5.d.ts — utility type definitions](https://github.com/microsoft/TypeScript/blob/main/src/lib/es5.d.ts)
- [TypeScript Handbook: Utility Types](https://www.typescriptlang.org/docs/handbook/utility-types.html)
- [TypeScript: exactOptionalPropertyTypes](https://www.typescriptlang.org/tsconfig/#exactOptionalPropertyTypes)
