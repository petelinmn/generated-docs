---
title: "Types for asynchronous code"
lang: en
track: typescript
kind: module
doc: overview
slug: 12-async-types
part: 2
levels: [1, 2, 3, 4]
tags: [typescript,async-await,promise,awaited,async-iterator,async-generator]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Types for asynchronous code

🌐 [Русский](overview.ru.md) · **English**

> Types for promises and `async`/`await`: how the compiler infers `Promise<T>`, what `await` does to a type, and how to write generic asynchronous functions.

## In a nutshell

Asynchronous code in TypeScript is built on one generic: `Promise<T>` means "a value of type `T` that will arrive later". An `async` function always returns a `Promise`, `await` removes the wrapper, and the combinators `Promise.all`, `race`, `allSettled` keep the element types. The compiler catches a forgotten `await`, a wrong result type and an unhandled `unknown` in `catch`, but it does not catch a promise thrown "into the void". The module builds on the promises of [JavaScript](../../../javascript/modules/12-promises-and-async-await/overview.en.md): here we cover only the types.

## Key ideas

- The result type of an `async` function is `Promise<T>`; an annotation must be `Promise<...>`, not `T`.
- `await` turns `Promise<T>` into `T`; the utility type `Awaited<T>` describes that operation.
- `new Promise<T>(...)` without a type argument gives `Promise<unknown>`.
- `Promise.all` on a tuple keeps the per-position types: `[number, string]`, not `(number | string)[]`.
- `allSettled` returns the discriminated union `PromiseSettledResult<T>`, which narrows by `status`.
- In `catch` the variable has type `unknown` (`strict` mode), so you must narrow the error.
- Asynchronous iterators are described by `AsyncIterable<T>` and `AsyncGenerator<T, TReturn, TNext>` and consumed with `for await`.
- The compiler does not track "floating" promises: you need a linter for that.

## Minimal example

```ts
interface User { id: number; name: string }

async function getUser(id: number): Promise<User> {
  return { id, name: `user${id}` };      // a plain value: TypeScript wraps it into Promise<User>
}

const user = await getUser(1);            // await unwraps Promise<User> into User
console.log(user.name);
```

```text
user1
```

## When to use and when not

| Task | Choice |
|---|---|
| The result of an asynchronous operation | `Promise<T>` and `async`/`await` |
| Several independent operations | `Promise.all` with a tuple |
| You need every result, even failed ones | `Promise.allSettled` and narrowing by `status` |
| A stream of values over time | `AsyncGenerator<T>` and `for await` |
| Wrapping a callback API | `new Promise<T>(...)` with an explicit `T` |

- ❌ Do not annotate an `async` function with `T` instead of `Promise<T>`: it is a compile error.
- ❌ Do not rely on the compiler to find "forgotten" promises: it reports an error only in a condition or a property access.

## Levels of this material

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | `Promise<T>`, `async`/`await`, errors in `catch`, `Promise.all` |
| [2. Advanced theory](advanced.en.md) | `allSettled` and narrowing, generic async functions, `Awaited`, floating promises, async iterators |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn typescript 12-async-types level 5` |
| 6. Tests | not created yet — `/learn typescript 12-async-types level 6` |

## Related materials

- Prerequisites: [05 · Unions and narrowing](../05-unions-and-narrowing/overview.en.md), [06 · Generics](../06-generics/overview.en.md), [JavaScript: promises and async/await](../../../javascript/modules/12-promises-and-async-await/overview.en.md)
- Next: [13 · Errors and data validation](../13-errors-and-validation/overview.en.md), [09 · Utility types](../09-utility-types/overview.en.md) (`Awaited`, `ReturnType`)
- Analogues: [Python: asyncio](../../../python/modules/14-asyncio/overview.en.md), [C#: async/await](../../../csharp/modules/10-async-await/overview.en.md)
- [13 · Errors and data validation](../13-errors-and-validation/overview.en.md)
- [Typed API client](../../recipes/typed-api-client/overview.en.md) — `fetch`, timeout and a response schema
