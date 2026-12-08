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
updated: 2026-12-08
---

# 06 · Higher-order mapping: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Four flattening strategies.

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
