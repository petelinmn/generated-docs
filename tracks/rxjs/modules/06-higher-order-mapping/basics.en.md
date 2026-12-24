---
title: "06 · Higher-order mapping: basics"
lang: en
track: rxjs
kind: module
doc: basics
slug: 06-higher-order-mapping
part: 2
tags: [rxjs, operators, switchmap, concurrency]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 06 · Higher-order mapping: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

In [module 05](../05-combination/basics.en.md) streams were combined but they were known in advance. Often a new stream arises from a value: user input starts a request and a click starts saving. The result of such a `map` is a stream of streams that needs to be "flattened". By the end of the module the reader can:

- explain why flattening is needed and what an inner stream is;
- choose among `mergeMap`, `switchMap`, `concatMap` and `exhaustMap` by what to do with overlapping requests;
- recognise a request race and eliminate it.

## The model: a checkout and a queue

Each value of the outer stream is a customer for whom an inner stream (a request) opens. The four strategies differ in what they do when a new customer arrives and the previous is not finished. `mergeMap` opens another till: all are served in parallel. `switchMap` abandons the previous one and serves the new one. `concatMap` queues: one by one in order of arrival. `exhaustMap` accepts no new ones until the current is finished.

```mermaid
flowchart LR
  O["outer values: 1, 2"] --> M{strategy}
  M -- mergeMap --> A["both run in parallel"]
  M -- switchMap --> B["1 cancelled, 2 runs"]
  M -- concatMap --> C["1, then 2"]
  M -- exhaustMap --> D["1 runs, 2 ignored"]
```

## Why flatten

```ts
import { map, of, switchMap } from 'rxjs';

const user$ = of({ id: 7 });
const orders = (userId: number) => of([`order of ${userId}`]);

// Mapping to an Observable gives a stream of streams.
user$.pipe(map((u) => orders(u.id))).subscribe((v) => console.log(typeof v.subscribe));

// A flattening operator subscribes to the inner stream for you.
user$.pipe(switchMap((u) => orders(u.id))).subscribe((v) => console.log(v.join()));
```

```text
function
order of 7
```

## mergeMap

In all four examples the clicks come at 0, 100 and 500 ms and a request takes 300 ms.

```ts
import { map, merge, mergeMap, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  const click = (ms: number, id: number) => timer(ms).pipe(map(() => id));
  // Three clicks: at 0, 100 and 500 ms.
  const clicks$ = merge(click(0, 1), click(100, 2), click(500, 3));
  // Each request answers after 300 ms.
  const request = (id: number) => {
    console.log(scheduler.now(), 'start', id);
    return timer(300).pipe(map(() => id));
  };

  clicks$.pipe(mergeMap(request)).subscribe({
    next: (id) => console.log(scheduler.now(), 'result', id),
    complete: () => console.log(scheduler.now(), 'complete'),
  });
});
```

```text
0 start 1
100 start 2
300 result 1
400 result 2
500 start 3
800 result 3
800 complete
```

## switchMap

```ts
import { map, merge, switchMap, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  const click = (ms: number, id: number) => timer(ms).pipe(map(() => id));
  // Three clicks: at 0, 100 and 500 ms.
  const clicks$ = merge(click(0, 1), click(100, 2), click(500, 3));
  // Each request answers after 300 ms.
  const request = (id: number) => {
    console.log(scheduler.now(), 'start', id);
    return timer(300).pipe(map(() => id));
  };

  clicks$.pipe(switchMap(request)).subscribe({
    next: (id) => console.log(scheduler.now(), 'result', id),
    complete: () => console.log(scheduler.now(), 'complete'),
  });
});
```

```text
0 start 1
100 start 2
400 result 2
500 start 3
800 result 3
800 complete
```

There is no result 1: click 2 cancelled the first request.

## concatMap

```ts
import { map, merge, concatMap, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  const click = (ms: number, id: number) => timer(ms).pipe(map(() => id));
  // Three clicks: at 0, 100 and 500 ms.
  const clicks$ = merge(click(0, 1), click(100, 2), click(500, 3));
  // Each request answers after 300 ms.
  const request = (id: number) => {
    console.log(scheduler.now(), 'start', id);
    return timer(300).pipe(map(() => id));
  };

  clicks$.pipe(concatMap(request)).subscribe({
    next: (id) => console.log(scheduler.now(), 'result', id),
    complete: () => console.log(scheduler.now(), 'complete'),
  });
});
```

```text
0 start 1
300 result 1
300 start 2
600 result 2
600 start 3
900 result 3
900 complete
```

The second request started only after the first.

## exhaustMap

```ts
import { map, merge, exhaustMap, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  const click = (ms: number, id: number) => timer(ms).pipe(map(() => id));
  // Three clicks: at 0, 100 and 500 ms.
  const clicks$ = merge(click(0, 1), click(100, 2), click(500, 3));
  // Each request answers after 300 ms.
  const request = (id: number) => {
    console.log(scheduler.now(), 'start', id);
    return timer(300).pipe(map(() => id));
  };

  clicks$.pipe(exhaustMap(request)).subscribe({
    next: (id) => console.log(scheduler.now(), 'result', id),
    complete: () => console.log(scheduler.now(), 'complete'),
  });
});
```

```text
0 start 1
300 result 1
500 start 3
800 result 3
800 complete
```

Click 2 was dropped: the first request was still running.

## What may be returned

