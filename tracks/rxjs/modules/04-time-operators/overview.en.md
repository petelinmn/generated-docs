---
title: "04 · Time operators"
lang: en
track: rxjs
kind: module
doc: overview
slug: 04-time-operators
part: 1
levels: [1, 2, 3, 4]
tags: [rxjs, operators, debounce, throttling, timeouts]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# 04 · Time operators

🌐 [Русский](overview.ru.md) · **English**

> Time operators control the pace: they wait for a pause, skip the excess, delay, batch and limit the waiting time.

## In short

All timings were produced in the virtual time of `TestScheduler` on RxJS 7.8.2.

## Key ideas

- `debounceTime` waits for silence and emits the latest value.
- `throttleTime` lets the first through and closes for the interval.
- `auditTime` and `sampleTime` emit the latest value, timed from different points.
- `bufferTime` and `bufferCount` collect values into arrays.
- `timeout` turns silence into an error or a fallback stream.

## Minimal example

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

## When to use and when not

| Task | Operator |
|---|---|
| Search as you type | `debounceTime` |
| Guard against repeated clicks | `throttleTime` |
| Update the UI at most once per interval | `auditTime` |
| Read a value on a clock | `sampleTime` |
| Send in batches | `bufferTime` |
| Do not wait forever | `timeout` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | debounceTime, throttleTime, delay |
| [2. Advanced theory](advanced.en.md) | audit, sample, timeout, buffering |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rxjs 04-time-operators level 5` |
| 6. Tests | not created yet — `/learn rxjs 04-time-operators level 6` |

## Related materials

- [03 · Basic operators](../../modules/03-basic-operators/overview.en.md)
- [02 · Creating streams](../../modules/02-creation/overview.en.md)
- [JavaScript event loop](../../../javascript/modules/13-event-loop-and-concurrency/overview.en.md)
- [RxJS combining streams](../05-combination/overview.en.md)
- [RxJS higher-order mapping](../06-higher-order-mapping/overview.en.md)
- [RxJS testing streams](../09-testing/overview.en.md)
- [RxJS schedulers](../10-schedulers/overview.en.md)
