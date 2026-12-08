---
title: "05 · Combining streams: advanced"
lang: en
track: rxjs
kind: module
doc: advanced
slug: 05-combination
part: 2
tags: [rxjs, operators, combination, forkjoin]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 05 · Combining streams: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Operator forms, limits and errors.

## The With operators

```ts
import { combineLatestWith, endWith, mergeWith, startWith, map, take, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
const show = (name: string) => ({
  next: (v: unknown) => console.log(String(scheduler.now()).padStart(4), name, JSON.stringify(v)),
  error: (e: Error) => console.log(String(scheduler.now()).padStart(4), name, 'error', e.message),
  complete: () => console.log(String(scheduler.now()).padStart(4), name, 'complete'),
});

scheduler.run(() => {
  // letters: A at 100, B at 200, C at 300
  const letters$ = timer(100, 100).pipe(take(3), map((i) => 'ABC'[i]));
  // numbers: 1 at 150, 2 at 350
  const numbers$ = timer(150, 200).pipe(take(2), map((i) => i + 1));
  letters$.pipe(mergeWith(numbers$)).subscribe(show('mergeWith'));
  letters$
    .pipe(combineLatestWith(numbers$.pipe(startWith(0))), take(2))
    .subscribe(show('combine with a seed'));
});
```

```text
 100 mergeWith "A"
 100 combine with a seed ["A",0]
 150 mergeWith 1
 150 combine with a seed ["A",1]
 150 combine with a seed complete
 200 mergeWith "B"
 300 mergeWith "C"
 350 mergeWith 2
 350 mergeWith complete
```

`startWith` gives `combineLatest` a seed so that it does not wait for a slow stream.

## Limiting concurrency

```ts
import { map, merge, take, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  const job = (name: string) =>
    timer(100).pipe(
      map(() => name),
      take(1),
    );

  merge(job('a'), job('b'), job('c'), 2) // at most two at a time
    .subscribe((v) => console.log(scheduler.now(), v));
});
```

```text
100 a
100 b
200 c
```

## forkJoin edge cases

```ts
import { EMPTY, forkJoin, of, throwError } from 'rxjs';

const watch = (name: string) => ({
  next: (v: unknown) => console.log(name, 'next', JSON.stringify(v)),
  error: (e: Error) => console.log(name, 'error', e.message),
  complete: () => console.log(name, 'complete'),
});

forkJoin([of(1), EMPTY]).subscribe(watch('one is empty'));
forkJoin([]).subscribe(watch('no inputs'));
forkJoin([of(1), throwError(() => new Error('boom'))]).subscribe(watch('one fails'));
```

```text
one is empty complete
no inputs complete
one fails error boom
```

A stream with no values leaves the whole `forkJoin` without a result. An endless one (`fromEvent`, a `Subject` never completed) makes it wait forever.

## Handling errors

```ts
import { catchError, finalize, forkJoin, of, throwError, timer } from 'rxjs';

const slow$ = timer(1000).pipe(finalize(() => console.log('slow request cancelled')));
const failing$ = throwError(() => new Error('boom'));

forkJoin([slow$, failing$])
  .pipe(catchError((e: Error) => of(e.message)))
  .subscribe((v) => console.log(v));
```

```text
slow request cancelled
boom
```

An error in one source cancels the others. To make part of the result optional, catch the error on the inner stream:

```ts
import { catchError, forkJoin, of, throwError } from 'rxjs';

const profile$ = of('profile');
const ads$ = throwError(() => new Error('ads are down'));

forkJoin({
  profile: profile$,
  ads: ads$.pipe(catchError(() => of(null))), // handle it on the inner stream
}).subscribe((v) => console.log(JSON.stringify(v)));
```

```text
{"profile":"profile","ads":null}
```

## Related materials

- [Expert theory](expert.en.md)
- [03 · Basic operators](../../modules/03-basic-operators/overview.en.md)
- [04 · Time operators](../../modules/04-time-operators/overview.en.md)
- [Asynchronous JavaScript](../../../javascript/modules/12-promises-and-async-await/overview.en.md)

## Sources

- [combineLatest](https://rxjs.dev/api/index/function/combineLatest)
- [forkJoin](https://rxjs.dev/api/index/function/forkJoin)
- [merge](https://rxjs.dev/api/index/function/merge)
- [concat](https://rxjs.dev/api/index/function/concat)
- [withLatestFrom](https://rxjs.dev/api/operators/withLatestFrom)
- [zip](https://rxjs.dev/api/index/function/zip)
- [race](https://rxjs.dev/api/index/function/race)
