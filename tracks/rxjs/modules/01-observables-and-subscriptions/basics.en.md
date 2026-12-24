---
title: "01 · Observables and subscriptions: basics"
lang: en
track: rxjs
kind: module
doc: basics
slug: 01-observables-and-subscriptions
part: 1
tags: [rxjs, observables, subscriptions, reactive-programming]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 01 · Observables and subscriptions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

This module opens the track: it starts working with streams of values over time. In [JavaScript](../../../javascript/modules/12-promises-and-async-await/basics.en.md) an event or request result is a callback or a `Promise` that gives one value once. But user input, a web socket and a timer give many values over time. By the end of the module the reader can:

- create an `Observable` and subscribe with an observer;
- explain that an `Observable` is lazy and cold (each subscription runs the producer again);
- stop a subscription and release resources with a returned cleanup function;
- tell a synchronous source from an asynchronous one and tell the three notification kinds (`next`, `error`, `complete`).

## The model: a radio station and listeners

An `Observable` is a description of "how to get values", like a radio programme schedule: while nobody has switched on a receiver nothing sounds. A **subscription** is switching on the receiver: the producer starts and each listener gets their own broadcast from the beginning. An **observer** is an object with three handlers: `next` (a new value), `error` (an error, end of stream) and `complete` (a normal end of stream). After `error` or `complete` there will be no more values. **Teardown** is a function the producer returns: it is called on unsubscribe or completion and releases timers, sockets and handlers.

```mermaid
sequenceDiagram
  participant S as Subscriber
  participant O as Observable
  participant P as Producer
  S->>O: subscribe(observer)
  O->>P: run the producer function
  P-->>S: next(1)
  P-->>S: next(2)
  P-->>S: complete()
  Note over P,S: teardown runs on complete or unsubscribe
```

## Observable and Observer

The function in the constructor is the producer: it receives a `subscriber` and tells it about values. The object with `next`, `error` and `complete` is the observer.

```ts
import { Observable } from 'rxjs';

const numbers$ = new Observable<number>((subscriber) => {
  subscriber.next(1);
  subscriber.next(2);
  subscriber.complete();
  subscriber.next(3); // ignored: the stream has completed
});

numbers$.subscribe({
  next: (value) => console.log('next', value),
  error: (error) => console.log('error', error),
  complete: () => console.log('complete'),
});
```

```text
next 1
next 2
complete
```

A `$` suffix is the convention for variables holding streams.

## Laziness

```ts
import { Observable } from 'rxjs';

let runs = 0;
const source$ = new Observable<number>((subscriber) => {
  runs += 1;
  console.log('producer starts, run', runs);
  subscriber.next(runs * 10);
});

console.log('declared');
source$.subscribe((v) => console.log('first got', v));
source$.subscribe((v) => console.log('second got', v));
```

```text
declared
producer starts, run 1
first got 10
producer starts, run 2
second got 20
```

Two subscriptions mean two independent executions. Such a stream is called cold.

## Synchronous or asynchronous

```ts
import { Observable, of } from 'rxjs';

console.log('before');
of('sync').subscribe((v) => console.log(v));
console.log('between');

new Observable<string>((subscriber) => {
  setTimeout(() => subscriber.next('async'), 10);
}).subscribe((v) => console.log(v));
console.log('after');
```

```text
before
sync
between
after
async
```

An `Observable` does not make code asynchronous by itself: the producer decides when a value arrives.

## Errors

```ts
import { Observable } from 'rxjs';

const failing$ = new Observable<number>((subscriber) => {
  subscriber.next(1);
  throw new Error('source failed'); // becomes an error notification
});

failing$.subscribe({
  next: (v) => console.log('next', v),
  error: (e: Error) => console.log('error:', e.message),
  complete: () => console.log('never printed'),
});
```

```text
next 1
error: source failed
```

## Unsubscribing

```ts
import { Observable } from 'rxjs';

const ticks$ = new Observable<number>((subscriber) => {
  let n = 0;
  const id = setInterval(() => subscriber.next(++n), 10);
  return () => {
    clearInterval(id); // without this the process would never exit
    console.log('timer cleared');
  };
});

const subscription = ticks$.subscribe((n) => {
  console.log('tick', n);
  if (n === 3) subscription.unsubscribe();
});
```

```text
tick 1
tick 2
tick 3
timer cleared
```

The function returned by the producer is called on unsubscribe.

## A scenario: tracking an order status

A service polls an order status with a timer. The source is an `Observable`, each subscriber gets its own timer and the cleanup (teardown) releases it. A comparison with `Promise` is included.

