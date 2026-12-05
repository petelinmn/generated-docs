---
title: "Functions: expert"
lang: en
track: typescript
kind: module
doc: expert
slug: 04-functions
part: 1
tags: [typescript,functions,overloads,this,void,type-guard,assertion-function,contextual-typing]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Functions: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Version: TypeScript 7.0.2, Node.js 24.15.

## Reference

| Construct | Purpose | Notes |
|---|---|---|
| `(a: T): R` | a function signature | the result is inferred if omitted |
| `a?: T` | an optional parameter | type `T \| undefined`, after required ones |
| `a = v` | a default value | makes the parameter optional |
| `...r: T[]` | rest parameters | tuples `...r: [A, B?]` are allowed too |
| `this: T` | the type of `this` | erased at compile time |
| `: void` | no meaningful result | `() => void` accepts any result |
| `: never` | the function does not return | `throw`, an infinite loop |
| `x is T` | a type guard | returns `boolean` |
| `asserts x is T` / `asserts x` | an assertion | throws if false |
| overloads | several signatures | the implementation is not part of the public type |
| `new (a: T): R` | a construct signature | for classes and factories |
| `typeof fn` | the type of a function value | with `Parameters`, `ReturnType` |
| `fn.prop = v` | function properties | allowed for declarations and `const` arrows |

`tsconfig` options: `noImplicitAny`, `strictFunctionTypes`, `noImplicitThis`, `strictBindCallApply`, `noImplicitReturns`, `noUnusedParameters`.

## Internals

A function type is an object type with call signatures. The result is compared covariantly (more may be returned), parameters contravariantly under `strictFunctionTypes` (for function properties) and bivariantly for methods and constructors. Contextual typing works "top down": the expected type passes parameter types to a function literal. For overloads the compiler goes through the signatures in order and picks the first that fits the arguments; the implementation does not take part in the choice. Parameters and annotations are erased, so overloads, the `this` parameter and `asserts` leave no trace in JavaScript.

## Gotchas

- **An overload and the implementation:** the implementation must be compatible with each overload, otherwise an error:

```ts
function f(x: string): number;
function f(x: string | number): string {
  return String(x);
}
```

```text
snippet.ts(1,10): error TS2394: This overload signature is not compatible with its implementation signature.
```

- **Parameter contravariance:**

```ts
type Handler = (e: { type: string }) => void;
const wider: Handler = (e: { type: string; extra?: number }) => console.log(e.type);   // ok: accepts more
const narrower: Handler = (e: { type: "click" }) => console.log(e.type);              // error under strictFunctionTypes
```

```text
snippet.ts(3,7): error TS2322: Type '(e: { type: "click"; }) => void' is not assignable to type 'Handler'.
  Types of parameters 'e' and 'e' are incompatible.
    Type '{ type: string; }' is not assignable to type '{ type: "click"; }'.
      Types of property 'type' are incompatible.
        Type 'string' is not assignable to type '"click"'.
```

- **Extra properties in a result are allowed:**

```ts
type Producer = () => { a: number };
const p: Producer = () => ({ a: 1, b: 2 });      // returning more is fine (covariant result)
console.log(p());
```

```text
{ a: 1, b: 2 }
```

- **Fewer parameters is fine, more is not:**

```ts
const nums = [1, 2, 3];
nums.forEach((n) => console.log(n));          // fewer parameters than the callback type: fine
const f: (a: number, b: number) => void = (a) => console.log(a);
f(1, 2);
const g: (a: number) => void = (a, b) => {};  // more parameters than allowed: error
```

```text
snippet.ts(5,7): error TS2322: Type '(a: any, b: any) => void' is not assignable to type '(a: number) => void'.
  Target signature provides too few arguments. Expected 2 or more, but got 1.
snippet.ts(5,33): error TS7006: Parameter 'a' implicitly has an 'any' type.
snippet.ts(5,36): error TS7006: Parameter 'b' implicitly has an 'any' type.
```

- **Properties on a function** (`counter.calls`) are a separate TypeScript feature:

