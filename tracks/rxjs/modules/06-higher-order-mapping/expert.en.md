---
title: "06 · Higher-order mapping: expert"
lang: en
track: rxjs
kind: module
doc: expert
slug: 06-higher-order-mapping
part: 2
tags: [rxjs, operators, switchmap, concurrency]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 06 · Higher-order mapping: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Equivalences, reference and pitfalls.

## map plus All

```ts
import { concatAll, from, map, of, toArray } from 'rxjs';

from([1, 2])
  .pipe(
    map((x) => of(`${x}a`, `${x}b`)), // a stream of streams
    concatAll(), // concatMap = map + concatAll
    toArray(),
  )
  .subscribe((v) => console.log(v.join(' ')));
```

```text
1a 1b 2a 2b
```

## mergeScan and switchScan

```ts
import { from, mergeScan, of, switchScan } from 'rxjs';

const add = (total: number, x: number) => of(total + x);

from([1, 2, 3]).pipe(mergeScan(add, 0)).subscribe((v) => console.log('mergeScan', v));
from([1, 2, 3]).pipe(switchScan(add, 100)).subscribe((v) => console.log('switchScan', v));
```

```text
mergeScan 1
mergeScan 3
mergeScan 6
switchScan 101
switchScan 103
switchScan 106
```

These are `scan` where the accumulator returns a stream.

## The value index

```ts
import { of, from, mergeMap } from 'rxjs';

from(['a', 'b'])
  .pipe(mergeMap((value, index) => of(`${index}:${value}`)))
  .subscribe((v) => console.log(v));
```

```text
0:a
1:b
```

## Reference

| Operator | While busy | Result order | Memory |
|---|---|---|---|
| `mergeMap` | starts another | by readiness | grows with slow inners |
| `concatMap` | queues | as the source | unbounded queue |
| `switchMap` | cancels the old one | the latest only | one inner |
| `exhaustMap` | drops the new value | as the source, with gaps | one inner |

| Stream-of-streams operator | Equals |
|---|---|
| `mergeAll(n)` | `mergeMap(x => x, n)` |
| `concatAll()` | `concatMap(x => x)` |
| `switchAll()` | `switchMap(x => x)` |
| `exhaustAll()` | `exhaustMap(x => x)` |

The result completes once the source and all relevant inner streams have completed. `flatMap` is a deprecated name of `mergeMap`; `mergeMap` and `concatMap` have a deprecated `resultSelector` argument.

> ⚠️ Check: The deprecated names and parameters come from the documentation; they were not run here.

## Pitfalls

- `switchMap` on saving loses results and leaves it unclear what was saved.
- `mergeMap` on user input shows a stale answer over a newer one.
- `concatMap` with an endless inner stream never moves to the next value.
- `map` with a `subscribe` inside gives nested subscriptions with no cancellation or error handling.
- An endless inner stream keeps the outer one from completing.
- `expand` without an exit to `EMPTY` loops; a synchronous source can overflow the stack.
- `forkJoin` inside `mergeMap` over a large list with no concurrency limit overloads the server.

> ⚠️ Check: These points follow from the operator semantics; they were not run separately here.

## Interview questions

<details><summary>1. What does `map` returning an `Observable` give?</summary>

A stream of streams.

→ [basics](basics.en.md#why-flatten)

</details>

<details><summary>2. What does `switchMap` do with the previous inner?</summary>

Unsubscribes.

→ [basics](basics.en.md#switchmap)

</details>

<details><summary>3. Which keeps order and loses nothing?</summary>

`concatMap`.

→ [basics](basics.en.md#concatmap)

</details>

<details><summary>4. When does `exhaustMap` drop a value?</summary>

While an inner stream is active.

→ [basics](basics.en.md#exhaustmap)

</details>

<details><summary>5. Express `concatMap` through `mergeMap`.</summary>

`mergeMap` with concurrency 1.

→ [advanced](advanced.en.md#limiting-concurrency)

</details>

<details><summary>6. Does cancellation roll back a server write?</summary>

No.

→ [advanced](advanced.en.md#cancellation)

</details>

<details><summary>7. Where to catch a request error?</summary>

Inside the inner stream.

→ [advanced](advanced.en.md#errors-in-inner-streams)

</details>

<details><summary>8. What is `expand` for?</summary>

Recursive loading.

→ [advanced](advanced.en.md#expand)

</details>

<details><summary>9. `switchMap` via `switchAll`?</summary>

`map` followed by `switchAll`.

→ [expert](expert.en.md#map-plus-all)

</details>

<details><summary>10. What grows in `concatMap` with a fast source?</summary>

The queue.

→ [expert](expert.en.md#reference)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [05 · Combining streams](../../modules/05-combination/overview.en.md)
- [04 · Time operators](../../modules/04-time-operators/overview.en.md)
- [Asynchronous JavaScript](../../../javascript/modules/12-promises-and-async-await/overview.en.md)

## Sources

- [switchMap](https://rxjs.dev/api/operators/switchMap)
- [mergeMap](https://rxjs.dev/api/operators/mergeMap)
- [concatMap](https://rxjs.dev/api/operators/concatMap)
- [exhaustMap](https://rxjs.dev/api/operators/exhaustMap)
- [groupBy](https://rxjs.dev/api/operators/groupBy)
- [expand](https://rxjs.dev/api/operators/expand)
