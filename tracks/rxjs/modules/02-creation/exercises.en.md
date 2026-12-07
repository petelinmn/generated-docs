---
title: "Exercises: 02 · Creating streams"
lang: en
track: rxjs
kind: module
doc: exercises
slug: 02-creation
part: 1
tags: [rxjs, observables, creation-functions, events]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Exercises: 02 · Creating streams

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with `tsc --strict` and run.

## 1. Countdown

**Task:** build a stream 3, 2, 1 one second apart and check it in virtual time.

**Expected result:** Values at 0, 1000 and 2000 ms.

<details><summary>Hint</summary>

`timer(0, 1000)` with `map` and `take`.

</details>

<details><summary>Solution</summary>

```ts
import { map, take, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const countdown$ = timer(0, 1000).pipe(
  map((i) => 3 - i),
  take(3),
);

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  countdown$.subscribe((v) => console.log(scheduler.now(), v));
});
```

```text
0 3
1000 2
2000 1
```

</details>

## 2. A lazy read

**Task:** make a stream that emits the length of an array as it is at subscribe time.

**Expected result:** `1`, then `3`.

<details><summary>Hint</summary>

`defer`.

</details>

<details><summary>Solution</summary>

```ts
import { defer, of } from 'rxjs';

const items = ['a'];
const length$ = defer(() => of(items.length));

length$.subscribe((n) => console.log(n));
items.push('b', 'c');
length$.subscribe((n) => console.log(n));
```

```text
1
3
```

</details>

## 3. A callback as a stream

**Task:** wrap the `setTimeout`-based API `delayedUpper(text, done)` as a stream.

**Expected result:** `ABC`.

<details><summary>Hint</summary>

`bindCallback`.

</details>

<details><summary>Solution</summary>

```ts
import { bindCallback } from 'rxjs';

const delayedUpper = (text: string, done: (result: string) => void) => {
  setTimeout(() => done(text.toUpperCase()), 10);
};

bindCallback(delayedUpper)('abc').subscribe((v) => console.log(v));
```

```text
ABC
```

</details>
