---
title: "06 · Операторы высшего порядка: продвинутая теория"
lang: ru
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

# 06 · Операторы высшего порядка: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Ограничение параллельности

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

`concatMap` — это `mergeMap` с параллельностью 1.

## Отмена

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

Отмена — это отписка от внутреннего потока. HTTP-запрос прервётся, если его источник это поддерживает; уже выполненное на сервере она не откатит. Поэтому `switchMap` не подходит для записи.

## Ошибки внутренних потоков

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

Ошибка, дошедшая до внешнего конвейера, завершает его навсегда: новые значения обрабатываться не будут.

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

`groupBy` отдаёт по потоку на ключ, и их нужно разворачивать через `mergeMap`. На бесконечном потоке с растущим числом ключей группы накапливаются — есть настройка `duration`.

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

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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
