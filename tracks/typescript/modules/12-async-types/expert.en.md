---
title: "Types for asynchronous code: expert"
lang: en
track: typescript
kind: module
doc: expert
slug: 12-async-types
part: 2
tags: [typescript,async-await,promise,awaited,async-iterator,async-generator]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Types for asynchronous code: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on [basics](basics.en.md) and [advanced theory](advanced.en.md). Checked with TypeScript 7.0.2 and Node.js 24.15. Type definitions are quoted from the TypeScript 7.0.2 `lib`.

## Reference

| Type or construct | Purpose |
|---|---|
| `Promise<T>` | a value of type `T` in the future; the result of any `async` function |
| `PromiseLike<T>` | the minimal "thenable" interface with a `then` method |
| `Awaited<T>` | the result type of `await T`; recursively unwraps `Promise` and thenables |
| `PromiseSettledResult<T>` | `PromiseFulfilledResult<T> \| PromiseRejectedResult` with a `status` field |
| `PromiseConstructor` | the type of the global `Promise`: `all`, `race`, `allSettled`, `any`, `resolve`, `reject`, `withResolvers`, `try` |
| `PromiseWithResolvers<T>` | `{ promise, resolve, reject }` from `Promise.withResolvers` |
| `AsyncIterable<T>` / `AsyncIterator<T>` | the asynchronous iteration protocol (`Symbol.asyncIterator`, `next()`) |
| `AsyncIterableIterator<T>` | an iterator that is also iterable |
| `AsyncGenerator<T, TReturn, TNext>` | the result of `async function*` |
| `ReturnType<typeof f>` | `Promise<...>` for an async function; for the value use `Awaited<ReturnType<...>>` |
| `lib` option | `es2015.promise`, `es2018.asynciterable`, `es2018.asyncgenerator`, `es2020.promise` (allSettled), `es2021.promise` (any), `es2024.promise` (withResolvers), `es2025.promise` (try) |
| `target` option | output level: below `es2017`, `async`/`await` is downleveled to generators or state machines |
| `useUnknownInCatchVariables` | part of `strict`: `catch (e)` gives `unknown` |
| `strictNullChecks` | affects `Awaited<null \| undefined>` and `Promise<T \| undefined>` |

Signatures from `lib` (TypeScript 7.0.2):

| Method | Signature (abridged) |
|---|---|
| `Promise.all` | `all<T extends readonly unknown[] \| []>(values: T): Promise<{ -readonly [P in keyof T]: Awaited<T[P]> }>` |
| `Promise.race` / `Promise.any` | `Promise<Awaited<T[number]>>` |
| `Promise.allSettled` | `Promise<{ -readonly [P in keyof T]: PromiseSettledResult<Awaited<T[P]>> }>` |
| `Promise.try` | `try<T, U extends unknown[]>(callbackFn: (...args: U) => T \| PromiseLike<T>, ...args: U): Promise<Awaited<T>>` |
| `Promise.withResolvers` | `withResolvers<T>(): PromiseWithResolvers<T>` |

## Internals

**How the compiler types `await`.** The expression `await e` has type `Awaited<typeof e>`. The definition in `lib.es5.d.ts`:

```ts
type Awaited<T> = T extends null | undefined ? T :
    T extends object & { then(onfulfilled: infer F, ...args: infer _): any } ?
        F extends ((value: infer V, ...args: infer _) => any) ?
            Awaited<V> :
        never :
    T;
```

It is a conditional type with `infer`: it takes the first parameter of the `then` callback and unwraps it recursively. That is why `Awaited<Promise<Promise<number>>>` is `number`, and an object with a `then` method is unwrapped just like a real promise.

**Why `Promise.all` returns a tuple.** The parameter is declared `T extends readonly unknown[] | []`. The `| []` part is a hint to infer a tuple rather than an array; the result is the mapped type `{ -readonly [P in keyof T]: Awaited<T[P]> }`, which applies `Awaited` element by element and removes `readonly`. In 7.0.2 the overload for an arbitrary `Iterable` in `lib.es2015.promise.d.ts` is commented out: you cannot pass a `Set<Promise<number>>` directly, spread it first: `[...set]`.

