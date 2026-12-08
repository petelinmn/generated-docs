---
title: "03 · Signals"
lang: en
track: angular
kind: module
doc: overview
slug: 03-signals
part: 1
levels: [1, 2, 3, 4]
tags: [angular, signals, reactivity]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 03 · Signals

🌐 [Русский](overview.ru.md) · **English**

> A signal is a value that knows who reads it. Templates, `computed` and `effect` subscribe to signals automatically, so after a change only what depends on it is updated.

## In short

Computation order and effect timing are shown by running on Angular 22.3.2.

## Key ideas

- A signal is read by calling it: `count()`.
- `computed` is lazy and cached.
- Dependencies are whatever was actually read.
- `effect` is for the outside world, not for deriving state.
- Replace the value rather than mutating the object.

## Minimal example

```ts
import { computed, signal } from '@angular/core';

const price = signal(10);
const quantity = signal(2);
const total = computed(() => price() * quantity());

console.log(total());
quantity.set(5);
price.update((value) => value + 1);
console.log(total());
```

```text
20
55
```

## When to use and when not

| Task | Tool |
|---|---|
| Mutable state | `signal` |
| A derived value | `computed` |
| Derived yet editable | `linkedSignal` |
| Writing to `localStorage`, logging, a third-party library | `effect` |
| Event streams, cancellation, time | RxJS |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | signal, computed, effect |
| [2. Advanced theory](advanced.en.md) | linkedSignal, equal, untracked, pitfalls |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn angular 03-signals level 5` |
| 6. Tests | not created yet — `/learn angular 03-signals level 6` |

## Related materials

- [02 · Templates](../../modules/02-templates/overview.en.md)
- [RxJS: Subjects and sharing](../../../rxjs/modules/07-subjects-and-sharing/overview.en.md)
- [State and events in React](../../../react/modules/03-state-and-events/overview.en.md)
- [Angular component interaction](../04-component-interaction/overview.en.md)
- [Angular dependency injection](../05-dependency-injection/overview.en.md)
- [Angular forms](../09-forms/overview.en.md)
- [RxJS in Angular](../10-rxjs-in-angular/overview.en.md)
- [Angular state management](../11-state-management/overview.en.md)
- [Angular change detection](../12-change-detection/overview.en.md)
- [Angular internals and migration](../20-internals-and-migration/overview.en.md)
