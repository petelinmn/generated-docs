---
title: "12 · Patterns and pitfalls: expert"
lang: en
track: rxjs
kind: module
doc: expert
slug: 12-patterns-and-pitfalls
part: 3
tags: [rxjs, patterns, state-management, memory-leaks]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 12 · Patterns and pitfalls: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Purity, upgrading and a checklist.

## Side effects

```ts
import { map, of, tap } from 'rxjs';

let total = 0;
const total$ = of(5).pipe(map((x) => (total += x))); // side effect in map

total$.subscribe((v) => console.log(v));
total$.subscribe((v) => console.log(v)); // same stream, different answer
```

```text
5
10
```

## Upgrading from 6 to 7

| Before | After |
|---|---|
| `toPromise()` | `firstValueFrom`, `lastValueFrom` |
| `retryWhen`, `repeatWhen` | `retry({ delay })`, `repeat({ delay })` |
| `multicast`, `publish`, `refCount` | `share`, `connectable`, `connect` |
| operators from `rxjs/operators` | the same from `rxjs` |
| `combineLatest(a$, b$)` | `combineLatest([a$, b$])` |
| `subscribe(next, error, complete)` | `subscribe({ next, error, complete })` |
| `of(…, scheduler)` | `scheduled(…, scheduler)` |
| `throwError(error)` | `throwError(() => error)` |

Some old forms still work in 7 and are marked deprecated; their removal was planned for 8. As of December 2026 the latest stable version on npm is 7.8.2 and the `next` tag points to `9.0.0-beta.1`.

> ⚠️ Check: The replacement list comes from the deprecation documentation; the old forms were not run here.

## A checklist

| Question | If you cannot answer |
|---|---|
| Who unsubscribes, and when? | add `takeUntil` or `take` |
| What happens on error? | `catchError` at the right level |
| What if values arrive faster than handling? | choose a flattening operator |
| How many times does the request run? | `share` or `shareReplay` |
| What if the stream is empty? | `defaultIfEmpty` |
| Is the timing tested? | `TestScheduler` |

## Pitfalls

- RxJS where a single `await` suffices only makes code harder to read.
- A `$` suffix is a convention, not a type guarantee.
- An `async` function passed to `subscribe` is not awaited: order and errors are lost.
- `distinctUntilChanged` compares references: an object mutated in place "did not change".
- `takeUntil` before `shareReplay` does not unsubscribe the shared source the way one expects.
- A `Subject` instead of a plain variable or callback obscures the data flow.
- A subscription in a service constructor with no stop lives as long as its source.

> ⚠️ Check: These points follow from the operator semantics; they were not run separately here.

## Interview questions

<details><summary>1. What accumulates state from actions?</summary>

`scan`.

→ [basics](basics.en.md#state)

</details>

<details><summary>2. Why `catchError` inside `switchMap`?</summary>

So search survives an error.

→ [basics](basics.en.md#search-as-you-type)

</details>

<details><summary>3. Where to put `takeUntil`?</summary>

At the end of the pipeline.

→ [basics](basics.en.md#stopping-subscriptions)

</details>

<details><summary>4. What does `lastValueFrom(from([1,2,3]))` give?</summary>

3\.

→ [basics](basics.en.md#bridging-to-promises)

</details>

<details><summary>5. Why `exhaustMap` in polling?</summary>

So requests do not overlap.

→ [advanced](advanced.en.md#polling)

</details>

<details><summary>6. What does a simple cache lack?</summary>

Eviction and expiry.

→ [advanced](advanced.en.md#a-keyed-cache)

</details>

<details><summary>7. When does `from(request())` run?</summary>

The request is sent at once.

→ [advanced](advanced.en.md#a-promise-has-already-started)

</details>

<details><summary>8. What does `forkJoin` give with an empty input?</summary>

Only completion.

→ [advanced](advanced.en.md#empty-and-silent-streams)

</details>

<details><summary>9. Why did the second subscriber get a different value?</summary>

`map` mutated outer state.

→ [expert](expert.en.md#side-effects)

</details>

<details><summary>10. What replaces `toPromise`?</summary>

`firstValueFrom` or `lastValueFrom`.

→ [expert](expert.en.md#upgrading-from-6-to-7)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [07 · Subjects and sharing](../../modules/07-subjects-and-sharing/overview.en.md)
- [08 · Error handling](../../modules/08-error-handling/overview.en.md)
- [Performance and memory](../../../javascript/modules/19-performance-and-memory/overview.en.md)

## Sources

- [Устаревшее API и переход](https://rxjs.dev/deprecations)
- [takeUntil](https://rxjs.dev/api/operators/takeUntil)
- [shareReplay](https://rxjs.dev/api/operators/shareReplay)
- [firstValueFrom](https://rxjs.dev/api/index/function/firstValueFrom)
