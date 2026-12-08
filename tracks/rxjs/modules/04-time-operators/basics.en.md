---
title: "04 · Time operators: basics"
lang: en
track: rxjs
kind: module
doc: basics
slug: 04-time-operators
part: 1
tags: [rxjs, operators, debounce, throttling, timeouts]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 04 · Time operators: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Pauses, rate limiting and delay.

## How to read the examples

The `events$` source is the same in the examples: values at 0, 100, 200, 700 and 750 ms. The number on the left is virtual time.

## debounceTime

```ts
import { map, merge, debounceTime, timer } from 'rxjs';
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
  events$.pipe(debounceTime(300)).subscribe(show('debounce'));
});
```

```text
 500 debounce "c"
 750 debounce "e"
 750 debounce complete
```

`c` came out after 300 ms of silence. `e` came out when the source completed: the pending value is not lost.

## throttleTime

```ts
import { map, merge, throttleTime, timer } from 'rxjs';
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
  events$.pipe(throttleTime(300)).subscribe(show('throttle'));
});
```

```text
   0 throttle "a"
 700 throttle "d"
 750 throttle complete
```

With the `trailing` option the last value of the interval is emitted too:

```ts
import { map, merge, asyncScheduler, throttleTime, timer } from 'rxjs';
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
    .pipe(throttleTime(300, asyncScheduler, { leading: true, trailing: true }))
    .subscribe(show('leading+trailing'));
});
```

```text
   0 leading+trailing "a"
 300 leading+trailing "c"
 700 leading+trailing "d"
1000 leading+trailing "e"
1000 leading+trailing complete
```

## delay

```ts
import { map, merge, delay, delayWhen, timer } from 'rxjs';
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
  events$.pipe(delay(1000)).subscribe(show('delay'));
  events$
    .pipe(delayWhen((v) => timer(v < 'c' ? 500 : 0)))
    .subscribe(show('delayWhen'));
});
```

```text
 200 delayWhen "c"
 500 delayWhen "a"
 600 delayWhen "b"
 700 delayWhen "d"
 750 delayWhen "e"
 750 delayWhen complete
1000 delay "a"
1100 delay "b"
1200 delay "c"
1700 delay "d"
1750 delay "e"
1750 delay complete
```

`delay` keeps the gaps between values, `delayWhen` delays each one separately and may reorder them.

## Buffering

```ts
import { map, merge, bufferCount, bufferTime, timer } from 'rxjs';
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
  events$.pipe(bufferTime(400)).subscribe(show('bufferTime'));
  events$.pipe(bufferCount(2)).subscribe(show('bufferCount'));
});
```

```text
 100 bufferCount ["a","b"]
 400 bufferTime ["a","b","c"]
 700 bufferCount ["c","d"]
 750 bufferTime ["d","e"]
 750 bufferTime complete
 750 bufferCount ["e"]
 750 bufferCount complete
```

## Related materials

- [Advanced theory](advanced.en.md)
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
