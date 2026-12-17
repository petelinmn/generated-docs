---
title: "02 · Polling a job status"
lang: en
track: rxjs
kind: code-review
doc: task
slug: 02-poll-status
part: 2
tags: [code-review]
versions: "RxJS 7.8, TypeScript 7.0"
status: draft
updated: 2026-12-16
---


# 02 · Polling a job status 🟡

🌐 [Русский](02-poll-status.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A page polls the server until a job finishes. Requirements:

- The first poll is immediate, later ones are once a second.
- Two polls never run at the same time: if a reply is still pending the next tick is skipped and the request is not cancelled.
- All statuses are emitted, **including** the final `'done'`, after which the stream completes.
- A failed poll is retried up to 3 times with a 2 second pause; then the error is passed on.
- Unsubscribing stops the polling.

## Code

`poll-status.ts`:

```typescript
import { interval, Observable, retry, switchMap, takeWhile } from 'rxjs';

export function pollStatus(check: () => Observable<string>): Observable<string> {
  return interval(1000).pipe(
    switchMap(() => check()),
    takeWhile((status) => status !== 'done'),
    retry(3),
  );
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 2 blockers and 2 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 4 · important · the first poll comes after a second**

`interval(1000)` waits a period before the first value. For "now, then every second" use `timer(0, 1000)`.

**PR comment:** "`timer(0, 1000)` instead of `interval`"

</details>

<details><summary>Problem 2</summary>

**Line 5 · blocker · `switchMap` cancels a slow poll**

If a reply takes longer than a second, every tick cancels the previous request and none ever finishes: the status never shows. Use `exhaustMap`, which ignores ticks while the inner stream is busy.

**PR comment:** "Blocker: use `exhaustMap`"

</details>

<details><summary>Problem 3</summary>

**Line 6 · blocker · the final status is lost**

By default `takeWhile` does not pass the element on which the condition turned false. The subscriber never sees `'done'` and does not learn how the job ended. Pass `inclusive = true` as the second argument.

**PR comment:** "Blocker: `takeWhile(..., true)`"

</details>

<details><summary>Problem 4</summary>

**Line 7 · important · a retry without a pause, on the outer stream**

`retry(3)` repeats at once, which on a failing service is three instant requests in a row. It also recreates the whole outer stream, the timer included. Use `retry({ count: 3, delay: 2000 })` on the request itself.

**PR comment:** "Retry with a delay, on the inner request"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 3.** The function takes a factory, not a ready `Observable`: every poll must start a new request. That is right.

</details>

<details><summary>Comments that do not count</summary>

Polling every second with no time limit can last for ever; for long jobs add a `timeout` or a growing interval.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/poll-status.ts](code/fixed/poll-status.ts), [code/tests/poll-status.test.ts](code/tests/poll-status.test.ts).

```bash
cd tracks/rxjs/code-review/code
npx vitest run poll-status
```

</details>

<details><summary>Related materials</summary>

- [06 · Higher-order mapping](../modules/06-higher-order-mapping/overview.en.md)
- [08 · Error handling](../modules/08-error-handling/overview.en.md)
- [04 · Time operators](../modules/04-time-operators/overview.en.md)

</details>

<details><summary>Sources</summary>

- [exhaustMap](https://rxjs.dev/api/operators/exhaustMap)
- [takeWhile](https://rxjs.dev/api/operators/takeWhile)
- [retry](https://rxjs.dev/api/operators/retry)

</details>
