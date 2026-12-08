---
title: "03 · Basic operators: expert"
lang: en
track: rxjs
kind: module
doc: expert
slug: 03-basic-operators
part: 1
tags: [rxjs, operators, filtering, transformation]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 03 · Basic operators: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Reference, state and pitfalls.

## State in a pipeline

```ts
import { map, Observable, of } from 'rxjs';

// A counter outside the pipeline is shared by every subscriber.
let outside = 0;
const shared$ = of('x').pipe(map(() => ++outside));

// scan keeps its state per subscription.
import { scan } from 'rxjs';
const isolated$: Observable<number> = of('x').pipe(scan((n) => n + 1, 0));

shared$.subscribe((v) => console.log('shared', v));
shared$.subscribe((v) => console.log('shared', v));
isolated$.subscribe((v) => console.log('isolated', v));
isolated$.subscribe((v) => console.log('isolated', v));
```

```text
shared 1
shared 2
isolated 1
isolated 1
```

## Reference

| Group | Operators |
|---|---|
| Transforming | `map`, `scan`, `mergeScan`, `pairwise`, `timestamp`, `timeInterval` |
| Filtering | `filter`, `distinct`, `distinctUntilChanged`, `distinctUntilKeyChanged`, `ignoreElements` |
| Start of a stream | `take`, `first`, `find`, `findIndex`, `elementAt`, `skip`, `skipWhile`, `skipUntil` |
| End of a stream | `takeLast`, `last`, `skipLast`, `takeWhile`, `takeUntil` |
| Adding values | `startWith`, `endWith`, `defaultIfEmpty`, `throwIfEmpty` |
| A result after completion | `reduce`, `toArray`, `count`, `min`, `max`, `isEmpty`, `every` |
| Side effects | `tap`, `finalize` |

`tap` takes a function or an object with `next`, `error`, `complete`, `subscribe`, `unsubscribe`, `finalize`. The `mapTo` and `pluck` operators are deprecated: use `map`.

> ⚠️ Check: The list comes from the API reference; only the operators in this module's examples were run.

## Pitfalls

- `scan` without a seed passes the first element through as is.
- `first()` on an empty stream is an `EmptyError`, `take(1)` just completes.
- `distinctUntilChanged` compares objects by reference.
- Mutating an object inside `map` changes it for everyone holding the reference.
- `tap` should not change values: that is what `map` is for.
- `toArray` before an endless source yields nothing.
- `startWith` emits on subscribe, before the source.

> ⚠️ Check: These points follow from the operator documentation; not all were run separately.

## Interview questions

<details><summary>1. Does an operator change the source stream?</summary>

No.

→ [basics](basics.en.md#pipe-map-filter)

</details>

<details><summary>2. Do values move stage by stage in batches?</summary>

No, one at a time through the pipeline.

→ [basics](basics.en.md#how-values-travel)

</details>

<details><summary>3. How does `scan` differ from `reduce`?</summary>

It emits every intermediate value.

→ [basics](basics.en.md#scan-and-reduce)

</details>

<details><summary>4. What happens to an exception in `map`?</summary>

It becomes `error`.

→ [basics](basics.en.md#errors-inside-operators)

</details>

<details><summary>5. Where should `takeUntil` go?</summary>

At the end of the pipeline.

→ [advanced](advanced.en.md#takeuntil)

</details>

<details><summary>6. `first()` versus `take(1)` on empty?</summary>

An error versus completion.

→ [advanced](advanced.en.md#an-empty-stream)

</details>

<details><summary>7. What is risky about `distinct`?</summary>

Growing memory.

→ [advanced](advanced.en.md#distinct-and-distinctuntilchanged)

</details>

<details><summary>8. What does `pairwise` emit?</summary>

Pairs of adjacent values.

→ [advanced](advanced.en.md#startwith-endwith-pairwise)

</details>

<details><summary>9. How to narrow a type in `filter`?</summary>

With a type predicate.

→ [advanced](advanced.en.md#types-and-filter)

</details>

<details><summary>10. Where to keep pipeline state?</summary>

Inside an operator such as `scan`.

→ [expert](expert.en.md#state-in-a-pipeline)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [01 · Observables and subscriptions](../../modules/01-observables-and-subscriptions/overview.en.md)
- [02 · Creating streams](../../modules/02-creation/overview.en.md)
- [JavaScript arrays and collections](../../../javascript/modules/07-arrays-and-collections/overview.en.md)

## Sources

- [Operators guide](https://rxjs.dev/guide/operators)
- [scan](https://rxjs.dev/api/operators/scan)
- [takeUntil](https://rxjs.dev/api/operators/takeUntil)
- [distinctUntilChanged](https://rxjs.dev/api/operators/distinctUntilChanged)
- [first](https://rxjs.dev/api/operators/first)
- [filter](https://rxjs.dev/api/operators/filter)
