---
title: "Promises and async/await: basics"
lang: en
track: javascript
kind: module
doc: basics
slug: 12-promises-and-async-await
part: 2
tags: [promise, then, catch, finally, async-await, error-handling, thenable]
versions: "ECMAScript 2025+, Node.js 24.15 LTS"
status: draft
updated: 2026-12-24
---

# Promises and async/await: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [04 · Functions](../04-functions/overview.en.md), [11 · Iterators and generators](../11-iterators-and-generators/overview.en.md) · **Time:** ~3 h

All examples were run on Node.js 24.15; the files sit next to a `package.json` (`{"type": "module"}`). The examples use a helper:

```js
const sleep = (ms, v) => new Promise(r => setTimeout(r, ms, v));
```

## What this module is about

A network request, reading a file and a database query take time, and a program must not stand and wait. The module explains promises — objects representing a result that will appear later — and the `async`/`await` syntax that lets such code be written like ordinary sequential code. Callbacks from [module 04](../04-functions/basics.en.md) are the old way to get a result later; generators from [module 11](../11-iterators-and-generators/basics.en.md) already know how to pause a function and `await` works in a similar way.

By the end of the module the reader can:

- explain the states of a promise (pending, fulfilled, rejected) and `then`/`catch`/`finally` chains;
- write `async` functions and handle errors through `try/catch`;
- choose between sequential and parallel execution, `Promise.all`, `allSettled`, `race`, `any`;
- state the output order of synchronous code, microtasks and timers.

## Why it matters

Reading a file, a network request, a timer run "in the background", and the result arrives later. A promise is one way to describe such a result and combine several operations without nesting callbacks inside each other.

## Promise states

A promise is in one of three states: pending, fulfilled, rejected. The transition happens once:

```js
const p = new Promise((res, rej) => { console.log('executor sync'); res(1); res(2); rej(new Error('x')); });
console.log(p);
p.then(v => console.log('then', v));
console.log('after then registered');
```

```text
executor sync
Promise { 1 }
after then registered
then 1
```

- The executor function runs **synchronously**, right at creation.
- The repeated `res(2)` and `rej(...)` are ignored: the first value is `1`.
- The `then` handler is called **after** the synchronous code (`after then registered` is printed before `then 1`), even if the promise is already fulfilled.
- An exception in the executor turns into a rejection: `new Promise(() => { throw new Error('executor throws') }).catch(...)` catches it.

## then, catch, finally

```js
Promise.resolve(1)
  .then(v => v + 1)
  .then(v => { throw new Error('boom ' + v) })
  .then(() => console.log('skipped'))
  .catch(e => { console.log('caught', e.message); return 'rec' })
  .then(v => console.log('after catch', v))
  .finally(() => console.log('finally'));
```

```text
caught boom 2
after catch rec
finally
```

- `then` returns a **new** promise: the value the handler returns becomes its result.
- An exception in a handler rejects the next promise; the chain skips a `then` without an error handler (`skipped` is not printed) up to the nearest `catch`.
- After `catch` the chain continues: `catch` returned `'rec'`, and the next `then` received it.
- `finally` runs in any case and receives no value; it does not change the chain's result.

If a handler returns a promise, the chain waits for it (the result is "flattened"):

```js
Promise.resolve().then(() => Promise.resolve('flat')).then(v => console.log(v));
```

```text
flat
```

## async and await

An `async function` always returns a promise. Inside, `await` pauses the function until the promise settles and returns its value (or throws the error):

```js
async function f() { return 1 }
console.log(f() instanceof Promise, Object.prototype.toString.call(f));
async function bad() { throw new Error('async boom') }
async function useTry() { try { await bad() } catch (e) { return 'handled ' + e.message } finally { console.log('fin') } }
useTry().then(console.log);
```

```text
true [object AsyncFunction]
fin
handled async boom
```

