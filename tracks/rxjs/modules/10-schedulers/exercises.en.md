---
title: "Exercises: 10 · Schedulers"
lang: en
track: rxjs
kind: module
doc: exercises
slug: 10-schedulers
part: 3
tags: [rxjs, schedulers, event-loop]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Exercises: 10 · Schedulers

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with `tsc --strict` and run.

## 1. Output order

**Task:** make the values print after `ready` without reordering lines.

**Expected result:** `ready 1 2`.

<details><summary>Hint</summary>

`observeOn(asapScheduler)`.

</details>

<details><summary>Solution</summary>

```ts
import { asapScheduler, observeOn, of } from 'rxjs';

of(1, 2)
  .pipe(observeOn(asapScheduler))
  .subscribe((v) => console.log(v));
console.log('ready');
```

```text
ready
1
2
```

</details>

## 2. Work in chunks

**Task:** process numbers in chunks of 3, yielding between chunks.

**Expected result:** `6`, `tick`, `15`, `7`: the timer ran between chunks.

<details><summary>Hint</summary>

`bufferCount` plus `concatMap` with `scheduled`.

</details>

<details><summary>Solution</summary>

```ts
import { asyncScheduler, bufferCount, concatMap, from, map, scheduled } from 'rxjs';

from([1, 2, 3, 4, 5, 6, 7])
  .pipe(
    bufferCount(3),
    concatMap((chunk) => scheduled([chunk], asyncScheduler)),
    map((chunk) => chunk.reduce((a, b) => a + b)),
  )
  .subscribe((sum) => {
    console.log(sum);
    if (sum === 6) setTimeout(() => console.log('tick'), 0); // runs between chunks
  });
```

```text
6
tick
15
7
```

</details>

## 3. A countdown

**Task:** write `countdown(n, scheduler)` and check it with a virtual scheduler.

**Expected result:** `3@0 2@1000 1@2000 0@3000`.

<details><summary>Hint</summary>

`timer(0, 1000, scheduler)` with `take`.

</details>

<details><summary>Solution</summary>

```ts
import { map, type SchedulerLike, take, timer, VirtualTimeScheduler } from 'rxjs';

const countdown = (n: number, scheduler: SchedulerLike) =>
  timer(0, 1000, scheduler).pipe(
    take(n + 1),
    map((i) => n - i),
  );

const scheduler = new VirtualTimeScheduler();
const seen: string[] = [];
countdown(3, scheduler).subscribe((v) => seen.push(`${v}@${scheduler.now()}`));
scheduler.flush();
console.log(seen.join(' '));
```

```text
3@0 2@1000 1@2000 0@3000
```

</details>