```ts
import { concatMap, of, toArray } from 'rxjs';

// The inner value may be an Observable, a promise or an array.
of(1, 2)
  .pipe(
    concatMap((x) => [x, x * 10]),
    concatMap((x) => Promise.resolve(x + 1)),
    toArray(),
  )
  .subscribe((v) => console.log(v.join(' ')));
```

```text
2 11 3 21
```

## A scenario: a request race and a "Save" button

The same technique, "start a request for each value", behaves differently when requests overlap. Part A is a search box with a race: the answer for "a" is slower than the one for "ab". Part B is a save button with three clicks.

```ts
import { concatMap, exhaustMap, map, merge, mergeMap, switchMap, timer, Observable } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
const now = () => String(scheduler.now()).padStart(4);
const at = <T>(ms: number, value: T) => timer(ms).pipe(map(() => value));

scheduler.run(() => {
  // A. The race of requests in a search box: the answer for "a" is slow, for "ab" is fast
  const typing$ = merge(at(0, 'a'), at(100, 'ab'));
  const search = (q: string) => timer(q === 'a' ? 300 : 50).pipe(map(() => `results for "${q}"`));

  typing$.pipe(mergeMap(search)).subscribe((r) => console.log(now(), 'mergeMap    ', r));
  typing$.pipe(switchMap(search)).subscribe((r) => console.log(now(), 'switchMap   ', r));

  // B. Clicks on "save" at 0, 100 and 500 ms; every request takes 300 ms
  const clicks$ = merge(at(0, 1), at(100, 2), at(500, 3));
  const save = (id: number): Observable<string> => timer(300).pipe(map(() => `saved #${id}`));

  clicks$.pipe(concatMap(save)).subscribe((r) => console.log(now(), 'concatMap   ', r));
  clicks$.pipe(exhaustMap(save)).subscribe((r) => console.log(now(), 'exhaustMap  ', r));
});
```

```text
 150 mergeMap     results for "ab"
 150 switchMap    results for "ab"
 300 mergeMap     results for "a"
 300 concatMap    saved #1
 300 exhaustMap   saved #1
 600 concatMap    saved #2
 800 exhaustMap   saved #3
 900 concatMap    saved #3
```

### Walkthrough

- `mergeMap` starts requests in parallel and emits answers as they are ready: the answer for the stale "a" came **after** the answer for "ab" (300 against 150) and would overwrite the screen with outdated data. This is the classic race.
- `switchMap` unsubscribes from the previous request on a new value: the answer for "a" is dropped and only "ab" remains. This is the strategy for search-as-you-type and autocomplete.
- `concatMap` handles values strictly in turn: saves are executed one by one in the order of clicks (at 300, 600, 900) and none is lost. It suits cases where order matters and work must not be lost.
- `exhaustMap` ignores clicks while the current request is running: the second click at 100 is lost and the third at 500 worked since the first had already finished. It suits a "Submit" button so the form is not sent twice.

## When to use what

| Scenario | Suits | Does not suit, better |
|---|---|---|
| search and autocomplete (the last request matters) | `switchMap` | `mergeMap` (race, stale answers) |
| saving where order must not change and nothing may be lost | `concatMap` | `switchMap` (cancels a write) |
| form submission, a "Pay" button | `exhaustMap` | `mergeMap` (double submission) |
| independent requests (loading thumbnails), order does not matter | `mergeMap` (with limited parallelism) | `concatMap` (slow) |
| a value turns into a `Promise` or an array | any of them (the inner source may be a `Promise`) | — |

Comparison with analogues: A nested subscription inside `subscribe` solves the same task but does not cancel requests and leads to leaks; `await` in a loop is the analogue of `concatMap`; `Promise.all` is the analogue of `mergeMap` for a known set. Request cancellation with `switchMap` works only if the inner source can be cancelled (for example `fromFetch` aborts the HTTP request). More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What does part B print if `exhaustMap` is replaced with `switchMap`?
2. How to limit `mergeMap` to five parallel requests?
3. Why does `map` with a request inside not replace `switchMap`?

<details>
<summary>Answers</summary>

1. The first save is cancelled by the second click (at 100) and `#1` is lost. `#2` arrives at 400 and `#3` at 800: each answer 300 ms after its click.
2. With the second argument: `mergeMap(fn, 5)`; the other values wait their turn.
3. `map` returns a stream of streams and the subscriber gets an `Observable` and not a result; the request also does not start without a subscription to the inner stream.

</details>

## Summary

- Flattening subscribes to the inner stream and emits its values into the outer one.
- `switchMap` cancels the previous request — the choice for search; `concatMap` preserves order; `exhaustMap` ignores new ones while the current one runs; `mergeMap` runs everything in parallel.
- `mergeMap` in search gives a race: a stale answer may arrive last.
- `mergeMap` has a parameter for the number of parallel inner streams.
- The inner source may be an `Observable`, a `Promise`, an array or an iterator.

**Next:** how to give one result to several subscribers and not start the request again — in [module 07](../07-subjects-and-sharing/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [05 · Combining streams](../../modules/05-combination/overview.en.md)
- [04 · Time operators](../../modules/04-time-operators/overview.en.md)
- [Asynchronous JavaScript](../../../javascript/modules/12-promises-and-async-await/overview.en.md)

## Sources

- [switchMap](https://rxjs.dev/api/operators/switchMap)
- [mergeMap](https://rxjs.dev/api/operators/mergeMap)
- [concatMap](https://rxjs.dev/api/operators/concatMap)
- [exhaustMap](https://rxjs.dev/api/operators/exhaustMap)
- [groupBy](https://rxjs.dev/api/operators/groupBy)
- [expand](https://rxjs.dev/api/operators/expand)
