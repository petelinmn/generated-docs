---
title: "Unions and narrowing: expert"
lang: en
track: typescript
kind: module
doc: expert
slug: 05-unions-and-narrowing
part: 1
tags: [typescript,union-types,intersection-types,narrowing,discriminated-union,type-guard,never]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Unions and narrowing: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Version: TypeScript 7.0.2, Node.js 24.15.

## Reference

| Narrowing way | Example | What is narrowed |
|---|---|---|
| `typeof` | `typeof x === "string"` | primitives: `string`, `number`, `boolean`, `bigint`, `symbol`, `undefined`, `function`, `object` |
| truthiness | `if (x)` | removes `null`, `undefined`, `0`, `""`, `false`, `0n` |
| equality | `x === y`, `x === null`, `x == null` | to the common type / literal |
| `instanceof` | `x instanceof Date` | classes and constructors |
| `in` | `"id" in x` | types with the given property |
| discriminant | `x.kind === "a"` | a discriminated union |
| predicate | `x is T` | by your function |
| assertion | `asserts x is T` | after the call |
| assignment | `x = 5` | by the assigned value |
| `Array.isArray` | `Array.isArray(x)` | arrays |

| Operator | Meaning | Notes |
|---|---|---|
| `A \| B` | one of | common properties available |
| `A & B` | both at once | a primitive conflict gives `never` |
| `Exclude<U, X>` | remove from a union | distributes over members |
| `Extract<U, X>` | keep matching ones | distributes over members |
| `NonNullable<T>` | remove `null` and `undefined` | |

## Internals

Narrowing is implemented as control flow analysis: the compiler builds a flow graph and at each point stores the "narrowed" type of a variable, intersecting and joining types at branches. Assignment, a check, `return`, `throw` and calls of functions with `asserts` change the type at subsequent points. Discriminated unions are narrowed by a literal property; if the discriminant property is not a literal (for example `string`) there will be no narrowing. Unions are normalized: nested unions are flattened, duplicates and subtypes (by certain rules) are reduced and `never` disappears from a union.

## Gotchas

- **`typeof` on a property does not narrow the parent:**

```ts
type U = { kind: "a"; v: number } | { kind: "b"; v: string };
function f(u: U) {
  if (typeof u.v === "number") {
    const k: "a" = u.kind;            // error: u is still the whole union
    return k;
  }
  return "other";
}
```

```text
snippet.ts(4,11): error TS2322: Type '"a" | "b"' is not assignable to type '"a"'.
  Type '"b"' is not assignable to type '"a"'.
```

Without a discriminated field the compiler does not link a property check with the type of the whole object.

- **Truthiness drops `0`:**

```ts
function count(n: number | undefined) {
  if (n) return `has ${n}`;
  return "none";                      // 0 is falsy too
}
console.log(count(0), count(undefined), count(5));
```

```text
none none has 5
```

- **An object literal may fit several variants:**

```ts
type A = { a: number };
type B = { b: number };
const both: A | B = { a: 1, b: 2 };   // an object literal can satisfy several members
console.log(both);
```

```text
{ a: 1, b: 2 }
```

- **Calling a union of functions** needs an argument fitting all signatures at once (an intersection of parameters):

```ts
type F = ((x: string) => void) | ((x: number) => void);
declare const f: F;
f("a");                              // the argument must fit both parameters: string & number
```

```text
snippet.ts(3,3): error TS2345: Argument of type '"a"' is not assignable to parameter of type 'never'.
```

- **Closures and `let`:** narrowing is not carried into callbacks if the variable may be reassigned later.
- **A destructured discriminant** narrows the other variables (TS 4.6+):

```ts
type Msg = { kind: "text"; body: string } | { kind: "num"; body: number };
function f({ kind, body }: Msg) {
  if (kind === "text") {
    return body.toUpperCase();        // narrowing through destructured discriminants (TS 4.6+)
  }
  return body.toFixed(1);
}
console.log(f({ kind: "text", body: "hi" }), f({ kind: "num", body: 2 }));
```

```text
HI 2.0
```

