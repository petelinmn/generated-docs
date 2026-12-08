---
title: "06 · Higher-order mapping: advanced"
lang: en
track: rxjs
kind: module
doc: advanced
slug: 06-higher-order-mapping
part: 2
tags: [rxjs, operators, switchmap, concurrency]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 06 · Higher-order mapping: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Concurrency, cancellation and errors.

## Limiting concurrency

```ts
import { from, map, mergeMap, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  from([1, 2, 3, 4, 5])
    .pipe(mergeMap((id) => timer(100).pipe(map(() => id)), 2)) // two at a time
    .subscribe((id) => console.log(scheduler.now(), id));
});
```

```text
100 1
100 2
200 3
200 4
300 5
```

`concatMap` is `mergeMap` with a concurrency of 1.

## Cancellation

```ts
import { finalize, map, merge, switchMap, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  const at = (ms: number, v: string) => timer(ms).pipe(map(() => v));
  merge(at(0, 'a'), at(50, 'ab'))
    .pipe(
      switchMap((query) =>
        timer(100).pipe(
          map(() => `results for ${query}`),
          finalize(() => console.log(scheduler.now(), 'finished or cancelled:', query)),
        ),
      ),
    )
    .subscribe((v) => console.log(scheduler.now(), v));
});
```

```text
50 finished or cancelled: a
150 results for ab
150 finished or cancelled: ab
```

Cancelling means unsubscribing from the inner stream. An HTTP request is aborted if its source supports it; what the server already did is not undone. That is why `switchMap` is wrong for writes.

## Errors in inner streams

```ts
import { catchError, from, of, switchMap, throwError } from 'rxjs';

const request = (id: number) => (id === 2 ? throwError(() => new Error('500')) : of(`ok ${id}`));
const ids$ = from([1, 2, 3]);

console.log('--- catch outside');
ids$
  .pipe(
    switchMap(request),
    catchError((e: Error) => of(`caught ${e.message}`)),
  )
  .subscribe({ next: (v) => console.log(v), complete: () => console.log('stream is over') });

console.log('--- catch inside');
ids$
  .pipe(switchMap((id) => request(id).pipe(catchError((e: Error) => of(`caught ${e.message}`)))))
  .subscribe({ next: (v) => console.log(v), complete: () => console.log('stream is over') });
```

```text
--- catch outside
ok 1
caught 500
stream is over
--- catch inside
ok 1
caught 500
ok 3
stream is over
```

An error that reaches the outer pipeline ends it for good: new values are no longer processed.

## groupBy

```ts
import { from, groupBy, mergeMap, reduce } from 'rxjs';

const payments = [
  { user: 'ann', sum: 10 },
  { user: 'bob', sum: 5 },
  { user: 'ann', sum: 7 },
];

from(payments)
  .pipe(
    groupBy((p) => p.user),
    mergeMap((group$) =>
      group$.pipe(reduce((total, p) => ({ user: group$.key, sum: total.sum + p.sum }), { user: group$.key, sum: 0 })),
    ),
  )
  .subscribe((v) => console.log(v.user, v.sum));
```

```text
ann 17
bob 5
```

`groupBy` emits a stream per key, to be flattened with `mergeMap`. On an endless stream with a growing set of keys groups pile up; there is a `duration` option.

## expand

```ts
import { EMPTY, expand, of, reduce } from 'rxjs';

// A fake paginated API.
const page = (n: number) => of({ items: [`item ${n}a`, `item ${n}b`], next: n < 3 ? n + 1 : null });

page(1)
  .pipe(
    expand((response) => (response.next ? page(response.next) : EMPTY)),
    reduce((all, response) => all.concat(response.items), [] as string[]),
  )
  .subscribe((items) => console.log(items.length, items.at(-1)));
```

```text
6 item 3b
```

## Related materials

- [Expert theory](expert.en.md)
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
