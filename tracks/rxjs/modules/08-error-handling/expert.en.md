---
title: "08 · Error handling: expert"
lang: en
track: rxjs
kind: module
doc: expert
slug: 08-error-handling
part: 2
tags: [rxjs, error-handling, retry]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 08 · Error handling: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Repetition, notifications and pitfalls.

## repeat

```ts
import { defer, of, repeat } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  const log = (...parts: unknown[]) => console.log(scheduler.now(), ...parts);

  let n = 0;
  defer(() => of(++n))
    .pipe(repeat({ count: 3, delay: 100 }))
    .subscribe({ next: (v) => log('poll', v), complete: () => log('complete') });
});
```

```text
0 poll 1
100 poll 2
200 poll 3
200 complete
```

`repeat` resubscribes after `complete`, `retry` after `error`.

## The second argument of catchError

```ts
import { catchError, map, of, take } from 'rxjs';

// The second argument of catchError is the stream that failed.
of(1, 2, 3)
  .pipe(
    map((x) => {
      if (x === 3) throw new Error('boom');
      return x;
    }),
    catchError((_error, caught) => caught),
    take(5),
  )
  .subscribe((v) => console.log(v));
```

```text
1
2
1
2
1
```

This is an endless retry. With no limit a persistent error loops forever.

## materialize

```ts
import { concat, dematerialize, materialize, of, throwError } from 'rxjs';

const source$ = concat(of(1), throwError(() => new Error('x')));

source$.pipe(materialize()).subscribe((n) => console.log(n.kind, n.kind === 'N' ? n.value : ''));

source$
  .pipe(materialize(), dematerialize())
  .subscribe({ next: (v) => console.log('back', v), error: () => console.log('back error') });
```

```text
N 1
E 
back 1
back error
```

## Logging

```ts
import { tap, throwError } from 'rxjs';

throwError(() => new Error('disk full'))
  .pipe(tap({ error: (e: Error) => console.log('logged:', e.message), finalize: () => console.log('done') }))
  .subscribe({ error: (e: Error) => console.log('handled:', e.message) });
```

```text
logged: disk full
handled: disk full
done
```

## Reference

| `retry({ … })` | Meaning |
|---|---|
| `count` | number of retries; unlimited by default |
| `delay` | milliseconds or a function `(error, retryCount)` returning a signal stream |
| `resetOnSuccess` | reset the counter after a successful value; `false` by default |

| `repeat({ … })` | Meaning |
|---|---|
| `count` | total number of subscriptions including the first |
| `delay` | a number or a function returning a signal stream |

| `timeout({ … })` | Meaning |
|---|---|
| `first` | limit until the first value |
| `each` | limit between values |
| `with` | a replacement stream instead of a `TimeoutError` |

`count` differs between `retry` and `repeat`: `retry(3)` gives up to four subscriptions, `repeat(3)` gives three. `retryWhen` and `repeatWhen` are deprecated.

> ⚠️ Check: The defaults come from the documentation; `resetOnSuccess`, `each`, `with` and `retryWhen` were not run here.

## Pitfalls

- A `catchError` in the outer pipeline after `switchMap` stops the whole stream; put it inside.
- `retry` without `count` and `delay` on a persistent error spins with no pause.
- A `retry` resubscribes only to what precedes it in the pipeline.
- `finalize` receives neither a value nor the reason for ending.
- `forkJoin` fails entirely because of one error: catch inside each input.
- An error thrown in a `next` handler does not reach the `error` handler of the same subscription.
- Many clients retrying at once finish off a server: add jitter to the delay.

> ⚠️ Check: These points follow from the operator semantics; they were not run separately here.

## Interview questions

<details><summary>1. Does `complete` follow `error`?</summary>

No.

→ [basics](basics.en.md#an-error-ends-the-stream)

</details>

<details><summary>2. What must the `catchError` function return?</summary>

A replacement stream.

→ [basics](basics.en.md#catcherror)

</details>

<details><summary>3. When does `finalize` run?</summary>

On completion, error and unsubscribe.

→ [basics](basics.en.md#finalize)

</details>

<details><summary>4. How many attempts does `retry(2)` give?</summary>

Up to three.

→ [basics](basics.en.md#retry)

</details>

<details><summary>5. What does the `delay` function return?</summary>

A stream whose first value triggers the retry.

→ [advanced](advanced.en.md#growing-delays)

</details>

<details><summary>6. How to stop retrying on 4xx?</summary>

Return `throwError` from `delay`.

→ [advanced](advanced.en.md#not-everything-is-worth-retrying)

</details>

<details><summary>7. Why did values repeat?</summary>

Resubscribing restarts the source.

→ [advanced](advanced.en.md#a-retry-starts-from-the-beginning)

</details>

<details><summary>8. How does `repeat` differ from `retry`?</summary>

It reacts to `complete`.

→ [expert](expert.en.md#repeat)

</details>

<details><summary>9. What is `caught`?</summary>

The failed stream itself.

→ [expert](expert.en.md#the-second-argument-of-catcherror)

</details>

<details><summary>10. What does `materialize` do?</summary>

Turns notifications into values.

→ [expert](expert.en.md#materialize)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [06 · Higher-order mapping](../../modules/06-higher-order-mapping/overview.en.md)
- [07 · Subjects and sharing](../../modules/07-subjects-and-sharing/overview.en.md)
- [Errors and debugging](../../../javascript/modules/14-errors-and-debugging/overview.en.md)

## Sources

- [catchError](https://rxjs.dev/api/operators/catchError)
- [retry](https://rxjs.dev/api/operators/retry)
- [repeat](https://rxjs.dev/api/operators/repeat)
- [finalize](https://rxjs.dev/api/operators/finalize)
- [timeout](https://rxjs.dev/api/operators/timeout)
- [Observer](https://rxjs.dev/guide/observer)
