---
title: "07 · Subjects and sharing: basics"
lang: en
track: rxjs
kind: module
doc: basics
slug: 07-subjects-and-sharing
part: 2
tags: [rxjs, subject, multicasting, sharereplay]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 07 · Subjects and sharing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

So far each subscriber has started the [producer](../01-observables-and-subscriptions/basics.en.md) anew: [operators](../03-basic-operators/basics.en.md) and [`switchMap`](../06-higher-order-mapping/basics.en.md) did not change that and a request in a stream would run as many times as there are subscribers. A way to give a result to several subscribers is needed. By the end of the module the reader can:

- tell cold and hot streams apart;
- choose `Subject`, `BehaviorSubject`, `ReplaySubject` or `AsyncSubject` for a task;
- share a result (`share`, `shareReplay`) and hide writing to a `Subject` with `asObservable()`.

## The model: a radio channel and a podcast

A **cold** stream is a podcast: each listener starts the recording from the beginning. A **hot** one is radio: the broadcast goes independently of listeners and whoever tuned in later missed the start. A `Subject` is both an observer and a stream: it can be written to (`next`) and subscribed to; it turns one source into a "broadcast" for many. The kinds differ in what a **late** subscriber gets: `Subject` — nothing from the past, `BehaviorSubject` — the current value, `ReplaySubject(n)` — the last `n`, `AsyncSubject` — the last value after `complete`.

```mermaid
flowchart LR
  P[producer] --> S["Subject / share"]
  S --> A[subscriber A]
  S --> B[subscriber B]
  S --> C["late subscriber C"]
```

## A cold source

```ts
import { Observable } from 'rxjs';

let runs = 0;
const cold$ = new Observable<number>((subscriber) => {
  runs += 1;
  console.log('producer runs', runs);
  subscriber.next(runs);
  subscriber.complete();
});

cold$.subscribe((v) => console.log('A', v));
cold$.subscribe((v) => console.log('B', v));
```

```text
producer runs 1
A 1
producer runs 2
B 2
```

Each subscriber gets its own execution. An HTTP request in such a stream would be made twice.

## Subject

```ts
import { Subject } from 'rxjs';

const subject = new Subject<number>();

subject.next(0); // nobody is listening yet
subject.subscribe((v) => console.log('A', v));
subject.next(1);
subject.subscribe((v) => console.log('B', v));
subject.next(2);
subject.complete();
subject.next(3); // ignored after complete
subject.subscribe({ complete: () => console.log('C: already complete') });
```

```text
A 1
A 2
B 2
C: already complete
```

A `Subject` is hot: values flow regardless of subscribers and what was missed is not repeated.

## BehaviorSubject

```ts
import { BehaviorSubject } from 'rxjs';

const theme$ = new BehaviorSubject('light'); // needs an initial value

theme$.subscribe((v) => console.log('A', v));
theme$.next('dark');
theme$.subscribe((v) => console.log('B', v)); // gets the current value at once
console.log('value:', theme$.value);
```

```text
A light
A dark
B dark
value: dark
```

## ReplaySubject and AsyncSubject

```ts
import { AsyncSubject, ReplaySubject } from 'rxjs';

const replay$ = new ReplaySubject<number>(2); // keeps the last two
const async$ = new AsyncSubject<number>(); // only the last one, on complete

for (const s of [replay$, async$]) [1, 2, 3].forEach((v) => s.next(v));

replay$.subscribe((v) => console.log('replay', v));
async$.subscribe((v) => console.log('async', v));
console.log('completing');
async$.complete();
```

```text
replay 2
replay 3
completing
async 3
```

## Encapsulation

```ts
import { BehaviorSubject, distinctUntilChanged, map, type Observable } from 'rxjs';

class CartStore {
  readonly #items = new BehaviorSubject<readonly string[]>([]);

  // Consumers can read but cannot call next().
  readonly items$: Observable<readonly string[]> = this.#items.asObservable();
  readonly count$ = this.items$.pipe(
    map((items) => items.length),
    distinctUntilChanged(),
  );

  add(item: string): void {
    this.#items.next([...this.#items.value, item]);
  }
}

const store = new CartStore();
store.count$.subscribe((n) => console.log('count', n));
store.add('tea');
store.add('jam');
```

```text
count 0
count 1
count 2
```

Expose an `Observable` and allow changes only through methods.

## A scenario: a cart and a shared request for rates

Two tasks where values must be "distributed" to several subscribers: the cart state read by different components and an expensive request for currency rates that must not be duplicated.

