---
title: "01 · Observables and subscriptions"
lang: en
track: rxjs
kind: module
doc: overview
slug: 01-observables-and-subscriptions
part: 1
levels: [1, 2, 3, 4]
tags: [rxjs, observables, subscriptions, reactive-programming]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# 01 · Observables and subscriptions

🌐 [Русский](overview.ru.md) · **English**

> An `Observable` is a description of how to obtain values. Nothing happens until you subscribe; a subscription starts a separate execution and lets you cancel it.

## In short

Subscribing, completion, errors, unsubscribing and the bridge to promises were checked by running RxJS 7.8.2.

## Key ideas

- An `Observable` is lazy: every `subscribe` runs the producer again.
- Three notifications: `next`, `error`, `complete`; nothing follows the last two.
- Values may arrive synchronously or later.
- A teardown function releases resources.
- Unsubscribing is the cancellation a `Promise` does not have.

## Minimal example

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

## When to use and when not

| Task | Use |
|---|---|
| A single request result | `Promise` and `await` |
| Many values over time | `Observable` |
| Cancellation and retry needed | `Observable` |
| A library already returns an `Observable` | stay with it to the end of the chain |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | Observable, Observer, subscribe, unsubscribe |
| [2. Advanced theory](advanced.en.md) | teardown, promises, unhandled errors |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rxjs 01-observables-and-subscriptions level 5` |
| 6. Tests | not created yet — `/learn rxjs 01-observables-and-subscriptions level 6` |

## Related materials

- [JavaScript functions and closures](../../../javascript/modules/10-closures-and-functional/overview.en.md)
- [Asynchronous JavaScript](../../../javascript/modules/12-promises-and-async-await/overview.en.md)
- [RxJS creating streams](../02-creation/overview.en.md)
- [RxJS basic operators](../03-basic-operators/overview.en.md)
- [RxJS subjects and sharing](../07-subjects-and-sharing/overview.en.md)
- [RxJS custom operators and internals](../11-custom-operators/overview.en.md)
