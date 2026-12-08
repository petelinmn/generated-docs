---
title: "01 · Observables and subscriptions: advanced"
lang: en
track: rxjs
kind: module
doc: advanced
slug: 01-observables-and-subscriptions
part: 1
tags: [rxjs, observables, subscriptions, reactive-programming]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 01 · Observables and subscriptions: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Releasing resources, promises and unhandled errors.

## When teardown runs

```ts
import { Observable } from 'rxjs';

function resource(kind: 'complete' | 'error' | 'open') {
  return new Observable<string>((subscriber) => {
    console.log(kind, '- acquire');
    subscriber.next('value');
    if (kind === 'complete') subscriber.complete();
    if (kind === 'error') subscriber.error(new Error('x'));
    return () => console.log(kind, '- release');
  });
}

resource('complete').subscribe({ complete: () => console.log('complete - handler') });
resource('error').subscribe({ error: () => console.log('error - handler') });
const open = resource('open').subscribe();
console.log('open - still held');
open.unsubscribe();
open.unsubscribe(); // safe to repeat: nothing happens
```

```text
complete - acquire
complete - handler
complete - release
error - acquire
error - handler
error - release
open - acquire
open - still held
open - release
```

Cleanup runs after completion, after an error and on unsubscribe, exactly once.

## Combining subscriptions

```ts
import { Observable, Subscription } from 'rxjs';

const named = (name: string) =>
  new Observable<never>(() => () => console.log('closed', name));

const bag = new Subscription();
bag.add(named('a').subscribe());
bag.add(named('b').subscribe());
bag.add(() => console.log('extra cleanup'));

console.log(bag.closed);
bag.unsubscribe();
console.log(bag.closed);

// Adding to a closed subscription releases the item immediately.
bag.add(named('c').subscribe());
```

```text
false
closed a
closed b
extra cleanup
true
closed c
```

## Stopping a synchronous producer

Unsubscribing does not interrupt a running JavaScript loop. The producer has to check `subscriber.closed` itself:

```ts
import { Observable, take } from 'rxjs';

const wasteful$ = new Observable<number>((subscriber) => {
  for (let i = 1; i <= 5; i++) {
    console.log('producing', i);
    subscriber.next(i);
  }
});

const polite$ = new Observable<number>((subscriber) => {
  for (let i = 1; i <= 5 && !subscriber.closed; i++) {
    console.log('producing', i);
    subscriber.next(i);
  }
});

wasteful$.pipe(take(1)).subscribe((v) => console.log('got', v));
console.log('---');
polite$.pipe(take(1)).subscribe((v) => console.log('got', v));
```

```text
producing 1
got 1
producing 2
producing 3
producing 4
producing 5
---
producing 1
got 1
```

## Observable and Promise

```ts
import { Observable } from 'rxjs';

const promise = new Promise<number>((resolve) => {
  console.log('promise executor runs at once');
  resolve(1);
  resolve(2); // ignored: one value only
});

const observable$ = new Observable<number>((subscriber) => {
  console.log('observable runs on subscribe');
  subscriber.next(1);
  subscriber.next(2);
});

console.log('--- consuming');
promise.then((v) => console.log('promise', v));
observable$.subscribe((v) => console.log('observable', v));
console.log('--- end of script');
```

```text
promise executor runs at once
--- consuming
observable runs on subscribe
observable 1
observable 2
--- end of script
promise 1
```

| | `Promise` | `Observable` |
|---|---|---|
| starts | on creation | on subscribe |
| values | one | any number |
| consumed again | the same result | a new execution |
| cancellation | none | `unsubscribe` |
| delivery | always asynchronous | synchronous or asynchronous |

## Bridging the two

```ts
import { EMPTY, firstValueFrom, from, lastValueFrom, of } from 'rxjs';

console.log(await firstValueFrom(of(1, 2, 3)));
console.log(await lastValueFrom(of(1, 2, 3)));

try {
  await firstValueFrom(EMPTY);
} catch (e) {
  console.log((e as Error).name);
}
console.log(await firstValueFrom(EMPTY, { defaultValue: 'nothing' }));

from(Promise.resolve('from a promise')).subscribe((v) => console.log(v));
```

```text
1
3
EmptyError
nothing
from a promise
```

`lastValueFrom` waits for completion: on an endless stream that promise never settles.

## Unhandled errors

```ts
import { throwError } from 'rxjs';

process.on('uncaughtException', (e) => console.log('uncaught:', e.message));

try {
  throwError(() => new Error('nobody listens')).subscribe();
  console.log('subscribe returned normally');
} catch {
  console.log('never printed');
}
```

```text
subscribe returned normally
uncaught: nobody listens
```

Without an `error` handler the exception does not reach the surrounding `try`: RxJS throws it asynchronously. In Node.js without a hook this ends the process.

## Related materials

- [Expert theory](expert.en.md)
- [JavaScript functions and closures](../../../javascript/modules/10-closures-and-functional/overview.en.md)
- [Asynchronous JavaScript](../../../javascript/modules/12-promises-and-async-await/overview.en.md)

## Sources

- [RxJS: Observable](https://rxjs.dev/guide/observable)
- [RxJS: Observer](https://rxjs.dev/guide/observer)
- [RxJS: Subscription](https://rxjs.dev/guide/subscription)
- [firstValueFrom](https://rxjs.dev/api/index/function/firstValueFrom)
- [Deprecated subscribe arguments](https://rxjs.dev/deprecations/subscribe-arguments)
- [Deprecated toPromise](https://rxjs.dev/deprecations/to-promise)
