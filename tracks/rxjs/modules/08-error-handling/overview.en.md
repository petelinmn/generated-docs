---
title: "08 · Error handling"
lang: en
track: rxjs
kind: module
doc: overview
slug: 08-error-handling
part: 2
levels: [1, 2, 3, 4]
tags: [rxjs, error-handling, retry]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# 08 · Error handling

🌐 [Русский](overview.ru.md) · **English**

> An error in RxJS is the end of a stream: no values follow `error`. Recovering means subscribing to something again: a replacement (`catchError`) or the same source (`retry`).

## In short

Catching, retrying, timeouts and operator order are checked on RxJS 7.8.2.

## Key ideas

- `error` terminates a stream.
- `catchError` swaps in another stream.
- `retry` resubscribes.
- `finalize` runs however the stream ends.
- Operator order changes behaviour.

## Minimal example

```ts
import { catchError, EMPTY, of, throwError } from 'rxjs';

const failing$ = throwError(() => new Error('404'));
const log = {
  next: (v: string) => console.log('next', v),
  error: (e: Error) => console.log('error', e.message),
  complete: () => console.log('complete'),
};

console.log('--- replace');
failing$.pipe(catchError(() => of('default'))).subscribe(log);

console.log('--- swallow');
failing$.pipe(catchError(() => EMPTY)).subscribe(log);

console.log('--- rethrow');
failing$
  .pipe(catchError((e: Error) => throwError(() => new Error(`load failed: ${e.message}`))))
  .subscribe(log);
```

```text
--- replace
next default
complete
--- swallow
complete
--- rethrow
error load failed: 404
```

## When to use and when not

| Task | Tool |
|---|---|
| A default value | `catchError` with `of` |
| A transient network failure | `retry` with a delay |
| A response that takes too long | `timeout` |
| Releasing a resource, hiding a spinner | `finalize` |
| Periodic polling | `repeat` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | catchError, retry, finalize |
| [2. Advanced theory](advanced.en.md) | delayed retries, repeat, materialize |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rxjs 08-error-handling level 5` |
| 6. Tests | not created yet — `/learn rxjs 08-error-handling level 6` |

## Related materials

- [06 · Higher-order mapping](../../modules/06-higher-order-mapping/overview.en.md)
- [07 · Subjects and sharing](../../modules/07-subjects-and-sharing/overview.en.md)
- [Errors and debugging](../../../javascript/modules/14-errors-and-debugging/overview.en.md)
- [RxJS testing streams](../09-testing/overview.en.md)
- [RxJS patterns and pitfalls](../12-patterns-and-pitfalls/overview.en.md)
- [Angular HTTP](../../../angular/modules/08-http/overview.en.md)
