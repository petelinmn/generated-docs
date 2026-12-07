---
title: "Упражнения: 10 · Планировщики"
lang: ru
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

# Упражнения: 10 · Планировщики

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены `tsc --strict` и запуском.

## 1. Порядок вывода

**Задача:** добейтесь, чтобы значения напечатались после `ready`, не меняя порядок строк.

**Ожидаемый результат:** `ready 1 2`.

<details><summary>Подсказка</summary>

`observeOn(asapScheduler)`.

</details>

<details><summary>Решение</summary>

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

## 2. Работа порциями

**Задача:** обработайте числа порциями по 3, отдавая управление между порциями.

**Ожидаемый результат:** `6`, `tick`, `15`, `7`: таймер успел сработать между порциями.

<details><summary>Подсказка</summary>

`bufferCount` и `scheduled`/`concatMap`.

</details>

<details><summary>Решение</summary>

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

## 3. Обратный отсчёт

**Задача:** функция `countdown(n, scheduler)`; проверьте на виртуальном планировщике.

**Ожидаемый результат:** `3@0 2@1000 1@2000 0@3000`.

<details><summary>Подсказка</summary>

`timer(0, 1000, scheduler)` и `take`.

</details>

<details><summary>Решение</summary>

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
