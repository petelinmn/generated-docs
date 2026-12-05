---
title: "Generics: expert"
lang: en
track: typescript
kind: module
doc: expert
slug: 06-generics
part: 1
tags: [typescript,generics,type-parameters,constraints,keyof,inference,variance]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Generics: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Version: TypeScript 7.0.2, Node.js 24.15.

## Reference

| Construct | Example | Notes |
|---|---|---|
| a type parameter | `<T>` | inferred from arguments |
| a constraint | `<T extends U>` | `T` is a subtype of `U` |
| several | `<A, B>` | |
| a default | `<T = string>` | after the required ones |
| explicit arguments | `f<number>(1)` | part can be given if the rest have defaults |
| `keyof` | `K extends keyof T` | object keys |
| indexed access | `T[K]` | a property type |
| `const T` | `<const T extends readonly unknown[]>` | literal inference (TS 5.0+) |
| `in`, `out` | `interface P<out T>` | variance (TS 4.7+) |
| `infer` | `T extends (infer E)[] ? E : never` | inference in conditional types |
| a constructor | `new () => T` | factories |
| a generic function type | `<T>(x: T) => T` | |

Utility types built on generics are in module 09.

## Internals

Generic functions are checked once in general form: inside the body `T` is an unknown type with a known constraint. At a call the compiler collects *candidates* for each type parameter from the arguments (covariant positions give subtype candidates, contravariant ones — supertypes), picks the best common type and substitutes it. The result of inference is an "instantiation" of the type. Recursive and conditional generics are evaluated lazily and cached, and the depth is limited. Everything is erased: `Array<T>` becomes `Array`, so `new T()` or `x instanceof T` cannot be written.

## Gotchas

- **`as T` does not check the value:**

```ts
function create<T>(): T {
  return {} as T;                          // a lie: nothing checks the cast
}
const n = create<number>();
console.log(typeof n, n);
```

```text
object {}
```

- **A type parameter used once** links nothing: `function f<T>(x: T): void` is equivalent to `x: unknown` with extra complexity.
- **A constraint does not narrow the value:** `T extends string | number` does not allow `x.toFixed()` without a `typeof` check.
- **Inference from context and from arguments conflict:** without an explicit `<T>` the compiler may pick a wider type (`string` instead of a literal).
- **`any` in a generic is contagious:** `Promise<any>` turns checking off for everything inferred from it.
- **The variance of `Array<T>`** is covariant although writing is unsafe: `Array<Dog>` is assignable to `Array<Animal>`.

## Trade-offs and alternatives

- **A generic or overloads:** a generic expresses the "input — output" link in one signature; overloads are for different call forms.
- **A generic or `unknown`:** `unknown` is simpler until the same type must be returned.
- **Complex type-level types** are costly for the compiler and the reader — see module 18.

## Interview questions

<details><summary>1. Why generics?</summary>

To link input and output types and write code for different types without losing checks; `any` loses that link.

→ [basics](basics.en.md#why-generics)

</details>

<details><summary>2. What does `T extends U` mean?</summary>

A constraint: `T` must be a subtype of `U`; inside the function the properties of `U` are available.

→ [basics](basics.en.md#constraints)

</details>

<details><summary>3. Must `<T>` be written at the call?</summary>

Usually not: type parameters are inferred from arguments; explicit arguments are needed when inference is impossible or gives too wide a type.

→ [advanced theory](advanced.en.md#how-type-parameters-are-inferred)

</details>

<details><summary>4. How does `<K extends keyof T>` differ from `key: string`?</summary>

`K` is one of the real keys of `T` and `T[K]` gives the exact property type; `string` allows any string.

→ [basics](basics.en.md#linking-a-key-and-an-object)

</details>

<details><summary>5. What does `const` on a type parameter do?</summary>

It keeps literal types and `readonly` tuples in inference, like `as const` at the call (TS 5.0+).

→ [advanced theory](advanced.en.md#const-type-parameters)

</details>

<details><summary>6. What is variance?</summary>

The substitution rules of parameterized types: `out T` is covariance (a producer), `in T` is contravariance (a consumer); annotations are checked by the compiler.

→ [advanced theory](advanced.en.md#variance-in-and-out)

</details>

<details><summary>7. Why no `new T()` in a generic?</summary>

Types are erased; the constructor is passed as a value: `ctor: new () => T`.

→ [advanced theory](advanced.en.md#constructors-and-factories)

</details>

<details><summary>8. What does `first([])` give for `first<T>(xs: T[]): T | undefined`?</summary>

`T` is inferred as `never`; the result is `undefined`.

→ [advanced theory](advanced.en.md#how-type-parameters-are-inferred)

</details>

<details><summary>9. Why is `as T` dangerous?</summary>

A cast checks nothing: `create<number>()` returns `{}` while the type is `number`.

→ [expert theory](expert.en.md#gotchas)

</details>

<details><summary>10. What is a default type?</summary>

`<T = unknown>` is used if the argument is neither given nor inferred; such parameters follow the required ones.

→ [basics](basics.en.md#default-values)

</details>

<details><summary>11. How is `T` chosen for `pick<T>(a: T, b: T)` with `pick(1, "x")`?</summary>

`T` is inferred from the first argument (`1`) and the second (`"x"`) does not fit: an error; the union must be given explicitly (`pick<number | string>`).

→ [advanced theory](advanced.en.md#how-type-parameters-are-inferred)

</details>

<details><summary>12. Why is `Map` without arguments `Map<any, any>`?</summary>

There is nothing to infer from; give the arguments explicitly (`new Map<string, number>()`).

→ [advanced theory](advanced.en.md#explicit-type-arguments-and-empty-containers)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [10 · Conditional types and infer](../10-conditional-types/overview.en.md)
- [17 · Type system internals](../17-type-system-internals/overview.en.md)

## Sources

- [TypeScript Handbook: Generics](https://www.typescriptlang.org/docs/handbook/2/generics.html)
- [TypeScript Handbook: Type Inference](https://www.typescriptlang.org/docs/handbook/type-inference.html)
- [TypeScript Handbook: Type Compatibility — Generics](https://www.typescriptlang.org/docs/handbook/type-compatibility.html#generics)
