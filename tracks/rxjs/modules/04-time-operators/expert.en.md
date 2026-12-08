---
title: "04 · Time operators: expert"
lang: en
track: rxjs
kind: module
doc: expert
slug: 04-time-operators
part: 1
tags: [rxjs, operators, debounce, throttling, timeouts]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 04 · Time operators: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Reference, windows and pitfalls.

## Timestamps

```ts
import { map, merge, take, timeInterval, timestamp, timer } from 'rxjs';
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
  events$.pipe(take(3), timeInterval()).subscribe(show('interval'));
  events$.pipe(take(2), timestamp()).subscribe(show('timestamp'));
});
```

```text
   0 interval {"value":"a","interval":0}
   0 timestamp {"value":"a","timestamp":0}
 100 interval {"value":"b","interval":100}
 100 timestamp {"value":"b","timestamp":100}
 100 timestamp complete
 200 interval {"value":"c","interval":100}
 200 interval complete
```

## Windows

The `window…` operators resemble `buffer…` but emit streams instead of arrays: values can be processed as they arrive.

```ts
import { map, merge, mergeMap, toArray, windowTime, timer } from 'rxjs';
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
      windowTime(400), // emits Observables, not arrays
      mergeMap((window$) => window$.pipe(toArray())),
    )
    .subscribe(show('window'));
});
```

```text
 400 window ["a","b","c"]
 750 window ["d","e"]
 750 window complete
```

## Reference

| Operator | The interval starts | Emits | On source completion |
|---|---|---|---|
| `debounceTime` | again with every value | the latest after a pause | emits the pending one |
| `throttleTime` | with a passed value | the first (optionally the last too) | completes |
| `auditTime` | with the first value after a pause | the latest at the end | emits the pending one at the interval end |
| `sampleTime` | on a clock from subscribe | the latest new one | the remainder is lost |
| `delay` | per value | the same, later | after the delayed ones |
| `bufferTime` | on a clock | an array per interval | emits the remainder |
| `timeout` | between values | values or a `TimeoutError` | completes |

`debounce`, `throttle`, `audit` and `sample` have forms where a stream defines the duration. All time operators accept a scheduler, which lets tests drive the clock.

## Pitfalls

- `debounceTime` on a continuous stream emits nothing until a pause appears.
- `throttleTime` drops the last value of a burst by default.
- `delay` does not delay an error: it arrives at once.
- `bufferTime` emits empty arrays during silence.
- `timeout` unsubscribes the source: a request is aborted if the source supports it.
- Time operators after `toArray` or `reduce` are pointless: there is one value.
- A background browser tab slows timers down.

> ⚠️ Check: These points come from operator and browser documentation; they were not run separately here.

## Interview questions

<details><summary>1. What does `debounceTime` emit?</summary>

The latest value after a pause.

→ [basics](basics.en.md#debouncetime)

</details>

<details><summary>2. What does `throttleTime` emit by default?</summary>

The first value of the interval.

→ [basics](basics.en.md#throttletime)

</details>

<details><summary>3. Does `delay` change the gaps between values?</summary>

No.

→ [basics](basics.en.md#delay)

</details>

<details><summary>4. How does `bufferCount` differ from `bufferTime`?</summary>

It closes the buffer by item count.

→ [basics](basics.en.md#buffering)

</details>

<details><summary>5. How does `auditTime` differ from `sampleTime`?</summary>

Where the interval starts.

→ [advanced](advanced.en.md#audittime-and-sampletime)

</details>

<details><summary>6. What does `timeout` with `with` do?</summary>

Switches to a fallback stream.

→ [advanced](advanced.en.md#timeout)

</details>

<details><summary>7. How does `first` differ from `each`?</summary>

It limits only the wait for the first value.

→ [advanced](advanced.en.md#timeout)

</details>

<details><summary>8. Why `filter` after `bufferTime`?</summary>

To drop empty batches.

→ [advanced](advanced.en.md#batching)

</details>

<details><summary>9. How does `windowTime` differ from `bufferTime`?</summary>

It emits streams, not arrays.

→ [expert](expert.en.md#windows)

</details>

<details><summary>10. How are time operators tested?</summary>

With a virtual scheduler clock.

→ [expert](expert.en.md#reference)

</details>


## Related materials

- [Quiz](quiz.en.md)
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
