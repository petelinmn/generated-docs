---
title: "07 · Subject и разделение потока: продвинутая теория"
lang: ru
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

# 07 · Subject и разделение потока: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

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

Источник подключён один раз; опоздавший `B` не получил значение 0.

## Когда подписчиков не осталось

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

По умолчанию `share` отписывается от источника, а следующий подписчик начинает заново.

## shareReplay без refCount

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

Источник доработал без подписчиков, и `B` получил последнее значение из кэша.

## shareReplay с refCount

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

Подписка на источник закрыта и открыта заново. Для бесконечных источников это то, что обычно нужно: `refCount: false` оставил бы их работать навсегда.

## Отсрочка сброса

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

Вернувшийся вовремя подписчик получил кэш без нового подключения; после его ухода источник отключился через 100 мс.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [06 · Операторы высшего порядка](../../modules/06-higher-order-mapping/overview.ru.md)
- [01 · Observable и подписки](../../modules/01-observables-and-subscriptions/overview.ru.md)
- [Замыкания](../../../javascript/modules/10-closures-and-functional/overview.ru.md)

## Источники

- [Руководство по Subject](https://rxjs.dev/guide/subject)
- [share](https://rxjs.dev/api/operators/share)
- [shareReplay](https://rxjs.dev/api/operators/shareReplay)
- [connectable](https://rxjs.dev/api/index/function/connectable)
- [BehaviorSubject](https://rxjs.dev/api/index/class/BehaviorSubject)
