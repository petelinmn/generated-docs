---
title: "11 · Custom operators and internals: expert"
lang: en
track: rxjs
kind: module
doc: expert
slug: 11-custom-operators
part: 3
tags: [rxjs, operators, internals, backpressure]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 11 · Custom operators and internals: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Subscription order, overload and unhandled errors.

## Subscription and delivery order

```ts
import { Observable } from 'rxjs';

// A minimal map, to show the order of subscription and delivery.
const myMap =
  <T, R>(name: string, project: (value: T) => R) =>
  (source$: Observable<T>) =>
    new Observable<R>((subscriber) => {
      console.log('subscribe', name);
      const subscription = source$.subscribe({
        next: (value) => {
          console.log('next', name);
          subscriber.next(project(value));
        },
        error: (error) => subscriber.error(error),
        complete: () => subscriber.complete(),
      });
      return () => subscription.unsubscribe();
    });

const source$ = new Observable<number>((subscriber) => {
  console.log('subscribe source');
  subscriber.next(1);
});

source$.pipe(myMap('A', (x) => x), myMap('B', (x) => x)).subscribe();
```

```text
subscribe B
subscribe A
subscribe source
next A
next B
```

Subscribing goes bottom-up, values flow top-down.

## Overload

```ts
import { concatMap, exhaustMap, from, interval, map, take, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  // The producer is ten times faster than the consumer.
  const fast$ = interval(10).pipe(take(30));
  const slow = (v: number) => timer(100).pipe(map(() => v));

  const queued: number[] = [];
  fast$.pipe(concatMap(slow)).subscribe({
    next: (v) => queued.push(v),
    complete: () => console.log('concatMap:', queued.length, 'values, done at', scheduler.now()),
  });

  const dropped: number[] = [];
  fast$.pipe(exhaustMap(slow)).subscribe({
    next: (v) => dropped.push(v),
    complete: () => console.log('exhaustMap:', dropped.join(','), 'done at', scheduler.now()),
  });
});
```

```text
exhaustMap: 0,11,22 done at 330
concatMap: 30 values, done at 3010
```

The producer does not slow down: `concatMap` builds a queue, `exhaustMap` loses values. Choose deliberately.

## Pull versus push

```ts
// An async generator is pull-based: it runs only when asked.
async function* numbers() {
  for (let i = 1; i <= 3; i++) {
    console.log('produce', i);
    yield i;
  }
}

for await (const n of numbers()) {
  await new Promise((resolve) => setTimeout(resolve, 5)); // slow consumer
  console.log('consume', n);
}
```

```text
produce 1
consume 1
produce 2
consume 2
produce 3
consume 3
```

```ts
import { concatMap, delay, from, of } from 'rxjs';

async function* numbers() {
  for (let i = 1; i <= 3; i++) {
    console.log('produce', i);
    yield i;
  }
}

// The consumer is just as slow, but RxJS does not wait for it.
from(numbers())
  .pipe(concatMap((n) => of(n).pipe(delay(5))))
  .subscribe((v) => console.log('consume', v));
```

```text
produce 1
produce 2
produce 3
consume 1
consume 2
consume 3
```

In the first case the next value is produced only once the consumer is free. In the second `from` takes values without waiting for the slow `concatMap`, and they pile up in its queue.

## Unhandled errors

```ts
import { config, of } from 'rxjs';

config.onUnhandledError = (error: Error) => console.log('global handler:', error.message);

of(1).subscribe(() => {
  throw new Error('bug in next');
});
console.log('script continues');
```

```text
script continues
global handler: bug in next
```

## Reference

| Part | Purpose |
|---|---|
| `OperatorFunction<T, R>` | the operator type |
| `MonoTypeOperatorFunction<T>` | an operator keeping the type |
| `UnaryFunction<T, R>` | the general result of `pipe` |
| `pipe(a, b)` | function composition |
| `subscriber.closed` | the subscription is already closed |
| `subscriber.add(fn)` | extra cleanup |
| `config.onUnhandledError` | catches what nobody handled |
| `config.onStoppedNotification` | notifications after termination |

The function given to `new Observable` may return a function, a `Subscription` or nothing. The internal `operate` and `createOperatorSubscriber`, on which built-in operators are written, are not public API. `Observable.lift` is internal too.

> ⚠️ Check: `UnaryFunction`, `subscriber.add`, `onStoppedNotification` and the notes on internals come from the documentation and the source; they were not run here.

## Pitfalls

- A variable outside `defer` or the constructor is shared by all subscriptions.
- Forgetting to return the subscription from `new Observable` leaves the source running.
- A synchronous source may emit everything before you hold the subscription object.
- Without forwarding `error` the error goes to the global handler and your stream stays silent.
- An exception in your own `next` callback is worth catching and passing to `subscriber.error`.
- An endless synchronous loop without checking `closed` cannot be stopped even by `take`.
- An operator that mutates input objects breaks other subscribers of the same source.

> ⚠️ Check: These points follow from how `Observable` works; they were not run separately here.

## Interview questions

<details><summary>1. What is an operator?</summary>

A function from `Observable` to `Observable`.

→ [basics](basics.en.md#an-operator-is-a-function)

</details>

<details><summary>2. The easiest way to make one?</summary>

Compose with `pipe`.

→ [basics](basics.en.md#composing-with-pipe)

</details>

<details><summary>3. Does `pipe` change the source?</summary>

No.

→ [basics](basics.en.md#pipe-creates-a-new-stream)

</details>

<details><summary>4. What must be forwarded from the source?</summary>

`next`, `error`, `complete`.

→ [advanced](advanced.en.md#new-observable)

</details>

<details><summary>5. Where to keep state?</summary>

Inside the subscribe function or `defer`.

→ [advanced](advanced.en.md#state-per-subscription)

</details>

<details><summary>6. When does teardown run?</summary>

On unsubscribe, error and completion.

→ [advanced](advanced.en.md#releasing-resources)

</details>

<details><summary>7. What follows `complete`?</summary>

Nothing.

→ [advanced](advanced.en.md#the-contract)

</details>

<details><summary>8. In what order do operators subscribe?</summary>

Bottom-up.

→ [expert](expert.en.md#subscription-and-delivery-order)

</details>

<details><summary>9. Does RxJS have backpressure?</summary>

Not built in; operators regulate it.

→ [expert](expert.en.md#overload)

</details>

<details><summary>10. Where does an unhandled error go?</summary>

To `config.onUnhandledError`, or it is rethrown.

→ [expert](expert.en.md#unhandled-errors)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [01 · Observables and subscriptions](../../modules/01-observables-and-subscriptions/overview.en.md)
- [10 · Schedulers](../../modules/10-schedulers/overview.en.md)
- [Iterators and generators](../../../javascript/modules/11-iterators-and-generators/overview.en.md)

## Sources

- [Операторы](https://rxjs.dev/guide/operators)
- [Observable](https://rxjs.dev/guide/observable)
- [config](https://rxjs.dev/api/index/const/config)
