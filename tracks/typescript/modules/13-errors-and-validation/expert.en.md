---
title: "Errors and data validation: expert"
lang: en
track: typescript
kind: module
doc: expert
slug: 13-errors-and-validation
part: 2
tags: [typescript,error-handling,unknown,type-guards,assertion-functions,result-type,validation,zod]
versions: "TypeScript 7.0.2, Node.js 24.15, zod 4.6.7"
status: draft
updated: 2026-12-04
---

# Errors and data validation: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Version: TypeScript 7.0.2, Node.js 24.15, zod 4.6.7.

## Reference

| Construct | Purpose | Notes |
|---|---|---|
| `catch (e)` | catching | `e: unknown` with `useUnknownInCatchVariables` (part of `strict`) |
| `catch (e: unknown)` or `catch (e: any)` | annotation | other types are error TS1196 |
| `class E extends Error` | a custom error | set `name`; accept `ErrorOptions` |
| `new Error(msg, { cause })` | a chain of causes | `cause` has type `unknown` |
| `v is T` | a type guard | narrows in a branch |
| `asserts v is T` | an assertion | the called name needs an explicit annotation |
| `never` | exhaustive checking | `assertNever(x: never)` |
| `Promise.allSettled` | all results | `reason: any` |
| `Promise.any` | the first success | `AggregateError` if all fail |
| `using`, `Symbol.dispose` | releasing | `lib: esnext.disposable` |
| `try … finally` | guaranteed execution | runs after `return` too |

## Internals

Types are erased at compile time, so `v is T` and `asserts v is T` are only the programmer's promise: the compiler trusts the function body and does not check that it matches the declared type. If a guard is written wrongly, the narrowing gives false confidence. An unannotated `catch` gets `unknown` from the `useUnknownInCatchVariables` flag. A `using` declaration is equivalent in meaning to `try/finally` in which `[Symbol.dispose]()` is called in reverse order of declaration.

> ⚠️ Check: the type of the `catch` variable without `strict` (`any`) and the call order of `[Symbol.dispose]()` for several `using` declarations — taken from the TypeScript documentation, not verified by running.

## Gotchas

- **A wrong type guard is not caught by the compiler:** it compiles, and at run time the narrowing turns out to be false:

```ts
interface User { id: number; name: string }
function isUser(v: unknown): v is User {
  return true;                              // wrong, but the compiler does not notice
}

const raw: unknown = JSON.parse('{"id":"oops"}');
if (isUser(raw)) console.log(raw.name.toUpperCase());
```

```text
snippet.ts:7
if (isUser(raw)) console.log(raw.name.toUpperCase());
                                      ^

TypeError: Cannot read properties of undefined (reading 'toUpperCase')

Node.js v24.15.0
```

- **`JSON.parse` returns `any`** — any field access passes the check (see the example in the basic theory).
- **An assertion through a `const` alias** is error TS2775 (see the advanced theory).
- **`finally` with `return`** overrides the value returned from `try`:

```ts
function f(): number {
  try {
    return 1;
  } finally {
    return 2;                      // overrides the value from try
  }
}
console.log(f());
```

```text
2
```

- **`instanceof Error` does not work across contexts** (for example between browser windows or `vm`): an error object from another context fails the check. It is more reliable to combine `instanceof` with a structure check.
- **`allSettled` never rejects:** errors come as data and are easy to leave unchecked.
- **The `cause` property is typed as `unknown`**, it must be narrowed before use.

## Trade-offs and alternatives

- **Exceptions or `Result`:** exceptions are concise and propagate on their own but are not visible in the signature; `Result` is explicit but requires a check at each step and does not cover programmer errors.
- **A hand-written guard or a schema:** a guard needs no dependencies, a schema describes the structure once and gives the type (see [Zod](../../libraries/zod/overview.en.md)).
- **Libraries:** type-fest and ts-pattern help with types and matching but do not replace data validation.

## Interview questions

<details><summary>1. Why does the `catch` variable have type `unknown`?</summary>

Any value can be thrown; `unknown` forces a type check before use (the `useUnknownInCatchVariables` option from `strict`).

→ [basics](basics.en.md#unknown-in-catch)

</details>

<details><summary>2. Which annotations are allowed on a `catch` variable?</summary>

Only `unknown` and `any`; other types are error TS1196.

→ [basics](basics.en.md#unknown-in-catch)

</details>

<details><summary>3. What is the `cause` parameter for?</summary>

It keeps the original reason when rethrowing; available as `error.cause` of type `unknown`.

→ [basics](basics.en.md#custom-errors)

</details>

<details><summary>4. What does `JSON.parse` return and why is that dangerous?</summary>

`any`: the compiler does not check field access, so typos go unnoticed. Assign the result to `unknown` and check it.

→ [basics](basics.en.md#validating-data-from-the-outside-world)

</details>

<details><summary>5. How does a type guard `v is T` differ from `asserts v is T`?</summary>

A guard returns a boolean and narrows in an `if` branch; an assertion throws on failure and narrows after the call.

→ [advanced theory](advanced.en.md#assertion-functions)

</details>

<details><summary>6. Why does an assertion through `const check = assertString` not work?</summary>

Assertion functions need the called name to have an explicit type annotation (error TS2775).

→ [advanced theory](advanced.en.md#assertion-functions)

</details>

<details><summary>7. How to check in a `switch` that all variants are handled?</summary>

Call `assertNever(x: never)` in `default`: an unhandled variant is not assignable to `never`, so a compile error occurs.

→ [advanced theory](advanced.en.md#exhaustive-checking-with-never)

</details>

<details><summary>8. When to use `Result` and when an exception?</summary>

`Result` for expected errors visible in the signature; exceptions for programmer errors and impossible states.

→ [expert theory](expert.en.md#trade-offs-and-alternatives)

</details>

<details><summary>9. How does `Promise.allSettled` differ from `Promise.all`?</summary>

`allSettled` waits for all and returns the status of each without rejecting; `all` rejects at the first error.

→ [advanced theory](advanced.en.md#several-async-operations)

</details>

<details><summary>10. What does `using` do?</summary>

It calls `[Symbol.dispose]()` when the block is left, including by an exception (needs `lib: esnext.disposable`).

→ [advanced theory](advanced.en.md#releasing-resources-using)

</details>

<details><summary>11. Why is a wrong type guard dangerous?</summary>

The compiler trusts `v is T` and does not check the body: `return true` compiles and gives false narrowing.

→ [expert theory](expert.en.md#gotchas)

</details>

<details><summary>12. Why is a Zod schema better than a hand-written guard?</summary>

It describes the structure once, validates at run time and infers the type (`z.infer`), so the type and the check cannot diverge.

→ [expert theory](expert.en.md#trade-offs-and-alternatives)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [17 · Type system internals](../17-type-system-internals/overview.en.md)
- [Zod](../../libraries/zod/overview.en.md)

## Sources

- [TypeScript Handbook: Narrowing](https://www.typescriptlang.org/docs/handbook/2/narrowing.html)
- [TSConfig: useUnknownInCatchVariables](https://www.typescriptlang.org/tsconfig/#useUnknownInCatchVariables)
- [MDN: Error.cause](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Error/cause)
