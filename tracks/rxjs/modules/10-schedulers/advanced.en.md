---
title: "10 · Schedulers: advanced"
lang: en
track: rxjs
kind: module
doc: advanced
slug: 10-schedulers
part: 3
tags: [rxjs, schedulers, event-loop]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 10 · Schedulers: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Position in the pipeline, tasks and time.

## Where observeOn sits

```ts
import { asyncScheduler, observeOn, of, tap } from 'rxjs';

of(1, 2)
  .pipe(
    tap((v) => console.log('above', v)), // still synchronous
    observeOn(asyncScheduler),
    tap((v) => console.log('below', v)), // moved to the scheduler
  )
  .subscribe();
console.log('subscribe returned');
```

```text
above 1
above 2
subscribe returned
below 1
below 2
```

`observeOn` affects only what is below it. `subscribeOn` affects the whole subscription wherever it stands.

## Cancelling a task

```ts
import { asyncScheduler } from 'rxjs';

const task = asyncScheduler.schedule(() => console.log('never'), 10);
task.unsubscribe();
console.log('closed:', task.closed);
```

```text
closed: true
```

## Self-scheduling

```ts
import { asyncScheduler, interval, take, timer } from 'rxjs';

asyncScheduler.schedule(
  function (state) {
    console.log('tick', state);
    // An action reschedules itself and keeps a single timer.
    if (state! < 3) this.schedule(state! + 1, 5);
  },
  5,
  1,
);
```

```text
tick 1
tick 2
tick 3
```

## Passing a scheduler

```ts
import { asyncScheduler, delay, of, type SchedulerLike, VirtualTimeScheduler } from 'rxjs';

// Accepting a scheduler makes time controllable in tests.
const reminder = (scheduler: SchedulerLike = asyncScheduler) => of('stand up').pipe(delay(3_600_000, scheduler));

const virtual = new VirtualTimeScheduler();
reminder(virtual).subscribe((v) => console.log(v, 'at', virtual.now()));
virtual.flush();
```

```text
stand up at 3600000
```

## Animation frames

```ts
import { animationFrames, map, takeWhile, endWith } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});

scheduler.run(({ animate }) => {
  animate('             ---x---x---x---x');
  animationFrames()
    .pipe(
      map(({ elapsed }) => elapsed / 8), // an 8 ms animation
      takeWhile((progress) => progress < 1),
      endWith(1),
    )
    .subscribe((p) => console.log(p));
});
```

```text
0.375
0.875
1
```

Node has no `requestAnimationFrame`, so frames here come from the `TestScheduler`'s `animate`.

## Related materials

- [Expert theory](expert.en.md)
- [09 · Testing streams](../../modules/09-testing/overview.en.md)
- [04 · Time operators](../../modules/04-time-operators/overview.en.md)
- [The event loop](../../../javascript/modules/13-event-loop-and-concurrency/overview.en.md)

## Sources

- [Планировщики](https://rxjs.dev/guide/scheduler)
- [observeOn](https://rxjs.dev/api/operators/observeOn)
- [subscribeOn](https://rxjs.dev/api/operators/subscribeOn)
- [animationFrames](https://rxjs.dev/api/index/function/animationFrames)
