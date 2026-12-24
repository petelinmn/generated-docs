---
title: "02 · Creating streams: basics"
lang: en
track: rxjs
kind: module
doc: basics
slug: 02-creation
part: 1
tags: [rxjs, observables, creation-functions, events]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 02 · Creating streams: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

In [module 01](../01-observables-and-subscriptions/basics.en.md) a stream was created by hand with `new Observable`. In practice the sources already exist: arrays, `Promise`s, events and timers. RxJS has creation functions for them. By the end of the module the reader can:

- create streams from values (`of`, `from`, `range`), events (`fromEvent`) and timers (`interval`, `timer`);
- postpone work until subscription with `defer` and not confuse it with `from(promise)`;
- use `EMPTY`, `NEVER` and `throwError` as stubs for tests and branching.

## The model: a stream factory

Creation functions are "sockets" for different sources: an array, a `Promise` and a DOM event turn into the same `Observable` interface and are then handled by the same operators. It matters to tell a **cold** source that starts work on subscription (`of`, `from(array)`, `interval`, `defer`) from a **hot** one that works independently of subscribers (`fromEvent`, `Promise`): events that pass without a subscriber are lost and a `Promise` is already running at creation.

```mermaid
flowchart LR
  V["values: of, from(array), range"] --> O[Observable]
  P["Promise, async generator: from"] --> O
  E["events: fromEvent"] --> O
  T["time: interval, timer"] --> O
  D["lazy factory: defer"] --> O
```

## of and from

```ts
import { from, of } from 'rxjs';

const show = (label: string) => (value: unknown) => console.log(label, value);

of(1, 2, 3).subscribe(show('of'));
of([1, 2, 3]).subscribe(show('of(array)')); // the array is one value
from([1, 2, 3]).subscribe(show('from'));
from('hi').subscribe(show('from(string)'));
from(new Map([['a', 1]])).subscribe(show('from(map)'));
```

```text
of 1
of 2
of 3
of(array) [ 1, 2, 3 ]
from 1
from 2
from 3
from(string) h
from(string) i
from(map) [ 'a', 1 ]
```

## Promises and async generators

```ts
import { from } from 'rxjs';

async function* pages() {
  yield 'page 1';
  yield 'page 2';
}

from(Promise.resolve('resolved')).subscribe((v) => console.log(v));
from(pages()).subscribe({
  next: (v) => console.log(v),
  complete: () => console.log('no more pages'),
});
console.log('subscribed');
```

```text
subscribed
resolved
page 1
page 2
no more pages
```

## Events

```ts
import { fromEvent } from 'rxjs';
import { EventEmitter } from 'node:events';

const button = new EventTarget(); // a DOM element works the same way
const clicks$ = fromEvent(button, 'click');

button.dispatchEvent(new Event('click')); // before subscribe: lost
const subscription = clicks$.subscribe((e) => console.log('event', e.type));
button.dispatchEvent(new Event('click'));
subscription.unsubscribe(); // removes the listener
button.dispatchEvent(new Event('click'));

const emitter = new EventEmitter();
const data$ = fromEvent(emitter, 'data');
const s = data$.subscribe((v) => console.log('emitter', v));
console.log(emitter.listenerCount('data'));
emitter.emit('data', 42);
s.unsubscribe();
console.log(emitter.listenerCount('data'));
```

```text
event click
1
emitter 42
0
```

Events that happen with no subscribers are not kept: this is a hot source.

## Timers

Time-based code is convenient to check in the virtual time of `TestScheduler`: the clock runs instantly.

```ts
import { interval, take, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  const log = (name: string) => ({
    next: (v: number) => console.log(`${scheduler.now()}ms ${name} ${v}`),
    complete: () => console.log(`${scheduler.now()}ms ${name} complete`),
  });
  interval(100).pipe(take(3)).subscribe(log('interval'));
  timer(50).subscribe(log('timer'));
  timer(0, 150).pipe(take(2)).subscribe(log('timer(0,150)'));
});
```

```text
0ms timer(0,150) 0
50ms timer 0
50ms timer complete
100ms interval 0
150ms timer(0,150) 1
150ms timer(0,150) complete
200ms interval 1
300ms interval 2
300ms interval complete
```

`interval(p)` emits first after `p`, `timer(d, p)` after `d` and then every `p`.

## EMPTY, NEVER, throwError, range

```ts
import { EMPTY, NEVER, range, throwError } from 'rxjs';

const watch = (name: string) => ({
  next: (v: unknown) => console.log(name, 'next', v),
  error: (e: Error) => console.log(name, 'error', e.message),
  complete: () => console.log(name, 'complete'),
});

EMPTY.subscribe(watch('EMPTY'));
NEVER.subscribe(watch('NEVER')); // silence
throwError(() => new Error('bad')).subscribe(watch('throwError'));
range(5, 3).subscribe(watch('range'));
```

```text
EMPTY complete
throwError error bad
range next 5
range next 6
range next 7
range complete
```

## A scenario: a price request and warehouse events

Two typical traps when creating streams: `from(promise)` does not postpone work and `fromEvent` does not remember past events. The solutions are `defer` and subscribing before the first event.

