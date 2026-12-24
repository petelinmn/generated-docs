---
title: "05 · Combining streams: basics"
lang: en
track: rxjs
kind: module
doc: basics
slug: 05-combination
part: 2
tags: [rxjs, operators, combination, forkjoin]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 05 · Combining streams: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

A single stream rarely solves a task: a page is assembled from several requests and a result depends on several filters. The [operators](../03-basic-operators/basics.en.md) and [time](../04-time-operators/basics.en.md) from earlier modules worked with one stream. By the end of the module the reader can:

- combine streams into one (`merge`) or line them up one after another (`concat`);
- combine latest values (`combineLatest`, `withLatestFrom`), pairs by order (`zip`) and the result of parallel requests (`forkJoin`);
- pick the fastest source (`race`).

## The model: merging rivers and assembling an order

Combination operators differ in **when** the result is emitted. `merge` is merging rivers: values go as they arrive. `concat` is a queue: the second stream starts after the first completes. `combineLatest` is a scoreboard: it shows the latest values of each source and updates on any change. `zip` is a zipper: the n-th value with the n-th. `forkJoin` is assembling an order: it waits until all sources complete and emits the result once. `withLatestFrom` is a main stream peeking at the latest value of a side one. `race` is a race: the first wins and the others are cancelled.

```mermaid
flowchart TD
  A[merge: as values arrive] --> R[result]
  B[concat: one after another] --> R
  C[combineLatest: latest of each] --> R
  D[forkJoin: last of each at the end] --> R
  E[race: the first wins] --> R
```

## How to read the examples

The examples use two streams: `letters$` emits A, B, C at 100, 200, 300 ms; `numbers$` emits 1 and 2 at 150 and 350 ms.

## merge and concat

```ts
import { concat, merge, map, take, timer } from 'rxjs';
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
  merge(letters$, numbers$).subscribe(show('merge'));
  concat(letters$, numbers$).subscribe(show('concat'));
});
```

```text
 100 merge "A"
 100 concat "A"
 150 merge 1
 200 merge "B"
 200 concat "B"
 300 merge "C"
 300 concat "C"
 350 merge 2
 350 merge complete
 450 concat 1
 650 concat 2
 650 concat complete
```

`concat` subscribes to the second stream only after the first completes, so the `numbers$` schedule starts over.

## combineLatest

```ts
import { combineLatest, map, take, timer } from 'rxjs';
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
  combineLatest([letters$, numbers$]).subscribe(show('latest'));
});
```

```text
 150 latest ["A",1]
 200 latest ["B",1]
 300 latest ["C",1]
 350 latest ["C",2]
 350 latest complete
```

The value A produced no result: `numbers$` had emitted nothing yet.

## forkJoin

```ts
import { delay, forkJoin, of } from 'rxjs';

const user$ = of({ name: 'Ann' }).pipe(delay(20));
const orders$ = of(1, 2, 3).pipe(delay(10)); // only the last value is kept

forkJoin({ user: user$, lastOrder: orders$ }).subscribe({
  next: (result) => console.log(JSON.stringify(result)),
  complete: () => console.log('complete'),
});
```

```text
{"user":{"name":"Ann"},"lastOrder":3}
complete
```

`forkJoin` resembles `Promise.all`: it takes the last value of each after completion.

## zip, withLatestFrom, race

```ts
import { zip, map, take, timer } from 'rxjs';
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
  zip(letters$, numbers$).subscribe(show('zip'));
});
```

```text
 150 zip ["A",1]
 350 zip ["B",2]
 350 zip complete
```

```ts
import { withLatestFrom, map, take, timer } from 'rxjs';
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
  letters$.pipe(withLatestFrom(numbers$)).subscribe(show('letters drive'));
  numbers$.pipe(withLatestFrom(letters$)).subscribe(show('numbers drive'));
});
```

```text
 150 numbers drive [1,"A"]
 200 letters drive ["B",1]
 300 letters drive ["C",1]
 300 letters drive complete
 350 numbers drive [2,"C"]
 350 numbers drive complete
```

```ts
import { race, map, take, timer } from 'rxjs';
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
  race(numbers$, letters$).subscribe(show('race'));
});
```

```text
 100 race "A"
 200 race "B"
 300 race "C"
 300 race complete
```

