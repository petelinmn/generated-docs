---
title: "Types for asynchronous code: basics"
lang: en
track: typescript
kind: module
doc: basics
slug: 12-async-types
part: 2
tags: [typescript,async-await,promise,awaited,async-iterator,async-generator]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Types for asynchronous code: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [06 · Generics](../06-generics/overview.en.md), [JavaScript: promises and async/await](../../../javascript/modules/12-promises-and-async-await/basics.en.md) · All examples were checked with TypeScript 7.0.2 (`strict`, `module: nodenext`) and Node.js 24.15, run through `tsx`.

A trick used below: the assignment `const x: never = value` deliberately fails, and the compiler's message shows the inferred type of the value.

## Why types for asynchronous code

In JavaScript a promise is just an object; without types it is easy to confuse "a value" with "a promise of a value". TypeScript makes the difference visible: `Promise<User>` and `User` are different types, and the compiler will not let you use one for the other.

## Async functions and Promise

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

- Inside an `async` function you return a plain `User`; outside you get a `Promise<User>`.
- The return type annotation must be `Promise<...>`:

```ts
async function count(): number {
  return 1;
}
```

```text
snippet.ts(1,25): error TS1064: The return type of an async function or method must be the global Promise<T> type. Did you mean to write 'Promise<number>'?
```

- Without an annotation the type is inferred: for `return 1` it is `Promise<number>`.
- A function with no meaningful result returns `Promise<void>`:

```ts
async function save(): Promise<void> {
  await Promise.resolve();
}

const r = await save();
console.log(r);
```

```text
undefined
```

## A forgotten await

The compiler reports a forgotten `await` only where the promise type clearly does not fit: in a property access and in a condition.

```ts
interface User { id: number; name: string }
declare function getUser(id: number): Promise<User>;
declare function isAdmin(id: number): Promise<boolean>;

async function main() {
  const user = getUser(1);
  console.log(user.name);
  if (isAdmin(1)) {
    console.log("admin");
  }
}
```

```text
snippet.ts(7,20): error TS2339: Property 'name' does not exist on type 'Promise<User>'.
snippet.ts(8,7): error TS2801: This condition will always return true since this 'Promise<boolean>' is always defined.
```

The `TS2801` error is a deliberate warning: a promise is always truthy, so `if (isAdmin(1))` runs whatever the result. Elsewhere (for example a call without `await` as a separate statement) there is no error: see [floating promises](advanced.en.md#floating-promises).

## Creating a promise: new Promise

```ts
function delay<T>(ms: number, value: T): Promise<T> {
  return new Promise<T>((resolve) => setTimeout(() => resolve(value), ms));
}

console.log(await delay(5, "ok"));

const lost = new Promise((resolve) => resolve(1));   // without <T> it is Promise<unknown>
const n: number = await lost;
```

```text
snippet.ts(8,7): error TS2322: Type 'unknown' is not assignable to type 'number'.
```

`new Promise` has a type parameter. Without it inference gives `Promise<unknown>`, and the result cannot be used as a `number`. Write `new Promise<T>(...)`.

## Errors in catch

```ts
async function fail(): Promise<never> {
  throw new Error("boom");
}

try {
  await fail();
} catch (e) {                     // strict: e is unknown, not any
  if (e instanceof Error) console.log("Error:", e.message);
  else console.log("not an Error:", e);
}

try {
  await fail();
} catch (e) {
  console.log(e.message);
}
```

```text
snippet.ts(15,15): error TS18046: 'e' is of type 'unknown'.
```

In `strict` mode (the `useUnknownInCatchVariables` option) the variable in `catch` has type `unknown`: anything can be thrown, not only an `Error`. Narrow the type with a check:

```ts
async function fail(): Promise<never> {
  throw new Error("boom");
}

try {
  await fail();
} catch (e) {
  if (e instanceof Error) console.log("Error:", e.message);
  else console.log("not an Error:", e);
}
```

```text
Error: boom
```

More about checks at boundaries is in [13 · Errors and data validation](../13-errors-and-validation/overview.en.md).

## Several promises: Promise.all

```ts
const a = Promise.resolve(1);
const b = Promise.resolve("two");

const [n, s] = await Promise.all([a, b]);
const first: never = n;        // reveal the inferred types
const second: never = s;
const list = await Promise.all([a, a, a]);
const l: never = list;
```

```text
snippet.ts(5,7): error TS2322: Type 'number' is not assignable to type 'never'.
snippet.ts(6,7): error TS2322: Type 'string' is not assignable to type 'never'.
snippet.ts(8,7): error TS2322: Type '[number, number, number]' is not assignable to type 'never'.
```

`Promise.all` takes an array tuple and returns a tuple of results: the per-position types are kept, and non-promise values (`true`) are allowed too:

```ts
const wait = <T,>(ms: number, v: T) => new Promise<T>((r) => setTimeout(r, ms, v));
const [n, s, flag] = await Promise.all([wait(5, 1), wait(1, "two"), true]);
console.log(n + 1, s.toUpperCase(), flag);
```

```text
2 TWO true
```

## Common beginner mistakes

- Annotating an `async` function with `T` instead of `Promise<T>`.
- Using `new Promise(...)` without `<T>` and getting `unknown`.
- Assuming `forEach(async ...)` waits for its callbacks: the type system does not check this (see [advanced theory](advanced.en.md#floating-promises)).
- Writing `catch (e)` and immediately `e.message`.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [06 · Generics](../06-generics/overview.en.md), [05 · Unions and narrowing](../05-unions-and-narrowing/overview.en.md)
- [JavaScript: promises and async/await](../../../javascript/modules/12-promises-and-async-await/basics.en.md)

## Sources

- [TypeScript Handbook: Everyday Types](https://www.typescriptlang.org/docs/handbook/2/everyday-types.html)
- [TypeScript: TSConfig, useUnknownInCatchVariables](https://www.typescriptlang.org/tsconfig/#useUnknownInCatchVariables)
- [TypeScript 4.5: the Awaited type](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-5.html#the-awaited-type-and-promise-improvements)
