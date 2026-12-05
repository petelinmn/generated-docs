---
title: "Types for asynchronous code: advanced"
lang: en
track: typescript
kind: module
doc: advanced
slug: 12-async-types
part: 2
tags: [typescript,async-await,promise,awaited,async-iterator,async-generator]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Types for asynchronous code: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [basic theory](basics.en.md). Checked with TypeScript 7.0.2 and Node.js 24.15.

## Combinator types

`Promise.race` returns the union of the result types, and so does `Promise.any`; for `any` the first rejection does not matter:

```ts
const slow = new Promise<string>((r) => setTimeout(r, 20, "slow"));
const fast = new Promise<number>((r) => setTimeout(r, 1, 7));

const winner = await Promise.race([slow, fast]);
const w: never = winner;
```

```text
snippet.ts(5,7): error TS2322: Type 'string | number' is not assignable to type 'never'.
  Type 'string' is not assignable to type 'never'.
```

```ts
const slow = new Promise<string>((r) => setTimeout(r, 20, "slow"));
const fast = new Promise<number>((r) => setTimeout(r, 1, 7));
const bad = () => Promise.reject(new Error("x"));

console.log(await Promise.race([slow, fast]));
console.log(await Promise.any([bad(), slow]));
try {
  await Promise.any([bad()]);
} catch (e) {
  console.log(e instanceof AggregateError, (e as AggregateError).errors.length);
}
```

```text
7
slow
true 1
```

When everything fails, `Promise.any` throws an `AggregateError` with an `errors` array.

## allSettled and narrowing

`Promise.allSettled` returns `PromiseSettledResult<T>`, a union with a shared `status` field. It is a discriminated union and narrows when you check `status`:

```ts
const results = await Promise.allSettled([
  Promise.resolve(1),
  Promise.reject(new Error("no")),
  Promise.resolve(3),
]);

for (const r of results) {
  if (r.status === "fulfilled") console.log("ok", r.value);   // narrowed to PromiseFulfilledResult<number>
  else console.log("fail", (r.reason as Error).message);       // narrowed to PromiseRejectedResult
}
```

```text
ok 1
fail no
ok 3
```

In a rejected result `reason` has type `any`: narrow it yourself.

## Generic asynchronous functions

The type parameter flows through `Promise<T>`: the function keeps the result type of whatever it is given.

```ts
async function retry<T>(fn: () => Promise<T>, times: number): Promise<T> {
  let lastError: unknown;
  for (let i = 0; i < times; i++) {
    try {
      return await fn();            // await keeps the error inside this try/catch
    } catch (e) {
      lastError = e;
    }
  }
  throw lastError;
}

let calls = 0;
const value = await retry(async () => {
  calls++;
  if (calls < 3) throw new Error("flaky");
  return { ok: true, calls };
}, 5);
console.log(value);
const v: never = value;
```

```text
snippet.ts(20,7): error TS2322: Type '{ ok: boolean; calls: number; }' is not assignable to type 'never'.
```

```ts
async function retry<T>(fn: () => Promise<T>, times: number): Promise<T> {
  let lastError: unknown;
  for (let i = 0; i < times; i++) {
    try {
      return await fn();            // await keeps the error inside this try/catch
    } catch (e) {
      lastError = e;
    }
  }
  throw lastError;
}

let calls = 0;
const value = await retry(async () => {
  calls++;
  if (calls < 3) throw new Error("flaky");
  return { ok: true, calls };
}, 5);
console.log(value);
```

```text
{ ok: true, calls: 3 }
```

`return await fn()` inside `try` is needed so that the error lands in this function's `catch`; the type is the same either way.

## Awaited and inferring the result type

`Awaited<T>` is a recursive unwrapping. It is handy for describing "the result of any async function":

```ts
type A = Awaited<Promise<string>>;
type B = Awaited<Promise<Promise<number>>>;      // unwrapped recursively
type D = Awaited<{ then(onfulfilled: (v: bigint) => void): void }>;   // a thenable

const a: never = "" as unknown as A;
const b: never = 0 as unknown as B;
const d: never = 0n as unknown as D;
```

```text
snippet.ts(5,7): error TS2322: Type 'string' is not assignable to type 'never'.
snippet.ts(6,7): error TS2322: Type 'number' is not assignable to type 'never'.
snippet.ts(7,7): error TS2322: Type 'bigint' is not assignable to type 'never'.
```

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

`Awaited<ReturnType<typeof f>>` is the idiom for "the type of the value `f` yields after `await`". Utility types are covered in [09 · Utility types](../09-utility-types/overview.en.md).

## Floating promises

The compiler does not check that someone waits for or handles a promise:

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

