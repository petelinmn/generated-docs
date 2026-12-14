---
title: "06 · Операторы высшего порядка: базовая теория"
lang: ru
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

# 06 · Операторы высшего порядка: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Четыре стратегии уплощения (flattening).

## Зачем разворачивать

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

Во всех четырёх примерах клики в 0, 100 и 500 мс, а запрос длится 300 мс.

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

Результата 1 нет: клик 2 отменил первый запрос.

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

Второй запрос начался только после первого.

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

Клик 2 пропущен: первый запрос ещё выполнялся.

## Что можно вернуть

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

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [05 · Комбинирование потоков](../../modules/05-combination/overview.ru.md)
- [04 · Операторы времени](../../modules/04-time-operators/overview.ru.md)
- [Асинхронность в JavaScript](../../../javascript/modules/12-promises-and-async-await/overview.ru.md)

## Источники

- [switchMap](https://rxjs.dev/api/operators/switchMap)
- [mergeMap](https://rxjs.dev/api/operators/mergeMap)
- [concatMap](https://rxjs.dev/api/operators/concatMap)
- [exhaustMap](https://rxjs.dev/api/operators/exhaustMap)
- [groupBy](https://rxjs.dev/api/operators/groupBy)
- [expand](https://rxjs.dev/api/operators/expand)
