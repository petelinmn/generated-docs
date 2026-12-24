---
title: "10 · RxJS in Angular: basics"
lang: en
track: angular
kind: module
doc: basics
slug: 10-rxjs-in-angular
part: 2
tags: [angular, rxjs, signals, interop]
versions: "Angular 22.3; TypeScript 6.0; RxJS 7.8"
status: draft
updated: 2026-12-24
---

# 10 · RxJS in Angular: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

In [module 08](../08-http/basics.en.md) requests returned streams and in [module 03](../03-signals/basics.en.md) state lived in signals. Here they are joined: streams are shown in the template and subscriptions are closed in time. By the end of the module the reader can:

- turn a stream into a signal with `toSignal` and a signal into a stream with `toObservable`;
- print a stream in a template with `async` and know why `as` saves subscriptions;
- close subscriptions with `takeUntilDestroyed`.

## The model: an adapter between two sockets

A signal and an Observable are two kinds of “sockets”: a signal always has a current value and is convenient for the template while an Observable is a stream of values over time with the operators `debounceTime`, `switchMap` and others ([RxJS](../../../rxjs/overview.en.md)). A **bridge** (interop) is an adapter between them: `toSignal` subscribes to a stream and keeps the last value and `toObservable` sends the signal's changes into a stream. The subscription is closed with the component: the bridge takes a `DestroyRef`, a “handle” of the component's destruction.

```mermaid
flowchart LR
  Q["query (signal)"] -->|toObservable| O["debounce, switchMap"]
  O -->|toSignal| R["results (signal)"]
  R --> T["template"]
  D["component destroyed"] -.->|"unsubscribe"| O
```

## toSignal

```ts
import { Component } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { render, html } from './harness';
import { BehaviorSubject, map } from 'rxjs';

const price$ = new BehaviorSubject(10);

@Component({ selector: 'app-price', template: `{{ label() }}` })
class Price {
  protected readonly label = toSignal(price$.pipe(map((p) => `${p} EUR`)), { requireSync: true });
}

const fixture = await render(Price);
console.log(html(fixture), price$.observed);
price$.next(12);
await fixture.whenStable();
console.log(html(fixture));
fixture.destroy();
console.log('subscribed after destroy:', price$.observed);
```

```text
10 EUR true
12 EUR
subscribed after destroy: false
```

## The initial value

```ts
import { toSignal } from '@angular/core/rxjs-interop';
import { TestBed } from '@angular/core/testing';
import { Observable, Subject } from 'rxjs';

const messages$ = new Subject<string>();
const lazy$ = new Observable<string>((subscriber) => {
  console.log('subscribed at once');
  messages$.subscribe(subscriber);
});

TestBed.runInInjectionContext(() => {
  const plain = toSignal(lazy$);
  const withInitial = toSignal(messages$, { initialValue: 'none' });
  console.log(plain(), withInitial());
  messages$.next('hi');
  console.log(plain(), withInitial());
  messages$.complete();
  console.log('after complete:', plain());
});
```

```text
subscribed at once
undefined none
hi hi
after complete: hi
```

Without `initialValue` or `requireSync` the signal is `undefined` while the stream is silent. After completion it keeps the last value.

## async in a template

```ts
import { AsyncPipe } from '@angular/common';
import { Component } from '@angular/core';
import { render, html } from './harness';
import { Observable } from 'rxjs';

let requests = 0;
const user$ = new Observable<{ name: string; role: string }>((subscriber) => {
  requests += 1;
  subscriber.next({ name: 'Ann', role: 'admin' });
});

@Component({
  selector: 'app-twice',
  imports: [AsyncPipe],
  template: `{{ (user$ | async)?.name }} {{ (user$ | async)?.role }}`,
})
class Twice {
  protected readonly user$ = user$;
}

@Component({
  selector: 'app-once',
  imports: [AsyncPipe],
  template: `@if (user$ | async; as user) { {{ user.name }} {{ user.role }} }`,
})
class Once {
  protected readonly user$ = user$;
}

console.log(html(await render(Twice)), '| subscriptions:', requests);
requests = 0;
console.log(html(await render(Once)).trim(), '| subscriptions:', requests);
```

```text
Ann admin | subscriptions: 2
Ann admin | subscriptions: 1
```

Every `async` is a separate subscription. Keep the result with `as`.

## takeUntilDestroyed

```ts
import { Component, DestroyRef, inject } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { TestBed } from '@angular/core/testing';
import { Subject } from 'rxjs';

const events$ = new Subject<string>();

@Component({ selector: 'app-log', template: `` })
class Log {
  private readonly destroyRef = inject(DestroyRef);

  constructor() {
    events$.pipe(takeUntilDestroyed()).subscribe((e) => console.log('constructor got', e));
  }

  start(): void {
    // Not an injection context here: pass the DestroyRef.
    events$.pipe(takeUntilDestroyed(this.destroyRef)).subscribe((e) => console.log('method got', e));
  }
}

const fixture = TestBed.createComponent(Log);
fixture.componentInstance.start();
events$.next('one');
fixture.destroy();
events$.next('two');
console.log('observed:', events$.observed);
```

```text
constructor got one
method got one
observed: false
```

## Outside an injection context

```ts
import { Component } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';

@Component({ selector: 'app-log', template: `` })
class Log {
  start(): void {
    of(1).pipe(takeUntilDestroyed()).subscribe();
  }
}

try {
  TestBed.createComponent(Log).componentInstance.start();
} catch (e) {
  console.log((e as Error).message.split(':')[0]);
}
```

```text
NG0203
```

## A scenario: product search as you type

The search text is kept in a signal. The `toObservable` bridge turns it into a stream where `debounceTime`, `distinctUntilChanged` and `switchMap` work (see [RxJS](../../../rxjs/modules/06-higher-order-mapping/basics.en.md)) and `toSignal` returns the result into a signal for the template. The server is replaced by a function with a 30 ms delay.

