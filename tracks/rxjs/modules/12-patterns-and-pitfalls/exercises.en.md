---
title: "Exercises: 12 · Patterns and pitfalls"
lang: en
track: rxjs
kind: module
doc: exercises
slug: 12-patterns-and-pitfalls
part: 3
tags: [rxjs, patterns, state-management, memory-leaks]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Exercises: 12 · Patterns and pitfalls

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with `tsc --strict` and run.

## 1. Undo

**Task:** derive a history from `push` and `undo` actions.

**Expected result:** `a / a,b / a`.

<details><summary>Hint</summary>

`scan` over an array.

</details>

<details><summary>Solution</summary>

```ts
import { from, scan, skip, toArray } from 'rxjs';

type Action = { type: 'push'; value: string } | { type: 'undo' };

from<Action[]>([{ type: 'push', value: 'a' }, { type: 'push', value: 'b' }, { type: 'undo' }])
  .pipe(
    scan((history, action) => (action.type === 'push' ? [...history, action.value] : history.slice(0, -1)), [] as string[]),
    toArray(),
  )
  .subscribe((states) => console.log(states.map((s) => s.join()).join(' / ')));
```

```text
a / a,b / a
```

</details>

## 2. A loading indicator

**Task:** count active requests and emit `true` while there is more than zero.

**Expected result:** `false true false`.

<details><summary>Hint</summary>

`scan` over `+1`/`-1` with `distinctUntilChanged`.

</details>

<details><summary>Solution</summary>

```ts
import { distinctUntilChanged, map, scan, startWith, Subject } from 'rxjs';

const delta$ = new Subject<1 | -1>();
const loading$ = delta$.pipe(
  scan((active, d) => active + d, 0),
  startWith(0),
  map((active) => active > 0),
  distinctUntilChanged(),
);

const seen: boolean[] = [];
loading$.subscribe((v) => seen.push(v));
delta$.next(1);
delta$.next(1);
delta$.next(-1);
delta$.next(-1);
console.log(seen.join(' '));
```

```text
false true false
```

</details>

## 3. Autosave

**Task:** save after a 200 ms pause, in order; skip unchanged text.

**Expected result:** `save a`, `save ab`.

<details><summary>Hint</summary>

`debounceTime`, `distinctUntilChanged`, `concatMap`.

</details>

<details><summary>Solution</summary>

```ts
import { concatMap, debounceTime, distinctUntilChanged, map, merge, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  const edit = (ms: number, text: string) => timer(ms).pipe(map(() => text));
  const save = (text: string) => timer(50).pipe(map(() => `save ${text}`));

  merge(edit(0, 'a'), edit(500, 'ab'), edit(1000, 'ab'))
    .pipe(debounceTime(200), distinctUntilChanged(), concatMap(save))
    .subscribe((v) => console.log(v));
});
```

```text
save a
save ab
```

</details>
