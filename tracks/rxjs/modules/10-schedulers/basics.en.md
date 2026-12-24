---
title: "10 · Schedulers: basics"
lang: en
track: rxjs
kind: module
doc: basics
slug: 10-schedulers
part: 3
tags: [rxjs, schedulers, event-loop]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 10 · Schedulers: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

In [module 09](../09-testing/basics.en.md) time was replaced with a virtual scheduler. In ordinary work RxJS decides **when** subscription code and value delivery run. By the end of the module the reader can:

- explain that a stream is synchronous by default and does not create asynchrony by itself (as in [module 01](../01-observables-and-subscriptions/basics.en.md));
- move delivery (`observeOn`) and start (`subscribeOn`) to another scheduler;
- distinguish `queueScheduler`, `asapScheduler` and `asyncScheduler` by where the value lands in the [event loop](../../../javascript/modules/13-event-loop-and-concurrency/basics.en.md).

## The model: queues at checkouts

JavaScript has several queues: the current code, the microtask queue (`Promise` callbacks) and the macrotask queue (timers, events). A **scheduler** is the choice of the queue the value will join. `queue` is the current queue (synchronously), `asap` is the microtask queue (right after the current code), `async` is the timer queue (after microtasks) and `animationFrame` is before repainting in a browser. `observeOn` changes the scheduler for **delivery** of values downstream and `subscribeOn` the scheduler for **starting** the producer.

```mermaid
flowchart LR
  A["current code: queue"] --> B["microtasks: asap, Promise"]
  B --> C["macrotasks: async (timers)"]
  C --> D["browser: animationFrame"]
```

## Synchronous by default

```ts
import { of } from 'rxjs';

console.log('before');
of(1, 2).subscribe((v) => console.log(v));
console.log('after');
```

```text
before
1
2
after
```

## observeOn

```ts
import { asyncScheduler, observeOn, of } from 'rxjs';

console.log('before');
of(1, 2)
  .pipe(observeOn(asyncScheduler))
  .subscribe((v) => console.log(v));
console.log('after');
```

```text
before
after
1
2
```

## Four schedulers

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

`queue` runs at once, `asap` after the current code among microtasks, `async` on a timer. The fourth, `animationFrame`, is for the browser.

## subscribeOn

```ts
import { asyncScheduler, Observable, subscribeOn, tap } from 'rxjs';

const source$ = new Observable<number>((subscriber) => {
  console.log('producer starts');
  subscriber.next(1);
  subscriber.complete();
});

console.log('before');
source$
  .pipe(
    subscribeOn(asyncScheduler),
    tap(() => console.log('value')),
  )
  .subscribe();
console.log('after');
```

```text
before
after
producer starts
value
```

## A scheduler for the source

```ts
import { asyncScheduler, merge, of, scheduled } from 'rxjs';

console.log('before');
scheduled(['a', 'b'], asyncScheduler).subscribe({ next: (v) => console.log(v), complete: () => console.log('done') });
console.log('after');
```

```text
before
after
a
b
done
```

## A scenario: where a value lands with different schedulers

One order event goes through the same pipeline without a scheduler and with each of the three schedulers. Two markers stand beside it: a `Promise` callback (a microtask) and `setTimeout(…, 0)` (a macrotask) so the position of the value relative to the rest of the code is visible.

```ts
import { asapScheduler, asyncScheduler, observeOn, of, queueScheduler, type SchedulerLike } from 'rxjs';

// One order event goes through the same pipeline with different schedulers.
// The markers show where the value lands relative to the rest of the script.
function trace(label: string, scheduler?: SchedulerLike): Promise<void> {
  return new Promise((resolve) => {
    const log = (what: string) => console.log(`${label.padEnd(6)} ${what}`);
    const source$ = scheduler ? of('order #1').pipe(observeOn(scheduler)) : of('order #1');

    log('subscribe');
    source$.subscribe((v) => log(`  value: ${v}`));
    Promise.resolve().then(() => log('  (promise callback)'));
    setTimeout(() => { log('  (timer 0 ms)'); }, 0);
    log('subscribe returned');
    setTimeout(resolve, 30);            // the next scenario starts when this one is quiet
  });
}

await trace('sync');
await trace('queue', queueScheduler);
await trace('asap', asapScheduler);
await trace('async', asyncScheduler);
```

