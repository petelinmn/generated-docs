---
title: "08 · Обработка ошибок: продвинутая теория"
lang: ru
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

# 08 · Обработка ошибок: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Растущая задержка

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

## Повторять не всё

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

## Повтор начинает сначала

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

Повторяйте только то, что безопасно выполнить ещё раз. Запросы, создающие данные, требуют идемпотентности на сервере.

## Тайм-аут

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

## Порядок retry и catchError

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

`catchError` перед `retry` превращает ошибку в значение, и повторять уже нечего.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [06 · Операторы высшего порядка](../../modules/06-higher-order-mapping/overview.ru.md)
- [07 · Subject и разделение потока](../../modules/07-subjects-and-sharing/overview.ru.md)
- [Ошибки и отладка](../../../javascript/modules/14-errors-and-debugging/overview.ru.md)

## Источники

- [catchError](https://rxjs.dev/api/operators/catchError)
- [retry](https://rxjs.dev/api/operators/retry)
- [repeat](https://rxjs.dev/api/operators/repeat)
- [finalize](https://rxjs.dev/api/operators/finalize)
- [timeout](https://rxjs.dev/api/operators/timeout)
- [Observer](https://rxjs.dev/guide/observer)
