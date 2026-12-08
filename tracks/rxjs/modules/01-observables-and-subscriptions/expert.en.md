---
title: "01 · Observables and subscriptions: expert"
lang: en
track: rxjs
kind: module
doc: expert
slug: 01-observables-and-subscriptions
part: 1
tags: [rxjs, observables, subscriptions, reactive-programming]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 01 · Observables and subscriptions: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). The contract, a reference and pitfalls.

## The notification contract

The sequence of notifications is `next*(error|complete)?`.

```ts
import { Observable } from 'rxjs';

new Observable<number>((subscriber) => {
  subscriber.error(new Error('first'));
  subscriber.next(1);
  subscriber.complete();
  subscriber.error(new Error('second'));
}).subscribe({
  next: (v) => console.log('next', v),
  error: (e: Error) => console.log('error', e.message),
  complete: () => console.log('complete'),
});
```

```text
error first
```

The `Subscriber` the producer receives wraps your observer: it enforces the contract and is tied to the subscription.

## Reference

| Construct | Meaning |
|---|---|
| `subscribe(fn)` | `next` only |
| `subscribe({ next, error, complete })` | an observer, every field optional |
| `subscribe()` | just start |
| `subscription.unsubscribe()` | cancel and release |
| `subscription.add(x)` | release `x` together with this subscription |
| `subscriber.closed` | the subscription is already closed |
| `firstValueFrom`, `lastValueFrom` | the first or last element as a promise |
| `from(promise)` | a promise or iterable as a stream |

The `subscribe(next, error, complete)` form with three functions is deprecated in RxJS 7, as is `toPromise()`.

## Pitfalls

- A forgotten unsubscribe from an endless stream leaks memory and keeps side effects running.
- `const sub = source$.subscribe(() => sub.unsubscribe())` crashes when the value arrives synchronously: `sub` is not assigned yet. Use `take`.
- A request wrapped as `from(fetch(url))` has already been sent: `defer` makes it lazy.
- Unsubscribing from `from(promise)` does not cancel the promise.
- An `async` function in `next` does not delay the following value, and its errors do not reach `error`.
- An exception in a `next` handler does not become an `error` notification of that subscription.

> ⚠️ Check: These points follow from the RxJS model and documentation; they were not run separately here.

## Interview questions

<details><summary>1. What notifications does an observer get?</summary>

`next`, `error`, `complete`.

→ [basics](basics.en.md#observable-and-observer)

</details>

<details><summary>2. What is a cold stream?</summary>

Each subscription runs its own producer.

→ [basics](basics.en.md#laziness)

</details>

<details><summary>3. Is an `Observable` always asynchronous?</summary>

No.

→ [basics](basics.en.md#synchronous-or-asynchronous)

</details>

<details><summary>4. How is a resource released?</summary>

Return a teardown function.

→ [basics](basics.en.md#unsubscribing)

</details>

<details><summary>5. When does teardown run?</summary>

After completion, error or unsubscribe.

→ [advanced](advanced.en.md#when-teardown-runs)

</details>

<details><summary>6. Does unsubscribing break a synchronous loop?</summary>

No, check `closed`.

→ [advanced](advanced.en.md#stopping-a-synchronous-producer)

</details>

<details><summary>7. The main differences from a `Promise`?</summary>

Laziness, many values, cancellation.

→ [advanced](advanced.en.md#observable-and-promise)

</details>

<details><summary>8. What does `firstValueFrom(EMPTY)` do?</summary>

Rejects with `EmptyError`.

→ [advanced](advanced.en.md#bridging-the-two)

</details>

<details><summary>9. Where does an error with no handler go?</summary>

It is thrown asynchronously.

→ [advanced](advanced.en.md#unhandled-errors)

</details>

<details><summary>10. Can `next` follow `error`?</summary>

No.

→ [expert](expert.en.md#the-notification-contract)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [JavaScript functions and closures](../../../javascript/modules/10-closures-and-functional/overview.en.md)
- [Asynchronous JavaScript](../../../javascript/modules/12-promises-and-async-await/overview.en.md)

## Sources

- [RxJS: Observable](https://rxjs.dev/guide/observable)
- [RxJS: Observer](https://rxjs.dev/guide/observer)
- [RxJS: Subscription](https://rxjs.dev/guide/subscription)
- [firstValueFrom](https://rxjs.dev/api/index/function/firstValueFrom)
- [Deprecated subscribe arguments](https://rxjs.dev/deprecations/subscribe-arguments)
- [Deprecated toPromise](https://rxjs.dev/deprecations/to-promise)
