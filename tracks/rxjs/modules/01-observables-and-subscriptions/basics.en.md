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
updated: 2026-12-08
---

# 01 · Observables and subscriptions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

First streams and subscriptions.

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
