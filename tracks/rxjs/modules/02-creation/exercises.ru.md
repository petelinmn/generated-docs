---
title: "Упражнения: 02 · Создание потоков"
lang: ru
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

# Упражнения: 02 · Создание потоков

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены `tsc --strict` и запуском.

## 1. Обратный отсчёт

**Задача:** сделайте поток 3, 2, 1 с интервалом 1 с и проверьте в виртуальном времени.

**Ожидаемый результат:** Значения в 0, 1000 и 2000 мс.

<details><summary>Подсказка</summary>

`timer(0, 1000)` с `map` и `take`.

</details>

<details><summary>Решение</summary>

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

## 2. Ленивое чтение

**Задача:** сделайте поток, отдающий текущую длину массива в момент подписки.

**Ожидаемый результат:** `1`, затем `3`.

<details><summary>Подсказка</summary>

`defer`.

</details>

<details><summary>Решение</summary>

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

## 3. Колбэк как поток

**Задача:** оберните `setTimeout`-API `delayedUpper(text, done)` в поток.

**Ожидаемый результат:** `ABC`.

<details><summary>Подсказка</summary>

`bindCallback`.

</details>

<details><summary>Решение</summary>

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