`race` picks the stream that notifies first and unsubscribes from the rest.

## A scenario: a shop page

A page is assembled from several independent sources: profile, cart and offers data load in parallel; the product list depends on two filters; the answer is taken from the cache or the network, whichever is faster. The time is virtual.

```ts
import { combineLatest, forkJoin, map, merge, of, race, delay, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
const now = () => String(scheduler.now()).padStart(4);
const at = <T>(ms: number, value: T) => timer(ms).pipe(map(() => value));

scheduler.run(() => {
  // 1. forkJoin: load the page data in parallel, render when ALL parts are ready
  forkJoin({
    user: of('Ann').pipe(delay(120)),
    cart: of(3).pipe(delay(200)),
    offers: of('spring sale').pipe(delay(80)),
  }).subscribe((page) => console.log(now(), 'page ready ->', JSON.stringify(page)));

  // 2. combineLatest: a product list depends on two filters; recompute on any change
  const category$ = merge(at(0, 'books'), at(500, 'music'));
  const sort$ = merge(at(100, 'price'), at(300, 'rating'));
  combineLatest([category$, sort$]).subscribe(([c, s]) =>
    console.log(now(), 'query ->', `${c} sorted by ${s}`));

  // 3. race: take the answer of whoever is faster, the cache or the network
  const cache$ = at(30, 'from cache');
  const network$ = at(250, 'from network');
  race(network$, cache$).subscribe((v) => console.log(now(), 'data ->', v));
});
```

```text
  30 data -> from cache
 100 query -> books sorted by price
 200 page ready -> {"user":"Ann","cart":3,"offers":"spring sale"}
 300 query -> books sorted by rating
 500 query -> music sorted by rating
```

### Walkthrough

- `forkJoin` waits for all sources to complete and emits an object with the last value of each: the page is ready at 200 ms when the slowest part (the cart) arrived. Like `Promise.all` it ends with an error if any source fails.
- `combineLatest` emits nothing until each source has sent at least one value (the first query is at 100 after `price`) and then emits a new combination on every value of any source: `rating` at 300 and `music` at 500 gave new queries.
- `race` subscribes to both streams and the cache answered first (30 ms): the rest are unsubscribed and the network answer never arrives.
- `merge` in the example combines two streams into one to set up the schedule of values "`books` at 0, `music` at 500".

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| values of several events in one handler | `merge` | separate subscriptions |
| strictly in turn (steps in order) | `concat` | `merge` |
| a result depends on several changing values (filters, a form) | `combineLatest` | `zip` |
| several requests, all must be awaited | `forkJoin` | `combineLatest` (emits intermediate ones) |
| the main stream with the latest value of another | `withLatestFrom` | `combineLatest` (also triggers from the second) |
| the fastest of sources (cache or network, mirrors) | `race` | `forkJoin` |

Comparison with analogues: `forkJoin` is the analogue of `Promise.all` ([asynchronous JavaScript](../../../javascript/modules/12-promises-and-async-await/basics.en.md)) and `race` of `Promise.race`; `combineLatest` and `merge` have no `Promise` analogues because they work with many values. For single requests `Promise.all` is simpler; streams are needed when values arrive over time. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What does `combineLatest` emit if `sort$` never sends a value?
2. Why does `forkJoin` not suit an endless stream?
3. What does `zip` give if one stream emitted three values and the other two?

<details>
<summary>Answers</summary>

1. Nothing: `combineLatest` waits for at least one value from each source.
2. `forkJoin` emits the result only when all sources complete; an endless one never completes and there will be no result.
3. Two pairs: the extra value of the first stream stays without a pair and the stream completes together with the shorter one.

</details>

## Summary

- `merge` passes values as they arrive and `concat` subscribes to the next stream after the previous completes.
- `combineLatest` emits a combination of the latest values on every new one but only once all have values.
- `forkJoin` emits the last value of each stream once after all complete (like `Promise.all`).
- `zip` links values by order and `withLatestFrom` adds the latest value of a side stream to the main one.
- `race` keeps the fastest source and unsubscribes from the others.

**Next:** how to start a new stream for each value (a request per input) and what to do about request races — in [module 06](../06-higher-order-mapping/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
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
