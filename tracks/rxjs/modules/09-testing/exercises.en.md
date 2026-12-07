---
title: "Exercises: 09 · Testing streams"
lang: en
track: rxjs
kind: module
doc: exercises
slug: 09-testing
part: 2
tags: [rxjs, testing, marble-testing, virtual-time]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Exercises: 09 · Testing streams

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with `tsc --strict` and run.

## 1. Testing a filter

**Task:** marble-test an operator that passes strings of length 3 or more.

**Expected result:** `passed`.

<details><summary>Hint</summary>

`cold` with a value object.

</details>

<details><summary>Solution</summary>

```ts
import assert from 'node:assert/strict';
import { filter } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler((actual, expected) => assert.deepStrictEqual(actual, expected));

scheduler.run(({ cold, expectObservable }) => {
  const source$ = cold('-a-b-c|', { a: 'rx', b: 'rxjs', c: 'map' });
  expectObservable(source$.pipe(filter((s) => s.length >= 3))).toBe('---b-c|', { b: 'rxjs', c: 'map' });
});
console.log('passed');
```

```text
passed
```

</details>

## 2. Testing a search

**Task:** `debounceTime(300)`, then `switchMap` to a supplied search: exactly one request must be made.

**Expected result:** `queries: rxjs`.

<details><summary>Hint</summary>

Pass the search in and record its arguments.

</details>

<details><summary>Solution</summary>

```ts
import assert from 'node:assert/strict';
import { debounceTime, type Observable, switchMap } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const search = (input$: Observable<string>, api: (q: string) => Observable<string>) =>
  input$.pipe(debounceTime(300), switchMap(api));

const scheduler = new TestScheduler((actual, expected) => assert.deepStrictEqual(actual, expected));
const queries: string[] = [];

scheduler.run(({ cold, hot, expectObservable }) => {
  const input$ = hot('a 99ms b', { a: 'rx', b: 'rxjs' });
  const api = (q: string) => {
    queries.push(q);
    return cold('10ms (r|)', { r: `found ${q}` });
  };

  expectObservable(search(input$, api)).toBe('410ms r', { r: 'found rxjs' });
});
console.log('queries:', queries.join(','));
```

```text
queries: rxjs
```

</details>

## 3. Testing an error

**Task:** verify that `retry(1)` subscribes twice and then errors.

**Expected result:** `passed`.

<details><summary>Hint</summary>

`expectSubscriptions` shows both subscriptions.

</details>

<details><summary>Solution</summary>

```ts
import assert from 'node:assert/strict';
import { retry } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler((actual, expected) => assert.deepStrictEqual(actual, expected));

scheduler.run(({ cold, expectObservable, expectSubscriptions }) => {
  const failing$ = cold('--#');

  expectObservable(failing$.pipe(retry(1))).toBe('----#');
  expectSubscriptions(failing$.subscriptions).toBe(['^-!', '--^-!']);
});
console.log('passed');
```

```text
passed
```

</details>