```ts
import { Observable, Subscription } from 'rxjs';

// A producer for order status updates; each subscriber gets its own polling timer
function orderUpdates(orderId: number): Observable<string> {
  return new Observable<string>((subscriber) => {
    const statuses = ['created', 'paid', 'shipped', 'delivered'];
    let step = 0;
    console.log(`  [producer] polling started for order ${orderId}`);
    const id = setInterval(() => {
      subscriber.next(`order ${orderId}: ${statuses[step++]}`);
      if (step === statuses.length) subscriber.complete();
    }, 20);
    return () => {
      clearInterval(id);
      console.log(`  [teardown] polling stopped for order ${orderId}`);
    };
  });
}

// A Promise runs at once and only once; an Observable runs per subscription
const promise = new Promise<string>((resolve) => {
  console.log('promise executor runs immediately');
  resolve('done');
});
const updates$ = orderUpdates(7);
console.log('observable declared, nothing started yet');

const all = new Subscription();           // one handle to cancel several subscriptions

const watcher = updates$.subscribe({
  next: (s) => console.log('watcher:', s),
  complete: () => console.log('watcher: complete'),
});
all.add(watcher);

const impatient = updates$.subscribe((s) => {
  console.log('impatient:', s);
  if (s.endsWith('paid')) {
    console.log('impatient leaves');
    impatient.unsubscribe();             // teardown of this subscription only
  }
});
all.add(impatient);

setTimeout(() => {
  all.unsubscribe();                     // idempotent: finished subscriptions are already closed
  console.log('closed:', watcher.closed, impatient.closed);
}, 200);
```

```text
promise executor runs immediately
observable declared, nothing started yet
  [producer] polling started for order 7
  [producer] polling started for order 7
watcher: order 7: created
impatient: order 7: created
watcher: order 7: paid
impatient: order 7: paid
impatient leaves
  [teardown] polling stopped for order 7
watcher: order 7: shipped
watcher: order 7: delivered
watcher: complete
  [teardown] polling stopped for order 7
closed: true true
```

### Walkthrough

- The `Promise` executor runs immediately at creation, before any subscription, and once. The line `[producer] polling started` appears only on `subscribe`: an `Observable` is lazy and each subscription starts the producer again, so there are two timers.
- The subscriptions are independent: `impatient` left after the status `paid` and got a teardown (`polling stopped`) while `watcher` reached `delivered` and `complete`; completion also triggers cleanup.
- A `Subscription` to which both are added closes them with one `unsubscribe()` call; repeated cancellation breaks nothing. That is why in Angular and React subscriptions are collected into one object and closed when a component is destroyed.
- Without the returned cleanup function the timer would live on after the subscriber left: a leak and extra work.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a stream of values over time (input, web socket, timer) | `Observable` | `Promise` (one value) |
| one asynchronous result (a request, reading a file) | `Promise` + `async`/`await` ([JavaScript](../../../javascript/modules/12-promises-and-async-await/basics.en.md)) | `Observable` (excessive) |
| DOM events without composition | `addEventListener` | `fromEvent` |
| cancellation, retries, timeouts in a chain of events | `Observable` with operators | manual timers |
| step-by-step values on consumer demand | an async generator (`for await`) | `Observable` |

Comparison with analogues: A `Promise` starts at once, gives one value and cannot be cancelled; an `Observable` starts on subscription, gives zero or many values and is cancelled by unsubscribing. An async iterator (`for await`) is a "pull" model: the consumer asks for the next value while an `Observable` has values "pushed" by the producer. DOM events are closest to an `Observable` but without operators. More in the [advanced theory](advanced.en.md); `Observable` is used in [Angular](../../../angular/overview.en.md).

## Try it yourself

1. What does the scenario print if `all.add(impatient)` is removed and only `all.unsubscribe()` is called?
2. What happens if the producer returns no cleanup function and `unsubscribe()` is called?
3. Will `subscriber.next(3)` run after `subscriber.complete()`?

<details>
<summary>Answers</summary>

1. `impatient` has already unsubscribed itself after `paid` so the result does not change; `all.unsubscribe()` would close only `watcher` if it has not completed. But if `impatient` had not unsubscribed itself it would stay subscribed and keep receiving values.
2. The subscriber stops receiving values but the timer keeps running: a leak. The cleanup must be returned.
3. No: values after `complete` are ignored as seen in the first example (`next 3` is not printed).

</details>

## Summary

- An `Observable` is a lazy description of a stream of values; work starts on `subscribe`.
- Three notification kinds: `next` (zero or more times), `error` or `complete` (once, after which the stream is closed).
- Each subscription runs the producer again (a cold stream).
- The function returned by the producer releases resources on unsubscribe or completion.
- An `Observable` does not make code asynchronous: the producer decides when values arrive.

**Next:** how to create streams from ready values, events and timers without writing a producer by hand — in [module 02](../02-creation/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [JavaScript functions and closures](../../../javascript/modules/10-closures-and-functional/overview.en.md)
- [Asynchronous JavaScript](../../../javascript/modules/12-promises-and-async-await/overview.en.md)

## Sources

- [RxJS: Observable](https://rxjs.dev/guide/observable)
- [RxJS: Observer](https://rxjs.dev/guide/observer)
- [RxJS: Subscription](https://rxjs.dev/guide/subscription)
- [firstValueFrom](https://rxjs.dev/api/index/function/firstValueFrom)
- [Deprecated subscribe arguments](https://rxjs.dev/deprecations/subscribe-arguments)
- [Deprecated toPromise](https://rxjs.dev/deprecations/to-promise)
