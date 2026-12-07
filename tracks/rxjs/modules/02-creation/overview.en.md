---
title: "02 · Creating streams"
lang: en
track: rxjs
kind: module
doc: overview
slug: 02-creation
part: 1
levels: [1, 2, 3, 4]
tags: [rxjs, observables, creation-functions, events]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# 02 · Creating streams

🌐 [Русский](overview.ru.md) · **English**

> Creation functions turn values, collections, events, timers and callbacks into an `Observable`. The choice decides when the work happens and how it is cancelled.

## In short

`of`, `from`, `fromEvent`, timers, `defer`, callbacks and `fromFetch` were checked by running RxJS 7.8.2.

## Key ideas

- `of` emits its arguments, `from` unpacks a collection or a promise.
- `fromEvent` adds the listener on subscribe and removes it on unsubscribe.
- `interval` and `timer` never complete, except a one-shot `timer`.
- `defer` postpones creation until subscribe.
- A promise and the arguments of `of` are evaluated immediately.

## Minimal example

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

## When to use and when not

| Source | Function |
|---|---|
| Ready values | `of` |
| Array, iterable, promise | `from` |
| DOM or `EventEmitter` events | `fromEvent` |
| Custom `add`/`remove` registration | `fromEventPattern` |
| Periodic values | `interval`, `timer` |
| Postpone creation | `defer` |
| A callback API | `bindCallback`, `bindNodeCallback` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | of, from, fromEvent, timers |
| [2. Advanced theory](advanced.en.md) | defer, callbacks, fetch, generate |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rxjs 02-creation level 5` |
| 6. Tests | not created yet — `/learn rxjs 02-creation level 6` |

## Related materials

- [01 · Observables and subscriptions](../../modules/01-observables-and-subscriptions/overview.en.md)
- [Browser DOM and events](../../../javascript/modules/17-browser-dom-and-events/overview.en.md)
- [JavaScript iterators and generators](../../../javascript/modules/11-iterators-and-generators/overview.en.md)
- [RxJS basic operators](../03-basic-operators/overview.en.md)
- [RxJS time operators](../04-time-operators/overview.en.md)