```ts
function counter() {
  counter.calls++;
  return counter.calls;
}
counter.calls = 0;                 // expando property on a function declaration
console.log(counter(), counter());
```

```text
1 2
```

- **`: void` does not mean `undefined`:** the result of a callback typed `void` cannot be assigned.
- **A default parameter before a required one** requires passing `undefined` explicitly.

## Trade-offs and alternatives

- **Overloads or a union:** overloads give exact results per call form but add noise to documentation; unions are simpler but lose the "input — output" link (a generic keeps it).
- **An arrow or a declaration:** a declaration is hoisted and allows properties; an arrow has no own `this`.
- **A parameter object:** for more than three arguments a single object with named fields is better.

## Interview questions

<details><summary>1. Must a function's result type be annotated?</summary>

Usually not: it is inferred from `return`. For a public API it is written explicitly so that changing the body does not change the contract.

→ [basics](basics.en.md#inferring-the-result-type)

</details>

<details><summary>2. What is contextual typing?</summary>

Inferring the parameter types of a function literal from the expected type (for example the `map` callback), so the parameters are not annotated.

→ [basics](basics.en.md#function-types)

</details>

<details><summary>3. How does `void` differ from `undefined`?</summary>

A function `: void` returns no value, but the type `() => void` accepts functions with any result: the returned value is ignored.

→ [basics](basics.en.md#void)

</details>

<details><summary>4. How do overloads work?</summary>

Several signatures and one implementation are declared; only signatures are visible outside, the implementation does not take part in the choice, and the compiler takes the first matching one.

→ [advanced theory](advanced.en.md#overloads)

</details>

<details><summary>5. When is a generic better than overloads?</summary>

When the result depends on the argument type uniformly (`first<T>(items: T[]): T`); overloads are for different call forms.

→ [advanced theory](advanced.en.md#generics-in-functions)

</details>

<details><summary>6. What does the `this` parameter in a signature do?</summary>

It sets the expected type of the call context; it exists only during type checking and is erased.

→ [advanced theory](advanced.en.md#the-this-parameter)

</details>

<details><summary>7. How does `x is T` differ from `asserts x is T`?</summary>

The first returns `boolean` and narrows the type in a branch; the second returns nothing, throws on a false condition and narrows the type after the call.

→ [advanced theory](advanced.en.md#type-guards-and-assertions)

</details>

<details><summary>8. Why are function parameters compared contravariantly?</summary>

A function accepting a more general type safely replaces a function with a narrower parameter; the reverse is unsafe and rejected under `strictFunctionTypes`.

→ [expert theory](expert.en.md#gotchas)

</details>

<details><summary>9. Why are methods compared bivariantly?</summary>

Historically, for convenient typing of hierarchies (arrays, DOM): `strictFunctionTypes` does not apply to methods and constructors.

→ [expert theory](expert.en.md#internals)

</details>

<details><summary>10. What does `Parameters<typeof fn>` give?</summary>

A tuple of the function's parameter types; with `...args: A` it lets you wrap functions without losing types.

→ [advanced theory](advanced.en.md#utility-types-for-functions)

</details>

<details><summary>11. Can a callback with fewer parameters be passed?</summary>

Yes: extra arguments are ignored; the reverse is an error.

→ [expert theory](expert.en.md#gotchas)

</details>

<details><summary>12. Why the `never` type as a function result?</summary>

For functions that do not return (throw, an infinite loop); the compiler treats code after the call as unreachable.

→ [advanced theory](advanced.en.md#functions-that-return-never)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [05 · Unions and narrowing](../05-unions-and-narrowing/overview.en.md)
- [17 · Type system internals](../17-type-system-internals/overview.en.md)

## Sources

- [TypeScript Handbook: More on Functions](https://www.typescriptlang.org/docs/handbook/2/functions.html)
- [TypeScript: strictFunctionTypes](https://www.typescriptlang.org/tsconfig/#strictFunctionTypes)
- [TypeScript Handbook: Type Compatibility — Comparing two functions](https://www.typescriptlang.org/docs/handbook/type-compatibility.html#comparing-two-functions)
