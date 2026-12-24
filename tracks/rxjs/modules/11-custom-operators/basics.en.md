---
title: "11 · Custom operators and internals: basics"
lang: en
track: rxjs
kind: module
doc: basics
slug: 11-custom-operators
part: 3
tags: [rxjs, operators, internals, backpressure]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 11 · Custom operators and internals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

The built-in operators from [modules 03–08](../03-basic-operators/basics.en.md) are not always enough: the same chains repeat across a project. By the end of the module the reader can:

- understand that an operator is an ordinary function from `Observable` to `Observable`;
- assemble a custom operator from existing ones with `pipe` and type it;
- write an operator from scratch with `new Observable` and fulfil its duties: pass on `error` and `complete` and return cleanup.

## The model: an adapter

An operator is an adapter between two sockets: it takes a stream and returns a new one. So an "operator" is a function of the form `(source$) => Observable`. An operator factory (for example `retryWithBackoff(3, 100)`) takes parameters and returns such a function. A composite operator is made of other operators with `pipe()`. A low-level operator subscribes to the source inside `new Observable` and is responsible for passing notifications on and for unsubscribing.

```mermaid
flowchart LR
  S["source$"] --> O["operator: (source$) => Observable"]
  O --> R["new Observable"]
  P["parameters"] --> F["factory: retryWithBackoff(3, 100)"]
  F --> O
```

## An operator is a function

```ts
import { map, Observable, of } from 'rxjs';

// An operator is a function from Observable to Observable.
const double = (source$: Observable<number>) => source$.pipe(map((x) => x * 2));

of(1, 2).pipe(double, double).subscribe((v) => console.log(v));
```

```text
4
8
```

## Composing with pipe

```ts
import { filter, from, map, type OperatorFunction, pipe, toArray } from 'rxjs';

// A custom operator is usually just a named pipe().
const lengthsAbove = (min: number): OperatorFunction<string, number> =>
  pipe(
    map((s: string) => s.length),
    filter((n) => n > min),
  );

from(['a', 'abc', 'abcde'])
  .pipe(lengthsAbove(2), toArray())
  .subscribe((v) => console.log(v.join(' ')));
```

```text
3 5
```

## Types

```ts
import { filter, from, type MonoTypeOperatorFunction, type OperatorFunction, tap, toArray } from 'rxjs';

const debug = <T>(label: string): MonoTypeOperatorFunction<T> => tap((v) => console.log(label, v));

const compact = <T>(): OperatorFunction<T | null | undefined, T> =>
  filter((v): v is T => v !== null && v !== undefined);

from([1, null, 0, undefined])
  .pipe(compact(), debug('seen'), toArray())
  .subscribe((v: number[]) => console.log(v.join(' ')));
```

```text
seen 1
seen 0
1 0
```

`MonoTypeOperatorFunction<T>` keeps the type, `OperatorFunction<T, R>` changes it.

## pipe creates a new stream

```ts
import { map, Observable, of } from 'rxjs';

const source$ = of(1);
const mapped$ = source$.pipe(map((x) => x));

console.log(mapped$ === source$, mapped$ instanceof Observable);
console.log(source$.pipe() === source$);
```

```text
false true
true
```

## A scenario: operators for a shop application

Three ways to write an operator from simple to complex: assemble from existing ones (`retryWithBackoff`), add types (`paidAmounts`) and write from scratch with `new Observable` (`everyNth`). The time is virtual.

```ts
import { Observable, type MonoTypeOperatorFunction, type OperatorFunction, catchError, defer, filter, from, interval, map, of, pipe, retry, take, throwError, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

// 1. An operator from existing ones: retry with growing pauses (100, 200, 400 ... ms)
const retryWithBackoff = <T>(retries: number, baseMs: number): MonoTypeOperatorFunction<T> =>
  retry({ count: retries, delay: (_e, n) => timer(baseMs * 2 ** (n - 1)) });

// 2. A typed operator: keep only paid orders and return their amounts
interface Order { id: number; paid: boolean; amount: number }
const paidAmounts = (): OperatorFunction<Order, number> =>
  pipe(filter((o: Order) => o.paid), map((o) => o.amount));

// 3. An operator from scratch: every n-th value. It must pass errors and completion on
//    and return the teardown, otherwise the source is never unsubscribed.
const everyNth = <T>(n: number): MonoTypeOperatorFunction<T> => (source$) =>
  new Observable<T>((subscriber) => {
    let index = 0;
    const subscription = source$.subscribe({
      next: (value) => { if (++index % n === 0) subscriber.next(value); },
      error: (e) => subscriber.error(e),
      complete: () => subscriber.complete(),
    });
    return () => { console.log('  everyNth: unsubscribed from the source'); subscription.unsubscribe(); };
  });

new TestScheduler(() => {}).run(() => {
  let attempt = 0;
  const flaky$ = defer(() => (++attempt < 4 ? throwError(() => new Error('503')) : of('ok')));
  flaky$.pipe(retryWithBackoff(3, 100), catchError(() => of('gave up'))).subscribe((v) => console.log('backoff result:', v, `after ${attempt} attempts`));

  from([
    { id: 1, paid: true, amount: 40 },
    { id: 2, paid: false, amount: 15 },
    { id: 3, paid: true, amount: 25 },
  ] satisfies Order[]).pipe(paidAmounts()).subscribe((v) => console.log('paid amount:', v));

  interval(10).pipe(everyNth(3), take(2)).subscribe((v) => console.log('every 3rd tick index:', v));
});
```

