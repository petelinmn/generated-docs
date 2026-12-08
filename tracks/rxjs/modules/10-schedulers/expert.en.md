---
title: "10 · Schedulers: expert"
lang: en
track: rxjs
kind: module
doc: expert
slug: 10-schedulers
part: 3
tags: [rxjs, schedulers, event-loop]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 10 · Schedulers: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Recursion, virtual time and reference.

## A queue versus recursion

```ts
import { queueScheduler } from 'rxjs';

console.log('--- direct recursion');
const direct = (n: number): void => {
  console.log('enter', n);
  if (n < 2) direct(n + 1);
  console.log('leave', n);
};
direct(0);

console.log('--- queueScheduler');
queueScheduler.schedule(function (n) {
  console.log('enter', n);
  if (n! < 2) this.schedule(n! + 1);
  console.log('leave', n);
}, 0, 0);
```

```text
--- direct recursion
enter 0
enter 1
enter 2
leave 2
leave 1
leave 0
--- queueScheduler
enter 0
leave 0
enter 1
leave 1
enter 2
leave 2
```

`queueScheduler` does not nest calls: it queues the task and runs it after the current one returns.

## A long expand chain

```ts
import { EMPTY, expand, type Observable, of, queueScheduler, scheduled } from 'rxjs';

const LIMIT = 100_000;
const countUp = (step: (n: number) => Observable<number>) =>
  of(0).pipe(expand((n) => (n < LIMIT ? step(n + 1) : EMPTY)));

let plain = 0;
countUp((n) => of(n)).subscribe({ next: (v) => (plain = v), error: () => {} });
console.log('plain reached the limit:', plain === LIMIT);

let queued = 0;
countUp((n) => scheduled([n], queueScheduler)).subscribe((v) => (queued = v));
console.log('queued reached:', queued);
```

```text
plain reached the limit: false
queued reached: 100000
```

A synchronous `expand` nests calls and overflows the stack. The danger is that the `RangeError` may not even reach the `error` handler: the stream just stops.

## VirtualTimeScheduler

```ts
import { VirtualTimeScheduler, interval, take } from 'rxjs';

const scheduler = new VirtualTimeScheduler();

interval(1000, scheduler)
  .pipe(take(3))
  .subscribe((v) => console.log(v, 'at', scheduler.now()));

console.log('nothing yet');
scheduler.flush();
```

```text
nothing yet
0 at 1000
1 at 2000
2 at 3000
```

For tests `TestScheduler`, a subclass of this one, is usually more convenient.

## Reference

| Scheduler | Mechanism in browser and Node | When |
|---|---|---|
| none | a direct call | by default |
| `queueScheduler` | a queue within the current stack | recursion |
| `asapScheduler` | a microtask | right after the current code |
| `asyncScheduler` | `setInterval` | delays and periods |
| `animationFrameScheduler` | `requestAnimationFrame` | painting |
| `VirtualTimeScheduler` | manual `flush` | tests |

With a non-zero delay `asapScheduler`, `asyncScheduler` and `animationFrameScheduler` fall back to timers. The `scheduler` argument of `of`, `from` and `range` is deprecated: use `scheduled`. The same argument of `merge`, `concat` and `startWith` is deprecated too.

> ⚠️ Check: The mechanisms, the non-zero delay behaviour and the deprecation list come from the documentation and the source; `animationFrameScheduler` was not run in a browser here.

## Pitfalls

- `observeOn` does not move work to another thread: JavaScript stays single-threaded.
- `observeOn(asyncScheduler)` creates a timer per value, which is costly for large streams.
- A fast synchronous source before `observeOn` piles up a task queue.
- Long synchronous work blocks the event loop with any scheduler; a Web Worker is needed.
- The order of `asap` relative to promises depends on what was queued first.
- Timers in a background browser tab are throttled.
- A scheduler added "to fix the order" usually hides a bug in subscription logic.

> ⚠️ Check: These points follow from the event loop model; they were not run separately here.

## Interview questions

<details><summary>1. Is `of` asynchronous?</summary>

No.

→ [basics](basics.en.md#synchronous-by-default)

</details>

<details><summary>2. What does `observeOn` do?</summary>

Delivers notifications through a scheduler.

→ [basics](basics.en.md#observeon)

</details>

<details><summary>3. Which runs first, `asap` or `async`?</summary>

`asap`.

→ [basics](basics.en.md#four-schedulers)

</details>

<details><summary>4. What does `subscribeOn` move?</summary>

The subscription to the source.

→ [basics](basics.en.md#subscribeon)

</details>

<details><summary>5. Does `observeOn` affect operators above it?</summary>

No.

→ [advanced](advanced.en.md#where-observeon-sits)

</details>

<details><summary>6. How to cancel a scheduled task?</summary>

`unsubscribe`.

→ [advanced](advanced.en.md#cancelling-a-task)

</details>

<details><summary>7. How does an action repeat itself?</summary>

`this.schedule`.

→ [advanced](advanced.en.md#self-scheduling)

</details>

<details><summary>8. Why accept a scheduler parameter?</summary>

To control time in tests.

→ [advanced](advanced.en.md#passing-a-scheduler)

</details>

<details><summary>9. What does `queueScheduler` do on nested scheduling?</summary>

Queues it.

→ [expert](expert.en.md#a-queue-versus-recursion)

</details>

<details><summary>10. When does `VirtualTimeScheduler` run?</summary>

On `flush`.

→ [expert](expert.en.md#virtualtimescheduler)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [09 · Testing streams](../../modules/09-testing/overview.en.md)
- [04 · Time operators](../../modules/04-time-operators/overview.en.md)
- [The event loop](../../../javascript/modules/13-event-loop-and-concurrency/overview.en.md)

## Sources

- [Планировщики](https://rxjs.dev/guide/scheduler)
- [observeOn](https://rxjs.dev/api/operators/observeOn)
- [subscribeOn](https://rxjs.dev/api/operators/subscribeOn)
- [animationFrames](https://rxjs.dev/api/index/function/animationFrames)
