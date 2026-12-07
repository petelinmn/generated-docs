---
title: "Exercises: 03 · Basic operators"
lang: en
track: rxjs
kind: module
doc: exercises
slug: 03-basic-operators
part: 1
tags: [rxjs, operators, filtering, transformation]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Exercises: 03 · Basic operators

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with `tsc --strict` and run.

## 1. Account balance

**Task:** from the operations `+100, -30, -100, +50` produce the balance, rejecting overdrafts.

**Expected result:** `100 70 70 120`.

<details><summary>Hint</summary>

`scan` with a check.

</details>

<details><summary>Solution</summary>

```ts
import { from, scan, toArray } from 'rxjs';

from([100, -30, -100, 50])
  .pipe(
    scan((balance, amount) => (balance + amount < 0 ? balance : balance + amount), 0),
    toArray(),
  )
  .subscribe((v) => console.log(v.join(' ')));
```

```text
100 70 70 120
```

</details>

## 2. Only the changes

**Task:** from sensor readings emit a value only when it differs from the last emitted one by more than 2.

**Expected result:** `20 24 21`.

<details><summary>Hint</summary>

A comparator for `distinctUntilChanged`.

</details>

<details><summary>Solution</summary>

```ts
import { distinctUntilChanged, from, toArray } from 'rxjs';

from([20, 21, 22, 24, 23, 21])
  .pipe(
    distinctUntilChanged((last, next) => Math.abs(next - last) <= 2),
    toArray(),
  )
  .subscribe((v) => console.log(v.join(' ')));
```

```text
20 24 21
```

</details>

## 3. A moving average

**Task:** emit the average of the last three values.

**Expected result:** `2 3 4`.

<details><summary>Hint</summary>

`scan` keeping a window, then `filter`.

</details>

<details><summary>Solution</summary>

```ts
import { filter, from, map, scan, toArray } from 'rxjs';

from([1, 2, 3, 4, 5])
  .pipe(
    scan<number, number[]>((window, x) => [...window, x].slice(-3), []),
    filter((window) => window.length === 3),
    map((window) => window.reduce((a, b) => a + b, 0) / 3),
    toArray(),
  )
  .subscribe((v) => console.log(v.join(' ')));
```

```text
2 3 4
```

</details>