- The `return` value is wrapped in a promise; a `throw` inside is a rejected promise.
- Errors are caught with an ordinary `try/catch/finally`.
- `await` can be applied to any value: a non-promise is returned as is, and a thenable (an object with a `then` method) is awaited (`await 5` → `5`).
- `await` is allowed only inside an `async` function or at the top level of an ES module ([module 09](../09-modules/basics.en.md#top-level-await)).

## Sequential and simultaneous

Two `await`s in a row run **one after another**; you can run operations simultaneously by starting both before the first `await`:

```js
const t = async (ms, tag) => { await sleep(ms); return tag };
let t0 = Date.now(); await t(30, 'a'); await t(30, 'b'); const seq = Date.now() - t0;
t0 = Date.now(); await Promise.all([t(30, 'a'), t(30, 'b')]); const par = Date.now() - t0;
console.log('seq>=55', seq >= 55, 'par<55', par < 55);
```

```text
seq>=55 true par<55 true
```

Sequential takes about 60 ms, simultaneous about 30 ms (the bounds in the output are loose; the exact time depends on the machine). More in the [advanced theory](advanced.en.md#sequential-and-parallel).

## An analogy: a ticket in a queue

A promise is a ticket from an electronic queue: the service has not been rendered yet but you hold a ticket by which it will be received later. The ticket can "fire" (fulfilled) or "fail" (rejected), and for each of the two events instructions can be left in advance (`then`, `catch`). `await` is "I will wait at the window of this ticket while all other business goes on". While you wait for one ticket others can already be served: that is why three requests should be taken at the same time rather than in turn.

```mermaid
gantt
    dateFormat X
    axisFormat %L
    section sequential
    cart     :0, 100
    user     :100, 200
    shipping :200, 300
    section parallel
    cart     :0, 100
    user     :0, 100
    shipping :0, 100
```

## A scenario: loading a checkout page

The page needs a cart, a user and a shipping method; each request takes about 100 ms (simulated through `setTimeout`). The file `checkout.js` loads them sequentially and in parallel, shows behaviour on an error, `race` and `any`, output order and typical traps. The time is rounded to 50 ms so that the output does not depend on random fluctuations:

```js
// Promises and async/await: loading data for a checkout page.
const sleep = (ms, value, fail) => new Promise((resolve, reject) =>
  setTimeout(() => (fail ? reject(new Error(fail)) : resolve(value)), ms));

const t0 = Date.now();
const since = () => `${Math.round((Date.now() - t0) / 50) * 50}ms`;

const getCart = () => sleep(100, { id: 1, items: 2 });
const getUser = () => sleep(100, { name: 'Ann' });
const getShipping = () => sleep(100, { method: 'courier' });

// sequential: three awaits one after another
const a = await getCart(); const b = await getUser(); const c = await getShipping();
console.log('sequential:', since(), [a.items, b.name, c.method]);

// parallel: start all, then wait together
const t1 = Date.now();
const [cart, user, ship] = await Promise.all([getCart(), getUser(), getShipping()]);
console.log('parallel:  ', `${Math.round((Date.now() - t1) / 50) * 50}ms`, [cart.items, user.name, ship.method]);

// a failure: Promise.all rejects at once; allSettled reports every result
const calls = [getCart(), sleep(50, null, 'payment service down'), getUser()];
try { await Promise.all(calls); } catch (e) { console.log('all rejected:', e.message); }
const settled = await Promise.allSettled([getCart(), sleep(50, null, 'payment service down')]);
console.log(settled.map((r) => r.status), settled[1].reason.message);

// race and any
console.log(await Promise.race([sleep(100, 'slow'), sleep(50, 'fast')]), await Promise.any([sleep(50, null, 'x'), sleep(100, 'backup')]));
try { await Promise.any([sleep(10, null, 'a'), sleep(10, null, 'b')]); } catch (e) { console.log(e.constructor.name, e.errors.map((x) => x.message)); }

// errors: a forgotten await and the order of logs
async function risky() { throw new Error('boom'); }
const p = risky();            // not awaited: the error is still a pending rejection
await p.catch((e) => console.log('caught later:', e.message));
console.log('1 sync');
setTimeout(() => console.log('4 timer'), 0);
Promise.resolve().then(() => console.log('3 microtask'));
(async () => { console.log('2 sync part of async fn'); await null; console.log('3b after await'); })();
await sleep(20);

// timeout pattern
const withTimeout = (promise, ms) => Promise.race([promise, new Promise((_, rej) => setTimeout(() => rej(new Error(`timeout after ${ms}ms`)), ms))]);
try { await withTimeout(sleep(200, 'late'), 50); } catch (e) { console.log(e.message); }

// async functions always return promises; await in a forEach does not wait
console.log(risky.constructor.name, (async () => 1)() instanceof Promise);
const out = [];
[1, 2, 3].forEach(async (n) => { await sleep(10); out.push(n); });
console.log('after forEach:', out.length);
await sleep(50);
console.log('later:', out);
```

```text
sequential: 300ms [ 2, 'Ann', 'courier' ]
parallel:   100ms [ 2, 'Ann', 'courier' ]
all rejected: payment service down
[ 'fulfilled', 'rejected' ] payment service down
fast backup
AggregateError [ 'a', 'b' ]
caught later: boom
1 sync
2 sync part of async fn
3 microtask
3b after await
4 timer
timeout after 50ms
AsyncFunction true
after forEach: 0
later: [ 1, 2, 3 ]
```

### Walkthrough

- Sequential `await`s took `300ms`: each next request starts only after the previous reply. `Promise.all([...])` starts three requests at once and waits for them together: `100ms`. If requests are independent the parallel variant is always chosen; the sequential one is needed when a request depends on the result of the previous.
- `Promise.all` rejects on the first error (`payment service down`), the results of the others are lost while the requests themselves keep running. `Promise.allSettled` waits for all and returns the status of each (`fulfilled`/`rejected`) — it suits independent optional data. `Promise.race` returns the fastest result (`fast`), `Promise.any` the first successful one (`backup`), and if none succeeded it throws `AggregateError` with the list of errors in `errors`.
- An `async` function always returns a promise: `risky()` without `await` does not throw immediately but returns a rejected promise. If no `catch` is attached, Node.js terminates the process with an unhandled rejection error. So every promise is either awaited through `await` or gets `.catch`.
- Output order: first synchronous code (`1 sync`, `2 sync part of async fn` — the part of an `async` function before the first `await` runs synchronously), then microtasks (`3 microtask`, `3b after await` — `then` callbacks and continuations after `await`) and only then timers (`4 timer`, even with a delay of 0). More about the queues is in [module 13](../13-event-loop-and-concurrency/basics.en.md).
- A timeout is built through `Promise.race` with a promise that rejects after `ms`: the result is the error `timeout after 50ms`. The slow request itself is not cancelled (cancellation needs `AbortController`, [module 13](../13-event-loop-and-concurrency/basics.en.md)).
- The `forEach(async ...)` trap: `forEach` does not wait for the returned promises, so right after it `out.length` is `0` and the results appear later. For sequential waiting `for...of` with `await` is used, for parallel `await Promise.all(items.map(async ...))`.

## When to use what

| Task | Solution | Why |
|---|---|---|
| independent requests | `await Promise.all([...])` | the time of the longest |
| a request depends on the previous | sequential `await` | order |
| all results are needed, errors are tolerable | `Promise.allSettled` | the status of each |
| take the fastest answer | `Promise.race` | the first to finish |
| take the first successful | `Promise.any` | ignores failures |
| limit time | `race` with a timer or `AbortSignal.timeout` | no eternal waiting |
| processing an array | `for...of` with `await` or `Promise.all(map)` | not `forEach` |
| very many tasks | in batches with a limit | do not overload the service |

Comparison: `async`/`await` in JavaScript, C# (`Task`) and Python (`asyncio`) look similar ([Python: asyncio](../../../python/modules/14-asyncio/basics.en.md)), but a promise in JavaScript starts working at creation while a Python coroutine only when it is started or awaited. JavaScript has one thread, and parallelism here means waiting for several I/O operations at once, not computing on several cores (that needs worker threads, [module 13](../13-event-loop-and-concurrency/basics.en.md)).

## Try it yourself

1. What will `await Promise.all([])` and `await Promise.race([])` do?
2. Replace `Promise.all` with three separate `await`s without `Promise.all` but start the calls in advance: `const p1 = getCart(), p2 = getUser(); await p1; await p2;`. How long will it take?
3. What happens if `risky()` is called without `await` and without `.catch`?

<details>
<summary>Answers</summary>

1. `Promise.all([])` immediately fulfils with an empty array `[]` while `Promise.race([])` never settles: there is nothing to wait for, an eternal pending.
2. About 100 ms: a promise starts working at creation, so both requests go simultaneously while `await` only waits for them in turn.
3. The promise is rejected without a handler and Node.js terminates the process with an `unhandledRejection` error (exit code 1).

</details>

## Beginner mistakes

- ❌ Forgetting `await` and working with a promise as a value → ✅ `await` or `.then`.
- ❌ Leaving a promise without a `catch` → ✅ handle errors (otherwise the process terminates).
- ❌ Nested `then`s (a "pyramid") → ✅ a flat chain or `async`/`await`.
- ❌ Awaiting independent operations one by one → ✅ `Promise.all`.
- ❌ Thinking `finally` changes the result → ✅ it only performs an action.
- ❌ Expecting the code in `then` to run at once → ✅ it runs after the synchronous code.

## Summary

- A promise is a result that will appear later: pending, fulfilled or rejected.
- An `async` function always returns a promise; `await` pauses it without blocking the thread, errors are caught with `try/catch`.
- Independent operations are started together (`Promise.all`), not in turn; `allSettled`, `race`, `any` cover the other scenarios.
- Order: synchronous code, microtasks, timers.
- Every promise has to be awaited or handled; `forEach(async ...)` gives no waiting.

**Next:** in the scenario the order `sync → microtask → timer` had to be taken on trust. How the queues and the event loop work, how to cancel operations and compute on several cores is explained by [module 13](../13-event-loop-and-concurrency/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md) — combinators, a timeout, cancellation, a pool, retry
- Earlier: [11 · Iterators and generators](../11-iterators-and-generators/advanced.en.md#async-iterators-and-generators)

## Sources

- [MDN: Using promises](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Guide/Using_promises)
- [MDN: Promise](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Promise)
- [MDN: async function](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Statements/async_function)
- [MDN: await](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Operators/await)
