---
title: "Generics"
lang: en
track: typescript
kind: module
doc: overview
slug: 06-generics
part: 1
levels: [1, 2, 3, 4]
tags: [typescript,generics,type-parameters,constraints,keyof,inference,variance]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Generics

🌐 [Русский](overview.ru.md) · **English**

> Generics in TypeScript: how to write type-safe functions, interfaces and classes that work with different types and keep the link between input and output.

## In short

A generic is a type with a parameter: `Array<T>`, `Promise<T>`, `Map<K, V>`. A type parameter is a "variable" at the type level that the compiler substitutes from the call arguments. Without generics you have to choose between a concrete type (flexibility is lost) and `any` (checks are lost). With the constraint `T extends U` you can require needed capabilities from a type. Type parameters are inferred from arguments, so explicit `<...>` are rarely needed. The previous module is [05 · Unions and narrowing](../05-unions-and-narrowing/overview.en.md).

## Key ideas

- `function f<T>(x: T): T` links the input and output type; `any` loses that link.
- `T extends U` constrains a parameter; `K extends keyof T` links a key to an object.
- Type parameters are usually inferred; `f<number>(...)` sets them explicitly.
- Generics exist for functions, interfaces, aliases and classes.
- A parameter can have a default: `<T = unknown>`.
- `in`/`out` set variance, `const T` — literal inference.
- Generics are erased at compile time: there is no type `T` at runtime.

## Minimal example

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

## When to use and when not

| Task | Choice |
|---|---|
| The result depends on the argument type | a generic function |
| A container of values of one type | a generic class or interface |
| Properties of the parameter are needed | an `extends` constraint |
| A type is needed in one place only | a plain type, no parameter |
| The type is known only at runtime | `unknown` and narrowing |

- ❌ Do not add a type parameter that is used once: it links nothing.
- ❌ Do not use `as T` to "create" a value: a cast checks nothing.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | type parameters, constraints, generic interfaces and classes, `keyof` |
| [2. Advanced theory](advanced.en.md) | parameter inference, `const T`, callbacks, `in`/`out`, factories |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn typescript 06-generics level 5` |
| 6. Tests | not created yet — `/learn typescript 06-generics level 6` |

## Related materials

- [04 · Functions](../04-functions/overview.en.md)
- [05 · Unions and narrowing](../05-unions-and-narrowing/overview.en.md)
- [09 · Utility types](../09-utility-types/overview.en.md)
- [10 · Conditional types and infer](../10-conditional-types/overview.en.md)
- Analogue: [C#: collections and generics](../../../csharp/modules/06-collections-and-generics/overview.en.md)
- [17 · Type system internals](../17-type-system-internals/overview.en.md)
- [10 · TypeScript (Vue)](../../../vue/modules/10-typescript/overview.en.md)
