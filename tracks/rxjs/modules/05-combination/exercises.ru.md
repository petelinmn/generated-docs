---
title: "Упражнения: 05 · Комбинирование потоков"
lang: ru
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

# Упражнения: 05 · Комбинирование потоков

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены `tsc --strict` и запуском.

## 1. Сводка пользователя

**Задача:** объедините потоки имени и числа заказов в один объект.

**Ожидаемый результат:** `{"name":"Ann","orders":3}`.

<details><summary>Подсказка</summary>

`forkJoin` с объектом.

</details>

<details><summary>Решение</summary>

```ts
import { forkJoin, of } from 'rxjs';

forkJoin({ name: of('Ann'), orders: of(3) }).subscribe((v) => console.log(JSON.stringify(v)));
```

```text
{"name":"Ann","orders":3}
```

</details>

## 2. Фильтр списка

**Задача:** пересчитывайте список при изменении запроса или самих элементов.

**Ожидаемый результат:** `["apple","apricot"]`, затем `["apple"]`.

<details><summary>Подсказка</summary>

`combineLatest` и `BehaviorSubject`.

</details>

<details><summary>Решение</summary>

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

## 3. Кеш или сеть

**Задача:** покажите кеш сразу, а затем ответ сети.

**Ожидаемый результат:** `cached`, затем `fresh`.

<details><summary>Подсказка</summary>

`concat`.

</details>

<details><summary>Решение</summary>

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