- **Branded types** are an intersection with a "tag"; the value stays compatible with the base type:

```ts
type Mixed = string & { __brand: "id" };
const id = "abc" as Mixed;
const s: string = id;                // a branded string is still a string
console.log(s, typeof id);
```

```text
abc string
```

## Trade-offs and alternatives

- **Discriminated unions or classes with inheritance:** unions are easier to serialize and match, classes are better for behaviour.
- **`Result<T>` or exceptions:** `Result` makes errors part of the type, exceptions are shorter on the happy path.
- **An `as` cast or narrowing:** narrowing is checked at runtime, `as` is not.
- **The utility types `Extract` and `Exclude`** shorten code but complicate reading error messages.

## Interview questions

<details><summary>1. What is type narrowing?</summary>

Refining a variable's type inside a code branch by a check (`typeof`, `instanceof`, `in`, `===`, truthiness, a predicate); implemented by control flow analysis.

→ [basics](basics.en.md#narrowing-with-typeof)

</details>

<details><summary>2. What is a discriminated union?</summary>

A union of object types with a common literal field (`kind`); checking the field narrows the type to a concrete variant.

→ [basics](basics.en.md#discriminated-unions)

</details>

<details><summary>3. How to guarantee all variants are handled?</summary>

In `default` assign the value to a variable of type `never` (or pass to `assertNever`): with a new variant the code stops compiling.

→ [advanced theory](advanced.en.md#exhaustiveness-check)

</details>

<details><summary>4. How does `x is T` differ from an ordinary check?</summary>

It is a type predicate: the function returns `boolean` and the compiler narrows the argument in the calling code; correctness is the author's responsibility.

→ [advanced theory](advanced.en.md#custom-predicates)

</details>

<details><summary>5. Why is `if (n)` bad for a number?</summary>

Truthiness drops `0` as well: for `number | undefined` `n !== undefined` is more correct.

→ [expert theory](expert.en.md#gotchas)

</details>

<details><summary>6. What does `A & B` give for two primitives, for example `string & number`?</summary>

`never`: there are no values fitting both types.

→ [basics](basics.en.md#intersections)

</details>

<details><summary>7. What can be done with a value of type `string | number` without narrowing?</summary>

Only what is common to both (`toString`, `valueOf`); specific methods are unavailable.

→ [basics](basics.en.md#unions)

</details>

<details><summary>8. Why does `typeof u.v === "number"` not narrow `u`?</summary>

The compiler links the check only to the property itself; to narrow the object a discriminated field is needed.

→ [expert theory](expert.en.md#gotchas)

</details>

<details><summary>9. What is distribution of conditional types?</summary>

`T extends U ? X : Y` for a union is applied to each member separately; `ToArray<string | number>` gives `string[] | number[]`.

→ [advanced theory](advanced.en.md#distribution-of-conditional-types)

</details>

<details><summary>10. What do `Exclude` and `Extract` do?</summary>

`Exclude<U, X>` removes from a union the members fitting `X`, `Extract<U, X>` keeps only them.

→ [expert theory](expert.en.md#reference)

</details>

<details><summary>11. How to narrow `unknown`?</summary>

With a chain of checks: `typeof`, `Array.isArray`, `x !== null`, `"id" in x`.

→ [advanced theory](advanced.en.md#narrowing-unknown)

</details>

<details><summary>12. What is `Result<T>` good for?</summary>

For expected errors: two discriminated variants (`ok: true`/`false`) force the caller to check the result.

→ [advanced theory](advanced.en.md#a-success-or-error-result)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [10 · Conditional types and infer](../10-conditional-types/overview.en.md)
- [17 · Type system internals](../17-type-system-internals/overview.en.md)

## Sources

- [TypeScript Handbook: Narrowing](https://www.typescriptlang.org/docs/handbook/2/narrowing.html)
- [TypeScript Handbook: Utility Types — Exclude, Extract](https://www.typescriptlang.org/docs/handbook/utility-types.html)
- [TypeScript 4.6: Control-Flow Analysis for Destructured Discriminated Unions](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-6.html#control-flow-analysis-for-destructured-discriminated-unions)
