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
updated: 2026-12-24
---

# 03 · Basic operators: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

Streams from [module 02](../02-creation/basics.en.md) need to be processed as conveniently as arrays with `map` and `filter` ([JavaScript arrays](../../../javascript/modules/07-arrays-and-collections/basics.en.md)). By the end of the module the reader can:

- assemble a pipeline of operators in `pipe`;
- transform, filter, accumulate (`map`, `filter`, `scan`, `reduce`) and limit (`take`, `skip`, `first`, `last`, `takeUntil`) stream values;
- drop repeats (`distinctUntilChanged`) and understand how an error inside an operator reaches the subscriber.

## The model: a factory conveyor

A value rides along a belt and at each station an **operator** processes it: one station filters, another transforms, a third counts. `pipe` connects the stations in the written order and returns a new `Observable`; the source stream does not change. Values go one by one through all operators and no intermediate arrays are created. An operator does not run until there is a subscription: the pipeline like the source stream is lazy. An error in an operator becomes an `error` notification and closes the stream.

```mermaid
flowchart LR
  S[source] --> F["filter"]
  F --> M["map"]
  M --> A["scan"]
  A --> O["subscriber"]
```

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

## A scenario: revenue from order events

Order events pass through a pipeline: keep the paid ones, take the amount, accumulate the total. Also shown are `distinctUntilChanged` (drops consecutive repeats) and `takeUntil` (stops a stream on a signal from another stream).

```ts
import { distinctUntilChanged, filter, interval, map, scan, take, takeUntil, tap, timer, from } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

interface OrderEvent { id: number; status: 'new' | 'paid' | 'cancelled'; amount: number }

const events: OrderEvent[] = [
  { id: 1, status: 'new', amount: 40 },
  { id: 1, status: 'paid', amount: 40 },
  { id: 2, status: 'paid', amount: 25 },
  { id: 3, status: 'cancelled', amount: 10 },
  { id: 4, status: 'paid', amount: 5 },
];

// Revenue pipeline: keep paid orders, take the amount, keep a running total
from(events)
  .pipe(
    filter((e) => e.status === 'paid'),
    map((e) => e.amount),
    scan((total, amount) => total + amount, 0),
  )
  .subscribe((total) => console.log('revenue so far:', total));

// distinctUntilChanged: report only changes of the status
from(['new', 'new', 'paid', 'paid', 'new'])
  .pipe(distinctUntilChanged())
  .subscribe((s) => console.log('status changed to', s));

// takeUntil: stop a ticker when a signal stream emits (virtual time makes it repeatable)
new TestScheduler(() => {}).run(() => {
  interval(10)
    .pipe(
      takeUntil(timer(35)),
      tap({ complete: () => console.log('ticker stopped by the signal') }),
    )
    .subscribe((n) => console.log('tick', n));
});
```

```text
revenue so far: 40
revenue so far: 65
revenue so far: 70
status changed to new
status changed to paid
status changed to new
tick 0
tick 1
tick 2
ticker stopped by the signal
```

### Walkthrough

- Of the five events three are paid (`40`, `25`, `5`) so `scan` emits three running totals. Unlike `reduce` it emits a total after every value and not only at the end.
- The order of operators matters: `filter` comes before `map` and `map` gets only paid orders; swapping them would change the result.
- `distinctUntilChanged` compares a value with the previous one: the second `new` and the second `paid` are dropped and the return to `new` at the end is passed as a change.
- `takeUntil(timer(35))` completes the ticker at the 35 ms mark of virtual time: three ticks fit (10, 20, 30). Operators do not touch the source streams: each `pipe` creates a new stream.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| transform or filter stream values | `map`, `filter` | a manual `if` in `subscribe` |
| a running total over events | `scan` | an external counter variable |
| a total when a finite stream completes | `reduce`, `toArray` | `scan` (emits intermediate values) |
| the first `n` values, stopping by condition or signal | `take`, `takeWhile`, `takeUntil` | manual unsubscribing in `next` |
| suppress consecutive repeats | `distinctUntilChanged` | comparing in `subscribe` |
| processing a ready finite collection | array methods ([JavaScript](../../../javascript/modules/07-arrays-and-collections/basics.en.md)) | `Observable` (excessive) |

Comparison with analogues: RxJS operators repeat array methods (`map`, `filter`, `reduce`) but work on values arriving over time and are lazy; an array is processed whole at once. Async iterators also support `for await` but have no ready time and cancellation operators. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What does the scenario print if `filter` and `map` are swapped in the first pipeline (`map` takes `e.amount`)?
2. What does `reduce` emit instead of `scan` on the stream `10, 25, 5` and why?
3. How many ticks fit if `timer(35)` is replaced with `timer(30)`?

<details>
<summary>Answers</summary>

1. A type error: after `map` the values are numbers that have no `status`. The order of operators matters.
2. A single value 40 at the end of the stream: `reduce` waits for `complete`. On an endless stream it would emit nothing.
3. Two ticks (10 and 20): the tick at 30 coincides with the signal and when times coincide the order is determined by the subscription; do not rely on such a case.

</details>

## Summary

- `pipe` connects operators into a pipeline and returns a new stream; the source does not change.
- `map` and `filter` transform and select values, `scan` accumulates with intermediate totals and `reduce` gives only the total on completion.
- `take`, `takeWhile`, `takeUntil` and `first` limit the stream and complete it.
- `distinctUntilChanged` drops consecutive repeats.
- An error inside an operator becomes an `error` notification and closes the stream.

**Next:** how to work with time: wait for a pause in events, limit the rate, delay — in [module 04](../04-time-operators/basics.en.md).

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
