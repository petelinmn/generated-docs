---
title: "12 · Patterns and pitfalls: basics"
lang: en
track: rxjs
kind: module
doc: basics
slug: 12-patterns-and-pitfalls
part: 3
tags: [rxjs, patterns, state-management, memory-leaks]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 12 · Patterns and pitfalls: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

Modules 01–11 gave the tools. This one collects the patterns where they are applied together and the traps that break RxJS code in production. By the end of the module the reader can:

- build state on `scan`, `shareReplay` and `distinctUntilChanged` and search-as-you-type on `debounceTime` and `switchMap` ([module 06](../06-higher-order-mapping/basics.en.md));
- close subscriptions with `takeUntil` in the right place and find leaks;
- not nest subscriptions in one another and move to a `Promise` with `firstValueFrom`/`lastValueFrom`.

## The model: plumbing and taps

Each subscription is an open tap: until it is closed, water flows. One forgotten tap is small but in a long-lived app hundreds pile up. A **subscription leak** is a subscription that stays alive after its consumer is destroyed. The protection is one "main valve": a destroy signal stream and `takeUntil` at the end of the chain. The second rule: a stream describes **what** happens so a chain of operators with one subscription is better than nested `subscribe` calls.

```mermaid
flowchart LR
  S[source] --> O["operators..."] --> T["takeUntil(destroy$): LAST"]
  D["destroy$"] --> T
  T --> U[subscriber]
```

## State

```ts
import { distinctUntilChanged, map, scan, shareReplay, startWith, Subject } from 'rxjs';

type State = { count: number; user: string };
type Action = { type: 'add' } | { type: 'login'; user: string };

const initial: State = { count: 0, user: 'guest' };
const reduce = (state: State, action: Action): State =>
  action.type === 'add' ? { ...state, count: state.count + 1 } : { ...state, user: action.user };

const actions$ = new Subject<Action>();
const state$ = actions$.pipe(
  scan(reduce, initial),
  startWith(initial),
  shareReplay({ bufferSize: 1, refCount: false }),
);
state$.subscribe(); // keep the state alive from the start

const count$ = state$.pipe(
  map((s) => s.count),
  distinctUntilChanged(),
);
count$.subscribe((v) => console.log('count', v));

actions$.next({ type: 'add' });
actions$.next({ type: 'login', user: 'ann' }); // count did not change
actions$.next({ type: 'add' });
state$.subscribe((s) => console.log('late subscriber', s.count, s.user));
```

```text
count 0
count 1
count 2
late subscriber 2 ann
```

## Search as you type

```ts
import { catchError, debounceTime, distinctUntilChanged, filter, map, merge, NEVER, of, switchMap, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  const log = (...parts: unknown[]) => console.log(scheduler.now(), ...parts);

  const type = (ms: number, text: string) => timer(ms).pipe(map(() => text));
  const input$ = merge(type(0, 'r'), type(100, 'rx'), type(200, 'rxj'), type(900, 'rxj '), type(1500, 'boom'), type(2000, 'rxjs'), NEVER); // an input field never completes

  const search = (q: string) =>
    timer(100).pipe(
      map(() => {
        if (q === 'boom') throw new Error('500');
        return `results for ${q}`;
      }),
    );

  input$
    .pipe(
      map((text) => text.trim()),
      filter((text) => text.length >= 2),
      debounceTime(300),
      distinctUntilChanged(),
      switchMap((q) => search(q).pipe(catchError(() => of(`failed for ${q}`)))),
    )
    .subscribe((v) => log(v));
});
```

```text
600 results for rxj
1900 failed for boom
2400 results for rxjs
```

## Stopping subscriptions

```ts
import { map, Subject, takeUntil } from 'rxjs';

class Widget {
  readonly #destroy$ = new Subject<void>();

  constructor(source$: Subject<number>) {
    source$
      .pipe(
        map((x) => x * 2),
        takeUntil(this.#destroy$), // keep it last
      )
      .subscribe({ next: (v) => console.log('got', v), complete: () => console.log('stopped') });
  }

  destroy(): void {
    this.#destroy$.next();
    this.#destroy$.complete();
  }
}

const source$ = new Subject<number>();
const widget = new Widget(source$);
source$.next(1);
widget.destroy();
source$.next(2);
console.log('observed:', source$.observed);
```

```text
got 2
stopped
observed: false
```

## No nested subscriptions

```ts
import { map, of, switchMap } from 'rxjs';

const id$ = of(1);
const load = (id: number) => of(`item ${id}`);

// Wrong: nested subscribe has no cancellation or error path.
id$.subscribe((id) => load(id).subscribe((v) => console.log('nested', v)));

// Right: one chain, one subscription.
id$.pipe(switchMap(load), map((v) => `flat ${v}`)).subscribe((v) => console.log(v));
```

```text
nested item 1
flat item 1
```

## Bridging to promises

```ts
import { firstValueFrom, from, lastValueFrom } from 'rxjs';

const values$ = from([1, 2, 3]);

console.log(await firstValueFrom(values$), await lastValueFrom(values$));
```

```text
1 3
```

## A scenario: subscription leaks

The most frequent production problem is subscriptions that are not closed after a component is gone. The leak detector is a `tracked` wrapper that counts live subscriptions. Three cases show the position of `takeUntil` and the bridge to `Promise`.

