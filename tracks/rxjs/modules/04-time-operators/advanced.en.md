---
title: "04 · Time operators: advanced"
lang: en
track: rxjs
kind: module
doc: advanced
slug: 04-time-operators
part: 1
tags: [rxjs, operators, debounce, throttling, timeouts]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 04 · Time operators: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Sampling, timeouts and custom durations.

## auditTime and sampleTime

```ts
import { map, merge, auditTime, sampleTime, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
const show = (name: string) => ({
  next: (v: unknown) => console.log(String(scheduler.now()).padStart(4), name, JSON.stringify(v)),
  complete: () => console.log(String(scheduler.now()).padStart(4), name, 'complete'),
  error: (e: Error) => console.log(String(scheduler.now()).padStart(4), name, 'error', e.name),
});

scheduler.run(() => {
  const at = <T>(ms: number, value: T) => timer(ms).pipe(map(() => value));
  // Events at 0, 100, 200, then a pause, then 700 and 750 ms.
  const events$ = merge(at(0, 'a'), at(100, 'b'), at(200, 'c'), at(700, 'd'), at(750, 'e'));
  events$.pipe(auditTime(300)).subscribe(show('audit'));
  events$.pipe(sampleTime(300)).subscribe(show('sample'));
});
```

```text
 300 sample "c"
 300 audit "c"
 750 sample complete
1000 audit "e"
1000 audit complete
```

`auditTime` starts the interval at a first value and emits the latest at its end. The `sampleTime` intervals run on a clock from subscribe. After the source completed at 750 ms `auditTime` still emitted `e`, `sampleTime` did not.

## timeout

```ts
import { map, merge, of, timeout, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
const show = (name: string) => ({
  next: (v: unknown) => console.log(String(scheduler.now()).padStart(4), name, JSON.stringify(v)),
  complete: () => console.log(String(scheduler.now()).padStart(4), name, 'complete'),
  error: (e: Error) => console.log(String(scheduler.now()).padStart(4), name, 'error', e.name),
});

scheduler.run(() => {
  const at = <T>(ms: number, value: T) => timer(ms).pipe(map(() => value));
  // Events at 0, 100, 200, then a pause, then 700 and 750 ms.
  const events$ = merge(at(0, 'a'), at(100, 'b'), at(200, 'c'), at(700, 'd'), at(750, 'e'));
  events$.pipe(timeout({ each: 400 })).subscribe(show('each 400'));
  events$
    .pipe(timeout({ each: 400, with: () => of('fallback') }))
    .subscribe(show('with fallback'));
});
```

```text
   0 each 400 "a"
   0 with fallback "a"
 100 each 400 "b"
 100 with fallback "b"
 200 each 400 "c"
 200 with fallback "c"
 600 each 400 error TimeoutError
 600 with fallback "fallback"
 600 with fallback complete
```

```ts
import { map, merge, NEVER, timeout, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
const show = (name: string) => ({
  next: (v: unknown) => console.log(String(scheduler.now()).padStart(4), name, JSON.stringify(v)),
  complete: () => console.log(String(scheduler.now()).padStart(4), name, 'complete'),
  error: (e: Error) => console.log(String(scheduler.now()).padStart(4), name, 'error', e.name),
});

scheduler.run(() => {
  const at = <T>(ms: number, value: T) => timer(ms).pipe(map(() => value));
  // Events at 0, 100, 200, then a pause, then 700 and 750 ms.
  const events$ = merge(at(0, 'a'), at(100, 'b'), at(200, 'c'), at(700, 'd'), at(750, 'e'));
  NEVER.pipe(timeout({ first: 250 })).subscribe(show('silent source'));
  events$.pipe(timeout({ first: 250 })).subscribe(show('only the first matters'));
});
```

```text
   0 only the first matters "a"
 100 only the first matters "b"
 200 only the first matters "c"
 250 silent source error TimeoutError
 700 only the first matters "d"
 750 only the first matters "e"
 750 only the first matters complete
```

`each` limits the gap between values, `first` the wait for the first one.

## A value-dependent duration

```ts
import { map, merge, debounce, throttle, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
const show = (name: string) => ({
  next: (v: unknown) => console.log(String(scheduler.now()).padStart(4), name, JSON.stringify(v)),
  complete: () => console.log(String(scheduler.now()).padStart(4), name, 'complete'),
  error: (e: Error) => console.log(String(scheduler.now()).padStart(4), name, 'error', e.name),
});

scheduler.run(() => {
  const at = <T>(ms: number, value: T) => timer(ms).pipe(map(() => value));
  // Events at 0, 100, 200, then a pause, then 700 and 750 ms.
  const events$ = merge(at(0, 'a'), at(100, 'b'), at(200, 'c'), at(700, 'd'), at(750, 'e'));
  const wait = (v: string) => timer(v < 'c' ? 50 : 400);
  events$.pipe(debounce(wait)).subscribe(show('debounce'));
  events$.pipe(throttle(wait)).subscribe(show('throttle'));
});
```

```text
   0 throttle "a"
  50 debounce "a"
 100 throttle "b"
 150 debounce "b"
 200 throttle "c"
 600 debounce "c"
 700 throttle "d"
 750 debounce "e"
 750 debounce complete
 750 throttle complete
```

## Batching

```ts
import { map, merge, bufferTime, filter, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
const show = (name: string) => ({
  next: (v: unknown) => console.log(String(scheduler.now()).padStart(4), name, JSON.stringify(v)),
  complete: () => console.log(String(scheduler.now()).padStart(4), name, 'complete'),
  error: (e: Error) => console.log(String(scheduler.now()).padStart(4), name, 'error', e.name),
});

scheduler.run(() => {
  const at = <T>(ms: number, value: T) => timer(ms).pipe(map(() => value));
  // Events at 0, 100, 200, then a pause, then 700 and 750 ms.
  const events$ = merge(at(0, 'a'), at(100, 'b'), at(200, 'c'), at(700, 'd'), at(750, 'e'));
  events$
    .pipe(
      bufferTime(300, null, 2), // at most 300 ms or 2 items
      filter((batch) => batch.length > 0),
    )
    .subscribe(show('batch'));
});
```

```text
 100 batch ["a","b"]
 400 batch ["c"]
 700 batch ["d"]
 750 batch ["e"]
 750 batch complete
```

The third argument caps the buffer size; `filter` removes the empty batches produced during silence.

## Related materials

- [Expert theory](expert.en.md)
- [03 · Basic operators](../../modules/03-basic-operators/overview.en.md)
- [02 · Creating streams](../../modules/02-creation/overview.en.md)
- [JavaScript event loop](../../../javascript/modules/13-event-loop-and-concurrency/overview.en.md)

## Sources

- [debounceTime](https://rxjs.dev/api/operators/debounceTime)
- [throttleTime](https://rxjs.dev/api/operators/throttleTime)
- [auditTime](https://rxjs.dev/api/operators/auditTime)
- [sampleTime](https://rxjs.dev/api/operators/sampleTime)
- [timeout](https://rxjs.dev/api/operators/timeout)
- [bufferTime](https://rxjs.dev/api/operators/bufferTime)
