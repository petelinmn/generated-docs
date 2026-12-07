---
title: "03 · Basic operators"
lang: en
track: rxjs
kind: module
doc: overview
slug: 03-basic-operators
part: 1
levels: [1, 2, 3, 4]
tags: [rxjs, operators, filtering, transformation]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# 03 · Basic operators

🌐 [Русский](overview.ru.md) · **English**

> An operator is a function that takes one stream and returns a new one. `pipe` chains them into a pipeline that starts working only on subscribe.

## In short

Transforming, filtering, accumulating and limiting a stream were checked by running RxJS 7.8.2.

## Key ideas

- Operators do not change the source, they create a new stream.
- Each value goes through the whole pipeline before the next one starts.
- `scan` emits intermediate results, `reduce` only the final one.
- `take` and `takeUntil` complete the stream and release the source.
- An exception inside an operator becomes an `error` notification.

## Minimal example

```ts
import { filter, map, of } from 'rxjs';

const source$ = of(1, 2, 3, 4, 5);
const squaresOfOdd$ = source$.pipe(
  filter((x) => x % 2 === 1),
  map((x) => x * x),
);

squaresOfOdd$.subscribe((v) => console.log(v));
source$.subscribe((v) => console.log('source is unchanged:', v));
```

```text
1
9
25
source is unchanged: 1
source is unchanged: 2
source is unchanged: 3
source is unchanged: 4
source is unchanged: 5
```

## When to use and when not

| Task | Operator |
|---|---|
| Transform a value | `map` |
| Drop values | `filter` |
| Look without changing | `tap` |
| Accumulate state | `scan` |
| Limit the count or lifetime | `take`, `takeUntil` |
| Remove consecutive repeats | `distinctUntilChanged` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | pipe, map, filter, scan, take |
| [2. Advanced theory](advanced.en.md) | takeUntil, distinct, pipeline laziness |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rxjs 03-basic-operators level 5` |
| 6. Tests | not created yet — `/learn rxjs 03-basic-operators level 6` |

## Related materials

- [01 · Observables and subscriptions](../../modules/01-observables-and-subscriptions/overview.en.md)
- [02 · Creating streams](../../modules/02-creation/overview.en.md)
- [JavaScript arrays and collections](../../../javascript/modules/07-arrays-and-collections/overview.en.md)
- [RxJS time operators](../04-time-operators/overview.en.md)
- [RxJS combining streams](../05-combination/overview.en.md)