```ts
import { defer, from, fromEvent, merge, map, take } from 'rxjs';
import { EventEmitter } from 'node:events';

let requests = 0;
async function fetchPrice(): Promise<number> {
  requests += 1;
  console.log(`  request #${requests} sent`);
  return 100 + requests;
}

// from(promise): the request is sent now, at creation
const eager$ = from(fetchPrice());
console.log('eager$ created, requests =', requests);

// defer: the request is sent on every subscription
const lazy$ = defer(() => fetchPrice());
console.log('lazy$ created, requests =', requests);

eager$.subscribe((p) => console.log('eager a:', p));
eager$.subscribe((p) => console.log('eager b:', p));
lazy$.subscribe((p) => console.log('lazy a:', p));
lazy$.subscribe((p) => console.log('lazy b:', p));

setTimeout(() => {
  console.log('requests in total:', requests);

  // fromEvent: wrap an event source; unsubscribe removes the listener
  const bus = new EventEmitter();
  const orders$ = fromEvent(bus, 'order').pipe(map((id) => `order ${id}`), take(2));
  const alerts$ = fromEvent(bus, 'alert');
  merge(orders$, alerts$).subscribe((v) => console.log('event:', v));
  bus.emit('order', 1);
  bus.emit('alert', 'low stock');
  bus.emit('order', 2);              // take(2) completes orders$ here
  bus.emit('order', 3);              // ignored: nobody listens to "order" any more
  console.log('listeners left:', bus.listenerCount('order'), bus.listenerCount('alert'));
}, 10);
```

```text
  request #1 sent
eager$ created, requests = 1
lazy$ created, requests = 1
  request #2 sent
  request #3 sent
eager a: 101
eager b: 101
lazy a: 102
lazy b: 103
requests in total: 3
event: order 1
event: low stock
event: order 2
listeners left: 0 1
```

### Walkthrough

- The `Promise` is already running by the time of `from(fetchPrice())`: request #1 was sent before any subscription and both subscribers of `eager$` get the same value 101. A subscription cannot repeat the request.
- `defer(() => fetchPrice())` calls the factory on each subscription: two subscribers give requests #2 and #3 with values 102 and 103. Three requests in total and not four as one might expect.
- `fromEvent` attaches a listener on subscription and removes it on unsubscribe: `take(2)` completed the orders stream and the `order` listener disappeared (`listeners left: 0 1`) while order #3 was lost. An event without listeners is not kept: the source is "hot".
- `merge` combines several streams into one: more in [module 05](../05-combination/basics.en.md).

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| several known values | `of`, `from([...])` | `new Observable` by hand |
| wrapping a `Promise` or an async iterator | `from(...)` (or `defer` if laziness is needed) | `from(promise)` when the request must repeat |
| wrapping a DOM event or `EventEmitter` | `fromEvent` | a manual `addEventListener` without unsubscribing |
| periodic ticks, a delayed value | `interval`, `timer` | a manual `setInterval` |
| an empty, "eternal" or error stream (tests, branches) | `EMPTY`, `NEVER`, `throwError` | `of()` without values |

Comparison with analogues: `from(promise)` is cheaper but the request has already been sent and does not repeat; `defer(() => promise)` repeats the work on each subscription. `fromEvent` saves from forgotten `removeEventListener` calls and `addEventListener` is simpler when no operator is needed. Some frameworks have their own wrappers for events (for example [Angular](../../../angular/overview.en.md) `output`/signals).

## Try it yourself

1. How many requests will the scenario make if `defer(() => fetchPrice())` is replaced with `from(fetchPrice())`?
2. What does `of([1, 2, 3])` print and how does it differ from `from([1, 2, 3])`?
3. Why does `NEVER.subscribe(...)` print nothing and when is that useful?

<details>
<summary>Answers</summary>

1. The request fires at creation and subscriptions get one result: one request in total instead of two for `lazy$`.
2. One value: the array itself; `from` unrolls it into three values (1, 2, 3).
3. `NEVER` emits neither values nor `complete`; it is useful in tests and as a "stub" when a branch must not complete.

</details>

## Summary

- `of` emits the passed values and `from` unrolls an array, a string, a `Promise` or an iterator.
- `from(promise)` is not lazy: the request is already sent; `defer` postpones the work until subscription and repeats it.
- `fromEvent` attaches a listener on subscription and removes it on unsubscribe; events without subscribers are lost.
- `interval(p)` emits the first value after `p` and `timer(d, p)` after `d` and then every `p`.
- `EMPTY`, `NEVER` and `throwError` are stubs for completion, silence and an error.

**Next:** how to transform, filter and accumulate stream values with operators — in [module 03](../03-basic-operators/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [01 · Observables and subscriptions](../../modules/01-observables-and-subscriptions/overview.en.md)
- [Browser DOM and events](../../../javascript/modules/17-browser-dom-and-events/overview.en.md)
- [JavaScript iterators and generators](../../../javascript/modules/11-iterators-and-generators/overview.en.md)

## Sources

- [from](https://rxjs.dev/api/index/function/from)
- [fromEvent](https://rxjs.dev/api/index/function/fromEvent)
- [defer](https://rxjs.dev/api/index/function/defer)
- [timer](https://rxjs.dev/api/index/function/timer)
- [fromFetch](https://rxjs.dev/api/fetch/fromFetch)
- [bindNodeCallback](https://rxjs.dev/api/index/function/bindNodeCallback)
