---
title: "Упражнения: 04 · Операторы времени"
lang: ru
track: rxjs
kind: module
doc: exercises
slug: 04-time-operators
part: 1
tags: [rxjs, operators, debounce, throttling, timeouts]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Упражнения: 04 · Операторы времени

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены `tsc --strict` и запуском.

## 1. Поиск

**Задача:** из нажатий `r`(0), `rx`(100), `rxj`(200), `rxjs`(800) отдавайте запрос после паузы 300 мс.

**Ожидаемый результат:** `500 rxj` и `800 rxjs`.

<details><summary>Подсказка</summary>

`debounceTime(300)`.

</details>

<details><summary>Решение</summary>

```ts
import { debounceTime, map, merge, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  const at = (ms: number, value: string) => timer(ms).pipe(map(() => value));
  merge(at(0, 'r'), at(100, 'rx'), at(200, 'rxj'), at(800, 'rxjs'))
    .pipe(debounceTime(300))
    .subscribe((q) => console.log(scheduler.now(), q));
});
```

```text
500 rxj
800 rxjs
```

</details>

## 2. Двойной клик

**Задача:** из кликов в 0, 100, 600 и 1500 мс найдите пары с интервалом не больше 250 мс.

**Ожидаемый результат:** Один двойной клик в 100 мс.

<details><summary>Подсказка</summary>

`timeInterval` и `filter`.

</details>

<details><summary>Решение</summary>

```ts
import { filter, map, merge, skip, timeInterval, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  const click = (ms: number) => timer(ms).pipe(map(() => 'click'));
  merge(click(0), click(100), click(600), click(1500))
    .pipe(
      timeInterval(),
      skip(1), // the first interval is measured from subscribe
      filter((c) => c.interval <= 250),
    )
    .subscribe(() => console.log('double click at', scheduler.now()));
});
```

```text
double click at 100
```

</details>

## 3. Медленный запрос

**Задача:** запрос длится 500 мс; при ожидании дольше 200 мс отдайте `cached`.

**Ожидаемый результат:** `200 cached`.

<details><summary>Подсказка</summary>

`timeout` с `first` и `with`.

</details>

<details><summary>Решение</summary>

```ts
import { map, of, timeout, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  const request$ = timer(500).pipe(map(() => 'fresh'));
  request$
    .pipe(timeout({ first: 200, with: () => of('cached') }))
    .subscribe((v) => console.log(scheduler.now(), v));
});
```

```text
200 cached
```

</details>
