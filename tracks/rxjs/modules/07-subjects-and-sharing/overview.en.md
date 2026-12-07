---
title: "07 · Subjects and sharing"
lang: en
track: rxjs
kind: module
doc: overview
slug: 07-subjects-and-sharing
part: 2
levels: [1, 2, 3, 4]
tags: [rxjs, subject, multicasting, sharereplay]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# 07 · Subjects and sharing

🌐 [Русский](overview.ru.md) · **English**

> A `Subject` is both an `Observable` and an observer: you write into it and every subscriber receives the same thing. `share` and `shareReplay` are built on it and let you avoid restarting the source for each subscriber.

## In short

Subject kinds, cold and hot sources and sharing options are checked on RxJS 7.8.2.

## Key ideas

- A cold `Observable` starts its producer for every subscription.
- A `Subject` hands values to all current subscribers.
- A `BehaviorSubject` holds the current value.
- `share` keeps one execution while there are subscribers.
- `shareReplay` also replays the latest values.

## Minimal example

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

## When to use and when not

| Task | Tool |
|---|---|
| Events without state | `Subject` |
| State with a current value | `BehaviorSubject` |
| History for late subscribers | `ReplaySubject` |
| One request for several subscribers | `share`, `shareReplay` |
| Choosing the start moment | `connectable` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | Subject, BehaviorSubject, hot and cold |
| [2. Advanced theory](advanced.en.md) | share, shareReplay, connectable |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rxjs 07-subjects-and-sharing level 5` |
| 6. Tests | not created yet — `/learn rxjs 07-subjects-and-sharing level 6` |

## Related materials

- [06 · Higher-order mapping](../../modules/06-higher-order-mapping/overview.en.md)
- [01 · Observables and subscriptions](../../modules/01-observables-and-subscriptions/overview.en.md)
- [Closures](../../../javascript/modules/10-closures-and-functional/overview.en.md)
- [RxJS error handling](../08-error-handling/overview.en.md)
- [RxJS patterns and pitfalls](../12-patterns-and-pitfalls/overview.en.md)
- [Angular signals](../../../angular/modules/03-signals/overview.en.md)
