---
title: "Functions"
lang: en
track: typescript
kind: module
doc: overview
slug: 04-functions
part: 1
levels: [1, 2, 3, 4]
tags: [typescript,functions,overloads,this,void,type-guard,assertion-function,contextual-typing]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Functions

🌐 [Русский](overview.ru.md) · **English**

> Functions in TypeScript: parameter and return types, optional and rest parameters, function types, overloads, `this`, `void` and type guards.

## In short

A function is the main unit of code, and its type is the types of parameters and the result. Parameters are almost always annotated; the result is usually inferred. For flexible calls there are optional parameters, default values and rest parameters; for several call forms — overloads; for binding context — the `this` parameter. Callbacks get parameter types from the context, so they are rarely annotated. The previous module is [03 · Objects and interfaces](../03-objects-and-interfaces/overview.en.md); JS functions are in [04 · Functions](../../../javascript/modules/04-functions/overview.en.md).

## Key ideas

- Parameters are annotated; the result type is inferred but written explicitly for public APIs.
- `?`, a default value and `...rest` are three ways to make an argument optional or variable.
- A function type is `(a: number) => string`; it can be an alias or part of an interface.
- Callback parameter types are inferred from the context.
- `void` means "the result is not used"; a callback typed `void` may return a value.
- Overloads describe several signatures over one implementation; the implementation is not visible outside.
- `this` is declared as a first "fake" parameter.
- Guards (`x is T`) and assertions (`asserts x is T`) narrow types.

## Minimal example

```ts
function add(a: number, b: number): number {
  return a + b;
}
const mul = (a: number, b: number) => a * b;       // the return type is inferred

console.log(add(2, 3), mul(2, 3));
```

```text
5 6
```

## When to use and when not

| Task | Choice |
|---|---|
| Different call forms with different result types | overloads |
| Linking argument and result types | a generic |
| An optional last argument | `?` or a default value |
| A variable number of arguments | `...rest` |
| A callback whose result is ignored | the type `() => void` |

- ❌ Do not write overloads where a union or a generic is enough.
- ❌ Do not leave an implicit `any` in parameters: `strict` mode forbids it.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | parameters and result, optional and rest parameters, function types, `void` |
| [2. Advanced theory](advanced.en.md) | overloads, `this`, generics, guards and assertions, `never`, utility types |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn typescript 04-functions level 5` |
| 6. Tests | not created yet — `/learn typescript 04-functions level 6` |

## Related materials

- [03 · Objects and interfaces](../03-objects-and-interfaces/overview.en.md)
- [05 · Unions and narrowing](../05-unions-and-narrowing/overview.en.md)
- [06 · Generics](../06-generics/overview.en.md)
- [04 · Functions (JavaScript)](../../../javascript/modules/04-functions/overview.en.md)
- Analogue: [C#: delegates, events and lambdas](../../../csharp/modules/09-delegates-events-lambdas/overview.en.md)
