---
title: "10 · Schedulers: basics"
lang: en
track: rxjs
kind: module
doc: basics
slug: 10-schedulers
part: 3
tags: [rxjs, schedulers, event-loop]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 10 · Schedulers: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Synchronous by default and moving execution.

## Synchronous by default

```ts
import { of } from 'rxjs';

console.log('before');
of(1, 2).subscribe((v) => console.log(v));
console.log('after');
```

```text
before
1
2
after
```

## observeOn

```ts
import { asyncScheduler, observeOn, of } from 'rxjs';

console.log('before');
of(1, 2)
  .pipe(observeOn(asyncScheduler))
  .subscribe((v) => console.log(v));
console.log('after');
```

```text
before
after
1
2
```

## Four schedulers

```ts
import { asapScheduler, asyncScheduler, queueScheduler } from 'rxjs';

asyncScheduler.schedule(() => console.log('async (macrotask)'));
asapScheduler.schedule(() => console.log('asap (microtask)'));
Promise.resolve().then(() => console.log('promise (microtask)'));
queueScheduler.schedule(() => console.log('queue (synchronous)'));
console.log('end of script');
```

```text
queue (synchronous)
end of script
asap (microtask)
promise (microtask)
async (macrotask)
```

`queue` runs at once, `asap` after the current code among microtasks, `async` on a timer. The fourth, `animationFrame`, is for the browser.

## subscribeOn

```ts
import { asyncScheduler, Observable, subscribeOn, tap } from 'rxjs';

const source$ = new Observable<number>((subscriber) => {
  console.log('producer starts');
  subscriber.next(1);
  subscriber.complete();
});

console.log('before');
source$
  .pipe(
    subscribeOn(asyncScheduler),
    tap(() => console.log('value')),
  )
  .subscribe();
console.log('after');
```

```text
before
after
producer starts
value
```

## A scheduler for the source

```ts
import { asyncScheduler, merge, of, scheduled } from 'rxjs';

console.log('before');
scheduled(['a', 'b'], asyncScheduler).subscribe({ next: (v) => console.log(v), complete: () => console.log('done') });
console.log('after');
```

```text
before
after
a
b
done
```

## Related materials

- [Advanced theory](advanced.en.md)
- [09 · Testing streams](../../modules/09-testing/overview.en.md)
- [04 · Time operators](../../modules/04-time-operators/overview.en.md)
- [The event loop](../../../javascript/modules/13-event-loop-and-concurrency/overview.en.md)

## Sources

- [Планировщики](https://rxjs.dev/guide/scheduler)
- [observeOn](https://rxjs.dev/api/operators/observeOn)
- [subscribeOn](https://rxjs.dev/api/operators/subscribeOn)
- [animationFrames](https://rxjs.dev/api/index/function/animationFrames)
