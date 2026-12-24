---
title: "The event loop and concurrency: basics"
lang: en
track: javascript
kind: module
doc: basics
slug: 13-event-loop-and-concurrency
part: 2
tags: [event-loop, call-stack, macrotask, microtask, set-timeout, set-immediate, next-tick, blocking]
versions: "ECMAScript 2025+, Node.js 24.15 LTS"
status: draft
updated: 2026-12-24
---

# The event loop and concurrency: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [12 · Promises and async/await](../12-promises-and-async-await/overview.en.md) · **Time:** ~2.5 h

All examples were run on Node.js 24.15; the files sit next to a `package.json` (`{"type": "module"}`) unless stated otherwise. The delays in the output are loose: the exact time depends on the machine.

## What this module is about

JavaScript runs code in one thread but manages to wait for hundreds of requests at once. This is managed by the event loop: it takes ready tasks from queues one by one. The module explains the order of the queues, why a heavy loop "freezes" a program and how to cancel operations and compute on several cores. Promises and `await` from [module 12](../12-promises-and-async-await/basics.en.md) are part of this mechanism: promise callbacks go to the microtask queue and timers to the macrotask queue.

By the end of the module the reader can:

- state the execution order of synchronous code, microtasks, timers and `setImmediate`;
- explain why a blocking loop delays timers and move heavy work into a worker thread;
- cancel waiting through `AbortController` and `AbortSignal.timeout`;
- limit the number of simultaneous tasks.

## Why it matters

To understand **when** code runs, why a server "hangs", and in what order timers and promises fire. Without this, asynchronous bugs look random.

## One thread

JavaScript runs code in one thread: there is a **call stack**, and until it is empty no other task starts. The runtime handles I/O, timers and network in the background and returns the result through **queues**, from which the **event loop** takes tasks when the stack is free.

## Macrotasks and microtasks

```js
console.log('1 sync');
setTimeout(() => console.log('4 timeout'), 0);
Promise.resolve().then(() => console.log('3 microtask'));
console.log('2 sync');
```

```text
1 sync
2 sync
3 microtask
4 timeout
```

- **Macrotasks:** timers, I/O, `setImmediate`. The loop takes them one at a time.
- **Microtasks:** `then`/`catch`/`finally` handlers, continuations after `await`, `queueMicrotask`. After every macrotask the microtask queue runs **to completion** before the next macrotask starts.
- So a promise always fires before a `0` timer.

