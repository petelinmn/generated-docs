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
updated: 2026-12-24
---

# Types for asynchronous code: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [06 · Generics](../06-generics/overview.en.md), [JavaScript: promises and async/await](../../../javascript/modules/12-promises-and-async-await/basics.en.md) · All examples were checked with TypeScript 7.0.2 (`strict`, `module: nodenext`) and Node.js 24.15, run through `tsx`.

A trick used below: the assignment `const x: never = value` deliberately fails, and the compiler's message shows the inferred type of the value.

## What this module is about

Almost any real code waits for something from outside: a database, the network, a file. In JavaScript such waiting is represented by a promise — an object "the result will come later". The module shows how to type such values: `Promise<T>`, `async` functions, `await`, parallel requests and errors in `catch`. The running example is order checkout: loading an order, a product and stock. The promises themselves and `async`/`await` are explained in [JavaScript module 12](../../../javascript/modules/12-promises-and-async-await/basics.en.md); here types are added — generics ([module 06](../06-generics/basics.en.md)) and narrowing of `unknown` in `catch` ([module 05](../05-unions-and-narrowing/basics.en.md)).

By the end of the module the reader can:

- annotate `async` functions with `Promise<T>` and read type inference;
- create a promise through `new Promise<T>` and write a typed `delay`;
- handle an error in `catch` with the type `unknown`;
- run requests in parallel through `Promise.all` and `Promise.allSettled` keeping the types;
- know which errors with `await` the compiler finds and which it does not.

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

## An analogy: a ticket in a queue

A promise is a ticket in a queue: not the result itself but a promise to deliver it. `Promise<Product>` is "a ticket for a product"; to get the product you must wait for the call (`await`). You cannot ask a ticket for the product name — the compiler stops such an attempt (`Property 'name' does not exist on type 'Promise<User>'`). `Promise.all` is taking several tickets and waiting until all are called; `catch` is a complaints window where anything can arrive, not only the official `Error` form.

```mermaid
sequenceDiagram
    participant C as checkout
    participant O as loadOrder
    participant P as loadProduct
    participant S as loadStock
    C->>O: await loadOrder(1)
    O-->>C: Order
    par in parallel
        C->>P: loadProduct(productId)
        C->>S: loadStock(productId)
    end
    P-->>C: Product
    S-->>C: number
    C-->>C: Promise.all returns [Product, number]
```

## A scenario: order checkout

Three asynchronous functions imitate external calls through a typed `delay<T>`. `checkout` first waits for the order and then requests the product and stock in parallel; the result of `Promise.all` is a tuple `[Product, number]`. `main` checks success, an error (`catch` with `unknown`) and `Promise.allSettled`. The file `checkout.ts` passes `tsc --strict` and runs directly:

```ts
interface Order {
  id: number;
  productId: number;
  qty: number;
}
interface Product {
  id: number;
  title: string;
  priceCents: number;
}

function delay<T>(ms: number, value: T): Promise<T> {
  return new Promise<T>((resolve) => setTimeout(() => resolve(value), ms));
}

async function loadOrder(id: number): Promise<Order> {
  if (id > 100) throw new Error(`order ${id} not found`);
  return delay(20, { id, productId: 7, qty: 3 });
}

async function loadProduct(id: number): Promise<Product> {
  return delay(10, { id, title: "Mug", priceCents: 1200 });
}

async function loadStock(productId: number): Promise<number> {
  return delay(5, productId === 7 ? 4 : 0);
}

async function checkout(orderId: number): Promise<string> {
  const order = await loadOrder(orderId);
  const [product, stock] = await Promise.all([loadProduct(order.productId), loadStock(order.productId)]);
  if (stock < order.qty) return `only ${stock} of ${product.title} left`;
  return `${product.title} x${order.qty} = ${(product.priceCents * order.qty) / 100}`;
}

async function main(): Promise<void> {
  console.log(await checkout(1));

  try {
    await checkout(500);
  } catch (e) {
    console.log(e instanceof Error ? `error: ${e.message}` : `unknown error: ${String(e)}`);
  }

  const results = await Promise.allSettled([checkout(1), checkout(500)]);
  for (const r of results) {
    console.log(r.status === "fulfilled" ? `ok: ${r.value}` : `failed: ${(r.reason as Error).message}`);
  }

  const started = Date.now();
  await Promise.all([delay(50, "a"), delay(50, "b")]);
  console.log("parallel took about 50 ms:", Date.now() - started < 90);
}

await main();
```

```text
Mug x3 = 36
error: order 500 not found
ok: Mug x3 = 36
failed: order 500 not found
parallel took about 50 ms: true
```

### Walkthrough

