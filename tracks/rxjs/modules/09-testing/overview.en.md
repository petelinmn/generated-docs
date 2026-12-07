---
title: "09 · Testing streams"
lang: en
track: rxjs
kind: module
doc: overview
slug: 09-testing
part: 2
levels: [1, 2, 3, 4]
tags: [rxjs, testing, marble-testing, virtual-time]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# 09 · Testing streams

🌐 [Русский](overview.ru.md) · **English**

> RxJS code is tested in two ways: synchronous streams with ordinary comparisons, and time-based streams in `TestScheduler`, where time is virtual and expectations are written as marble diagrams.

## In short

All tests in the module run on `node:assert` and the RxJS 7.8.2 `TestScheduler`; in a project the same works inside any test framework.

## Key ideas

- Synchronous code is tested without a scheduler.
- Inside `run` one character is one millisecond.
- `cold` starts on subscription, `hot` runs on its own.
- Values, timing and subscriptions can all be asserted.
- Promises do not obey virtual time.

## Minimal example

```ts
import assert from 'node:assert/strict';
import { filter, map } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler((actual, expected) => assert.deepStrictEqual(actual, expected));

scheduler.run(({ cold, expectObservable }) => {
  const source$ = cold('-a-b-c|', { a: 1, b: 2, c: 3 });
  const result$ = source$.pipe(
    filter((x) => x % 2 === 1),
    map((x) => x * 10),
  );

  expectObservable(result$).toBe('-a---c|', { a: 10, c: 30 });
});
console.log('passed');
```

```text
passed
```

## When to use and when not

| What is tested | Approach |
|---|---|
| Value transformation | `toArray` and compare |
| A single result | `firstValueFrom`, `lastValueFrom` |
| Delays, `debounce`, retries | `TestScheduler` |
| Cancellation and unsubscription | `expectSubscriptions` |
| Real HTTP | an integration test |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | TestScheduler, marble diagrams |
| [2. Advanced theory](advanced.en.md) | subscriptions, errors, async code |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rxjs 09-testing level 5` |
| 6. Tests | not created yet — `/learn rxjs 09-testing level 6` |

## Related materials

- [04 · Time operators](../../modules/04-time-operators/overview.en.md)
- [08 · Error handling](../../modules/08-error-handling/overview.en.md)
- [Testing in JavaScript](../../../javascript/modules/15-testing/overview.en.md)
- [RxJS schedulers](../10-schedulers/overview.en.md)