```ts
import { EMPTY, EmptyError, Observable, Subject, firstValueFrom, interval, map, switchMap, takeUntil } from 'rxjs';

// A stream that counts its live subscriptions: a leak detector
let alive = 0;
const tracked = <T>(source$: Observable<T>) =>
  new Observable<T>((subscriber) => {
    alive += 1;
    const inner = source$.subscribe(subscriber);
    return () => { alive -= 1; inner.unsubscribe(); };
  });
const sleep = (ms: number) => new Promise((resolve) => setTimeout(resolve, ms));

const prices$ = tracked(interval(10).pipe(map((i) => 100 + i)));
const details = (price: number) => tracked(interval(10).pipe(map(() => price)));

// 1. Forgotten unsubscribe: the "component" is gone, the subscription lives on
const leaked = prices$.subscribe();
await sleep(35);
console.log('1. no unsubscribe, alive after destroy:', alive);
leaked.unsubscribe();

// 2. takeUntil BEFORE switchMap: the outer stream stops, the inner one stays
const destroyA$ = new Subject<void>();
const early = prices$.pipe(takeUntil(destroyA$), switchMap(details)).subscribe();
await sleep(35);
console.log('2. while shown, alive:', alive);
destroyA$.next();
console.log('2. takeUntil too early, alive after destroy:', alive);
early.unsubscribe();                 // clean up the leaked inner stream before the next case

// 3. takeUntil as the LAST operator closes everything above it
const destroyB$ = new Subject<void>();
prices$.pipe(switchMap(details), takeUntil(destroyB$)).subscribe();
await sleep(35);
destroyB$.next();
console.log('3. takeUntil last, alive after destroy:', alive);

// 4. Bridging to a Promise: an empty stream rejects firstValueFrom
try {
  await firstValueFrom(EMPTY);
} catch (error) {
  console.log('4. firstValueFrom(EMPTY) rejects with', error instanceof EmptyError ? 'EmptyError' : error);
}
console.log('4. with a default value:', await firstValueFrom(EMPTY, { defaultValue: 'n/a' }));

```

```text
1. no unsubscribe, alive after destroy: 1
2. while shown, alive: 2
2. takeUntil too early, alive after destroy: 1
3. takeUntil last, alive after destroy: 0
4. firstValueFrom(EMPTY) rejects with EmptyError
4. with a default value: n/a
```

### Walkthrough

- Case 1: without unsubscribing the subscription lives on after the "component is destroyed" and keeps receiving values: this is the leak.
- Case 2: `takeUntil` stands **before** `switchMap`. The destroy signal closes the outer stream but `switchMap` waits for the inner one to complete and it stays alive (`alive` = 1 after destroy); an explicit unsubscribe closes it before the next case.
- Case 3: `takeUntil` stands **last** and closes the whole chain above it including the inner stream. The counter is 0: nothing is left. The rule: `takeUntil` last in `pipe`.
- Case 4: `firstValueFrom` is rejected with `EmptyError` if the stream completed without values; `defaultValue` sets a fallback result.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| application state as a stream | `scan` + `shareReplay` / `BehaviorSubject` | global variables |
| search-as-you-type | `debounceTime` + `distinctUntilChanged` + `switchMap` + `catchError` inside | `mergeMap` (race) |
| close subscriptions on destruction | `takeUntil(destroy$)` last in `pipe` | a manual list of subscriptions |
| one value as the result in `async` code | `firstValueFrom`, `lastValueFrom` | `toPromise` (deprecated) |
| a one-off request without composition | `fetch` and `Promise` | RxJS |

Comparison with analogues: Subscriptions without `takeUntil` are simpler but in Angular they are closed automatically by the `async` pipe, `toSignal` and `takeUntilDestroyed` ([Angular](../../../angular/overview.en.md)); in React a subscription is closed in an effect cleanup ([React](../../../react/overview.en.md)). Signals and `Promise` are simpler for one value and RxJS is for streams. More in the [advanced theory](advanced.en.md) and [JavaScript memory leaks](../../../javascript/modules/19-performance-and-memory/basics.en.md).

## Try it yourself

1. What does the line `2. takeUntil too early` print if the `destroyA$.next()` call is removed?
2. Why is a `subscribe` inside a `subscribe` bad practice?
3. What does `lastValueFrom(EMPTY, { defaultValue: 0 })` return?

<details>
<summary>Answers</summary>

1. `2`: without the destroy signal both the outer and the inner streams stay alive.
2. The inner subscription is not cancelled on a new value and gets no errors of the outer one: races and leaks arise. `switchMap`/`mergeMap` is needed.
3. The value `0`: `EMPTY` completes without values and `defaultValue` is used.

</details>

## Summary

- State is built from `scan`, `startWith`, `shareReplay` and changes from `distinctUntilChanged`.
- Search-as-you-type: `debounceTime`, `distinctUntilChanged`, `switchMap` and `catchError` inside.
- `takeUntil(destroy$)` goes last in `pipe`: otherwise inner streams stay alive.
- Nested `subscribe` calls are replaced by flattening operators.
- `firstValueFrom` and `lastValueFrom` link a stream with a `Promise`; an empty stream gives `EmptyError` unless a `defaultValue` is set.

**Next:** the next level is the [advanced theory](advanced.en.md): subscription internals, hot and cold streams in detail and performance techniques.

## Related materials

- [Advanced theory](advanced.en.md)
- [07 · Subjects and sharing](../../modules/07-subjects-and-sharing/overview.en.md)
- [08 · Error handling](../../modules/08-error-handling/overview.en.md)
- [Performance and memory](../../../javascript/modules/19-performance-and-memory/overview.en.md)

## Sources

- [Устаревшее API и переход](https://rxjs.dev/deprecations)
- [takeUntil](https://rxjs.dev/api/operators/takeUntil)
- [shareReplay](https://rxjs.dev/api/operators/shareReplay)
- [firstValueFrom](https://rxjs.dev/api/index/function/firstValueFrom)