**The type of an `async` function.** The compiler requires an annotated result to be the global `Promise<T>` (error `TS1064`). The inferred type is `Promise<` the union of the types of all `return`s `>`. Returning a promise does not create nesting: the type of the returned expression is unwrapped.

**Downleveling.** With `target` below `es2017` the compiler rewrites `async`/`await` into generators (for `es2015`/`es2016`) or state machines. With `target: es2023` and higher, `async` stays in the output as is. Types are erased and do not affect runtime.

**`for await`.** It needs `Symbol.asyncIterator` or a plain iterable (the elements are then unwrapped with `Awaited`). It is enabled by the `lib` entry `es2018.asynciterable`.

## Gotchas

### 1. A promise-returning callback fits a void callback

```ts
const log = async (m: string): Promise<void> => { console.log(m); };

[1, 2].forEach(async (n) => {          // compiles: a callback returning Promise fits a void callback
  await Promise.resolve();
  await log(`n=${n}`);
});
console.log("after forEach");
await new Promise((r) => setTimeout(r, 5));
```

```text
after forEach
n=1
n=2
```

The type `() => Promise<void>` is assignable to `() => void`: the return value is ignored. The compiler sees no error; `"after forEach"` prints before the callbacks finish.

### 2. A thenable can be awaited but is not a PromiseLike

```ts
const thenable = {
  then(onFulfilled: (value: number) => void) {
    onFulfilled(7);
  },
};

const n = await thenable;       // await accepts any thenable
console.log(n + 1);
console.log(Promise.resolve(thenable) instanceof Promise);
```

```text
8
true
```

```ts
const thenable = {
  then(onFulfilled: (value: number) => void) {
    onFulfilled(7);
  },
};
const p: PromiseLike<number> = thenable;   // await accepts it, but the type does not match PromiseLike
```

```text
snippet.ts(6,7): error TS2322: Type '{ then(onFulfilled: (value: number) => void): void; }' is not assignable to type 'PromiseLike<number>'.
  Types of property 'then' are incompatible.
    Type '(onFulfilled: (value: number) => void) => void' is not assignable to type '<TResult1 = number, TResult2 = never>(onfulfilled?: ((value: number) => TResult1 | PromiseLike<TResult1>) | null | undefined, onrejected?: ((reason: any) => TResult2 | PromiseLike<...>) | null | undefined) => PromiseLike<...>'.
      Types of parameters 'onFulfilled' and 'onfulfilled' are incompatible.
        Type '((value: number) => TResult1 | PromiseLike<TResult1>) | null | undefined' is not assignable to type '(value: number) => void'.
          Type 'undefined' is not assignable to type '(value: number) => void'.
```

`await` accepts any object with a `then` method, but the type `PromiseLike<T>` requires the full `then` signature (with `onrejected` and a `PromiseLike` result).

### 3. A nested promise does not exist

```ts
async function f(): Promise<number> {
  return Promise.resolve(1);       // returning a Promise<number> from async: still Promise<number>, not Promise<Promise<number>>
}
const p: Promise<Promise<number>> = f();
```

```text
snippet.ts(4,7): error TS2322: Type 'Promise<number>' is not assignable to type 'Promise<Promise<number>>'.
  Type 'number' is not assignable to type 'Promise<number>'.
```

The runtime does not create `Promise<Promise<number>>`: returning a promise from `async` "flattens" it. The type reflects that.

### 4. Awaiting a non-promise is not an error

```ts
const n = await 5;
console.log(n);
```

```text
5
```

`tsc` reports nothing about `await 5` (the editor shows only the suggestion 80007 "`await` has no effect"). The value is simply wrapped in a promise.

### 5. The result type is a union

