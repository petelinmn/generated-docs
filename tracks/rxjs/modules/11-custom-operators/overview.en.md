---
title: "11 · Custom operators and internals"
lang: en
track: rxjs
kind: module
doc: overview
slug: 11-custom-operators
part: 3
levels: [1, 2, 3, 4]
tags: [rxjs, operators, internals, backpressure]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# 11 · Custom operators and internals

🌐 [Русский](overview.ru.md) · **English**

> An operator is a plain function from `Observable` to `Observable`. Usually a custom one is composed from existing ones with `pipe`; `new Observable` is for when they are not enough, and then the contract is your responsibility.

## In short

Per-subscription state, resource cleanup, subscription order and overload are shown on RxJS 7.8.2.

## Key ideas

- Composing with `pipe` is the first choice.
- State is created per subscription.
- The teardown function releases resources.
- Nothing follows `complete` or `error`.
- RxJS pushes values: overload is handled with operators.

## Minimal example

```ts
import { filter, from, map, type OperatorFunction, pipe, toArray } from 'rxjs';

// A custom operator is usually just a named pipe().
const lengthsAbove = (min: number): OperatorFunction<string, number> =>
  pipe(
    map((s: string) => s.length),
    filter((n) => n > min),
  );

from(['a', 'abc', 'abcde'])
  .pipe(lengthsAbove(2), toArray())
  .subscribe((v) => console.log(v.join(' ')));
```

```text
3 5
```

## When to use and when not

| Task | Approach |
|---|---|
| A repeated chain | `pipe(...)` |
| State is needed | `defer` or `new Observable` |
| A new event source | `new Observable`, `fromEventPattern` |
| A stream that is too fast | `throttle`, `sample`, `buffer`, `exhaustMap` |
| The consumer sets the pace | an async iterator, not RxJS |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | composition and new Observable |
| [2. Advanced theory](advanced.en.md) | teardown, backpressure, the contract |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rxjs 11-custom-operators level 5` |
| 6. Tests | not created yet — `/learn rxjs 11-custom-operators level 6` |

## Related materials

- [01 · Observables and subscriptions](../../modules/01-observables-and-subscriptions/overview.en.md)
- [10 · Schedulers](../../modules/10-schedulers/overview.en.md)
- [Iterators and generators](../../../javascript/modules/11-iterators-and-generators/overview.en.md)
