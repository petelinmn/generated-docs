---
title: "Упражнения: 03 · Базовые операторы"
lang: ru
track: rxjs
kind: module
doc: exercises
slug: 03-basic-operators
part: 1
tags: [rxjs, operators, filtering, transformation]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Упражнения: 03 · Базовые операторы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены `tsc --strict` и запуском.

## 1. Баланс счёта

**Задача:** из потока операций `+100, -30, -100, +50` получите баланс, отклоняя уход в минус.

**Ожидаемый результат:** `100 70 70 120`.

<details><summary>Подсказка</summary>

`scan` с проверкой.

</details>

<details><summary>Решение</summary>

```ts
import { from, scan, toArray } from 'rxjs';

from([100, -30, -100, 50])
  .pipe(
    scan((balance, amount) => (balance + amount < 0 ? balance : balance + amount), 0),
    toArray(),
  )
  .subscribe((v) => console.log(v.join(' ')));
```

```text
100 70 70 120
```

</details>

## 2. Только изменения

**Задача:** из показаний датчика выдавайте значение, только если оно отличается от предыдущего выданного больше чем на 2.

**Ожидаемый результат:** `20 24 21`.

<details><summary>Подсказка</summary>

Компаратор у `distinctUntilChanged`.

</details>

<details><summary>Решение</summary>

```ts
import { distinctUntilChanged, from, toArray } from 'rxjs';

from([20, 21, 22, 24, 23, 21])
  .pipe(
    distinctUntilChanged((last, next) => Math.abs(next - last) <= 2),
    toArray(),
  )
  .subscribe((v) => console.log(v.join(' ')));
```

```text
20 24 21
```

</details>

## 3. Скользящее среднее

**Задача:** выдайте среднее по последним трём значениям.

**Ожидаемый результат:** `2 3 4`.

<details><summary>Подсказка</summary>

`scan`, хранящий окно, затем `filter`.

</details>

<details><summary>Решение</summary>

```ts
import { filter, from, map, scan, toArray } from 'rxjs';

from([1, 2, 3, 4, 5])
  .pipe(
    scan<number, number[]>((window, x) => [...window, x].slice(-3), []),
    filter((window) => window.length === 3),
    map((window) => window.reduce((a, b) => a + b, 0) / 3),
    toArray(),
  )
  .subscribe((v) => console.log(v.join(' ')));
```

```text
2 3 4
```

</details>
