---
title: "Упражнения: 06 · Операторы высшего порядка"
lang: ru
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

# Упражнения: 06 · Операторы высшего порядка

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены `tsc --strict` и запуском.

## 1. Заказы пользователя

**Задача:** по потоку идентификаторов загрузите имя и затем заказы; результат одной строкой.

**Ожидаемый результат:** `Ann: 2 orders`.

<details><summary>Подсказка</summary>

Два вложенных `switchMap` или `switchMap` и `map`.

</details>

<details><summary>Решение</summary>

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

## 2. Устойчивый поиск

**Задача:** запрос `boom` падает; поиск должен продолжать работать для следующих запросов.

**Ожидаемый результат:** `result a`, `failed`, `result c`.

<details><summary>Подсказка</summary>

`catchError` внутри `switchMap`.

</details>

<details><summary>Решение</summary>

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

## 3. Прогресс загрузки

**Задача:** загрузите 4 файла не более чем по два и считайте готовые.

**Ожидаемый результат:** `1/4` … `4/4`.

<details><summary>Подсказка</summary>

`mergeMap` с пределом и `scan`.

</details>

<details><summary>Решение</summary>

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
