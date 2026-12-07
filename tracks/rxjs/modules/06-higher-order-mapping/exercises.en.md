---
title: "Exercises: 06 · Higher-order mapping"
lang: en
track: rxjs
kind: module
doc: exercises
slug: 06-higher-order-mapping
part: 2
tags: [rxjs, operators, switchmap, concurrency]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Exercises: 06 · Higher-order mapping

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with `tsc --strict` and run.

## 1. A user's orders

**Task:** from an id stream load a name and then orders; produce one line.

**Expected result:** `Ann: 2 orders`.

<details><summary>Hint</summary>

Two `switchMap`s, or `switchMap` plus `map`.

</details>

<details><summary>Solution</summary>

```ts
import { map, of, switchMap } from 'rxjs';

const user = (id: number) => of({ id, name: 'Ann' });
const orders = (_userId: number) => of(['a', 'b']);

of(1)
  .pipe(
    switchMap(user),
    switchMap((u) => orders(u.id).pipe(map((list) => `${u.name}: ${list.length} orders`))),
  )
  .subscribe((v) => console.log(v));
```

```text
Ann: 2 orders
```

</details>

## 2. A resilient search

**Task:** the query `boom` fails; search must keep working for later queries.

**Expected result:** `result a`, `failed`, `result c`.

<details><summary>Hint</summary>

`catchError` inside `switchMap`.

</details>

<details><summary>Solution</summary>

```ts
import { catchError, from, of, switchMap, throwError } from 'rxjs';

const search = (q: string) => (q === 'boom' ? throwError(() => new Error('x')) : of(`result ${q}`));

from(['a', 'boom', 'c'])
  .pipe(switchMap((q) => search(q).pipe(catchError(() => of('failed')))))
  .subscribe((v) => console.log(v));
```

```text
result a
failed
result c
```

</details>

## 3. Download progress

**Task:** download 4 files at most two at a time and count the finished ones.

**Expected result:** `1/4` … `4/4`.

<details><summary>Hint</summary>

`mergeMap` with a limit, then `scan`.

</details>

<details><summary>Solution</summary>

```ts
import { delay, from, mergeMap, of, scan } from 'rxjs';

const files = ['a', 'b', 'c', 'd'];
const download = (name: string) => of(name).pipe(delay(10));

from(files)
  .pipe(
    mergeMap(download, 2),
    scan((done) => done + 1, 0),
  )
  .subscribe((done) => console.log(`${done}/${files.length}`));
```

```text
1/4
2/4
3/4
4/4
```

</details>