```ts
async function load() {
  if (Math.random() > 2) return "text";
  return 42;
}
const p = load();
const x: never = p;

type Result = Awaited<ReturnType<typeof load>>;
const y: never = null as unknown as Result;
```

```text
snippet.ts(6,7): error TS2322: Type 'Promise<"text" | 42>' is not assignable to type 'never'.
snippet.ts(9,7): error TS2322: Type '"text" | 42' is not assignable to type 'never'.
  Type '"text"' is not assignable to type 'never'.
```

When branches return different types the result is `Promise<"text" | 42>`; the literals are kept (`"text"`, `42`) rather than widened, because this is the return value of a function with no annotation.

### 6. `Promise<never>` disappears from a union

```ts
const fail = (): Promise<never> => Promise.reject(new Error("x"));
const value: number = await Promise.race([fail(), Promise.resolve(1)]);
console.log(value);
const f = async () => { throw new Error("y"); };
const g: never = f;
```

```text
snippet.ts(5,7): error TS2322: Type '() => Promise<never>' is not assignable to type 'never'.
```

`Promise<never>` contributes nothing to the result of `race`: the type of `value` is `number`. The only error is on the last line (the `never` check for `f`).

### 7. new Promise without a type argument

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

### 8. for-of over an asynchronous iterator

```ts
const nums = [1, 2, 3];
for await (const n of nums) {
  console.log(n);            // allowed: for await also accepts a sync iterable
}
for (const n of (async function* () { yield 1; })()) {
  console.log(n);
}
```

```text
snippet.ts(5,17): error TS2488: Type 'AsyncGenerator<number, void, unknown>' must have a '[Symbol.iterator]()' method that returns an iterator.
```

### 9. catch and unknown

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

## Trade-offs and alternatives

- **Explicit annotations versus inference.** For public functions an explicit `Promise<T>` protects the contract; for local ones inference is enough.
- **`Promise.all` versus `allSettled`.** `all` fails fast at the first error; `allSettled` gives the full picture at the cost of manual narrowing.
- **A result as a value (`Result<T, E>`).** Instead of exceptions some code returns `{ ok: true, value } | { ok: false, error }`: errors become part of the type (see [13 · Errors and data validation](../13-errors-and-validation/overview.en.md)). The price is that signatures become "infected".
- **Libraries.** For cancellation and concurrency people use `AbortSignal`, `p-limit`, Effect; their types are their own.
- **A linter instead of the compiler.** Floating promises are caught only by `typescript-eslint`.

## Interview questions

<details><summary>1. What is the type of an `async` function's result?</summary>

`Promise<T>`, where `T` is the returned value's type; an annotation `: T` without `Promise` is error `TS1064`.

