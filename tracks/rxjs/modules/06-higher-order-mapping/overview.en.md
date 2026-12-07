---
title: "06 · Higher-order mapping"
lang: en
track: rxjs
kind: module
doc: overview
slug: 06-higher-order-mapping
part: 2
levels: [1, 2, 3, 4]
tags: [rxjs, operators, switchmap, concurrency]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# 06 · Higher-order mapping

🌐 [Русский](overview.ru.md) · **English**

> Higher-order operators turn each value into a new stream and flatten the result. They differ in what to do when a new value arrives while the previous stream is still running.

## In short

The four strategies are shown on one click schedule in the virtual time of RxJS 7.8.2.

## Key ideas

- `mergeMap` runs everything in parallel.
- `switchMap` cancels the previous one and takes the new.
- `concatMap` queues and keeps order.
- `exhaustMap` ignores new values while busy.
- An inner stream's error is caught inside it.

## Minimal example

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

## When to use and when not

| Task | Operator |
|---|---|
| Search input, route changes | `switchMap` |
| Independent parallel requests | `mergeMap` |
| Writes whose order matters | `concatMap` |
| Repeated clicks on a submit button | `exhaustMap` |
| Paginated loading | `expand` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | switchMap, mergeMap, concatMap, exhaustMap |
| [2. Advanced theory](advanced.en.md) | inner errors, groupBy, expand |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rxjs 06-higher-order-mapping level 5` |
| 6. Tests | not created yet — `/learn rxjs 06-higher-order-mapping level 6` |

## Related materials

- [05 · Combining streams](../../modules/05-combination/overview.en.md)
- [04 · Time operators](../../modules/04-time-operators/overview.en.md)
- [Asynchronous JavaScript](../../../javascript/modules/12-promises-and-async-await/overview.en.md)
- [RxJS subjects and sharing](../07-subjects-and-sharing/overview.en.md)
- [RxJS error handling](../08-error-handling/overview.en.md)
- [Angular routing](../../../angular/modules/07-routing/overview.en.md)
- [RxJS in Angular](../../../angular/modules/10-rxjs-in-angular/overview.en.md)
