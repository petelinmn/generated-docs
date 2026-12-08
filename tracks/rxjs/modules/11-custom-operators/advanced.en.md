---
title: "11 · Custom operators and internals: advanced"
lang: en
track: rxjs
kind: module
doc: advanced
slug: 11-custom-operators
part: 3
tags: [rxjs, operators, internals, backpressure]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 11 · Custom operators and internals: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Writing the implementation and its duties.

## new Observable

```ts
import { Observable, of, type OperatorFunction } from 'rxjs';

const pairs =
  <T>(): OperatorFunction<T, [T, T]> =>
  (source$) =>
    new Observable<[T, T]>((subscriber) => {
      let pending: T[] = []; // state lives per subscription

      return source$.subscribe({
        next: (value) => {
          pending.push(value);
          if (pending.length === 2) {
            subscriber.next([pending[0]!, pending[1]!]);
            pending = [];
          }
        },
        error: (error) => subscriber.error(error),
        complete: () => subscriber.complete(),
      });
    });

of(1, 2, 3, 4, 5)
  .pipe(pairs())
  .subscribe({ next: (p) => console.log(p.join(',')), complete: () => console.log('complete') });
```

```text
1,2
3,4
complete
```

Forward all three notifications and return the source subscription.

## State per subscription

```ts
import { defer, map, of, type OperatorFunction } from 'rxjs';

// Wrong: the counter is shared by every subscription.
const numberedBad = <T>(): OperatorFunction<T, string> => {
  let i = 0;
  return map((v) => `${++i}:${v}`);
};

// Right: defer creates fresh state for each subscription.
const numbered =
  <T>(): OperatorFunction<T, string> =>
  (source$) =>
    defer(() => {
      let i = 0;
      return source$.pipe(map((v) => `${++i}:${v}`));
    });

const bad$ = of('a').pipe(numberedBad());
const good$ = of('a').pipe(numbered());

bad$.subscribe((v) => console.log('bad', v));
bad$.subscribe((v) => console.log('bad', v));
good$.subscribe((v) => console.log('good', v));
good$.subscribe((v) => console.log('good', v));
```

```text
bad 1:a
bad 2:a
good 1:a
good 1:a
```

## Releasing resources

```ts
import { Observable, take } from 'rxjs';

const ticks$ = new Observable<number>((subscriber) => {
  let n = 0;
  const id = setInterval(() => subscriber.next(++n), 5);
  return () => {
    clearInterval(id);
    console.log('timer cleared');
  };
});

ticks$.pipe(take(2)).subscribe({ next: (v) => console.log(v), complete: () => console.log('complete') });
```

```text
1
2
complete
timer cleared
```

## Checking closed

```ts
import { Observable, take } from 'rxjs';

const naive$ = new Observable<number>((subscriber) => {
  let produced = 0;
  for (let i = 0; i < 5; i++) {
    produced += 1;
    subscriber.next(i); // ignored once closed, but the loop goes on
  }
  console.log('produced', produced);
});

const polite$ = new Observable<number>((subscriber) => {
  let produced = 0;
  for (let i = 0; i < 5 && !subscriber.closed; i++) {
    produced += 1;
    subscriber.next(i);
  }
  console.log('produced', produced);
});

naive$.pipe(take(2)).subscribe();
polite$.pipe(take(2)).subscribe();
```

```text
produced 5
produced 2
```

## The contract

```ts
import { Observable } from 'rxjs';

const rude$ = new Observable<number>((subscriber) => {
  subscriber.next(1);
  subscriber.complete();
  subscriber.next(2); // ignored
  subscriber.error(new Error('late')); // ignored by the observer
});

rude$.subscribe({
  next: (v) => console.log('next', v),
  error: () => console.log('error'),
  complete: () => console.log('complete'),
});
```

```text
next 1
complete
```

Notifications follow the grammar: any number of `next`, then at most one `error` or `complete`.

## Related materials

- [Expert theory](expert.en.md)
- [01 · Observables and subscriptions](../../modules/01-observables-and-subscriptions/overview.en.md)
- [10 · Schedulers](../../modules/10-schedulers/overview.en.md)
- [Iterators and generators](../../../javascript/modules/11-iterators-and-generators/overview.en.md)

## Sources

- [Операторы](https://rxjs.dev/guide/operators)
- [Observable](https://rxjs.dev/guide/observable)
- [config](https://rxjs.dev/api/index/const/config)
