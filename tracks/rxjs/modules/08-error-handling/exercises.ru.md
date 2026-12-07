---
title: "Упражнения: 08 · Обработка ошибок"
lang: ru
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

# Упражнения: 08 · Обработка ошибок

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены `tsc --strict` и запуском.

## 1. Запасной источник

**Задача:** если основной источник падает, берите значение из кэша и пометьте это.

**Ожидаемый результат:** `cache: v1`.

<details><summary>Подсказка</summary>

`catchError` с другим потоком.

</details>

<details><summary>Решение</summary>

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

## 2. Состояние запроса

**Задача:** превратите запрос в поток `loading`, затем `data` или `failed`.

**Ожидаемый результат:** `loading data ann` и `loading failed 500`.

<details><summary>Подсказка</summary>

`map`, `catchError`, `startWith`.

</details>

<details><summary>Решение</summary>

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

## 3. Свой оператор повторов

**Задача:** `retryTransient(times)` повторяет только ошибки с `transient: true`.

**Ожидаемый результат:** Три попытки, затем `ok`.

<details><summary>Подсказка</summary>

`retry` с функцией `delay`.

</details>

<details><summary>Решение</summary>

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
