---
title: "ts-pattern: expert"
lang: en
track: typescript
kind: library
doc: expert
slug: ts-pattern
part: 2
tags: [ts-pattern,pattern-matching,discriminated-unions,exhaustive,typescript]
versions: "ts-pattern 5.9.2, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# ts-pattern: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Version: ts-pattern 5.9.2, TypeScript 7.0.2, Node.js 24.15.

## Reference

| Tool | Purpose | Verified |
|---|---|---|
| `match(x)` | start of the expression | yes |
| `.with(pattern, handler)` | a branch | yes |
| `.exhaustive()` | completeness check | yes (compile error and exception) |
| `.otherwise(handler)` | the default branch | yes |
| literals (`0`, `"a"`) | equality | yes |
| object `{ kind: "circle" }` | partial field match | yes |
| `P.string`, `P.number` | type check | yes |
| `P.number.gt(n)` | a numeric condition | yes |
| `P.array(p)` | an array of elements of a pattern | yes |
| `P.union(a, b)` | any of the variants | yes |
| `P.select()` | pass a part of the value | yes |
| `P.nullish`, `P.any` | `null`/`undefined`, anything | yes |
| `isMatching(p)` | a type guard | yes |
| `P.when(fn)`, `P.not`, `P.optional`, `P.instanceOf`, `.when()` | other patterns and branches | not run |

> ⚠️ Check: the patterns and methods not run here (`P.when`, `P.not`, `P.optional`, `P.instanceOf`, `.returnType`, `P.intersection`, `P.record`, `P.map`, `P.set`) — see the ts-pattern 5 documentation.

## Internals

The `match` chain accumulates "pattern — handler" pairs and on completion (`exhaustive`, `otherwise`, `run`) goes through them in order. The types for completeness and narrowing are computed at the type level from the patterns and the value's type.

> ⚠️ Check: the internals of type inference and the limits on union size in ts-pattern 5 — see the documentation and sources; not verified.

## Gotchas

- **An exception on a completeness violation at run time:** verified above; the message is shown in the output.
- **`.otherwise` switches off the completeness check:** a new variant does not cause a compile error.
- **Branch order matters:** the first matching one fires.
- **The cost of types:** deep patterns and large unions load the compiler (see [module 20](../../modules/20-compiler-performance/overview.en.md)).
- **Run-time cost:** `match` creates objects and goes through branches; in a hot loop `switch` is preferable.

## Trade-offs and alternatives

- **`match` or `switch`:** `switch` is faster and built in; `match` is more expressive for nested patterns.
- **`match` or an `if` chain with narrowing:** `if` has no dependency; `match` gives completeness and a single expression.
- **Matching or polymorphism:** class methods or a handler table are sometimes clearer.

## Interview questions

<details><summary>1. Why ts-pattern if there is `switch`?</summary>

Patterns for nested objects, narrowing in the handler, `match` as an expression and the `.exhaustive()` completeness check.

→ [basics](basics.en.md#the-first-match-expression)

</details>

<details><summary>2. What does `.exhaustive()` do?</summary>

It requires all variants to be handled: a gap is a compile error, and if types are bypassed, a run-time exception.

→ [basics](basics.en.md#completeness-check)

</details>

<details><summary>3. When is `.otherwise` needed?</summary>

When there are too many variants; it switches off the completeness check.

→ [basics](basics.en.md#the-default-branch-otherwise)

</details>

<details><summary>4. How do you match a value against a condition, for example numbers over 100?</summary>

`P.number.gt(100)`; branches are checked from top to bottom.

→ [advanced theory](advanced.en.md#p-patterns)

</details>

<details><summary>5. What does `P.select` do?</summary>

It passes the selected part of the value to the handler instead of the whole value.

→ [advanced theory](advanced.en.md#selecting-a-part-of-the-value-pselect)

</details>

<details><summary>6. How do you match several values with one pattern?</summary>

`P.union(a, b)`.

→ [advanced theory](advanced.en.md#several-variants-punion)

</details>

<details><summary>7. How do you implement a finite state machine?</summary>

Match a tuple `[state, action]` against patterns and `P.any`.

→ [advanced theory](advanced.en.md#tuples)

</details>

<details><summary>8. How does `isMatching` differ from a zod schema?</summary>

It returns a type guard but does not say which field is wrong; zod gives messages and transforms.

→ [advanced theory](advanced.en.md#a-type-guard-ismatching)

</details>

<details><summary>9. What happens if types are bypassed with a cast?</summary>

`.exhaustive()` throws an error at run time.

→ [advanced theory](advanced.en.md#what-happens-at-run-time-when-completeness-is-not-met)

</details>

<details><summary>10. Why does branch order matter?</summary>

The first matching one fires; a special case goes above a general one.

→ [expert theory](expert.en.md#gotchas)

</details>

<details><summary>11. When is `switch` better than `match`?</summary>

In hot loops and for simple primitive values: no overhead and no dependency.

→ [expert theory](expert.en.md#trade-offs-and-alternatives)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [05 · Unions and narrowing](../../modules/05-unions-and-narrowing/overview.en.md)
- [20 · Compiler performance](../../modules/20-compiler-performance/overview.en.md)

## Sources

- [ts-pattern: README](https://github.com/gvergnaud/ts-pattern)
- [ts-pattern: API reference](https://github.com/gvergnaud/ts-pattern#api-reference)
