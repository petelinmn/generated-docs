---
title: "Conditional types and infer: expert"
lang: en
track: typescript
kind: module
doc: expert
slug: 10-conditional-types
part: 2
tags: [typescript,conditional-types,infer,distribution,never,template-literal-types]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Conditional types and infer: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Version: TypeScript 7.0.2, Node.js 24.15.

## Reference

| Construct | Purpose | Notes |
|---|---|---|
| `T extends U ? X : Y` | a conditional type | `extends` is an assignability check |
| `infer R` | inferring a type variable | only in the `extends` branch |
| `infer R extends C` | inference with a constraint | TS 4.7+ |
| `[T] extends [U]` | without distribution | checks the union as a whole |
| `T extends U ? never : T` | filtering | the basis of `Exclude` |
| `T extends \`${infer A}x${infer B}\`` | parsing strings | template literal types |
| `T extends readonly (infer E)[]` | an array element | |
| `T extends (...a: infer A) => infer R` | parameters and result | |
| `T extends Promise<infer U>` | a promise value | |
| `never` | an empty result | disappears from a union |

## Internals

A conditional type is evaluated "lazily" while the parameters are unknown: for `T extends U ? X : Y` with an unresolved `T` the compiler stores the conditional type itself and treats it as compatible only with an identical one. Once the parameter is substituted the check is performed as assignability of `T` to `U` (for the distributive case — for each union member). `infer` creates inference variables whose candidates are collected from the matching structure; for several occurrences in covariant positions the candidates are united, in contravariant ones intersected. The evaluation depth is limited (up to 1000 steps for tail recursion, see the TypeScript 4.5 release notes) and exceeding it produces the error "Type instantiation is excessively deep".

> ⚠️ Check: the exact limit for ordinary (non-tail) recursion depends on the compiler version and was not verified here.

## Gotchas

- **`never` distributes into `never`:**

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type IsNever<T> = T extends never ? true : false;
type R = IsNever<never>;                    // never: distribution over an empty union
type _1 = Expect<Equal<R, never>>;

type IsNever2<T> = [T] extends [never] ? true : false;
type _2 = Expect<Equal<IsNever2<never>, true>>;
type _3 = Expect<Equal<IsNever2<string>, false>>;
console.log("ok");
```

```text
ok
```

- **`any` gives both branches:**

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type X = string extends any ? 1 : 2;
type Y<T> = T extends string ? "s" : "n";
type _1 = Expect<Equal<Y<any>, "s" | "n">>;       // any produces both branches
type _2 = Expect<Equal<Y<unknown>, "n">>;
console.log("ok");
```

```text
ok
```

- **`boolean` is `true | false`:**

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Y<T> = T extends true ? "t" : "f";
type _1 = Expect<Equal<Y<boolean>, "t" | "f">>;      // boolean is true | false: distributes
console.log("ok");
```

```text
ok
```

- **A conditional type in a function body does not narrow:** `as` or overloads are needed (see the advanced theory).
- **`ReturnType` of an overloaded function** takes the last overload:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
declare function f(x: string): number;
declare function f(x: number): string;
type R = ReturnType<typeof f>;
type _1 = Expect<Equal<R, string>>;          // the last overload wins
console.log("ok");
```

```text
ok
```

- **Distribution only for a "naked" parameter:** `T[] extends U[]` or `[T] extends [U]` do not distribute.
- **Recursion** without a tail call quickly hits the depth limit.

## Trade-offs and alternatives

- **A conditional type or overloads:** overloads are easier to read and implement; a conditional type is for when the "input — output" link is needed inside other types.
- **Conditional types or mapped ones:** for transforming fields mapped types are often enough.
- **Complexity and speed:** heavy conditional types slow checking and spoil error messages — measure (see module 20).

## Interview questions

<details><summary>1. What is a conditional type?</summary>

A type of the form `T extends U ? X : Y`: it selects `X` if `T` is assignable to `U`, otherwise `Y`.

→ [basics](basics.en.md#a-conditional-type)

</details>

<details><summary>2. What is distribution?</summary>

If the checked type is a "naked" type parameter the conditional type is applied to each union member separately and the results are united.

→ [basics](basics.en.md#distribution-over-a-union)

</details>

<details><summary>3. How do you turn distribution off?</summary>

Wrap both sides in a tuple: `[T] extends [U]`.

→ [basics](basics.en.md#distribution-over-a-union)

</details>

<details><summary>4. What does `infer` do?</summary>

It declares a type variable inside the condition: the compiler infers it from the matching structure (`T extends Promise<infer U>`).

→ [basics](basics.en.md#type-inference-infer)

</details>

<details><summary>5. Why does `IsNever<never>` via `T extends never ? true : false` give `never`?</summary>

`never` is the empty union: distribution over it runs no branch. `[T] extends [never]` is needed.

→ [basics](basics.en.md#the-values-never-and-boolean)

</details>

<details><summary>6. What is `Y<boolean>` for `T extends true ? "t" : "f"`?</summary>

`"t" | "f"`: `boolean` is `true | false` and it distributes.

→ [basics](basics.en.md#the-values-never-and-boolean)

</details>

<details><summary>7. Why can't a function with a conditional result type return a value without `as`?</summary>

Inside the body the conditional type is unresolved: the compiler does not know the branch and does not narrow by `instanceof`/`typeof`; a cast or overloads are used.

→ [advanced theory](advanced.en.md#conditional-types-in-function-signatures)

</details>

<details><summary>8. What does `infer X extends number` give?</summary>

It constrains the inferred type (TS 4.7+): if the inference does not fit the constraint the branch is not chosen; it is the basis of parsing numbers from strings.

→ [advanced theory](advanced.en.md#infer-with-a-constraint-and-in-templates)

</details>

<details><summary>9. What happens with several `infer X` in different positions?</summary>

In covariant positions a union of candidates, in contravariant ones an intersection.

→ [advanced theory](advanced.en.md#several-infers-of-one-variable)

</details>

<details><summary>10. How are `Exclude` and `Extract` implemented?</summary>

`T extends U ? never : T` and `T extends U ? T : never`: distribution over the union filters the members.

→ [advanced theory](advanced.en.md#utility-types-built-on-conditionals)

</details>

<details><summary>11. What is `Y<any>` for `T extends string ? "s" : "n"`?</summary>

The union of both branches `"s" | "n"`.

→ [expert theory](expert.en.md#gotchas)

</details>

<details><summary>12. What limits recursive conditional types?</summary>

The evaluation depth limit; tail recursion (since TS 4.5) allows about 1000 steps, otherwise "excessively deep" occurs.

→ [expert theory](expert.en.md#internals)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [18 · Type-level programming](../18-type-level-programming/overview.en.md)
- [20 · Compiler performance](../20-compiler-performance/overview.en.md)

## Sources

- [TypeScript Handbook: Conditional Types](https://www.typescriptlang.org/docs/handbook/2/conditional-types.html)
- [TypeScript 4.5: Tail-Recursion Elimination on Conditional Types](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-5.html#tail-recursion-elimination-on-conditional-types)
- [TypeScript Wiki: Performance](https://github.com/microsoft/TypeScript/wiki/Performance)
