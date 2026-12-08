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
updated: 2026-12-08
---

# 07 · Subjects and sharing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Cold and hot sources, Subject kinds.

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
