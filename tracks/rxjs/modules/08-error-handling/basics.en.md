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
updated: 2026-12-08
---

# 08 · Error handling: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

How an error travels and how to catch it.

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
