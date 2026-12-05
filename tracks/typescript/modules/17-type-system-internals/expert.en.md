---
title: "Type system internals: expert"
lang: en
track: typescript
kind: module
doc: expert
slug: 17-type-system-internals
part: 3
tags: [typescript,type-system,structural-typing,variance,assignability,satisfies,branded-types,soundness]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Type system internals: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Version: TypeScript 7.0.2, Node.js 24.15.

## Reference

| Concept | Rule | Verified in |
|---|---|---|
| Object compatibility | structural: required members present, extra allowed | basic theory |
| A fresh literal | excess property check (TS2353) | basic theory |
| `never` | assignable to everything | basic theory |
| `unknown` | assignable only to `unknown`/`any` | basic theory |
| Literal → primitive | a subtype, the reverse is forbidden | basic theory |
| Function parameters (`strictFunctionTypes`) | contravariant | advanced theory |
| Method parameters | bivariant | advanced theory |
| Arrays | covariant | advanced theory |
| `in` / `out` | explicit variance of a type parameter | advanced theory |
| `satisfies` | checking without widening the type | basic theory |
| `as const` and `const T` | literals and `readonly` tuples | advanced theory |
| `unique symbol` | compatible only with itself | advanced theory |
| A brand (`T & { __brand }`) | imitation of nominal typing | advanced theory |
| `any` | switches checking off | advanced theory |

> ⚠️ Check: the compiler's formal names for the relations (identity, subtype, assignability, comparability) and their exact differences in TypeScript 7 — taken from documentation and source, not verified by running.

## Internals

The compiler compares types by structure, expanding type references into members; for recursive and generic types it caches comparison results and assumes compatibility when the same pair is met again (otherwise the computation would never end). The variance of a generic type's parameter is computed from how the parameter is used in the members (read positions — covariance, write positions — contravariance) and cached; the `in`/`out` annotations are checked against these positions and speed up comparison. The freshness of an object literal is a property of the expression, not of the type: it is lost on assignment to a variable.

## Gotchas

- **`Object.keys` returns `string[]`** because a value may have extra properties (structural compatibility, see the advanced theory).
- **A method and a function-valued property differ in variance:** `put(x: T): void` and `put: (x: T) => void` are different checks.
- **`satisfies` versus an annotation:** the result of `satisfies` keeps literal types, so calling methods of a specific member works (unlike with an annotation).
- **A brand exists only at the type level:** at run time it is a plain string, and `as` creates it without a check.
- **Numeric enums and literals:** in TypeScript 7.0.2 a literal outside the value set is not assignable (verified), but a value of type `number` is.

```ts
enum Color { Red, Green }
declare const n: number;
const c: Color = n;                          // allowed: number is assignable to a numeric enum
console.log(c);
```

- **`readonly` does not protect against assignment to a mutable type** (see the advanced theory).

## Trade-offs and alternatives

- **Structural or nominal typing:** structural is flexible and fits JavaScript but does not tell same-shaped values (identifiers) apart; brands close the gap at the price of `as` in constructors.
- **`satisfies` or an annotation:** `satisfies` for constants that need exact types; an annotation for public boundaries that need a fixed type.
- **Run-time checks:** the type system does not replace them at boundaries (see [module 13](../13-errors-and-validation/overview.en.md)).

## Interview questions

<details><summary>1. What is structural typing?</summary>

Compatibility is decided by the presence of the required members, not by the type's name: extra members are allowed.

→ [basics](basics.en.md#structural-compatibility)

</details>

<details><summary>2. When are extra properties still forbidden?</summary>

For a "fresh" object literal assigned to a type (the excess property check); for a variable no check is made.

→ [basics](basics.en.md#structural-compatibility)

</details>

<details><summary>3. How does `satisfies` differ from a type annotation?</summary>

`satisfies` checks the value but keeps its exact type; an annotation widens the type to the declared one.

→ [basics](basics.en.md#satisfies)

</details>

<details><summary>4. What is literal widening?</summary>

`let a = "x"` gives `string` while `const b = "x"` gives `"x"`; `as const` keeps literals.

→ [basics](basics.en.md#literal-widening)

</details>

<details><summary>5. How does `never` differ from `unknown`?</summary>

`never` is assignable to any type (there are no values); `unknown` is assignable only to `unknown` and `any`.

→ [basics](basics.en.md#subtypes-and-special-types)

</details>

<details><summary>6. What is contravariance of function parameters?</summary>

A function accepting `Animal` fits as a function accepting `Dog`, but not the other way round (`strictFunctionTypes`).

→ [advanced theory](advanced.en.md#variance)

</details>

<details><summary>7. Why are methods and function-valued properties checked differently?</summary>

Method parameters are bivariant (for compatibility with real APIs) while function-valued properties are strictly contravariant.

→ [advanced theory](advanced.en.md#bivariant-methods)

</details>

<details><summary>8. Why are arrays covariant and why is it dangerous?</summary>

`Dog[]` is assignable to `Animal[]`, and writing an `Animal` breaks the original array; the fix is `readonly Animal[]`.

→ [advanced theory](advanced.en.md#where-the-type-system-is-imprecise)

</details>

<details><summary>9. What are the `in` and `out` annotations for?</summary>

They set a type parameter's variance explicitly; the compiler checks them against the interface members and speeds up comparison.

→ [advanced theory](advanced.en.md#variance)

</details>

<details><summary>10. How to implement nominal typing?</summary>

With a brand: `string & { readonly __brand: "UserId" }` plus a constructor function with `as`.

→ [advanced theory](advanced.en.md#branded-types)

</details>

<details><summary>11. Why does `Object.keys(obj)` return `string[]`?</summary>

Because of structural compatibility a value may have extra properties, so the keys cannot be assumed to be `keyof T`.

→ [expert theory](expert.en.md#gotchas)

</details>

<details><summary>12. What does `any` switch off and why is it dangerous?</summary>

Any checking along the whole usage chain; the error shows only at run time.

→ [advanced theory](advanced.en.md#where-the-type-system-is-imprecise)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [18 · Type-level programming](../18-type-level-programming/overview.en.md)
- [13 · Errors and data validation](../13-errors-and-validation/overview.en.md)

## Sources

- [TypeScript Handbook: Type Compatibility](https://www.typescriptlang.org/docs/handbook/type-compatibility.html)
- [TypeScript Handbook: Type Compatibility — soundness note](https://www.typescriptlang.org/docs/handbook/type-compatibility.html#a-note-on-soundness)
- [TypeScript Handbook: Variance annotations (4.7)](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-7.html)
