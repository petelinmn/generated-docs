---
title: "08 · Error handling: basics"
lang: en
track: rxjs
kind: module
doc: basics
slug: 08-error-handling
part: 2
tags: [rxjs, error-handling, retry]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 08 · Error handling: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

The streams from [module 07](../07-subjects-and-sharing/basics.en.md) live long and a source failure can happen at any moment. An [error in an operator](../03-basic-operators/basics.en.md) closes the stream and `try/catch` around `subscribe` does not catch it. By the end of the module the reader can:

- catch an error (`catchError`): replace it with a value, swallow it or pass it on;
- repeat a request with pauses (`retry`) and clean up in any outcome (`finalize`);
- place `catchError` so that the outer stream survives the failure of one request.

## The model: a fuse

An error in a stream is a blown fuse: the circuit no longer works. An **`error` notification** is the end of a stream like `complete`: no values after it. Error-handling operators are backup circuits: `catchError` swaps a failing source for another, `retry` tries to subscribe again and `finalize` runs on any completion like a `finally` block. Exceptions do not fly out of `subscribe`: they go along the chain as notifications and without an `error` handler the exception is thrown separately (in Node as `uncaughtException`).

```mermaid
flowchart LR
  S[source] -->|error| R["retry: subscribe again"]
  R -->|still failing| C["catchError: fallback value"]
  C --> F["finalize: always"]
  F --> O[subscriber]
```

## An error ends the stream

```ts
import { map, of } from 'rxjs';

of(1, 2, 3)
  .pipe(
    map((x) => {
      if (x === 2) throw new Error('bad value');
      return x;
    }),
  )
  .subscribe({
    next: (v) => console.log('next', v),
    error: (e: Error) => console.log('error', e.message),
    complete: () => console.log('complete'), // never runs
  });
```

```text
next 1
error bad value
```

## try does not help

```ts
import { map, of } from 'rxjs';

const broken$ = of(1).pipe(
  map(() => {
    throw new Error('boom');
  }),
);

process.on('uncaughtException', (e) => console.log('uncaught:', e.message));

try {
  broken$.subscribe(); // no error handler
  console.log('subscribe returned normally');
} catch {
  console.log('never reached');
}
```

```text
subscribe returned normally
uncaught: boom
```

RxJS does not throw out of `subscribe`; it rethrows the error separately. Pass an `error` handler or use `catchError`.

## catchError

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

## finalize

```ts
import { finalize, NEVER, of, throwError } from 'rxjs';

const watch = (name: string) => finalize(() => console.log('finalize', name));

of(1).pipe(watch('complete')).subscribe();
throwError(() => new Error('x')).pipe(watch('error')).subscribe({ error: () => {} });

const subscription = NEVER.pipe(watch('unsubscribe')).subscribe();
console.log('unsubscribing');
subscription.unsubscribe();
```

```text
finalize complete
finalize error
unsubscribing
finalize unsubscribe
```

## retry

```ts
import { defer, of, retry, throwError } from 'rxjs';

let attempt = 0;
const request$ = defer(() => {
  attempt += 1;
  console.log('attempt', attempt);
  return attempt < 3 ? throwError(() => new Error('503')) : of('ok');
});

request$.pipe(retry(2)).subscribe((v) => console.log(v));
```

```text
attempt 1
attempt 2
attempt 3
ok
```

`retry(2)` means up to two retries, that is up to three attempts.

## A scenario: an unreliable profile service

The service answers with a 503 error to the first two attempts. The request has to be repeated with pauses, a fallback value shown on failure and the loading indicator turned off in any case. Separately it shows how the position of `catchError` decides the fate of the outer stream.