```ts
import { BehaviorSubject, Observable, defer, map, shareReplay, share, timer } from 'rxjs';

// 1. A shared state: the cart. Components read it, only the store writes it.
class CartStore {
  private readonly items = new BehaviorSubject<string[]>([]);
  readonly items$: Observable<string[]> = this.items.asObservable();   // no next() for outsiders
  readonly count$ = this.items$.pipe(map((list) => list.length));

  add(product: string) {
    this.items.next([...this.items.value, product]);
  }
}

const cart = new CartStore();
cart.add('book');
cart.count$.subscribe((n) => console.log('header badge:', n));        // gets the current value at once
cart.add('pen');
cart.count$.subscribe((n) => console.log('checkout page:', n));       // a late subscriber also gets the latest
cart.add('lamp');

// 2. An expensive request used by three components
let requests = 0;
const loadRates$ = defer(() => {
  requests += 1;
  console.log('  GET /rates, request', requests);
  return timer(10).pipe(map(() => ({ usd: 1, eur: 0.9 })));
});

loadRates$.subscribe();
loadRates$.subscribe();
setTimeout(() => {
  console.log('cold, two subscribers -> requests:', requests);

  requests = 0;
  const shared$ = loadRates$.pipe(shareReplay({ bufferSize: 1, refCount: true }));
  shared$.subscribe((r) => console.log('component A got', JSON.stringify(r)));
  shared$.subscribe((r) => console.log('component B got', JSON.stringify(r)));
  setTimeout(() => {
    shared$.subscribe((r) => console.log('late component C got', JSON.stringify(r)));
    console.log('shareReplay, three subscribers -> requests:', requests);
  }, 30);
}, 40);
```

```text
header badge: 1
header badge: 2
checkout page: 2
header badge: 3
checkout page: 3
  GET /rates, request 1
  GET /rates, request 2
cold, two subscribers -> requests: 2
  GET /rates, request 1
component A got {"usd":1,"eur":0.9}
component B got {"usd":1,"eur":0.9}
late component C got {"usd":1,"eur":0.9}
shareReplay, three subscribers -> requests: 1
```

### Walkthrough

- `BehaviorSubject` stores the current value and gives it to each new subscriber: the header badge got 1 at once and the checkout page that subscribed later got the current 2. A plain `Subject` would have missed that value.
- `asObservable()` is exposed: components have no `next` and the cart can only be changed with the `add` method. This way the state is not broken from outside.
- The cold `loadRates$` with two subscribers makes two requests. `shareReplay({ bufferSize: 1, refCount: true })` starts one request for everyone and remembers the last result: subscriber C that came later got it without a request. One request instead of three in total.
- `refCount: true` closes the source when there are no subscribers left; without it `shareReplay` holds the source subscription forever.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| state read by many, the current value needed at once | `BehaviorSubject` | `Subject` (a late subscriber gets nothing) |
| events for several listeners (a message bus) | `Subject` | `BehaviorSubject` |
| one request for several subscribers | `share`, `shareReplay` | separate subscriptions (many requests) |
| a subscriber must get the last `n` values | `ReplaySubject(n)`, `shareReplay(n)` | `Subject` |
| modern state in Angular components | signals ([Angular](../../../angular/overview.en.md)) | a `BehaviorSubject` in each component |

Comparison with analogues: A `BehaviorSubject` as a store is simple and enough for small apps; Angular signals and state libraries (NgRx, Redux) add structure. `shareReplay` remembers the result and `share` does not: a late subscriber without replay starts the source anew. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What does a subscriber to a `Subject` get if it subscribes after three `next` calls?
2. Why is `asObservable()` exposed from a store and not the `BehaviorSubject` itself?
3. What happens with `shareReplay(1)` without `refCount` when no subscribers are left?

<details>
<summary>Answers</summary>

1. Nothing from the past: a `Subject` stores no values, only later `next` calls.
2. An `Observable` has no `next`: components cannot write a value bypassing the store methods.
3. The source subscription stays open and holds resources (a leak) and the last value stays in the buffer for the next ones.

</details>

## Summary

- A cold stream starts the producer for each subscriber and a hot one works independently of them.
- A `Subject` is both a stream and a write point; `BehaviorSubject` stores the current value, `ReplaySubject` the last `n` and `AsyncSubject` the last one on completion.
- `share` distributes one run of the source and `shareReplay` also remembers the result for late subscribers.
- `refCount: true` unsubscribes from the source when no subscribers are left.
- `asObservable()` is exposed so that writing goes only through the owner's methods.

**Next:** what to do when a source fails: catch, retry, clean up resources — in [module 08](../08-error-handling/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [06 · Higher-order mapping](../../modules/06-higher-order-mapping/overview.en.md)
- [01 · Observables and subscriptions](../../modules/01-observables-and-subscriptions/overview.en.md)
- [Closures](../../../javascript/modules/10-closures-and-functional/overview.en.md)

## Sources

- [Руководство по Subject](https://rxjs.dev/guide/subject)
- [share](https://rxjs.dev/api/operators/share)
- [shareReplay](https://rxjs.dev/api/operators/shareReplay)
- [connectable](https://rxjs.dev/api/index/function/connectable)
- [BehaviorSubject](https://rxjs.dev/api/index/class/BehaviorSubject)
