---
title: "10 · Schedulers"
lang: en
track: rxjs
kind: module
doc: overview
slug: 10-schedulers
part: 3
levels: [1, 2, 3, 4]
tags: [rxjs, schedulers, event-loop]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# 10 · Schedulers

🌐 [Русский](overview.ru.md) · **English**

> A scheduler decides when work runs: synchronously, in a microtask, on a timer or before a paint frame. By default most operators are synchronous and time operators use `asyncScheduler`.

## In short

Execution order is shown by running on Node 24 with RxJS 7.8.2.

## Key ideas

- RxJS is not asynchronous by itself.
- `observeOn` moves the delivery of values.
- `subscribeOn` moves the moment of subscription.
- `asap` is a microtask, `async` a timer.
- Accepting a scheduler makes code testable.

## Minimal example

```ts
import { asapScheduler, asyncScheduler, queueScheduler } from 'rxjs';

asyncScheduler.schedule(() => console.log('async (macrotask)'));
asapScheduler.schedule(() => console.log('asap (microtask)'));
Promise.resolve().then(() => console.log('promise (microtask)'));
queueScheduler.schedule(() => console.log('queue (synchronous)'));
console.log('end of script');
```

```text
queue (synchronous)
end of script
asap (microtask)
promise (microtask)
async (macrotask)
```

## When to use and when not

| Task | Tool |
|---|---|
| Yield after subscribing | `observeOn(asyncScheduler)` |
| Postpone starting the source | `subscribeOn` |
| Animation | `animationFrames`, `animationFrameScheduler` |
| Deep recursion without overflow | `queueScheduler` |
| Controlling time in tests | `TestScheduler`, `VirtualTimeScheduler` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | asyncScheduler, observeOn, subscribeOn |
| [2. Advanced theory](advanced.en.md) | task queues, recursion, a custom scheduler |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rxjs 10-schedulers level 5` |
| 6. Tests | not created yet — `/learn rxjs 10-schedulers level 6` |

## Related materials

- [09 · Testing streams](../../modules/09-testing/overview.en.md)
- [04 · Time operators](../../modules/04-time-operators/overview.en.md)
- [The event loop](../../../javascript/modules/13-event-loop-and-concurrency/overview.en.md)
- [RxJS custom operators and internals](../11-custom-operators/overview.en.md)
