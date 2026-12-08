---
title: "12 · Patterns and pitfalls: advanced"
lang: en
track: rxjs
kind: module
doc: advanced
slug: 12-patterns-and-pitfalls
part: 3
tags: [rxjs, patterns, state-management, memory-leaks]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 12 · Patterns and pitfalls: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Polling, caching and leaks.

## Polling

```ts
import { exhaustMap, map, retry, takeWhile, tap, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  const log = (...parts: unknown[]) => console.log(scheduler.now(), ...parts);

  let call = 0;
  const status = () =>
    timer(10).pipe(
      map(() => {
        call += 1;
        if (call === 2) throw new Error('glitch');
        return call < 4 ? 'running' : 'done';
      }),
      tap({ error: () => log('request failed') }),
    );

  timer(0, 100)
    .pipe(
      exhaustMap(() => status().pipe(retry({ count: 2, delay: 20 }))),
      takeWhile((s) => s !== 'done', true), // true: let the last value through
    )
    .subscribe({ next: (s) => log(s), complete: () => log('complete') });
});
```

```text
10 running
110 request failed
140 running
210 done
210 complete
```

`exhaustMap` keeps requests from overlapping, and `retry` is inside so that a glitch does not stop polling.

## A keyed cache

```ts
import { defer, finalize, type Observable, of, shareReplay, delay } from 'rxjs';

const cache = new Map<number, Observable<string>>();
let requests = 0;

const load = (id: number) =>
  defer(() => {
    requests += 1;
    return of(`user ${id}`).pipe(delay(5));
  });

const user = (id: number): Observable<string> => {
  let entry = cache.get(id);
  if (!entry) {
    entry = load(id).pipe(shareReplay({ bufferSize: 1, refCount: false }));
    cache.set(id, entry);
  }
  return entry;
};

user(1).subscribe();
user(1).subscribe();
user(2).subscribe();
user(1)
  .pipe(finalize(() => console.log('requests:', requests)))
  .subscribe((v) => console.log(v));
```

```text
user 1
requests: 2
```

Such a cache grows without bound and never expires: real code needs eviction and a lifetime.

## Where takeUntil goes

```ts
import { interval, map, Subject, switchMap, takeUntil } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(({ cold }) => {
  const run = (label: string, wrong: boolean) => {
    const destroy$ = new Subject<void>();
    let ticks = 0;
    const click$ = cold('a|');
    const inner = () => interval(10).pipe(map(() => ++ticks));

    const result$ = wrong
      ? click$.pipe(takeUntil(destroy$), switchMap(inner)) // inner stream survives
      : click$.pipe(switchMap(inner), takeUntil(destroy$));

    const subscription = result$.subscribe();
    cold('25ms a').subscribe(() => destroy$.next());
    cold('55ms a').subscribe(() => {
      console.log(label, 'ticks:', ticks);
      subscription.unsubscribe();
    });
  };

  run('takeUntil first:', true);
  run('takeUntil last: ', false);
});
```

```text
takeUntil first: ticks: 5
takeUntil last:  ticks: 2
```

## A promise has already started

```ts
import { defer, from, of, switchMap } from 'rxjs';

const request = () => {
  console.log('request sent');
  return Promise.resolve('ok');
};

console.log('--- from: eager');
const eager$ = from(request());
console.log('--- defer: lazy');
const lazy$ = defer(request);
console.log('--- subscribe');
lazy$.subscribe((v) => console.log(v));
```

```text
--- from: eager
request sent
--- defer: lazy
--- subscribe
request sent
ok
```

## Empty and silent streams

```ts
import { combineLatest, defaultIfEmpty, EMPTY, first, firstValueFrom, forkJoin, of, startWith, Subject } from 'rxjs';

forkJoin([of(1), EMPTY]).subscribe({ next: () => console.log('value'), complete: () => console.log('forkJoin: no value') });

const never$ = new Subject<number>();
combineLatest([of(1), never$]).subscribe(() => console.log('never printed'));
combineLatest([of(1), never$.pipe(startWith(0))]).subscribe((v) => console.log('startWith unblocks:', v.join()));

EMPTY.pipe(first()).subscribe({ error: (e: Error) => console.log('first:', e.name) });
console.log(await firstValueFrom(EMPTY.pipe(defaultIfEmpty('fallback'))));
```

```text
forkJoin: no value
startWith unblocks: 1,0
first: EmptyError
fallback
```

## Related materials

- [Expert theory](expert.en.md)
- [07 · Subjects and sharing](../../modules/07-subjects-and-sharing/overview.en.md)
- [08 · Error handling](../../modules/08-error-handling/overview.en.md)
- [Performance and memory](../../../javascript/modules/19-performance-and-memory/overview.en.md)

## Sources

- [Устаревшее API и переход](https://rxjs.dev/deprecations)
- [takeUntil](https://rxjs.dev/api/operators/takeUntil)
- [shareReplay](https://rxjs.dev/api/operators/shareReplay)
- [firstValueFrom](https://rxjs.dev/api/index/function/firstValueFrom)
