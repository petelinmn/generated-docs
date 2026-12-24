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
updated: 2026-12-24
---

# 04 · Time operators: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

The operators from [module 03](../03-basic-operators/basics.en.md) worked with values and not with the moments of their arrival. Real events — text input, scrolling, server answers — matter exactly by time. By the end of the module the reader can:

- wait for a pause in events (`debounceTime`) and limit the rate (`throttleTime`, `auditTime`);
- delay values (`delay`, `delayWhen`) and collect them into batches (`bufferTime`, `bufferCount`);
- set a waiting limit (`timeout`) and test time-dependent code with the virtual clock of `TestScheduler`.

## The model: a traffic light and an elevator

`debounceTime` is an elevator that does not close its doors while people are getting in: it goes only when no one has entered for the given time. `throttleTime` is a turnstile: it lets one through and then is closed for a period. `auditTime` is a turnstile that after the period lets through the last one who waited. **Virtual time** (`TestScheduler.run`) is a clock where "seconds" fly by instantly: a test does not wait for real time.

```mermaid
flowchart LR
  K["keys: s, se, sea, sear"] --> D["debounceTime 300: wait for silence"]
  D --> R["one request: sear"]
```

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

## A scenario: a search box

A user types "search" and the service has to send requests sensibly. The same key presses go through `debounceTime`, `throttleTime` and `auditTime` and a slow answer is limited with `timeout`. The time is virtual (`TestScheduler`): the run is instant and repeatable.

```ts
import { auditTime, catchError, debounceTime, distinctUntilChanged, map, merge, of, throttleTime, timeout, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
const now = () => String(scheduler.now()).padStart(4);

scheduler.run(() => {
  const at = <T>(ms: number, value: T) => timer(ms).pipe(map(() => value));

  // Keystrokes in a search box: the text after each key press
  const typing$ = merge(at(0, 's'), at(80, 'se'), at(160, 'sea'), at(240, 'sear'), at(900, 'searc'), at(960, 'search'));

  // Without limiting: one request per key press
  typing$.subscribe((q) => console.log(now(), 'every key  ->', q));

  // debounceTime: ask only after 300 ms of silence
  typing$
    .pipe(debounceTime(300), distinctUntilChanged())
    .subscribe((q) => console.log(now(), 'debounced  ->', q));

  // throttleTime: at most one value per 500 ms, the first one wins
  typing$.pipe(throttleTime(500)).subscribe((q) => console.log(now(), 'throttled  ->', q));

  // auditTime: at most one value per 500 ms, the last one in the window wins
  typing$.pipe(auditTime(500)).subscribe((q) => console.log(now(), 'audited    ->', q));

  // timeout: an answer must arrive within 200 ms
  at(300, 'slow answer')
    .pipe(
      timeout(200),
      catchError((e) => of(`failed: ${e.name}`)),
    )
    .subscribe((v) => console.log(now(), 'request    ->', v));
});
```

```text
   0 every key  -> s
   0 throttled  -> s
  80 every key  -> se
 160 every key  -> sea
 200 request    -> failed: TimeoutError
 240 every key  -> sear
 500 audited    -> sear
 540 debounced  -> sear
 900 every key  -> searc
 900 throttled  -> searc
 960 every key  -> search
 960 debounced  -> search
1400 audited    -> search
```

### Walkthrough

- Without limiting six requests go out, one per key press. `debounceTime(300)` sent two: `sear` after 300 ms of silence (at 540) and `search` at 960 when the source completed and the pending value was emitted at once. This is the standard solution for search-as-you-type.
- `throttleTime(500)` passes the first value of a window and ignores the rest until its end; `auditTime(500)` waits for the end of the window and emits the last one. The first suits quick reaction (a button, scrolling), the second the current value (a cursor position).
- `timeout(200)` raised a `TimeoutError` because the answer came after 300 ms; `catchError` turned it into a fallback value. Without `catchError` the error would reach the subscriber and close the stream.
- `distinctUntilChanged` after `debounceTime` drops a repeated request for the same text.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| search-as-you-type | `debounceTime` + `distinctUntilChanged` | a request on every key press |
| scrolling, resizing, a "send" button | `throttleTime` (first value) | `debounceTime` (reacts only after a pause) |
| periodic recording of the latest value (mouse position) | `auditTime`, `sampleTime` | `throttleTime` |
| batch sending of events | `bufferTime`, `bufferCount` | a request for every event |
| a limit on waiting for an answer | `timeout` | endless waiting |
| testing time-dependent code | `TestScheduler` | real `setTimeout` and `sleep` |

Comparison with analogues: `debounceTime` postpones until a pause (and may emit nothing on a continuous stream) while `throttleTime` and `auditTime` emit regularly; `delay` shifts all values by the same time. In JavaScript without RxJS the same is done by hand with `setTimeout`/`clearTimeout` ([event loop](../../../javascript/modules/13-event-loop-and-concurrency/basics.en.md)); utility libraries (`lodash.debounce`) solve this for functions but not for streams.

## Try it yourself

1. What does the scenario print if `debounceTime(300)` is replaced with `debounceTime(1000)`?
2. What is the difference between `throttleTime(500)` and `auditTime(500)` for the values `s`, `se`, `sea`?
3. What happens if `catchError` after `timeout(200)` is removed?

<details>
<summary>Answers</summary>

1. One value "search" at the end of the input: the pause between the series (660 ms) is shorter than 1000 ms and both series merge into one.
2. `throttleTime` emits `s` (the first in the window) and `auditTime` emits the last value of the window (`sea`): the first reacts at once, the second gives currency.
3. The `TimeoutError` reaches the subscriber (in the scenario without an `error` handler that means an unhandled exception) and the stream closes.

</details>

## Summary

- `debounceTime(t)` emits a value after `t` ms of silence; ideal for search-as-you-type.
- `throttleTime` passes the first value of a window and `auditTime` the last; both limit the rate.
- `delay` shifts values and `bufferTime` and `bufferCount` collect them into batches.
- `timeout` turns waiting that is too long into an error handled through `catchError`.
- `TestScheduler` tests time without real waiting.

**Next:** how to combine several streams into one — in [module 05](../05-combination/basics.en.md).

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
