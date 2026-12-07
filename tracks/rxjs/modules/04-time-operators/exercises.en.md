---
title: "Exercises: 04 · Time operators"
lang: en
track: rxjs
kind: module
doc: exercises
slug: 04-time-operators
part: 1
tags: [rxjs, operators, debounce, throttling, timeouts]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Exercises: 04 · Time operators

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with `tsc --strict` and run.

## 1. Search

**Task:** from keystrokes `r`(0), `rx`(100), `rxj`(200), `rxjs`(800) emit a query after a 300 ms pause.

**Expected result:** `500 rxj` and `800 rxjs`.

<details><summary>Hint</summary>

`debounceTime(300)`.

</details>

<details><summary>Solution</summary>

```ts
import { debounceTime, map, merge, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  const at = (ms: number, value: string) => timer(ms).pipe(map(() => value));
  merge(at(0, 'r'), at(100, 'rx'), at(200, 'rxj'), at(800, 'rxjs'))
    .pipe(debounceTime(300))
    .subscribe((q) => console.log(scheduler.now(), q));
});
```

```text
500 rxj
800 rxjs
```

</details>

## 2. Double click

**Task:** from clicks at 0, 100, 600 and 1500 ms find pairs no more than 250 ms apart.

**Expected result:** One double click at 100 ms.

<details><summary>Hint</summary>

`timeInterval` and `filter`.

</details>

<details><summary>Solution</summary>

```ts
import { filter, map, merge, skip, timeInterval, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  const click = (ms: number) => timer(ms).pipe(map(() => 'click'));
  merge(click(0), click(100), click(600), click(1500))
    .pipe(
      timeInterval(),
      skip(1), // the first interval is measured from subscribe
      filter((c) => c.interval <= 250),
    )
    .subscribe(() => console.log('double click at', scheduler.now()));
});
```

```text
double click at 100
```

</details>

## 3. A slow request

**Task:** a request takes 500 ms; if the wait exceeds 200 ms emit `cached`.

**Expected result:** `200 cached`.

<details><summary>Hint</summary>

`timeout` with `first` and `with`.

</details>

<details><summary>Solution</summary>

```ts
import { map, of, timeout, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  const request$ = timer(500).pipe(map(() => 'fresh'));
  request$
    .pipe(timeout({ first: 200, with: () => of('cached') }))
    .subscribe((v) => console.log(scheduler.now(), v));
});
```

```text
200 cached
```

</details>
