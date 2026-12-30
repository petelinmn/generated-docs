---
title: "Basic types"
lang: en
track: typescript
kind: module
doc: overview
slug: 02-basic-types
part: 1
levels: [1, 2, 3, 4]
tags: [typescript,types,primitives,tuple,any,unknown,never,enum,literal-types]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Basic types

🌐 [Русский](overview.ru.md) · **English**

> TypeScript basic types: primitives, arrays, tuples, `any`/`unknown`/`never`, literal types and `enum` enumerations.

## In short

The TypeScript type system describes JavaScript values. The basic set: primitives (`string`, `number`, `boolean`, `bigint`, `symbol`, `null`, `undefined`), arrays and tuples, object types, literal types such as `"up"` or `1`, and three special types: `any` (checking is off), `unknown` (a safe replacement for `any`) and `never` (no values). Types exist only at compile time and are erased from the executed code. The previous module is [01 · Environment and tools](../01-environment/overview.en.md); the basics of JS values are in [02 · Types and values](../../../javascript/modules/02-types-and-values/overview.en.md).

## Key ideas

- An annotation `: type` goes after the name; without it the compiler infers the type.
- `string`, `number`, `boolean` are primitive types, not the wrappers `String`/`Number`/`Boolean`.
- `number[]` and `Array<number>` are the same type; `readonly number[]` forbids modification.
- A tuple `[number, string]` fixes the length and the type of each position.
- `any` turns checking off, `unknown` requires narrowing before use, `never` means "no values".
- Literal types (`"up"`, `1`) narrow `string` and `number` to specific values.
- `enum` creates a real object at runtime; a union of literals does not.
- The `as` assertion is not checked at runtime.

## Minimal example

```ts
const title: string = "TypeScript";
const year: number = 2012;
const big: bigint = 9007199254740993n;
const ok: boolean = true;
const id: symbol = Symbol("id");
let maybe: string | undefined;                 // before assignment it is undefined
const inferred = 42;                           // no annotation: the compiler infers the type

console.log(typeof title, typeof year, typeof big, typeof ok, typeof id, maybe, inferred);
```

```text
string number bigint boolean symbol undefined 42
```

## When to use and when not

| Task | Choice |
|---|---|
| A value of unknown shape (input, JSON) | `unknown` and narrowing |
| A finite set of variants | a union of literals |
| A pair or triple of values of a fixed shape | a tuple |
| An impossible branch, an exhaustive check | `never` |
| Giving up checking | `any` — only as a temporary measure |

- ❌ Do not use `any` where `unknown` fits.
- ❌ Do not write `String`, `Number`, `Object` instead of `string`, `number`, `object`.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | primitives, arrays, tuples, `any`/`unknown`/`never`, literal types, `enum` |
| [2. Advanced theory](advanced.en.md) | literal widening, tuples, `as const`, `enum` or a union, `null`, exhaustive checking |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn typescript 02-basic-types level 5` |
| 6. Tests | not created yet — `/learn typescript 02-basic-types level 6` |

## Related materials

- [01 · Environment and tools](../01-environment/overview.en.md)
- [02 · Types and values (JavaScript)](../../../javascript/modules/02-types-and-values/overview.en.md)
- [03 · Objects and interfaces](../03-objects-and-interfaces/overview.en.md)
- [05 · Unions and narrowing](../05-unions-and-narrowing/overview.en.md)
- Analogue: [Python: type hints](../../../python/modules/09-type-hints/overview.en.md)
- [05 · Unions and narrowing](../05-unions-and-narrowing/overview.en.md)
