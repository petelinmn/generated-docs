---
title: "03 · Basic operators: basics"
lang: en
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

# 03 · Basic operators: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The pipeline and the core operators.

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

## How values travel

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

Unlike array methods, no intermediate collections are built.

## scan and reduce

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

`reduce` and `toArray` wait for completion: on an endless stream they emit nothing.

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

## Errors inside operators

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

## Related materials

- [Advanced theory](advanced.en.md)
- [01 · Observables and subscriptions](../../modules/01-observables-and-subscriptions/overview.en.md)
- [02 · Creating streams](../../modules/02-creation/overview.en.md)
- [JavaScript arrays and collections](../../../javascript/modules/07-arrays-and-collections/overview.en.md)

## Sources

- [Operators guide](https://rxjs.dev/guide/operators)
- [scan](https://rxjs.dev/api/operators/scan)
- [takeUntil](https://rxjs.dev/api/operators/takeUntil)
- [distinctUntilChanged](https://rxjs.dev/api/operators/distinctUntilChanged)
- [first](https://rxjs.dev/api/operators/first)
- [filter](https://rxjs.dev/api/operators/filter)