```ts
import { Component, signal } from '@angular/core';
import { toObservable, toSignal } from '@angular/core/rxjs-interop';
import { debounceTime, distinctUntilChanged, map, Observable, switchMap, timer } from 'rxjs';
import { render, html } from './harness';

const sleep = (ms: number) => new Promise((resolve) => setTimeout(resolve, ms));
const searches: string[] = [];

// A fake server: answers 30 ms after the request
const searchApi = (query: string): Observable<string[]> => {
  searches.push(query);
  return timer(30).pipe(map(() => ['Green tea', 'Black tea', 'Jam'].filter((p) => p.toLowerCase().includes(query))));
};

@Component({
  selector: 'app-search',
  template: `
    <input (input)="query.set($any($event.target).value)" />
    <p>{{ results().length }} found: {{ results().join(', ') }}</p>
  `,
})
class Search {
  protected readonly query = signal('');
  // signal -> stream -> operators -> signal
  protected readonly results = toSignal(
    toObservable(this.query).pipe(
      debounceTime(50),
      distinctUntilChanged(),
      switchMap((q) => (q.length < 2 ? [[]] : searchApi(q))),
    ),
    { initialValue: [] as string[] },
  );
}

const fixture = await render(Search);
const input = (fixture.nativeElement as HTMLElement).querySelector('input')!;
const type = (value: string) => {
  input.value = value;
  input.dispatchEvent(new Event('input'));
};

for (const text of ['t', 'te', 'tea']) {   // fast typing: 10 ms between keys
  type(text);
  await sleep(10);
}
await sleep(200);                           // the debounce and the answer
await fixture.whenStable();
console.log('searches sent:', JSON.stringify(searches));
console.log(html(fixture).match(/<p>.*<\/p>/)![0]);

fixture.destroy();                          // toSignal unsubscribes with the component
type('jam');
await sleep(120);
console.log('searches after destroy:', JSON.stringify(searches));

```

```text
searches sent: ["tea"]
<p>2 found: Green tea, Black tea</p>
searches after destroy: ["tea"]
```

### Walkthrough

- Three keystrokes in a row (`t`, `te`, `tea`) with 10 ms pauses became one request `["tea"]`: `debounceTime(50)` waits for a pause and the intermediate values do not reach the server.
- The request for `t` would not be sent anyway because of the condition `q.length < 2`: a short string gives an empty result without the server.
- `toSignal` put the answer into `results` and the template printed `2 found: Green tea, Black tea`.
- After `fixture.destroy()` the subscription is closed: typing `jam` caused no request and the `searches` list stayed the same. No manual unsubscribing was needed.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| print a stream in a template | `toSignal` or `async` | a manual `subscribe` with a field |
| search as you type, retries, combining streams | a stream with operators inside a bridge | a loop on timers |
| subscribing to events in a service or component | `takeUntilDestroyed` | a list of subscriptions and `ngOnDestroy` |
| a simple derivative of a signal | `computed` ([module 03](../03-signals/basics.en.md)) | a bridge there and back |
| a one-off request and answer | `httpResource` or `HttpClient` with `toSignal` | a stream with operators |

Comparison with analogues: A bridge is needed only where a stream is really necessary: for time (debounce), cancellation (`switchMap`) and combining. Wherever a value is enough a signal is simpler. In [React](../../../react/modules/06-effects/basics.en.md) the unsubscribe is returned from the effect, in Angular it is tied to `DestroyRef`. Details of the operators are in [RxJS](../../../rxjs/modules/12-patterns-and-pitfalls/basics.en.md).

## Try it yourself

1. What does the scenario print if `debounceTime(50)` is removed?
2. Why is each `| async` in a template a separate subscription?
3. What happens if `takeUntilDestroyed()` is called without an argument in an ordinary method?

<details>
<summary>Answers</summary>

1. There may be more requests: besides `tea` there are requests for intermediate values of two or more characters (for example `te`) and `switchMap` cancels the previous request when the next one arrives. There are more calls to the server than needed.
2. `async` subscribes to the Observable itself; two `async` are two subscriptions and two requests if the stream is cold (see “async in a template”). The result is kept with `as`.
3. The error `NG0203`: outside an injection context there is no `DestroyRef`; it must be passed explicitly (sections “takeUntilDestroyed” and “Outside an injection context”).

</details>

## Summary

- `toSignal` turns a stream into a signal; `initialValue` or `requireSync` is needed, otherwise there is `undefined` before the first value.
- `toObservable` sends a signal's changes into a stream; values pass through a change check and not synchronously.
- Each `async` is a separate subscription; the result is kept with `as`.
- `takeUntilDestroyed()` closes a subscription with the component; outside an injection context a `DestroyRef` is needed.
- A stream is taken when time, cancellation or combining is needed; otherwise signals are enough.

**Next:** values are collected and the application grows: how to keep shared state so that it does not spread over components is in [module 11](../11-state-management/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [03 · Signals](../../modules/03-signals/overview.en.md)
- [08 · HTTP](../../modules/08-http/overview.en.md)
- [RxJS: higher-order mapping](../../../rxjs/modules/06-higher-order-mapping/overview.en.md)
- [RxJS: patterns and pitfalls](../../../rxjs/modules/12-patterns-and-pitfalls/overview.en.md)

## Sources

- [RxJS interop](https://angular.dev/ecosystem/rxjs-interop)
- [Output interop](https://angular.dev/ecosystem/rxjs-interop/output-interop)
- [takeUntilDestroyed](https://angular.dev/ecosystem/rxjs-interop/take-until-destroyed)
- [Resource](https://angular.dev/guide/signals/resource)