- `async function loadOrder(...): Promise<Order>` returns an ordinary `Order` inside (more exactly the result of `delay`) and outside it is a `Promise<Order>`. The annotation `Order` instead of `Promise<Order>` would give `TS1064`. The expression `await loadOrder(orderId)` unwraps the promise so `order.productId` is checked as a number.
- `Promise.all([loadProduct(...), loadStock(...)])` returns a tuple: the destructuring `[product, stock]` gives `Product` and `number` and the positions are not confused. Both requests start at once: the last output line `parallel took about 50 ms: true` confirms that two waits of 50 ms took about 50 ms and not 100.
- `checkout(500)` throws an `Error` and in `catch (e)` the variable `e` has the type `unknown` (`strict` mode, the option `useUnknownInCatchVariables`): any value can be thrown. So `e instanceof Error` is used; accessing `e.message` without a check does not compile (`TS18046`). The output `error: order 500 not found` is obtained through the checked branch.
- `Promise.allSettled` returns for each promise a `PromiseSettledResult`: an object of either `{ status: "fulfilled", value }` or `{ status: "rejected", reason }`. The check `r.status === "fulfilled"` narrows the type (a discriminated union, [module 05](../05-unions-and-narrowing/basics.en.md)) so `r.value` is available only in the right branch. `reason` has the type `any` which is why the explicit `as Error` cast is needed. The output lines `ok: ...` and `failed: ...` show that one failure did not cancel the other result — unlike `Promise.all` which rejects on the first error.
- The typed `delay<T>(ms, value: T): Promise<T>` creates a promise through `new Promise<T>(...)`. Without `<T>` inference would give `Promise<unknown>` and the result could not be used as an `Order` (checked in "Try it yourself").

## When to use what

| Situation | What to write | Note |
|---|---|---|
| a function with waiting | `async f(): Promise<T>` | inside — a value `T` |
| waiting for a result | `await p` | `Promise<T>` → `T` |
| create a promise | `new Promise<T>(...)` | without `<T>` — `unknown` |
| independent requests | `Promise.all([...])` | a tuple of types; rejects on the first error |
| all outcomes are needed | `Promise.allSettled([...])` | `fulfilled` / `rejected` |
| the first answer | `Promise.race([...])` | |
| an error | `catch (e)` + `instanceof` | `e` is `unknown` |
| a function result without `await` | `Awaited<ReturnType<F>>` | |

Comparison: in C# the analogue is `Task<T>` and `async`/`await` ([C#: async/await](../../../csharp/overview.en.md)), in Python coroutines and `asyncio` ([Python: asyncio](../../../python/modules/14-asyncio/basics.en.md)). The main difference of TypeScript: the compiler does not force waiting for a promise. If `loadOrder(1);` is called and `await` is not put there is no error — the promise is "lost" together with a possible error. So in projects the linter rule `no-floating-promises` is turned on ([module 21](../21-typescript-in-production/overview.en.md)).

## Try it yourself

1. Write `const name = getName(); console.log(name.toUpperCase());` without `await` where `getName(): Promise<string>`. What does `tsc` say?
2. Call `getName();` as a separate statement without `await` and also `[1, 2].forEach(async (n) => { await getName(); })`. Will there be errors?
3. Create `new Promise((resolve) => resolve(1))` and assign its `await` to a variable of type `number`.

<details>
<summary>Answers</summary>

1. `error TS2339: Property 'toUpperCase' does not exist on type 'Promise<string>'.` And the condition `if (getName())` gives `TS2801: This condition will always return true`.
2. No, `tsc` is silent: a lost promise and an `async` callback in `forEach` pass the check. At run time: `forEach` does not wait for callbacks and an error inside them becomes an unhandled rejection. Such cases are caught by a linter.
3. `error TS2322: Type 'unknown' is not assignable to type 'number'`: without `<number>` the promise type is `Promise<unknown>`. The fix is `new Promise<number>(...)`.

</details>

## Common beginner mistakes

- Annotating an `async` function with `T` instead of `Promise<T>`.
- Using `new Promise(...)` without `<T>` and getting `unknown`.
- Assuming `forEach(async ...)` waits for its callbacks: the type system does not check this (see [advanced theory](advanced.en.md#floating-promises)).
- Writing `catch (e)` and immediately `e.message`.

## Summary

- An `async` function returns `Promise<T>`; `await` turns `Promise<T>` into `T`.
- A promise is created as `new Promise<T>(...)`: without the type parameter `unknown` results.
- `catch (e)` gives `unknown`: the error is narrowed through `instanceof`.
- `Promise.all` keeps the types of positions in a tuple, `allSettled` returns discriminated results.
- The compiler does not require `await`: lost promises are caught by a linter.

**Next:** the `unknown` type in `catch` is a special case of a general problem: the compiler cannot check data from outside (a network response, JSON, user input). How to check it at run time and link it with types is in the module [Errors and validation](../13-errors-and-validation/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [06 · Generics](../06-generics/overview.en.md), [05 · Unions and narrowing](../05-unions-and-narrowing/overview.en.md)
- [JavaScript: promises and async/await](../../../javascript/modules/12-promises-and-async-await/basics.en.md)

## Sources

- [TypeScript Handbook: Everyday Types](https://www.typescriptlang.org/docs/handbook/2/everyday-types.html)
- [TypeScript: TSConfig, useUnknownInCatchVariables](https://www.typescriptlang.org/tsconfig/#useUnknownInCatchVariables)
- [TypeScript 4.5: the Awaited type](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-5.html#the-awaited-type-and-promise-improvements)
