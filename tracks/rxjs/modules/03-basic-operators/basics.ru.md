---
title: "03 · Базовые операторы: базовая теория"
lang: ru
track: rxjs
kind: module
doc: basics
slug: 03-basic-operators
part: 1
tags: [rxjs, operators, filtering, transformation]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 03 · Базовые операторы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Конвейер и основные операторы.

## pipe, map, filter

```ts
import { filter, map, of } from 'rxjs';

const source$ = of(1, 2, 3, 4, 5);
const squaresOfOdd$ = source$.pipe(
  filter((x) => x % 2 === 1),
  map((x) => x * x),
);

squaresOfOdd$.subscribe((v) => console.log(v));
source$.subscribe((v) => console.log('source is unchanged:', v));
```

```text
1
9
25
source is unchanged: 1
source is unchanged: 2
source is unchanged: 3
source is unchanged: 4
source is unchanged: 5
```

## Как идут значения

```ts
import { filter, map, of, tap } from 'rxjs';

of(1, 2, 3)
  .pipe(
    tap((x) => console.log('in', x)),
    filter((x) => x !== 2),
    map((x) => x * 10),
    tap((x) => console.log('  out', x)),
  )
  .subscribe();
```

```text
in 1
  out 10
in 2
in 3
  out 30
```

В отличие от методов массива, здесь не создаётся промежуточных коллекций.

## scan и reduce

```ts
import { of, reduce, scan, toArray } from 'rxjs';

const payments$ = of(10, 25, 5);

payments$.pipe(scan((total, x) => total + x, 0)).subscribe((v) => console.log('scan', v));
payments$.pipe(reduce((total, x) => total + x, 0)).subscribe((v) => console.log('reduce', v));
payments$.pipe(toArray()).subscribe((v) => console.log('toArray', v));
```

```text
scan 10
scan 35
scan 40
reduce 40
toArray [ 10, 25, 5 ]
```

`reduce` и `toArray` ждут завершения: на бесконечном потоке они ничего не выдадут.

## take, skip, first, last

```ts
import { first, last, Observable, skip, take, takeLast, takeWhile } from 'rxjs';

const source$ = new Observable<number>((subscriber) => {
  for (const x of [1, 2, 3, 4, 1]) {
    if (subscriber.closed) return;
    subscriber.next(x);
  }
  subscriber.complete();
});
const show = (name: string) => (v: number) => console.log(name, v);

source$.pipe(take(2)).subscribe(show('take'));
source$.pipe(takeWhile((x) => x < 3)).subscribe(show('takeWhile'));
source$.pipe(takeWhile((x) => x < 3, true)).subscribe(show('takeWhile inclusive'));
source$.pipe(takeLast(2)).subscribe(show('takeLast'));
source$.pipe(skip(3)).subscribe(show('skip'));
source$.pipe(first((x) => x > 1)).subscribe(show('first'));
source$.pipe(last()).subscribe(show('last'));
```

```text
take 1
take 2
takeWhile 1
takeWhile 2
takeWhile inclusive 1
takeWhile inclusive 2
takeWhile inclusive 3
takeLast 4
takeLast 1
skip 4
skip 1
first 2
last 1
```

## Ошибки в операторах

```ts
import { map, of } from 'rxjs';

of(1, 2, 3)
  .pipe(
    map((x) => {
      if (x === 2) throw new Error('cannot handle 2');
      return x;
    }),
  )
  .subscribe({
    next: (v) => console.log(v),
    error: (e: Error) => console.log('error:', e.message),
    complete: () => console.log('complete'),
  });
```

```text
1
error: cannot handle 2
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [01 · Observable и подписки](../../modules/01-observables-and-subscriptions/overview.ru.md)
- [02 · Создание потоков](../../modules/02-creation/overview.ru.md)
- [Массивы и коллекции в JavaScript](../../../javascript/modules/07-arrays-and-collections/overview.ru.md)

## Источники

- [Operators guide](https://rxjs.dev/guide/operators)
- [scan](https://rxjs.dev/api/operators/scan)
- [takeUntil](https://rxjs.dev/api/operators/takeUntil)
- [distinctUntilChanged](https://rxjs.dev/api/operators/distinctUntilChanged)
- [first](https://rxjs.dev/api/operators/first)
- [filter](https://rxjs.dev/api/operators/filter)
