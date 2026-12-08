---
title: "08 · Error handling: advanced"
lang: en
track: rxjs
kind: module
doc: advanced
slug: 08-error-handling
part: 2
tags: [rxjs, error-handling, retry]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 08 · Error handling: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Retry strategies, timeouts and order.

## Growing delays

```ts
import { defer, retry, throwError, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  const log = (...parts: unknown[]) => console.log(scheduler.now(), ...parts);

  const request$ = defer(() => {
    log('attempt');
    return throwError(() => new Error('503'));
  });

  request$
    .pipe(retry({ count: 3, delay: (_error, retryCount) => timer(100 * 2 ** (retryCount - 1)) }))
    .subscribe({ error: (e: Error) => log('gave up:', e.message) });
});
```

```text
0 attempt
100 attempt
300 attempt
700 attempt
700 gave up: 503
```

## Not everything is worth retrying

```ts
import { defer, retry, throwError, timer } from 'rxjs';

class HttpError extends Error {
  readonly status: number;

  constructor(status: number) {
    super(`HTTP ${status}`);
    this.status = status;
  }
}

const request = (status: number) =>
  defer(() => {
    console.log('request', status);
    return throwError(() => new HttpError(status));
  }).pipe(
    retry({
      count: 2,
      // Throwing from delay stops the retries at once.
      delay: (error: HttpError) => (error.status >= 500 ? timer(1) : throwError(() => error)),
    }),
  );

request(404).subscribe({
  error: (e: Error) => {
    console.log('failed', e.message);
    request(503).subscribe({ error: (e2: Error) => console.log('failed', e2.message) });
  },
});
```

```text
request 404
failed HTTP 404
request 503
request 503
request 503
failed HTTP 503
```

## A retry starts from the beginning

```ts
import { defer, from, retry } from 'rxjs';

let first = true;
const stream$ = defer(() => {
  const fail = first;
  first = false;
  return from(
    (function* () {
      yield 1;
      yield 2;
      if (fail) throw new Error('dropped');
      yield 3;
    })(),
  );
});

// retry resubscribes from the start, so values repeat.
stream$.pipe(retry(1)).subscribe((v) => console.log(v));
```

```text
1
2
1
2
3
```

Retry only what is safe to run again. Requests that create data need idempotency on the server.

## Timeouts

```ts
import { catchError, map, of, timeout, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  const log = (...parts: unknown[]) => console.log(scheduler.now(), ...parts);

  timer(500)
    .pipe(
      map(() => 'data'),
      timeout({ first: 200 }),
      catchError((e: Error) => of(`fallback after ${e.name}`)),
    )
    .subscribe((v) => log(v));
});
```

```text
200 fallback after TimeoutError
```

## The order of retry and catchError

```ts
import { catchError, map, of, retry, throwError } from 'rxjs';

let calls = 0;
const request$ = of(null).pipe(
  map(() => {
    calls += 1;
    throw new Error('x');
  }),
);

calls = 0;
request$.pipe(retry(2), catchError(() => of('fallback'))).subscribe(() => console.log('retry first:', calls));

calls = 0;
request$.pipe(catchError(() => of('fallback')), retry(2)).subscribe(() => console.log('catch first:', calls));
```

```text
retry first: 3
catch first: 1
```

`catchError` before `retry` turns the error into a value, leaving nothing to retry.

## Related materials

- [Expert theory](expert.en.md)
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