The callback `async (n) => ...` returns `Promise<void>`, and `forEach` expects a callback returning `void`; that substitution is allowed, so `"after forEach"` prints before `n=1`. To find such mistakes use the linter rules `no-floating-promises` and `no-misused-promises` ([typescript-eslint](https://typescript-eslint.io/rules/no-floating-promises/)); see [21 · TypeScript in production](../21-typescript-in-production/overview.en.md).

## Asynchronous iterators and generators

The type `AsyncGenerator<T, TReturn, TNext>`: `T` is the yielded values, `TReturn` the result of `return`, `TNext` the type of the argument of `next()`.

```ts
async function* countTo(n: number): AsyncGenerator<number, string, undefined> {
  for (let i = 1; i <= n; i++) {
    await new Promise((r) => setTimeout(r, 1));
    yield i;
  }
  return "done";
}

for await (const i of countTo(3)) {
  console.log(i);                       // i: number
}

const it = countTo(1);
console.log(await it.next(), await it.next(), await it.next());
```

```text
1
2
3
{ value: 1, done: false } { value: 'done', done: true } { value: undefined, done: true }
```

The `AsyncIterable<T>` interface is implemented by the `[Symbol.asyncIterator]()` method:

```ts
class Ticker implements AsyncIterable<number> {
  constructor(private readonly limit: number) {}

  [Symbol.asyncIterator](): AsyncIterator<number> {
    let i = 0;
    const limit = this.limit;
    return {
      async next(): Promise<IteratorResult<number>> {
        return i < limit ? { value: i++, done: false } : { value: undefined, done: true };
      },
    };
  }
}

const seen: number[] = [];
for await (const t of new Ticker(3)) seen.push(t);
console.log(seen);
```

```text
[ 0, 1, 2 ]
```

`for...of` over an asynchronous iterator is an error (while `for await` accepts a plain iterable too):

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

## Promise.withResolvers, Promise.try and AbortSignal

`Promise.withResolvers<T>()` returns `{ promise, resolve, reject }`; `Promise.try(fn)` turns a synchronous exception into a rejected promise. Their types are available with the `lib` entries `es2024` and `es2025`/`esnext` respectively (the check used `"lib": ["esnext"]`).

```ts
const { promise, resolve, reject } = Promise.withResolvers<number>();
setTimeout(() => resolve(42), 1);
console.log(await promise);
const r: typeof reject = reject;
console.log(typeof r);
```

```text
42
function
```

```ts
const r = await Promise.try(() => JSON.parse('{"a":1}'));
console.log(r);
const rejected = Promise.try(() => { throw new Error("sync throw"); });
console.log(await rejected.catch((e: Error) => e.message));
```

```text
{ a: 1 }
sync throw
```

Cancellation is described by `AbortSignal` (a type from `lib`/`@types/node`); the reason is `signal.reason`, typed `any`:

```ts
async function fetchLike(signal: AbortSignal): Promise<string> {
  return new Promise((resolve, reject) => {
    const t = setTimeout(() => resolve("done"), 50);
    signal.addEventListener("abort", () => {
      clearTimeout(t);
      reject(signal.reason);
    }, { once: true });
  });
}

try {
  await fetchLike(AbortSignal.timeout(5));
} catch (e) {
  console.log(e instanceof DOMException, (e as DOMException).name);
}
```

```text
true TimeoutError
```

## Best practices

- Annotate the return type of public `async` functions explicitly: `Promise<User>` reads better than inference.
- Always give `<T>` to `new Promise`.
- Type errors as `unknown` and narrow; do not write `catch (e: any)`.
- Enable the linter for floating promises.
- Narrow the `allSettled` result by `status`; do not cast.

## Common mistakes

- `forEach(async ...)` instead of `for...of` with `await` or `Promise.all(items.map(...))`.
- Expecting `Promise.race` to cancel the losers: types cannot help here, you need an `AbortSignal`.
- Using `Promise<Promise<T>>`: nested promises do not exist, see [expert theory](expert.en.md#gotchas).

## Related materials

- [Basic theory](basics.en.md) · [Expert theory](expert.en.md)
- [09 · Utility types](../09-utility-types/overview.en.md), [10 · Conditional types and infer](../10-conditional-types/overview.en.md)
- [JavaScript: promises and async/await, advanced](../../../javascript/modules/12-promises-and-async-await/advanced.en.md)

## Sources

- [TypeScript: lib.es2015.promise.d.ts](https://github.com/microsoft/TypeScript/blob/main/src/lib/es2015.promise.d.ts)
- [TypeScript 4.5: Awaited](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-5.html#the-awaited-type-and-promise-improvements)
- [TypeScript 2.3: async iteration](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-2-3.html#generators-and-iteration-for-es5es3)
- [typescript-eslint: no-floating-promises](https://typescript-eslint.io/rules/no-floating-promises/)