More about promises is in [module 12](../12-promises-and-async-await/expert.en.md#internals).

## Timers

```js
setTimeout((a, b) => console.log('args', a, b), 100, 'x', 'y');
let n = 0; const iv = setInterval(() => { if (++n === 3) { clearInterval(iv); console.log('interval x3'); } }, 3);
const t = setTimeout(() => {}, 1000);
console.log(typeof t, typeof t.ref, t.hasRef());
t.unref(); console.log(t.hasRef()); clearTimeout(t);
```

```text
object function true
false
interval x3
args x y
```

- `setTimeout(fn, ms, ...args)` calls `fn` no earlier than `ms` milliseconds later; extra arguments are passed to `fn`.
- `setInterval` repeats the call; it is stopped with `clearInterval`.
- In Node.js a timer is an **object** (`typeof t` is `object`, not a number as in browsers) with the methods `ref()`, `unref()`, `hasRef()`. `unref()` allows the process to exit even if the timer has not fired.
- `ms` is a **minimum** delay: the actual firing depends on the load of the loop.

## Blocking the loop

Long synchronous code delays everything:

```js
const t0 = Date.now();
setTimeout(() => console.log('timer fired late:', Date.now() - t0 >= 80), 10);
while (Date.now() - t0 < 80);
console.log('blocked');
```

```text
blocked
timer fired late: true
```

The 10 ms timer fired only after the 80 ms blocking loop. On a server this means one heavy request slows all the others.

**How not to block:** split the work into chunks and give control back to the loop with `setImmediate`:

```js
function heavy(n) { let s = 0; for (let i = 0; i < n; i++) s += i; return s; }
let ticks = 0; const iv = setInterval(() => ticks++, 1);
let done = 0;
await new Promise(res => { function step() { heavy(2e6); if (++done < 20) setImmediate(step); else res(); } step(); });
clearInterval(iv); console.log('chunked: timer ran during work', ticks > 0);
```

```text
chunked: timer ran during work true
```

The same amount of work in one block would not let the timer fire even once (in the experiment — `blocking: timer ran during work false`). For heavy computations a [worker thread](advanced.en.md#worker-threads) is better.

## setImmediate and process.nextTick

- `setImmediate(fn)` — call `fn` on the next iteration of the loop, **after** the current I/O.
- `process.nextTick(fn)` — call `fn` **right after the current operation**, before promise microtasks (in CommonJS).

```js
// CommonJS (.cjs)
Promise.resolve().then(() => { console.log('p1'); process.nextTick(() => console.log('tick from p1')); }).then(() => console.log('p2'));
process.nextTick(() => { console.log('n1'); Promise.resolve().then(() => console.log('promise from n1')); });
console.log('sync end');
```

```text
sync end
n1
p1
promise from n1
p2
tick from p1
```

First the `nextTick` queue (`n1`), then the whole promise queue (`p1`, `promise from n1`, `p2`), and only then the `nextTick` queued from a promise (`tick from p1`). A recursive `nextTick` can "freeze" the loop, letting neither I/O nor timers in. In an ES module the order differs ([module 12](../12-promises-and-async-await/expert.en.md#internals)).

## An analogy: one waiter and a kitchen

There is one waiter but the restaurant does not stand still: he takes an order, passes it to the kitchen (I/O is done by the system) and goes straight to the next table. When a dish is ready it is put in the serving queue and the waiter picks it up as soon as he is free. If the waiter decides to cook a complex dessert at the table himself for an hour (a heavy loop), all other tables wait. A "cook on the side" is a worker thread: a separate worker with his own memory who cooks and sends a note.

```mermaid
flowchart TB
    S["synchronous code (call stack)"] --> M["microtasks: promise then, queueMicrotask"]
    M --> N["process.nextTick queue"]
    N --> T["timers: setTimeout / setInterval"]
    T --> I["I/O callbacks"]
    I --> C["setImmediate (check phase)"]
    C --> S2["next iteration"]
```

## A scenario: queue order, blocking and a worker

The file `loop.js` shows the order of the queues, a blocking loop that delays a timer, cancelling a wait, calculation in a worker thread (the file starts itself as a worker) and limiting the number of simultaneous tasks with two "workers". It runs as an ES module, Node.js 24:

```js
// Event loop: ordering, blocking, cancellation and worker threads.
import { Worker, isMainThread, parentPort, workerData } from 'node:worker_threads';
import { setTimeout as sleep } from 'node:timers/promises';

if (!isMainThread) {
  // worker side: CPU-heavy work off the main thread
  let sum = 0;
  for (let i = 0; i < workerData.n; i++) sum += i % 7;
  parentPort.postMessage(sum);
} else {
  // 1. order of queues
  setTimeout(() => console.log('setTimeout 0'), 0);
  setImmediate(() => console.log('setImmediate'));
  process.nextTick(() => console.log('nextTick'));
  Promise.resolve().then(() => console.log('promise microtask'));
  console.log('sync');
  queueMicrotask(() => console.log('queueMicrotask'));
  await sleep(30);

  // 2. a blocking loop delays a timer
  const t = Date.now();
  setTimeout(() => console.log('timer planned for 10ms fired after', Math.round((Date.now() - t) / 100) * 100, 'ms'), 10);
  while (Date.now() - t < 300) { /* busy wait: nothing else runs */ }
  await sleep(30);

  // 3. cancellation with AbortController
  const ac = new AbortController();
  const slow = sleep(1000, 'done', { signal: ac.signal });
  setTimeout(() => ac.abort(), 50);
  try { await slow; } catch (e) { console.log(e.name, e.code); }
  try { await sleep(1000, null, { signal: AbortSignal.timeout(100) }); } catch (e) { console.log(e.name, e.code); }

  // 4. a worker thread keeps the main loop responsive
  let ticks = 0;
  const timer = setInterval(() => ticks++, 10);
  const result = await new Promise((resolve, reject) => {
    const w = new Worker(new URL(import.meta.url), { workerData: { n: 3e8 } });
    w.once('message', resolve); w.once('error', reject);
  });
  clearInterval(timer);
  console.log('worker result:', result, '| main thread kept ticking:', ticks > 5);

  // 5. concurrency limit: 6 tasks, 2 at a time
  let running = 0, peak = 0;
  const task = async (i) => { running++; peak = Math.max(peak, running); await sleep(20); running--; return i; };
  const queue = [1, 2, 3, 4, 5, 6];
  const workers = Array.from({ length: 2 }, async () => { const done = []; while (queue.length) done.push(await task(queue.shift())); return done; });
  console.log((await Promise.all(workers)).flat().sort(), 'peak concurrency:', peak);
}
```

```text
sync
promise microtask
queueMicrotask
nextTick
setTimeout 0
setImmediate
timer planned for 10ms fired after 300 ms
AbortError ABORT_ERR
AbortError ABORT_ERR
worker result: 899999997 | main thread kept ticking: true
[ 1, 2, 3, 4, 5, 6 ] peak concurrency: 2
```

### Walkthrough

- First synchronous code (`sync`), then microtasks (`promise microtask`, `queueMicrotask`), then the `process.nextTick` queue, then timers and `setImmediate`. In an ES module the order "a microtask before `nextTick`" differs from an ordinary CommonJS script where `nextTick` runs first: the module's main code itself runs inside a microtask. The main rule: microtasks are fully drained before the next macrotask, and an endless chain of microtasks "freezes" timers.
- The timer for 10 ms fired after `300 ms`: the `while` loop occupied the only thread and the event loop could not take a task from the queue. The time in `setTimeout` is "not earlier than", not "exactly in". While code computes, neither requests nor timers nor user events are processed.
- `AbortController` cancels waiting: `ac.abort()` after 50 ms rejected `sleep(1000)` with an `AbortError` with the code `ABORT_ERR` long before a thousand milliseconds. `AbortSignal.timeout(ms)` creates a signal that fires by itself. The same signals are accepted by `fetch`, file reading and timers from `node:timers/promises`.
- The worker ran a loop of 300 million iterations and sent the result through `postMessage` while the main thread kept ticking (`ticks > 5`). A worker runs in a separate thread with its own memory: data is copied in messages (or shared through `SharedArrayBuffer`). Worker threads are justified for computation but not for waiting on I/O: one thread is enough for that.
- Six tasks were handled by two "workers" taking from a shared queue: `peak concurrency: 2`. This is how load on an external service is limited without creating hundreds of requests at once (`Promise.all` over six tasks would start all of them).

## How to notice blocking

Signs of a blocked loop: timers fire with a big delay, a server stops answering simple requests during one heavy one. Loop delay can be measured through `perf_hooks.monitorEventLoopDelay()`, and a profile shows which function occupies the thread ([module 19](../19-performance-and-memory/overview.en.md)).

## When to use what

| Task | Solution | Why |
|---|---|---|
| run after the current code | `queueMicrotask`, `Promise.then` | a microtask |
| run after I/O | `setImmediate` | the next phase of the loop |
| postpone for a time | `setTimeout` | "not earlier than" |
| a heavy computation | `worker_threads` | does not block the loop |
| waiting for network and disk | `async`/`await` | one thread copes |
| cancel an operation | `AbortController` | a single mechanism |
| limit parallelism | a queue with N workers | protects a service |
| several cores for a server | `cluster`, processes | separate processes ([module 16](../16-nodejs-files-streams-processes/basics.en.md)) |

Comparison: in C# and Java "parallelism" usually means threads with shared memory and locks, while in JavaScript the main thread is one and there are no races for variables inside it; the price is that the loop must not be blocked. Python `asyncio` is arranged the same way ([Python: asyncio](../../../python/modules/14-asyncio/basics.en.md)), while Go uses lightweight threads (goroutines) instead of one loop. The browser uses the same event loop, and Web Workers instead of `worker_threads`.

## Try it yourself

1. Replace `while (...)` with `await sleep(300)`. After how many milliseconds will the 10 ms timer fire?
2. Increase the number of workers from 2 to 3. What will `peak concurrency` be?
3. What happens to timers if a microtask keeps creating a new microtask?

<details>
<summary>Answers</summary>

1. In about 10 ms: `await` gives control to the event loop and the timer fires on time. Only synchronous code blocks.
2. `3`: the queue is shared by three consumers and three tasks run at once.
3. Timers will never get control: the microtask queue is drained completely and it never empties, so the program "hangs" without a blocking loop.

</details>

## Beginner mistakes

- ❌ Expecting `setTimeout(fn, 0)` to run at once → ✅ after synchronous code and microtasks.
- ❌ A long synchronous loop in a request handler → ✅ chunks or a worker thread.
- ❌ Relying on the exact time of `setTimeout` → ✅ treat the delay as a minimum.
- ❌ A recursive `process.nextTick` → ✅ `setImmediate`.
- ❌ Using a numeric timer id as in browsers → ✅ in Node.js it is an object.
- ❌ Forgetting `clearInterval` → ✅ the process will not exit.

## Summary

- JavaScript runs code in one thread; waiting for I/O is done by the system and the event loop returns results through queues.
- Order: synchronous code, microtasks, `nextTick`, timers and `setImmediate`; microtasks are drained completely.
- Heavy synchronous code blocks everything; it is moved to a worker thread.
- `AbortController` and `AbortSignal.timeout` cancel operations uniformly.
- The number of simultaneous tasks is limited by a queue with a fixed number of workers.

**Next:** in the scenario any unhandled error in a promise or worker would terminate the process. How to create, wrap and find the cause of errors is explained by [module 14](../14-errors-and-debugging/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md) — Node.js loop phases, worker threads, shared memory
- Earlier: [12 · Promises and async/await](../12-promises-and-async-await/basics.en.md)

## Sources

- [Node.js: The Node.js Event Loop](https://nodejs.org/en/learn/asynchronous-work/event-loop-timers-and-nexttick)
- [Node.js: Timers](https://nodejs.org/docs/latest-v24.x/api/timers.html)
- [MDN: The event loop](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Event_loop)
- [MDN: Using microtasks](https://developer.mozilla.org/en-US/docs/Web/API/HTML_DOM_API/Microtask_guide)
