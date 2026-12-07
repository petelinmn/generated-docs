---
title: "Exercises: 08 · Error handling"
lang: en
track: rxjs
kind: module
doc: exercises
slug: 08-error-handling
part: 2
tags: [rxjs, error-handling, retry]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Exercises: 08 · Error handling

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with `tsc --strict` and run.

## 1. A fallback source

**Task:** if the primary source fails, take the cached value and mark it.

**Expected result:** `cache: v1`.

<details><summary>Hint</summary>

`catchError` with another stream.

</details>

<details><summary>Solution</summary>

```ts
import { catchError, map, of, throwError } from 'rxjs';

const primary$ = throwError(() => new Error('down'));
const cache$ = of('v1').pipe(map((v) => `cache: ${v}`));

primary$.pipe(catchError(() => cache$)).subscribe((v) => console.log(v));
```

```text
cache: v1
```

</details>

## 2. Request state

**Task:** turn a request into `loading`, then `data` or `failed`.

**Expected result:** `loading data ann` and `loading failed 500`.

<details><summary>Hint</summary>

`map`, `catchError`, `startWith`.

</details>

<details><summary>Solution</summary>

```ts
import { catchError, map, type Observable, of, startWith, throwError, toArray } from 'rxjs';

type State = { status: 'loading' } | { status: 'data'; value: string } | { status: 'failed'; reason: string };

const toState = (request$: Observable<string>): Observable<State> =>
  request$.pipe(
    map((value): State => ({ status: 'data', value })),
    catchError((e: Error) => of<State>({ status: 'failed', reason: e.message })),
    startWith<State>({ status: 'loading' }),
  );

const print = (states: State[]) =>
  console.log(states.map((s) => (s.status === 'data' ? `data ${s.value}` : s.status === 'failed' ? `failed ${s.reason}` : s.status)).join(' '));

toState(of('ann')).pipe(toArray()).subscribe(print);
toState(throwError(() => new Error('500'))).pipe(toArray()).subscribe(print);
```

```text
loading data ann
loading failed 500
```

</details>

## 3. A custom retry operator

**Task:** `retryTransient(times)` retries only errors with `transient: true`.

**Expected result:** Three attempts, then `ok`.

<details><summary>Hint</summary>

`retry` with a `delay` function.

</details>

<details><summary>Solution</summary>

```ts
import { defer, type MonoTypeOperatorFunction, of, retry, throwError, timer } from 'rxjs';

const retryTransient = <T>(times: number): MonoTypeOperatorFunction<T> =>
  retry({
    count: times,
    delay: (error: { transient?: boolean }) => (error.transient ? timer(1) : throwError(() => error)),
  });

let attempts = 0;
defer(() => {
  attempts += 1;
  console.log('attempt', attempts);
  return attempts < 3 ? throwError(() => ({ transient: true })) : of('ok');
})
  .pipe(retryTransient(5))
  .subscribe((v) => console.log(v));
```

```text
attempt 1
attempt 2
attempt 3
ok
```

</details>