```text
paid amount: 40
paid amount: 25
every 3rd tick index: 2
every 3rd tick index: 5
  everyNth: unsubscribed from the source
backoff result: ok after 4 attempts
```

### Walkthrough

- `retryWithBackoff` is a function returning a ready operator: the parameters (the number of retries, the base pause) are fixed at creation. The pauses grow as 100, 200, 400 ms; the result `ok` arrived after the fourth attempt at the 700 ms mark of virtual time.
- `paidAmounts` assembles `filter` and `map` with `pipe` and declares the types `OperatorFunction<Order, number>`: the compiler knows orders go in and numbers come out. For operators that do not change the type there is `MonoTypeOperatorFunction<T>`.
- `everyNth` is written from scratch and shows three duties of a real operator: pass on `error` and `complete`, emit no values after completion and **return a cleanup function**. The message `unsubscribed from the source` appeared when `take(2)` closed the stream: without the returned cleanup the `interval` timer would have kept running.
- The rule: first try to assemble an operator from existing ones; `new Observable` is needed when the logic cannot be expressed otherwise.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| the same chain of operators in several places | a named operator with `pipe` | copying the chain |
| an "input → output" type is needed | `OperatorFunction`, `MonoTypeOperatorFunction` | `any` |
| logic that existing operators cannot express | an operator with `new Observable` | nested subscriptions in `subscribe` |
| a one-off transformation | an ordinary chain in `pipe` | a separate operator |
| repeated Angular logic | an operator or a signal/`toSignal` | duplication in components |

Comparison with analogues: A named `pipe` is simpler and safer than an operator from scratch: the latter easily forgets unsubscribing and passing errors on. Higher-order functions in [JavaScript](../../../javascript/modules/10-closures-and-functional/basics.en.md) solve the same task for ordinary functions; generators ([iterators and generators](../../../javascript/modules/11-iterators-and-generators/basics.en.md)) for pull streams. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What does `retryWithBackoff(3, 100)` do if the source fails five times in a row?
2. What happens to `everyNth` if `return () => …` is removed from `new Observable`?
3. Why does `source$.pipe()` without arguments return the same object?

<details>
<summary>Answers</summary>

1. After three retries (four attempts) the last error goes to the subscriber: `retry` with `count: 3` gives up.
2. The source stops being unsubscribed when the subscriber finishes: the `interval` timer keeps running and values go nowhere — a leak.
3. An empty `pipe()` returns the source itself: there is no chain of operators and nothing to create a new stream from.

</details>

## Summary

- An operator is a function `(source$) => Observable`; an operator factory returns such a function.
- A composite operator is made of existing ones with `pipe()`; the types are `OperatorFunction<T, R>` and `MonoTypeOperatorFunction<T>`.
- An operator from scratch with `new Observable` must pass on `error` and `complete` and return a cleanup function.
- Existing operators are tried first and one's own are written only after.
- `pipe` creates a new stream and the source does not change.

**Next:** which traps occur in practice and how to avoid them — in [module 12](../12-patterns-and-pitfalls/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [01 · Observables and subscriptions](../../modules/01-observables-and-subscriptions/overview.en.md)
- [10 · Schedulers](../../modules/10-schedulers/overview.en.md)
- [Iterators and generators](../../../javascript/modules/11-iterators-and-generators/overview.en.md)

## Sources

- [Операторы](https://rxjs.dev/guide/operators)
- [Observable](https://rxjs.dev/guide/observable)
- [config](https://rxjs.dev/api/index/const/config)
