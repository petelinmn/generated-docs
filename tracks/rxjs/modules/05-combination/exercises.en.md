---
title: "Exercises: 05 · Combining streams"
lang: en
track: rxjs
kind: module
doc: exercises
slug: 05-combination
part: 2
tags: [rxjs, operators, combination, forkjoin]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Exercises: 05 · Combining streams

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with `tsc --strict` and run.

## 1. A user summary

**Task:** combine a name stream and an order count stream into one object.

**Expected result:** `{"name":"Ann","orders":3}`.

<details><summary>Hint</summary>

`forkJoin` with an object.

</details>

<details><summary>Solution</summary>

```ts
import { forkJoin, of } from 'rxjs';

forkJoin({ name: of('Ann'), orders: of(3) }).subscribe((v) => console.log(JSON.stringify(v)));
```

```text
{"name":"Ann","orders":3}
```

</details>

## 2. Filtering a list

**Task:** recompute the list when the query or the items change.

**Expected result:** `["apple","apricot"]`, then `["apple"]`.

<details><summary>Hint</summary>

`combineLatest` and `BehaviorSubject`.

</details>

<details><summary>Solution</summary>

```ts
import { BehaviorSubject, combineLatest, map } from 'rxjs';

const items$ = new BehaviorSubject(['apple', 'banana', 'apricot']);
const query$ = new BehaviorSubject('ap');

combineLatest([items$, query$])
  .pipe(map(([items, query]) => items.filter((i) => i.startsWith(query))))
  .subscribe((v) => console.log(JSON.stringify(v)));

query$.next('app');
```

```text
["apple","apricot"]
["apple"]
```

</details>

## 3. Cache or network

**Task:** show the cache at once and then the network answer.

**Expected result:** `cached`, then `fresh`.

<details><summary>Hint</summary>

`concat`.

</details>

<details><summary>Solution</summary>

```ts
import { concat, delay, of } from 'rxjs';

const cache$ = of('cached');
const network$ = of('fresh').pipe(delay(20));

concat(cache$, network$).subscribe((v) => console.log(v));
```

```text
cached
fresh
```

</details>
