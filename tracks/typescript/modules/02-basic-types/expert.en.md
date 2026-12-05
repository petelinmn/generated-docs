---
title: "Basic types: expert"
lang: en
track: typescript
kind: module
doc: expert
slug: 02-basic-types
part: 1
tags: [typescript,types,primitives,tuple,any,unknown,never,enum,literal-types]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Basic types: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Version: TypeScript 7.0.2, Node.js 24.15.

## Reference

| Type | Values | Notes |
|---|---|---|
| `string` | text | not `String` |
| `number` | floating-point numbers, `NaN`, `Infinity` | there are no integer or decimal types |
| `bigint` | integers of arbitrary length (`1n`) | cannot be mixed with `number` without conversion |
| `boolean` | `true`, `false` | |
| `symbol`, `unique symbol` | symbols | `unique symbol` is for `const` |
| `null`, `undefined` | separate types | without `strictNullChecks` they belong to all types |
| `void` | a function without a result | not equal to `undefined` in callback assignments |
| `object` | any non-primitive value | not `Object`, not `{}` |
| `{}` | any value except `null` and `undefined` | includes primitives |
| `any` | everything | turns checking off |
| `unknown` | everything | requires narrowing |
| `never` | nothing | the bottom of the type lattice |
| `T[]`, `Array<T>`, `readonly T[]` | arrays | |
| `[A, B]`, `[A, B?]`, `[...A[]]` | tuples | named elements |
| `"a"`, `1`, `true`, `` `x${string}` `` | literal types | |
| `enum`, `const enum` | enumerations | `const enum` is limited by build modes |

`tsconfig` options that affect basic types: `strict`, `strictNullChecks`, `noImplicitAny`, `useUnknownInCatchVariables`, `exactOptionalPropertyTypes`, `noUncheckedIndexedAccess`, `erasableSyntaxOnly`.

## Internals

Types are erased at compile time: only values remain in JavaScript. The compiler checks the "subtype" relation (assignability) structurally: `never` is a subtype of all types, `unknown` is their common supertype, `any` turns checking off on both sides. The type `number` includes all numbers, so `1 | 2` is a subtype of `number`. The `enum` and `namespace` objects are an exception: they produce runtime code, so the `erasableSyntaxOnly` flag forbids them (it is needed to run `.ts` in Node.js without compiling).

## Gotchas

- **A numeric enum accepts any value of type `number`** (see the example in the advanced theory): the literal `42` is rejected but a variable `n: number` is not.
- **`typeof null` is `"object"`:**

```ts
const a: object = { x: 1 };
const b: {} = 5;                    // {} means "any non-null value"
const c: Object = "text";           // Object is the wrapper type: avoid it
console.log(typeof a, typeof b, typeof c);
```

```text
object number string
```

The types `{}` and `object` differ: `{}` accepts primitives, `object` does not. The type `Object` is best avoided.

- **`number` precision:**

```ts
console.log(Number.MAX_SAFE_INTEGER + 2, 9007199254740991n + 2n);
console.log(0.1 + 0.2, typeof NaN, Number.isNaN(NaN));   // NaN === NaN is rejected by the compiler (TS2845)
```

```text
9007199254740992 9007199254740993n
0.30000000000000004 number true
```

- **Assertions are not checked:** `raw as { b: string }` in the basics compiled, and `wrong.b` is `undefined` at runtime.
- **`as const` does not freeze an object**: it only changes the type; `Object.freeze` is a separate runtime operation.
- **`readonly` is only a compile check:** when cast to a regular array the protection disappears.

## Trade-offs and alternatives

- **`enum` or a union of literals:** `enum` gives an object and reverse lookup, a union gives no runtime code and better compatibility with `erasableSyntaxOnly`.
- **`unknown` or `any`:** `unknown` is safe but needs narrowing code; `any` is shorter but hides errors.
- **A tuple or an object:** a tuple is shorter for pairs, an object is self-documenting and extensible.
- **`bigint` or `number`:** `bigint` gives exact big integers but does not work with `Math` and JSON.

## Interview questions

<details><summary>1. How does `unknown` differ from `any`?</summary>

`any` turns checking off; `unknown` accepts any value but it can be used only after narrowing (`typeof`, `instanceof`).

→ [basics](basics.en.md#any-unknown-and-never)

</details>

<details><summary>2. When is `never` used?</summary>

For functions that do not return (`throw`), for impossible branches and exhaustive checks: the assignment to `never` breaks when a new variant appears.

→ [advanced theory](advanced.en.md#exhaustive-checking-through-never)

</details>

<details><summary>3. How does `number[]` differ from `Array<number>`?</summary>

It does not: these are two syntaxes of the same type.

→ [basics](basics.en.md#arrays-and-tuples)

</details>

<details><summary>4. What is a tuple and how does it differ from an array?</summary>

A fixed-length array with a type for each position; access beyond the length is a compile error.

→ [basics](basics.en.md#arrays-and-tuples)

</details>

<details><summary>5. Why does `let l = "up"` have type `string` while `const c = "up"` has `"up"`?</summary>

For a mutable variable the type widens to `string`, for `const` the literal is kept.

→ [advanced theory](advanced.en.md#literal-widening)

</details>

<details><summary>6. How does `enum` differ from a union of literals?</summary>

`enum` creates a runtime object (and reverse lookup for numeric ones); a union is erased at compile time.

→ [advanced theory](advanced.en.md#enum-or-a-union-of-literals)

</details>

<details><summary>7. What hole do numeric `enum`s have?</summary>

A value of type `number` is assignable to a numeric `enum` without a check (a literal outside the range is rejected, but a variable `n: number` passes).

→ [advanced theory](advanced.en.md#enum-or-a-union-of-literals)

</details>

<details><summary>8. Does `as` check the value at runtime?</summary>

No: it is an instruction for the compiler. A wrong assertion gives an error only on use.

→ [basics](basics.en.md#objects-and-type-assertions)

</details>

<details><summary>9. How do `object`, `{}` and `Object` differ?</summary>

`object` is any non-primitive value; `{}` is anything but `null`/`undefined` (including primitives); `Object` is the wrapper type, not to be used.

→ [expert theory](expert.en.md#gotchas)

</details>

<details><summary>10. What does `as const` do?</summary>

It makes literals read-only and narrow: an array becomes a `readonly` tuple, properties become `readonly` with literal types. The object is not frozen.

→ [advanced theory](advanced.en.md#literal-widening)

</details>

<details><summary>11. Why is `strictNullChecks` important?</summary>

Without it `null` and `undefined` are assignable to any type and null-access errors are not caught; with it an explicit `T | null` is required.

→ [basics](basics.en.md#primitives-and-annotations)

</details>

<details><summary>12. Why `erasableSyntaxOnly`?</summary>

It forbids syntax that produces runtime code (`enum`, `namespace`, parameter properties) so `.ts` can be run in Node.js by simply erasing types.

→ [expert theory](expert.en.md#internals)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [05 · Unions and narrowing](../05-unions-and-narrowing/overview.en.md)
- [02 · Types and values (JavaScript)](../../../javascript/modules/02-types-and-values/overview.en.md)

## Sources

- [TypeScript: Type Compatibility](https://www.typescriptlang.org/docs/handbook/type-compatibility.html)
- [TypeScript: TSConfig Reference — strict](https://www.typescriptlang.org/tsconfig/#strict)
- [TypeScript: erasableSyntaxOnly](https://www.typescriptlang.org/tsconfig/#erasableSyntaxOnly)
