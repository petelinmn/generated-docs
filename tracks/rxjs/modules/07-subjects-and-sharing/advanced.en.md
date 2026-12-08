---
title: "07 · Subjects and sharing: advanced"
lang: en
track: rxjs
kind: module
doc: advanced
slug: 07-subjects-and-sharing
part: 2
tags: [rxjs, subject, multicasting, sharereplay]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 07 · Subjects and sharing: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Sharing one execution between subscribers.

## share

```ts
import { interval, Observable, take, timer, share } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  const log = (...parts: unknown[]) => console.log(scheduler.now(), ...parts);
  const source = (name: string) =>
    new Observable<number>((subscriber) => {
      log(name, 'connect');
      const sub = interval(100).pipe(take(3)).subscribe(subscriber);
      return () => {
        log(name, 'teardown');
        sub.unsubscribe();
      };
    });

  const shared$ = source('S').pipe(share());

  shared$.subscribe((v) => log('A', v));
  timer(150).subscribe(() => shared$.subscribe((v) => log('B', v)));
});
```

```text
0 S connect
100 A 0
200 A 1
200 B 1
300 A 2
300 B 2
300 S teardown
```

The source connected once; the late `B` did not receive value 0.

## When the last subscriber leaves

```ts
import { interval, Observable, take, timer, share } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  const log = (...parts: unknown[]) => console.log(scheduler.now(), ...parts);
  const source = (name: string) =>
    new Observable<number>((subscriber) => {
      log(name, 'connect');
      const sub = interval(100).pipe(take(3)).subscribe(subscriber);
      return () => {
        log(name, 'teardown');
        sub.unsubscribe();
      };
    });

  const shared$ = source('S').pipe(share());

  const a = shared$.subscribe((v) => log('A', v));
  timer(150).subscribe(() => a.unsubscribe()); // last subscriber leaves
  timer(200).subscribe(() => shared$.subscribe((v) => log('B', v)));
});
```

```text
0 S connect
100 A 0
150 S teardown
200 S connect
300 B 0
400 B 1
500 B 2
500 S teardown
```

By default `share` unsubscribes from the source and the next subscriber starts over.

## shareReplay without refCount

```ts
import { interval, Observable, take, timer, shareReplay } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  const log = (...parts: unknown[]) => console.log(scheduler.now(), ...parts);
  const source = (name: string) =>
    new Observable<number>((subscriber) => {
      log(name, 'connect');
      const sub = interval(100).pipe(take(3)).subscribe(subscriber);
      return () => {
        log(name, 'teardown');
        sub.unsubscribe();
      };
    });

  const cached$ = source('S').pipe(shareReplay({ bufferSize: 1, refCount: false }));

  const a = cached$.subscribe((v) => log('A', v));
  timer(150).subscribe(() => a.unsubscribe()); // the source keeps running
  timer(500).subscribe(() => cached$.subscribe((v) => log('B', v)));
});
```

```text
0 S connect
100 A 0
300 S teardown
500 B 2
```

The source ran to the end without subscribers, and `B` received the last value from the cache.

## shareReplay with refCount

```ts
import { interval, Observable, take, timer, shareReplay } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  const log = (...parts: unknown[]) => console.log(scheduler.now(), ...parts);
  const source = (name: string) =>
    new Observable<number>((subscriber) => {
      log(name, 'connect');
      const sub = interval(100).pipe(take(3)).subscribe(subscriber);
      return () => {
        log(name, 'teardown');
        sub.unsubscribe();
      };
    });

  const cached$ = source('S').pipe(shareReplay({ bufferSize: 1, refCount: true }));

  const a = cached$.subscribe((v) => log('A', v));
  timer(150).subscribe(() => a.unsubscribe()); // the source is torn down
  timer(500).subscribe(() => cached$.subscribe((v) => log('B', v)));
});
```

```text
0 S connect
100 A 0
150 S teardown
500 S connect
600 B 0
700 B 1
800 B 2
800 S teardown
```

The source subscription was closed and reopened. For endless sources this is usually what you want: `refCount: false` would leave them running forever.

## A delayed reset

```ts
import { interval, Observable, take, timer, ReplaySubject, share } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  const log = (...parts: unknown[]) => console.log(scheduler.now(), ...parts);
  const source = (name: string) =>
    new Observable<number>((subscriber) => {
      log(name, 'connect');
      const sub = interval(100).pipe(take(3)).subscribe(subscriber);
      return () => {
        log(name, 'teardown');
        sub.unsubscribe();
      };
    });

  const shared$ = source('S').pipe(
    share({
      connector: () => new ReplaySubject<number>(1),
      resetOnRefCountZero: () => timer(100), // grace period
    }),
  );

  const a = shared$.subscribe((v) => log('A', v));
  timer(150).subscribe(() => a.unsubscribe());
  timer(180).subscribe(() => {
    const b = shared$.subscribe((v) => log('B', v)); // within the grace period
    timer(10).subscribe(() => b.unsubscribe());
  });
});
```

```text
0 S connect
100 A 0
180 B 0
290 S teardown
```

The subscriber returning in time got the cache without a new connection; after it left, the source was torn down 100 ms later.

## Related materials

- [Expert theory](expert.en.md)
- [06 · Higher-order mapping](../../modules/06-higher-order-mapping/overview.en.md)
- [01 · Observables and subscriptions](../../modules/01-observables-and-subscriptions/overview.en.md)
- [Closures](../../../javascript/modules/10-closures-and-functional/overview.en.md)

## Sources

- [Руководство по Subject](https://rxjs.dev/guide/subject)
- [share](https://rxjs.dev/api/operators/share)
- [shareReplay](https://rxjs.dev/api/operators/shareReplay)
- [connectable](https://rxjs.dev/api/index/function/connectable)
- [BehaviorSubject](https://rxjs.dev/api/index/class/BehaviorSubject)
