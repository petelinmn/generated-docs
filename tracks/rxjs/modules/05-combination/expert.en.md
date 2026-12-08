---
title: "05 · Combining streams: expert"
lang: en
track: rxjs
kind: module
doc: expert
slug: 05-combination
part: 2
tags: [rxjs, operators, combination, forkjoin]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 05 · Combining streams: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Ordering traps and a reference.

## Synchronous sources

```ts
import { combineLatest, of } from 'rxjs';

// The first source emits everything before the second one is even subscribed.
combineLatest([of(1, 2, 3), of('a', 'b')]).subscribe((v) => console.log(JSON.stringify(v)));
```

```text
[3,"a"]
[3,"b"]
```

Sources are subscribed in argument order, so the values 1 and 2 are "missed".

## The diamond problem

```ts
import { combineLatest, map, Subject, withLatestFrom } from 'rxjs';

const source$ = new Subject<number>();
const double$ = source$.pipe(map((x) => x * 2));
const square$ = source$.pipe(map((x) => x * x));

combineLatest([double$, square$]).subscribe((v) => console.log('combineLatest', JSON.stringify(v)));
source$.next(2);
source$.next(3); // one input, two emissions: the first mixes old and new
```

```text
combineLatest [4,4]
combineLatest [6,4]
combineLatest [6,9]
```

One source change travels the two branches in turn, and between them an inconsistent result is visible. The cure is to compute both in a single `map`.

## partition

```ts
import { of, partition } from 'rxjs';

const [even$, odd$] = partition(of(1, 2, 3, 4), (x) => x % 2 === 0);
even$.subscribe((v) => console.log('even', v));
odd$.subscribe((v) => console.log('odd', v));
```

```text
even 2
even 4
odd 1
odd 3
```

`partition` makes two streams over one source: with a cold source that means two executions.

## Reference

| Function | Subscribes | Emits | Completes |
|---|---|---|---|
| `merge` / `mergeWith` | to all at once (or limited) | every value | when all complete |
| `concat` / `concatWith` | one after another | every value | after the last source |
| `combineLatest` / `…With` | at once | an array or object of the latest | when all complete; at once if a source completes empty |
| `zip` / `zipWith` | at once | sets by index | when no more sets can be formed |
| `forkJoin` | at once | one set of last values | after all |
| `race` / `raceWith` | at once, then only the winner | the winner's values | as the winner |
| `withLatestFrom` | to the secondary before the main one | one per main value | as the main stream |

`combineLatest` and `forkJoin` take an array or an object; listing arguments is deprecated. For a stream of streams there are `mergeAll`, `concatAll`, `combineLatestAll`, `switchAll`.

> ⚠️ Check: Parts of the "Completes" column come from the documentation and were not checked separately.

## Interview questions

<details><summary>1. How does `merge` differ from `concat`?</summary>

Simultaneous versus sequential.

→ [basics](basics.en.md#merge-and-concat)

</details>

<details><summary>2. When does `combineLatest` first emit?</summary>

Once every source has a value.

→ [basics](basics.en.md#combinelatest)

</details>

<details><summary>3. The promise analogue of `forkJoin`?</summary>

`Promise.all`.

→ [basics](basics.en.md#forkjoin)

</details>

<details><summary>4. Who drives `withLatestFrom`?</summary>

The main stream.

→ [basics](basics.en.md#zip-withlatestfrom-race)

</details>

<details><summary>5. How to limit `merge` concurrency?</summary>

With a trailing number argument.

→ [advanced](advanced.en.md#limiting-concurrency)

</details>

<details><summary>6. What if one `forkJoin` input is empty?</summary>

There is no result.

→ [advanced](advanced.en.md#forkjoin-edge-cases)

</details>

<details><summary>7. What happens to the others on an error?</summary>

They are unsubscribed.

→ [advanced](advanced.en.md#handling-errors)

</details>

<details><summary>8. How to make a part optional?</summary>

`catchError` on the inner stream.

→ [advanced](advanced.en.md#handling-errors)

</details>

<details><summary>9. Why does `combineLatest` miss values of a synchronous source?</summary>

It subscribes in order.

→ [expert](expert.en.md#synchronous-sources)

</details>

<details><summary>10. What is the diamond problem?</summary>

One source via two branches yields an inconsistent intermediate value.

→ [expert](expert.en.md#the-diamond-problem)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [03 · Basic operators](../../modules/03-basic-operators/overview.en.md)
- [04 · Time operators](../../modules/04-time-operators/overview.en.md)
- [Asynchronous JavaScript](../../../javascript/modules/12-promises-and-async-await/overview.en.md)

## Sources

- [combineLatest](https://rxjs.dev/api/index/function/combineLatest)
- [forkJoin](https://rxjs.dev/api/index/function/forkJoin)
- [merge](https://rxjs.dev/api/index/function/merge)
- [concat](https://rxjs.dev/api/index/function/concat)
- [withLatestFrom](https://rxjs.dev/api/operators/withLatestFrom)
- [zip](https://rxjs.dev/api/index/function/zip)
- [race](https://rxjs.dev/api/index/function/race)