→ [basics](basics.en.md#async-functions-and-promise)

</details>

<details><summary>2. What does `Awaited<T>` do?</summary>

It recursively unwraps `Promise` and thenables and describes the type of the `await` result; `Awaited<Promise<Promise<number>>>` is `number`.

→ [internals](expert.en.md#internals)

</details>

<details><summary>3. Why does `Promise.all([a, b])` return a tuple rather than an array?</summary>

The parameter is declared `T extends readonly unknown[] | []`: the `| []` part makes inference produce a tuple; the result is a mapped type applying `Awaited` to every position.

→ [internals](expert.en.md#internals)

</details>

<details><summary>4. What is the type of `e` in `catch`?</summary>

`unknown` in `strict` mode (`useUnknownInCatchVariables`): narrow it first (`instanceof Error`), then use it.

→ [basics](basics.en.md#errors-in-catch)

</details>

<details><summary>5. What is the type of `new Promise(...)` without a type argument?</summary>

`Promise<unknown>`: you would have to cast the result; write `new Promise<T>(...)`.

→ [basics](basics.en.md#creating-a-promise-new-promise)

</details>

<details><summary>6. Why does `forEach(async ...)` compile even though it does not wait for the callbacks?</summary>

`() => Promise<void>` is assignable to `() => void`: the return value of a void callback is ignored. Only a linter (`no-misused-promises`) catches it.

→ [gotcha 1](expert.en.md#1-a-promise-returning-callback-fits-a-void-callback)

</details>

<details><summary>7. How do you narrow the result of `Promise.allSettled`?</summary>

By checking the `status` field: `"fulfilled"` gives `PromiseFulfilledResult<T>` with `value`, `"rejected"` gives `PromiseRejectedResult` with `reason`.

→ [advanced theory](advanced.en.md#allsettled-and-narrowing)

</details>

<details><summary>8. How does `Promise<void>` differ from `void` in a callback position?</summary>

`Promise<void>` is a real promise that can be awaited; `void` in a callback type means "the result is not used", so a function with any result can be assigned to it.

→ [gotcha 1](expert.en.md#1-a-promise-returning-callback-fits-a-void-callback)

</details>

<details><summary>9. Can a thenable be assigned to `PromiseLike<T>`?</summary>

Not always: `await` accepts an object with `then(onFulfilled)`, but `PromiseLike<T>` requires the full `then` signature with optional `onfulfilled`/`onrejected` and a `PromiseLike` result.

→ [gotcha 2](expert.en.md#2-a-thenable-can-be-awaited-but-is-not-a-promiselike)

</details>

<details><summary>10. What do the three parameters of `AsyncGenerator<T, TReturn, TNext>` mean?</summary>

`T` is the values produced by `yield`, `TReturn` the value of `return` (the `value` field when `done: true`), `TNext` the type of the argument of `next()`.

→ [advanced theory](advanced.en.md#asynchronous-iterators-and-generators)

</details>

<details><summary>11. How do you get the type of the value an async function returns?</summary>

`Awaited<ReturnType<typeof f>>`: `ReturnType` gives `Promise<...>`, `Awaited` removes the wrapper.

→ [advanced theory](advanced.en.md#awaited-and-inferring-the-result-type)

</details>

<details><summary>12. Why is `Promise<Promise<number>>` practically never seen?</summary>

Returning a promise from `async` or `then` "flattens" the result: the type of the returned expression is unwrapped, and `Promise<number>` is not assignable to `Promise<Promise<number>>`.

→ [gotcha 3](expert.en.md#3-a-nested-promise-does-not-exist)

</details>

<details><summary>13. How can a forgotten `await` be caught at the type level?</summary>

Partly: errors `TS2339` (property of a `Promise`) and `TS2801` (condition always true). Everything else needs a linter (`no-floating-promises`).

→ [basics](basics.en.md#a-forgotten-await)

</details>

<details><summary>14. Can `for...of` be used over an async generator?</summary>

No, `TS2488`: you need `for await...of`. The reverse is allowed: `for await` accepts a synchronous iterable too.

→ [advanced theory](advanced.en.md#asynchronous-iterators-and-generators)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [10 · Conditional types and infer](../10-conditional-types/overview.en.md) (how `Awaited` works)
- [JavaScript: promises and async/await](../../../javascript/modules/12-promises-and-async-await/expert.en.md)
- Analogues: [Python: asyncio](../../../python/modules/14-asyncio/expert.en.md), [C#: async/await](../../../csharp/modules/10-async-await/expert.en.md)

## Sources

- [TypeScript Handbook: Generics](https://www.typescriptlang.org/docs/handbook/2/generics.html)
- [TypeScript 4.5: Awaited](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-5.html#the-awaited-type-and-promise-improvements)
- [TypeScript: lib.es5.d.ts](https://github.com/microsoft/TypeScript/blob/main/src/lib/es5.d.ts)
- [TypeScript: lib.es2015.promise.d.ts](https://github.com/microsoft/TypeScript/blob/main/src/lib/es2015.promise.d.ts)
- [TSConfig: lib](https://www.typescriptlang.org/tsconfig/#lib)