```ts
import { catchError, concat, defer, finalize, map, of, retry, switchMap, throwError, timer, from } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
const now = () => String(scheduler.now()).padStart(4);

scheduler.run(() => {
  // A flaky service: attempts 1 and 2 fail with 503, attempt 3 succeeds
  let attempt = 0;
  const loadProfile$ = defer(() => {
    attempt += 1;
    console.log(now(), `attempt ${attempt}`);
    return attempt < 3 ? throwError(() => new Error('503')) : of('profile of Ann');
  });

  let spinner = true;
  loadProfile$
    .pipe(
      retry({ count: 3, delay: (_error, n) => timer(100 * n) }),   // wait 100, 200, ... ms between attempts
      catchError(() => of('default profile')),                     // the last resort
      finalize(() => { spinner = false; console.log(now(), 'finalize: spinner off'); }),
    )
    .subscribe((v) => console.log(now(), 'result:', v));

  // Where catchError stands decides whether the OUTER stream survives
  const clicks$ = from([1, 2, 3]);
  const call = (id: number) => (id === 2 ? throwError(() => new Error(`id ${id} failed`)) : of(`ok ${id}`));

  console.log('-- catchError outside: the first failure ends everything');
  clicks$.pipe(switchMap(call), catchError((e) => of(`stopped: ${e.message}`)))
    .subscribe((v) => console.log('  ', v));

  console.log('-- catchError inside: the outer stream continues');
  clicks$.pipe(switchMap((id) => call(id).pipe(catchError((e) => of(`recovered: ${e.message}`)))))
    .subscribe((v) => console.log('  ', v));
});
```

```text
   0 attempt 1
-- catchError outside: the first failure ends everything
   ok 1
   stopped: id 2 failed
-- catchError inside: the outer stream continues
   ok 1
   recovered: id 2 failed
   ok 3
 100 attempt 2
 300 attempt 3
 300 result: profile of Ann
 300 finalize: spinner off
```

### Walkthrough

- `retry({ count: 3, delay })` resubscribes to the source after an error. The `delay` factory gets the retry number and returns a timer stream: pauses of 100 and 200 ms (virtual time). The third attempt at the 300 mark succeeds and `catchError` was not needed.
- `defer` is necessary: without it a retry would subscribe to the same ready result. `defer` calls the function again and makes a new attempt.
- `finalize` ran once at the end after the result: it fires on completion, error and unsubscribe so it suits turning an indicator off.
- In the "outside" part the error on `id 2` ended the whole outer stream: `3` was not handled. In the "inside" part `catchError` is inside `switchMap`, the error becomes a value of the inner stream and the outer stream continues. The rule: for an event stream to live after one request fails, catch inside.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a fallback value on failure | `catchError(() => of(default))` | `try/catch` around `subscribe` |
| a temporary network failure | `retry` with a delay | an immediate retry in a loop |
| turn an indicator off in any outcome | `finalize` | code in `next` and `error` |
| the outer stream must survive a request failure | `catchError` inside `switchMap` | `catchError` outside |
| report an error upward | `catchError` + `throwError` | swallowing without a trace |

Comparison with analogues: `catchError` corresponds to `catch` of a `Promise` and `try/catch` in an `async` function but does not finish the chain for good: it can swap the source. `retry` has no direct `Promise` analogue: a retry has to be written by hand. `finalize` is the analogue of `finally`. More in the [advanced theory](advanced.en.md); about retries and failures in distributed systems see [distributed systems](../../../distributed-systems/overview.en.md).

## Try it yourself

1. What does the scenario print if `defer` around `loadProfile$` is removed?
2. What happens with `retry({ count: 3 })` without `delay` if the source fails instantly?
3. Why does `catchError(() => EMPTY)` swallow the error and why is that dangerous?

<details>
<summary>Answers</summary>

1. The function would run once at stream creation and `retry` would subscribe to the same ready `throwError` and all retries would end with an error.
2. Three resubscriptions in a row without pauses: instant retries would load the service; a delay is needed.
3. `EMPTY` completes the stream without a value and without an error: the subscriber does not learn about the failure. The error should at least be logged.

</details>

## Summary

- An error ends the stream; `try/catch` around `subscribe` does not catch it, an `error` handler or `catchError` is needed.
- `catchError` swaps the source: for a value, an empty stream or a new error.
- `retry({ count, delay })` resubscribes; the source for a retry must be wrapped in `defer`.
- `finalize` fires on completion, error and unsubscribe.
- `catchError` inside `switchMap`/`mergeMap` keeps the outer stream.

**Next:** how to test such streams without real time — in [module 09](../09-testing/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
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
