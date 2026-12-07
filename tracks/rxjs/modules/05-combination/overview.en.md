---
title: "05 · Combining streams"
lang: en
track: rxjs
kind: module
doc: overview
slug: 05-combination
part: 2
levels: [1, 2, 3, 4]
tags: [rxjs, operators, combination, forkjoin]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# 05 · Combining streams

🌐 [Русский](overview.ru.md) · **English**

> Combination functions join several streams. They differ in two questions: when a result is emitted and when each source is subscribed.

## In short

The behaviour is shown on two streams with a known schedule in the virtual time of RxJS 7.8.2.

## Key ideas

- `merge` takes everything as it comes, `concat` goes one after another.
- `combineLatest` waits for a first value from each, then reacts to any.
- `forkJoin` emits one result after all complete.
- `zip` pairs by index, `withLatestFrom` on demand of the main stream.
- An error from any source ends the combination.

## Minimal example

```ts
import { delay, forkJoin, of } from 'rxjs';

const user$ = of({ name: 'Ann' }).pipe(delay(20));
const orders$ = of(1, 2, 3).pipe(delay(10)); // only the last value is kept

forkJoin({ user: user$, lastOrder: orders$ }).subscribe({
  next: (result) => console.log(JSON.stringify(result)),
  complete: () => console.log('complete'),
});
```

```text
{"user":{"name":"Ann"},"lastOrder":3}
complete
```

## When to use and when not

| Task | Function |
|---|---|
| Several requests, one combined result | `forkJoin` |
| Recompute when any input changes | `combineLatest` |
| On an event, take the current state | `withLatestFrom` |
| Merge events from several sources | `merge` |
| Run in order | `concat` |
| The first to answer | `race` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | merge, concat, combineLatest, forkJoin |
| [2. Advanced theory](advanced.en.md) | zip, withLatestFrom, race, errors and empty streams |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rxjs 05-combination level 5` |
| 6. Tests | not created yet — `/learn rxjs 05-combination level 6` |

## Related materials

- [03 · Basic operators](../../modules/03-basic-operators/overview.en.md)
- [04 · Time operators](../../modules/04-time-operators/overview.en.md)
- [Asynchronous JavaScript](../../../javascript/modules/12-promises-and-async-await/overview.en.md)
- [RxJS higher-order mapping](../06-higher-order-mapping/overview.en.md)