```text
sync   subscribe
sync     value: order #1
sync   subscribe returned
sync     (promise callback)
sync     (timer 0 ms)
queue  subscribe
queue    value: order #1
queue  subscribe returned
queue    (promise callback)
queue    (timer 0 ms)
asap   subscribe
asap   subscribe returned
asap     value: order #1
asap     (promise callback)
asap     (timer 0 ms)
async  subscribe
async  subscribe returned
async    (promise callback)
async    value: order #1
async    (timer 0 ms)
```

### Walkthrough

- Without a scheduler and with `queueScheduler` the value arrives synchronously inside `subscribe` before the `subscribe returned` line. `queue` differs only in putting nested tasks into a queue instead of recursing.
- `asapScheduler` delivers the value right after the current code as a microtask: after `subscribe returned` but before the timer. It was scheduled before the `Promise` callback so it came first.
- `asyncScheduler` uses a timer: the value arrives after microtasks in the timer queue and before the `0 ms` timer from the scenario because it was scheduled before it.
- For the browser there is a fourth one, `animationFrameScheduler`: the value arrives before the next repaint like `requestAnimationFrame`.
- An addition: `subscribeOn(asyncScheduler)` moves the start of the producer itself to a timer: the value arrives at the same place (after the `Promise` callback, before the timer) but the producer's work begins later and not only delivery.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| values must not block the current code | `observeOn(asyncScheduler)` | a synchronous chain |
| run right after the current code, before timers | `asapScheduler` | `asyncScheduler` |
| animation and repainting in a browser | `animationFrameScheduler` | `asyncScheduler` |
| postpone the start of a heavy producer | `subscribeOn` | `observeOn` (the source still starts at once) |
| test time without waiting | `TestScheduler` ([module 09](../09-testing/basics.en.md)) | a real `asyncScheduler` |

Comparison with analogues: Most code needs no schedulers: time operators (`delay`, `debounceTime`) and `fromEvent` are already asynchronous. They are needed to yield to the event loop during long synchronous processing, to tie values to animation frames or to test time. They do not help heavy computation: the code still runs in one thread; Web Workers or `worker_threads` are needed ([JavaScript](../../../javascript/modules/13-event-loop-and-concurrency/basics.en.md)). More in the [advanced theory](advanced.en.md).

## Try it yourself

1. Where does the value land if `observeOn(asapScheduler)` is replaced with `observeOn(asyncScheduler)` and a `Promise` callback is added before the subscription?
2. How does `observeOn` differ from `subscribeOn`?
3. Does `observeOn(asyncScheduler)` speed up heavy computation?

<details>
<summary>Answers</summary>

1. The value arrives after the `Promise` callback (microtasks run before timers) as in the `async` lines of the output.
2. `observeOn` moves delivery of values downstream and `subscribeOn` the moment the producer itself starts on subscription.
3. No: values are delivered later but on the same thread; heavy work blocks the loop just the same. Workers are needed.

</details>

## Summary

- A stream is synchronous by default: values arrive inside `subscribe`.
- `observeOn` changes the delivery scheduler and `subscribeOn` the producer start scheduler.
- `queue` is synchronous, `asap` a microtask, `async` a timer and `animationFrame` a browser frame.
- The order: current code, microtasks (`asap`, `Promise`), macrotasks (`async`, timers).
- Schedulers give no parallelism; workers are needed for that.

**Next:** how to write a custom operator that behaves like the built-in ones — in [module 11](../11-custom-operators/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [09 · Testing streams](../../modules/09-testing/overview.en.md)
- [04 · Time operators](../../modules/04-time-operators/overview.en.md)
- [The event loop](../../../javascript/modules/13-event-loop-and-concurrency/overview.en.md)

## Sources

- [Планировщики](https://rxjs.dev/guide/scheduler)
- [observeOn](https://rxjs.dev/api/operators/observeOn)
- [subscribeOn](https://rxjs.dev/api/operators/subscribeOn)
- [animationFrames](https://rxjs.dev/api/index/function/animationFrames)
